#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.DependencyInjection;
using AvalonDox.Mvvm;
using AvalonDox.Serializer.Xml;
using AvalonDox.Themes.Type1Legacy;
using AvalonDox.Themes.Type2Hybrid;
using AvalonDox.Themes.Type3New;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace AvalonDoxTest
{
	/// <summary>
	/// Architectural guardrails for Phase 2 (<c>net48</c> hardening):
	/// verifies that <c>AvalonDox.DependencyInjection</c> stays locked at
	/// <c>Microsoft.Extensions.DependencyInjection.Abstractions 2.1.1</c> with zero Microsoft OOB BCL
	/// dependencies, that the other 7 component assemblies reference only inbox BCL/WPF + sibling
	/// <c>AvalonDox*</c> assemblies, and that shipped sample <c>.exe.config</c> files need zero binding redirects.
	/// </summary>
	[TestFixture]
	[Category("Unit")]
	public class ComponentDependencyAuditTests
	{
		private static readonly HashSet<string> AllowedInboxReferences = new HashSet<string>(StringComparer.Ordinal)
		{
			"mscorlib",
			"netstandard",
			"System",
			"System.Core",
			"System.Xml",
			"System.Xml.Linq",
			"System.Xaml",
			"WindowsBase",
			"PresentationCore",
			"PresentationFramework",
			"UIAutomationProvider",
			"UIAutomationTypes",
		};

		private static readonly HashSet<string> AllowedSiblingComponentReferences = new HashSet<string>(StringComparer.Ordinal)
		{
			"AvalonDox",
			"AvalonDox.Core",
			"AvalonDox.Mvvm",
			"AvalonDox.Themes.Type3New",
		};

		private static readonly string[] BannedOrOobAssemblies =
		{
			"System.Text.Json",
			"System.Text.Encodings.Web",
			"Microsoft.Bcl.AsyncInterfaces",
			"System.Memory",
			"System.Buffers",
			"System.Runtime.CompilerServices.Unsafe",
			"System.Threading.Tasks.Extensions",
			"System.Numerics.Vectors",
			"System.ValueTuple",
			"CommunityToolkit.Mvvm",
		};

		[Test]
		public void AvalonDoxDependencyInjection_ManifestLocksAbstractionsAtExact211_WithZeroOobDeps()
		{
			var diAssembly = typeof(DockLayoutBuilder).Assembly;
			var refs = diAssembly.GetReferencedAssemblies();
			var refNames = refs.Select(r => r.Name!).ToArray();

			var abstractionsRef = refs.SingleOrDefault(
				r => string.Equals(r.Name, "Microsoft.Extensions.DependencyInjection.Abstractions", StringComparison.Ordinal));

			var loadedAbstractions = typeof(IServiceCollection).Assembly.GetName();
			var loadedContainer = typeof(ServiceCollection).Assembly.GetName();

			Assert.Multiple(() =>
			{
				Assert.That(
					refNames,
					Is.EquivalentTo(new[]
					{
						"netstandard",
						"AvalonDox.Core",
						"AvalonDox.Mvvm",
						"Microsoft.Extensions.DependencyInjection.Abstractions",
					}),
					"AvalonDox.DependencyInjection must reference only netstandard, Core, Mvvm, and M.E.DI.Abstractions.");

				Assert.That(abstractionsRef, Is.Not.Null);
				Assert.That(abstractionsRef!.Version, Is.EqualTo(new Version(2, 1, 1, 0)),
					"AvalonDox.DependencyInjection must stay locked against M.E.DI.Abstractions 2.1.1.0.");

				Assert.That(loadedAbstractions.Version, Is.EqualTo(new Version(2, 1, 1, 0)));
				Assert.That(loadedContainer.Version, Is.EqualTo(new Version(2, 1, 1, 0)));

				var containerRefs = typeof(ServiceCollection).Assembly
					.GetReferencedAssemblies()
					.Select(r => r.Name!)
					.ToArray();

				Assert.That(
					containerRefs,
					Is.SubsetOf(new[] { "mscorlib", "System.Core", "netstandard", "Microsoft.Extensions.DependencyInjection.Abstractions" }),
					"M.E.DI 2.1.1 on net48 must not pull Microsoft.Bcl.AsyncInterfaces or any OOB BCL assembly.");
			});
		}

		[Test]
		public void SevenCoreAndThemeComponentAssemblies_HaveZeroExternalNuGetReferences()
		{
			var nonDiComponentAssemblies = new[]
			{
				typeof(IDockable).Assembly,
				typeof(DockingManager).Assembly,
				typeof(DockableBase).Assembly,
				typeof(XmlLayoutSerializer).Assembly,
				typeof(VisualStudio2010BlueTheme).Assembly,
				typeof(Vs2013DarkTheme).Assembly,
				typeof(VS2022DarkTheme).Assembly,
			};

			Assert.Multiple(() =>
			{
				foreach (var assembly in nonDiComponentAssemblies)
				{
					var asmName = assembly.GetName().Name!;
					foreach (var reference in assembly.GetReferencedAssemblies())
					{
						var refName = reference.Name!;
						bool isAllowed = AllowedInboxReferences.Contains(refName)
							|| AllowedSiblingComponentReferences.Contains(refName);

						Assert.That(
							isAllowed,
							Is.True,
							$"Component assembly '{asmName}' gained unexpected assembly reference '{reference.FullName}'.");
					}
				}
			});
		}

		[Test]
		public void AllEightComponentAssemblies_NeverReferenceBannedJsonOrOobPackages()
		{
			var allComponents = new[]
			{
				typeof(IDockable).Assembly,
				typeof(DockingManager).Assembly,
				typeof(DockableBase).Assembly,
				typeof(DockLayoutBuilder).Assembly,
				typeof(XmlLayoutSerializer).Assembly,
				typeof(VisualStudio2010BlueTheme).Assembly,
				typeof(Vs2013DarkTheme).Assembly,
				typeof(VS2022DarkTheme).Assembly,
			};

			Assert.Multiple(() =>
			{
				foreach (var assembly in allComponents)
				{
					var refNames = assembly.GetReferencedAssemblies().Select(r => r.Name!).ToArray();
					Assert.That(
						refNames.Intersect(BannedOrOobAssemblies, StringComparer.OrdinalIgnoreCase),
						Is.Empty,
						$"Assembly '{assembly.GetName().Name}' references a banned or OOB assembly.");
				}
			});
		}

		[Test]
		public void ComponentCsprojAndDependabot_LockDiAndAbstractionsAtMandatoryExact211()
		{
			string repoRoot = FindRepositoryRoot();
			string componentsDir = Path.Combine(repoRoot, "source", "Components");
			var csprojFiles = Directory.GetFiles(componentsDir, "*.csproj", SearchOption.AllDirectories)
				.OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
				.ToArray();

			Assert.That(csprojFiles, Has.Length.EqualTo(8), "Expected all 8 component .csproj files under source/Components.");

			var discoveredPackageRefs = new List<(string Project, string Include, string Version)>();
			foreach (string csprojPath in csprojFiles)
			{
				var doc = XDocument.Load(csprojPath);
				foreach (var pkgRef in doc.Descendants().Where(e => e.Name.LocalName == "PackageReference"))
				{
					string include = pkgRef.Attribute("Include")?.Value ?? string.Empty;
					string version = pkgRef.Attribute("Version")?.Value
						?? pkgRef.Elements().FirstOrDefault(e => e.Name.LocalName == "Version")?.Value
						?? string.Empty;
					discoveredPackageRefs.Add((Path.GetFileName(csprojPath), include, version));
				}
			}

			string dependabotYaml = File.ReadAllText(Path.Combine(repoRoot, ".github", "dependabot.yml"));

			Assert.Multiple(() =>
			{
				Assert.That(
					discoveredPackageRefs,
					Is.EquivalentTo(new[]
					{
						("AvalonDox.DependencyInjection.csproj", "Microsoft.Extensions.DependencyInjection", "[2.1.1]"),
						("AvalonDox.DependencyInjection.csproj", "Microsoft.Extensions.DependencyInjection.Abstractions", "[2.1.1]"),
					}),
					"AvalonDox.DependencyInjection.csproj must lock both M.E.DI and M.E.DI.Abstractions to mandatory exact [2.1.1], with zero PackageReferences in the other 7 components.");

				Assert.That(dependabotYaml, Does.Contain("Microsoft.Extensions.DependencyInjection*"),
					"dependabot.yml must ignore M.E.DI upgrades above 2.1.1.");
				Assert.That(dependabotYaml, Does.Contain(">=2.1.2"),
					"dependabot.yml must block versions >= 2.1.2.");
			});
		}

		[Test]
		public void VendoredNuGetFeed_ContainsExactSigned211Packages_AndStrictSourceMapping_AndNoFloatingAnalyzerWildcards()
		{
			const string expectedDiSha256 = "97F52F0D945793567E6221405CD57E9A701129DB00F6AF8EF0CF6A866E9D87D2";
			const string expectedAbstractionsSha256 = "04C534D109A686D1F78CFE5C7A9267A13AF1ACF11259E0D4D22E54AC8A48C066";

			string repoRoot = FindRepositoryRoot();
			string vendorFeedDir = Path.Combine(repoRoot, "source", "vendor", "nuget");
			Assert.That(Directory.Exists(vendorFeedDir), Is.True, "Expected vendored NuGet directory source/vendor/nuget.");

			var nupkgFiles = Directory.GetFiles(vendorFeedDir, "*.nupkg", SearchOption.AllDirectories)
				.Select(Path.GetFileName)
				.OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
				.ToArray();

			string nugetConfigPath = Path.Combine(repoRoot, "NuGet.Config");
			Assert.That(File.Exists(nugetConfigPath), Is.True, "Expected root NuGet.Config.");
			var nugetDoc = XDocument.Load(nugetConfigPath);

			var vendoredMappedPatterns = nugetDoc
				.Descendants("packageSource")
				.Where(ps => string.Equals(ps.Attribute("key")?.Value, "AvalonDoxVendored", StringComparison.Ordinal))
				.Elements("package")
				.Select(p => p.Attribute("pattern")?.Value ?? string.Empty)
				.ToArray();

			var propsDoc = XDocument.Load(Path.Combine(repoRoot, "source", "Directory.Build.props"));
			var propsVersions = propsDoc.Descendants()
				.Where(e => e.Name.LocalName == "PackageReference")
				.Select(e => e.Attribute("Version")?.Value ?? string.Empty)
				.ToArray();

			Assert.Multiple(() =>
			{
				Assert.That(
					nupkgFiles,
					Is.EqualTo(new[]
					{
						"microsoft.extensions.dependencyinjection.2.1.1.nupkg",
						"microsoft.extensions.dependencyinjection.abstractions.2.1.1.nupkg",
					}),
					"source/vendor/nuget must contain exclusively the 2.1.1 M.E.DI and Abstractions .nupkg archives.");

				Assert.That(
					ComputeSha256Hex(Path.Combine(vendorFeedDir, "microsoft.extensions.dependencyinjection.2.1.1.nupkg")),
					Is.EqualTo(expectedDiSha256));
				Assert.That(
					ComputeSha256Hex(Path.Combine(vendorFeedDir, "microsoft.extensions.dependencyinjection.abstractions.2.1.1.nupkg")),
					Is.EqualTo(expectedAbstractionsSha256));

				Assert.That(
					vendoredMappedPatterns,
					Is.EquivalentTo(new[]
					{
						"Microsoft.Extensions.DependencyInjection",
						"Microsoft.Extensions.DependencyInjection.Abstractions",
					}),
					"NuGet.Config must route M.E.DI and M.E.DI.Abstractions exclusively to AvalonDoxVendored.");

				Assert.That(
					propsVersions.Any(v => v.Contains('*')),
					Is.False,
					"source/Directory.Build.props must not contain floating wildcard versions that force online feed checks.");
			});
		}

		private static string ComputeSha256Hex(string filePath)
		{
			using var sha256 = SHA256.Create();
			using var stream = File.OpenRead(filePath);
			byte[] hash = sha256.ComputeHash(stream);
			return BitConverter.ToString(hash).Replace("-", string.Empty);
		}

		[Test]
		public void SampleAppExeConfigs_ContainZeroBindingRedirects()
		{
			string testBinDir = TestContext.CurrentContext.TestDirectory;
			string[] sampleConfigs =
			{
				"AvalonDoxCodeApp.exe.config",
				"CaliburnDockTestApp.exe.config",
				"FrameWorklessMVVMTestApp.exe.config",
			};

			bool isDebug = testBinDir.IndexOf(
				Path.DirectorySeparatorChar + "Debug" + Path.DirectorySeparatorChar,
				StringComparison.OrdinalIgnoreCase) >= 0;
			string configuration = isDebug ? "Debug" : "Release";
			string expConfigPath = Path.Combine(
				FindRepositoryRoot(),
				"source",
				"ExperimentalTestApp",
				"bin",
				configuration,
				"net48",
				"ExperimentalTestApp.exe.config");

			Assert.Multiple(() =>
			{
				foreach (string configName in sampleConfigs)
				{
					string configPath = Path.Combine(testBinDir, configName);
					Assert.That(File.Exists(configPath), Is.True, $"Expected built sample config '{configPath}'.");

					var doc = XDocument.Load(configPath);
					var redirects = doc.Descendants().Where(e => e.Name.LocalName == "bindingRedirect").ToArray();
					Assert.That(redirects, Is.Empty, $"Sample '{configName}' must require zero <bindingRedirect> entries on net48.");
				}

				if (File.Exists(expConfigPath))
				{
					var expDoc = XDocument.Load(expConfigPath);
					var expRedirects = expDoc.Descendants().Where(e => e.Name.LocalName == "bindingRedirect").ToArray();
					Assert.That(expRedirects, Is.Empty, "Sample 'ExperimentalTestApp.exe.config' must require zero <bindingRedirect> entries on net48.");
				}
			});
		}

		[Test]
		public void GitHubWorkflowsAndProps_EnforceForkUrls_AndNeverPushToNuGetOrg()
		{
			string repoRoot = FindRepositoryRoot();
			string ciYaml = File.ReadAllText(Path.Combine(repoRoot, ".github", "workflows", "ci.yml"));
			string releaseYaml = File.ReadAllText(Path.Combine(repoRoot, ".github", "workflows", "release.yml"));
			var propsDoc = XDocument.Load(Path.Combine(repoRoot, "source", "Directory.Build.props"));

			string product = propsDoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "Product")?.Value ?? string.Empty;
			string projectUrl = propsDoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "PackageProjectUrl")?.Value ?? string.Empty;
			string repoUrl = propsDoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "RepositoryUrl")?.Value ?? string.Empty;
			string authors = propsDoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "Authors")?.Value ?? string.Empty;
			string deterministic = propsDoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "Deterministic")?.Value ?? string.Empty;
			string includeSymbols = propsDoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "IncludeSymbols")?.Value ?? string.Empty;
			string symbolFormat = propsDoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "SymbolPackageFormat")?.Value ?? string.Empty;
			string propsRaw = File.ReadAllText(Path.Combine(repoRoot, "source", "Directory.Build.props"));

			string[] forbiddenNuGetTokens =
			{
				"NuGet/login",
				"dotnet nuget push",
				"dotnet nuget delete",
				"api.nuget.org",
				"NUGET_USER",
				"id-token:",
				"packages: write",
			};

			Assert.Multiple(() =>
			{
				foreach (string token in forbiddenNuGetTokens)
				{
					Assert.That(ciYaml, Does.Not.Contain(token), $"ci.yml must never contain '{token}'.");
					Assert.That(releaseYaml, Does.Not.Contain(token), $"release.yml must never contain '{token}'.");
				}

				Assert.That(ciYaml, Does.Contain("contents: read"), "ci.yml must enforce read-only contents permission.");
				Assert.That(ciYaml, Does.Contain("push:"), "ci.yml must run on branch pushes.");
				Assert.That(ciYaml, Does.Contain("pull_request:"), "ci.yml must run on pull requests.");
				Assert.That(ciYaml, Does.Contain("--no-build"), "ci.yml test/pack steps must pass --no-build.");
				Assert.That(ciYaml, Does.Contain("dotnet pack source/AvalonDox.Components.slnf"), "ci.yml must validate dotnet pack via AvalonDox.Components.slnf.");

				Assert.That(releaseYaml, Does.Contain("tags: ['v*']"), "release.yml must trigger on v* release tags.");
				Assert.That(releaseYaml, Does.Not.Contain("branches:"), "release.yml must never trigger on ordinary branch pushes.");
				Assert.That(releaseYaml, Does.Contain("--no-build"), "release.yml test/pack steps must pass --no-build.");
				Assert.That(releaseYaml, Does.Contain("dotnet pack source/AvalonDox.Components.slnf"), "release.yml must pack via AvalonDox.Components.slnf.");

				Assert.That(product, Is.EqualTo("AvalonDox"));
				Assert.That(projectUrl, Is.EqualTo("https://github.com/NTLDR2/AvalonDox"));
				Assert.That(repoUrl, Is.EqualTo("https://github.com/NTLDR2/AvalonDox"));
				Assert.That(authors, Does.Contain("NTLDR2").And.Contain("Dirkster99"));
				Assert.That(deterministic, Is.EqualTo("true"));
				Assert.That(includeSymbols, Is.EqualTo("true"));
				Assert.That(symbolFormat, Is.EqualTo("snupkg"));
				Assert.That(propsRaw, Does.Contain("PackageReadmeFile").And.Contain("ATTRIBUTION.md"));
				Assert.That(File.Exists(Path.Combine(repoRoot, "ATTRIBUTION.md")), Is.True, "Expected root ATTRIBUTION.md.");
				Assert.That(ciYaml, Does.Contain("nupkg/*.snupkg"), "ci.yml must validate .snupkg symbol packages.");
				Assert.That(releaseYaml, Does.Contain("nupkg/*.snupkg"), "release.yml must attach .snupkg symbol packages.");
			});
		}

		[Test]
		public void SourceTreeAndComponentsSlnf_AreHermeticallyIsolatedForVendoring()
		{
			string repoRoot = FindRepositoryRoot();
			string sourceDir = Path.Combine(repoRoot, "source");

			string propsPath = Path.Combine(sourceDir, "Directory.Build.props");
			string targetsPath = Path.Combine(sourceDir, "Directory.Build.targets");
			string editorConfigPath = Path.Combine(sourceDir, ".editorconfig");
			string slnPath = Path.Combine(sourceDir, "AvalonDox.sln");
			string slnfPath = Path.Combine(sourceDir, "AvalonDox.Components.slnf");

			Assert.That(File.Exists(targetsPath), Is.True, "Expected root-stopping source/Directory.Build.targets.");
			Assert.That(File.Exists(slnfPath), Is.True, "Expected components-only filter source/AvalonDox.Components.slnf.");

			var propsDoc = XDocument.Load(propsPath);
			var targetsDoc = XDocument.Load(targetsPath);

			string propsActiveExpressions = string.Join(
				"\n",
				propsDoc.Descendants().SelectMany(e => e.Attributes().Select(a => a.Value).Concat(new[] { e.HasElements ? string.Empty : e.Value })));
			string targetsActiveExpressions = string.Join(
				"\n",
				targetsDoc.Descendants().SelectMany(e => e.Attributes().Select(a => a.Value).Concat(new[] { e.HasElements ? string.Empty : e.Value })));

			string importDirPackages = propsDoc.Descendants()
				.FirstOrDefault(e => e.Name.LocalName == "ImportDirectoryPackagesProps")?.Value ?? string.Empty;
			string manageCentrally = propsDoc.Descendants()
				.FirstOrDefault(e => e.Name.LocalName == "ManagePackageVersionsCentrally")?.Value ?? string.Empty;
			string enableAnalyzers = propsDoc.Descendants()
				.FirstOrDefault(e => e.Name.LocalName == "EnableAvalonDoxAnalyzers")?.Value ?? string.Empty;

			// Verify root = true appears in the preamble before the first [section] in source/.editorconfig
			string[] editorConfigLines = File.ReadAllLines(editorConfigPath);
			int firstSectionIdx = Array.FindIndex(
				editorConfigLines,
				line => line.TrimStart().StartsWith("[", StringComparison.Ordinal));
			var preambleLines = (firstSectionIdx >= 0 ? editorConfigLines.Take(firstSectionIdx) : editorConfigLines)
				.Select(line => line.Trim())
				.Where(line => line.Length > 0 && !line.StartsWith("#", StringComparison.Ordinal) && !line.StartsWith(";", StringComparison.Ordinal))
				.ToArray();
			bool hasEditorConfigRootTrue = preambleLines.Any(line =>
				Regex.IsMatch(line, @"^root\s*=\s*true$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2)));

			// Verify component .csproj isolation and self-discovering local DI feed
			string componentsDir = Path.Combine(sourceDir, "Components");
			var componentCsprojs = Directory.GetFiles(componentsDir, "*.csproj", SearchOption.AllDirectories)
				.OrderBy(Path.GetFileNameWithoutExtension, StringComparer.OrdinalIgnoreCase)
				.ToArray();

			string diCsprojRaw = File.ReadAllText(
				Path.Combine(componentsDir, "AvalonDox.DependencyInjection", "AvalonDox.DependencyInjection.csproj"));

			// Parse AvalonDox.Components.slnf using pure BCL regex (zero System.Text.Json)
			string slnfRaw = File.ReadAllText(slnfPath);
			var slnfSolutionMatch = Regex.Match(
				slnfRaw,
				"\"path\"\\s*:\\s*\"([^\"]+)\"",
				RegexOptions.CultureInvariant,
				TimeSpan.FromSeconds(2));
			var projectsArrayMatch = Regex.Match(
				slnfRaw,
				"\"projects\"\\s*:\\s*\\[(.*?)\\]",
				RegexOptions.Singleline | RegexOptions.CultureInvariant,
				TimeSpan.FromSeconds(2));
			var slnfProjects = projectsArrayMatch.Success
				? Regex.Matches(projectsArrayMatch.Groups[1].Value, "\"([^\"]+)\"", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2))
					.Cast<Match>()
					.Select(m => m.Groups[1].Value.Replace(@"\\", @"\"))
					.ToArray()
				: Array.Empty<string>();

			var expectedComponentRelativePaths = componentCsprojs
				.Select(fullPath => fullPath.Substring(sourceDir.Length + 1).Replace('/', '\\'))
				.ToArray();

			string slnRaw = File.ReadAllText(slnPath);
			var slnComponentPaths = Regex.Matches(
					slnRaw,
					"\"(Components\\\\[^\"]+\\.csproj)\"",
					RegexOptions.CultureInvariant,
					TimeSpan.FromSeconds(2))
				.Cast<Match>()
				.Select(m => m.Groups[1].Value)
				.ToArray();

			Assert.Multiple(() =>
			{
				Assert.That(importDirPackages, Is.EqualTo("false"),
					"source/Directory.Build.props must set <ImportDirectoryPackagesProps>false</ImportDirectoryPackagesProps>.");
				Assert.That(manageCentrally, Is.EqualTo("false"),
					"source/Directory.Build.props must set <ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>.");
				Assert.That(enableAnalyzers, Is.EqualTo("true"),
					"source/Directory.Build.props must default <EnableAvalonDoxAnalyzers> to true.");

				Assert.That(propsDoc.Descendants().Where(e => e.Name.LocalName == "Import"), Is.Empty,
					"source/Directory.Build.props must not import parent props files.");
				Assert.That(propsActiveExpressions, Does.Not.Contain("GetPathOfFileAbove").And.Not.Contain("GetDirectoryNameOfFileAbove"),
					"source/Directory.Build.props must not walk upward into parent directories.");

				Assert.That(targetsDoc.Root?.Name.LocalName, Is.EqualTo("Project"));
				Assert.That(targetsDoc.Descendants().Where(e => e.Name.LocalName == "Import"), Is.Empty,
					"source/Directory.Build.targets must not import parent targets files.");
				Assert.That(targetsActiveExpressions, Does.Not.Contain("GetPathOfFileAbove").And.Not.Contain("GetDirectoryNameOfFileAbove"),
					"source/Directory.Build.targets must act as an unconditional upward-walk stop.");

				Assert.That(hasEditorConfigRootTrue, Is.True,
					"source/.editorconfig must declare 'root = true' before the first section header.");

				foreach (string csprojPath in componentCsprojs)
				{
					string csprojText = File.ReadAllText(csprojPath);
					Assert.That(csprojText, Does.Not.Contain("$(SolutionDir)"),
						$"Component '{Path.GetFileName(csprojPath)}' must never depend on $(SolutionDir).");
				}

				Assert.That(diCsprojRaw, Does.Contain("RestoreAdditionalProjectSources"),
					"AvalonDox.DependencyInjection.csproj must self-register source/vendor/nuget via RestoreAdditionalProjectSources.");
				Assert.That(diCsprojRaw, Does.Contain(@"..\..\vendor\nuget"),
					"AvalonDox.DependencyInjection.csproj must point to ..\\..\\vendor\\nuget.");

				Assert.That(slnfSolutionMatch.Success, Is.True, "AvalonDox.Components.slnf must specify solution.path.");
				Assert.That(slnfSolutionMatch.Groups[1].Value, Is.EqualTo("AvalonDox.sln"));
				Assert.That(slnfProjects, Is.EqualTo(expectedComponentRelativePaths),
					"AvalonDox.Components.slnf must list all 8 shipped component projects in deterministic order and zero sample/test projects.");
				Assert.That(slnfProjects, Is.EquivalentTo(slnComponentPaths),
					"AvalonDox.Components.slnf component paths must match AvalonDox.sln exactly.");
			});
		}

		[Test]
		public void RepositoryLineEndings_EnforceWindowsCrLf_WithZeroBareLfOrBareCr()
		{
			string repoRoot = FindRepositoryRoot();
			string gitAttributesPath = Path.Combine(repoRoot, ".gitattributes");
			string rootEditorConfigPath = Path.Combine(repoRoot, ".editorconfig");
			string sourceEditorConfigPath = Path.Combine(repoRoot, "source", ".editorconfig");

			Assert.Multiple(() =>
			{
				Assert.That(File.Exists(gitAttributesPath), Is.True, "Root .gitattributes must exist.");
				Assert.That(File.Exists(rootEditorConfigPath), Is.True, "Root .editorconfig must exist.");
				Assert.That(File.Exists(sourceEditorConfigPath), Is.True, "source/.editorconfig must exist.");
			});

			string gitAttributes = File.ReadAllText(gitAttributesPath);
			string rootEditorConfig = File.ReadAllText(rootEditorConfigPath);
			string sourceEditorConfig = File.ReadAllText(sourceEditorConfigPath);

			var ignoredDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
			{
				".git", ".vs", "bin", "obj", "TestResults", "nupkg", "_site", "packages", "AgentBridge",
			};

			var binaryExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
			{
				".png", ".jpg", ".jpeg", ".gif", ".ico", ".bmp", ".cur", ".design",
				".snk", ".pfx", ".nupkg", ".snupkg", ".gz", ".zip", ".dll", ".exe", ".pdb",
			};

			var bareLfFiles = new List<string>();
			var bareCrFiles = new List<string>();
			int scannedCount = 0;

			var pendingDirs = new Stack<string>();
			pendingDirs.Push(repoRoot);

			while (pendingDirs.Count > 0)
			{
				string currentDir = pendingDirs.Pop();

				foreach (string subDir in Directory.EnumerateDirectories(currentDir))
				{
					string dirName = Path.GetFileName(subDir);
					if (!ignoredDirs.Contains(dirName))
					{
						pendingDirs.Push(subDir);
					}
				}

				foreach (string filePath in Directory.EnumerateFiles(currentDir))
				{
					string ext = Path.GetExtension(filePath);
					if (binaryExts.Contains(ext))
					{
						continue;
					}

					scannedCount++;
					byte[] bytes = File.ReadAllBytes(filePath);
					bool hasBareLf = false;
					bool hasBareCr = false;

					for (int i = 0; i < bytes.Length; i++)
					{
						if (bytes[i] == 0x0A)
						{
							if (i == 0 || bytes[i - 1] != 0x0D)
							{
								hasBareLf = true;
							}
						}
						else if (bytes[i] == 0x0D)
						{
							if (i + 1 >= bytes.Length || bytes[i + 1] != 0x0A)
							{
								hasBareCr = true;
							}
						}

						if (hasBareLf && hasBareCr)
						{
							break;
						}
					}

					string relPath = filePath.Substring(repoRoot.Length + 1).Replace('\\', '/');
					if (hasBareLf)
					{
						bareLfFiles.Add(relPath);
					}

					if (hasBareCr)
					{
						bareCrFiles.Add(relPath);
					}
				}
			}

			Assert.Multiple(() =>
			{
				Assert.That(gitAttributes, Does.Contain("* text=auto eol=crlf"));
				Assert.That(gitAttributes, Does.Not.Contain("eol=lf"));
				Assert.That(gitAttributes, Does.Contain("*.png binary"));
				Assert.That(gitAttributes, Does.Contain("*.snk binary"));
				Assert.That(gitAttributes, Does.Contain("*.nupkg binary"));
				Assert.That(gitAttributes, Does.Contain("*.gz binary"));
				Assert.That(gitAttributes, Does.Contain("*.design binary"));

				Assert.That(rootEditorConfig, Does.Contain("end_of_line = crlf"));
				Assert.That(rootEditorConfig, Does.Not.Contain("end_of_line = lf"));
				Assert.That(sourceEditorConfig, Does.Contain("end_of_line = crlf"));
				Assert.That(sourceEditorConfig, Does.Not.Contain("end_of_line = lf"));

				Assert.That(scannedCount, Is.GreaterThanOrEqualTo(650),
					"Expected at least 650 non-binary repository files to be audited.");
				Assert.That(bareLfFiles, Is.Empty,
					() => $"Found files containing bare LF (\\n): {string.Join(", ", bareLfFiles.Take(20))}");
				Assert.That(bareCrFiles, Is.Empty,
					() => $"Found files containing bare CR (\\r): {string.Join(", ", bareCrFiles.Take(20))}");
			});
		}

		private static string FindRepositoryRoot()
		{
			var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
			while (dir != null)
			{
				if (Directory.Exists(Path.Combine(dir.FullName, "source", "Components"))
					&& File.Exists(Path.Combine(dir.FullName, ".github", "dependabot.yml")))
				{
					return dir.FullName;
				}

				dir = dir.Parent;
			}

			Assert.Fail("Could not locate repository root from TestDirectory.");
			return string.Empty;
		}
	}
}