#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Xml.Linq;
using AvalonDock;
using AvalonDock.Core;
using AvalonDock.DependencyInjection;
using AvalonDock.Mvvm;
using AvalonDock.Serializer.Xml;
using AvalonDock.Themes.Type1Legacy;
using AvalonDock.Themes.Type2Hybrid;
using AvalonDock.Themes.Type3New;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace AvalonDockTest
{
	/// <summary>
	/// Architectural guardrails for Phase 2 (<c>net48</c> hardening):
	/// verifies that <c>AvalonDock.DependencyInjection</c> stays locked at
	/// <c>Microsoft.Extensions.DependencyInjection.Abstractions 2.1.1</c> with zero Microsoft OOB BCL
	/// dependencies, that the other 7 component assemblies reference only inbox BCL/WPF + sibling
	/// <c>AvalonDock*</c> assemblies, and that shipped sample <c>.exe.config</c> files need zero binding redirects.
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
			"AvalonDock",
			"AvalonDock.Core",
			"AvalonDock.Mvvm",
			"AvalonDock.Themes.Type3New",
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
		public void AvalonDockDependencyInjection_ManifestLocksAbstractionsAtExact211_WithZeroOobDeps()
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
						"AvalonDock.Core",
						"AvalonDock.Mvvm",
						"Microsoft.Extensions.DependencyInjection.Abstractions",
					}),
					"AvalonDock.DependencyInjection must reference only netstandard, Core, Mvvm, and M.E.DI.Abstractions.");

				Assert.That(abstractionsRef, Is.Not.Null);
				Assert.That(abstractionsRef!.Version, Is.EqualTo(new Version(2, 1, 1, 0)),
					"AvalonDock.DependencyInjection must stay locked against M.E.DI.Abstractions 2.1.1.0.");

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
						("AvalonDock.DependencyInjection.csproj", "Microsoft.Extensions.DependencyInjection", "[2.1.1]"),
						("AvalonDock.DependencyInjection.csproj", "Microsoft.Extensions.DependencyInjection.Abstractions", "[2.1.1]"),
					}),
					"AvalonDock.DependencyInjection.csproj must lock both M.E.DI and M.E.DI.Abstractions to mandatory exact [2.1.1], with zero PackageReferences in the other 7 components.");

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
				.Where(ps => string.Equals(ps.Attribute("key")?.Value, "AvalonDockVendored", StringComparison.Ordinal))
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
					"NuGet.Config must route M.E.DI and M.E.DI.Abstractions exclusively to AvalonDockVendored.");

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
				"AvalonDockCodeApp.exe.config",
				"CaliburnDockTestApp.exe.config",
				"FrameWorklessMVVMTestApp.exe.config",
				"ThemeSuperTestApp.exe.config",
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