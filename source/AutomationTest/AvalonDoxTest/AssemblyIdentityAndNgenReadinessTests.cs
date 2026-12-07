#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.DependencyInjection;
using AvalonDox.Mvvm;
using AvalonDox.Serializer.Xml;
using AvalonDox.Themes.Type1Legacy;
using AvalonDox.Themes.Type2Hybrid;
using AvalonDox.Themes.Type3New;
using NUnit.Framework;

namespace AvalonDoxTest
{
	/// <summary>
	/// Cryptographic strong-name identity, assembly GUID isolation, <c>NeutralResourcesLanguage</c>,
	/// and <c>.NET Framework 4.8</c> NGEN dependency-closure guardrails for all 8 <c>AvalonDox*</c> libraries.
	/// </summary>
	[TestFixture]
	[Category("Unit")]
	public class AssemblyIdentityAndNgenReadinessTests
	{
		private const string ExpectedRsa2048PublicKeyToken = "8450d0a5e6bfe430";
		private const string LegacyUpstreamPublicKeyToken = "3e4669d2f30244f4";
		private const int ExpectedRsa2048PublicKeyBlobBytes = 288;

		private static readonly Dictionary<string, string> ExpectedAssemblyGuids = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["AvalonDox"] = "c4091a01-6e5b-4b28-a731-9f82d41e6b01",
			["AvalonDox.Core"] = "c4091a02-6e5b-4b28-a731-9f82d41e6b02",
			["AvalonDox.Mvvm"] = "c4091a03-6e5b-4b28-a731-9f82d41e6b03",
			["AvalonDox.DependencyInjection"] = "c4091a04-6e5b-4b28-a731-9f82d41e6b04",
			["AvalonDox.Serializer.Xml"] = "c4091a05-6e5b-4b28-a731-9f82d41e6b05",
			["AvalonDox.Themes.Type1Legacy"] = "c4091a06-6e5b-4b28-a731-9f82d41e6b06",
			["AvalonDox.Themes.Type2Hybrid"] = "c4091a07-6e5b-4b28-a731-9f82d41e6b07",
			["AvalonDox.Themes.Type3New"] = "c4091a08-6e5b-4b28-a731-9f82d41e6b08",
		};

		[Test]
		public void AllEightComponentAssemblies_UseAvalonDoxIdentity_Rsa2048Key_DistinctGuids_AndStrongNamedClosure()
		{
			var assemblies = new[]
			{
				typeof(DockingManager).Assembly,
				typeof(IDockable).Assembly,
				typeof(DockableBase).Assembly,
				typeof(DockLayoutBuilder).Assembly,
				typeof(XmlLayoutSerializer).Assembly,
				typeof(VisualStudio2010BlueTheme).Assembly,
				typeof(Vs2013DarkTheme).Assembly,
				typeof(VS2022DarkTheme).Assembly,
			};

			Assert.Multiple(() =>
			{
				Assert.That(
					assemblies.Select(a => a.GetName().Name!),
					Is.EquivalentTo(ExpectedAssemblyGuids.Keys),
					"Expected the exact 8 AvalonDox* component assembly identities.");

				foreach (var asm in assemblies)
				{
					var asmName = asm.GetName();
					string simpleName = asmName.Name!;
					string pkt = ToLowerHex(asmName.GetPublicKeyToken());
					byte[]? pk = asmName.GetPublicKey();

					Assert.That(simpleName, Does.StartWith("AvalonDox").And.Not.StartWith("AvalonDock").And.Not.Contain("Dirkster"));
					Assert.That(pkt, Is.Not.EqualTo(LegacyUpstreamPublicKeyToken), $"{simpleName} must not use legacy upstream sn.snk.");
					Assert.That(pkt, Is.EqualTo(ExpectedRsa2048PublicKeyToken), $"{simpleName} must be signed with shared RSA-2048 AvalonDox.snk.");
					Assert.That(pk, Is.Not.Null.And.Length.EqualTo(ExpectedRsa2048PublicKeyBlobBytes), $"{simpleName} must carry a 288-byte RSA-2048 public key.");
					Assert.That(asm.ManifestModule.ModuleVersionId, Is.Not.EqualTo(Guid.Empty), $"{simpleName} must carry a non-empty MVID.");

					var guidAttr = asm.GetCustomAttribute<GuidAttribute>();
					Assert.That(guidAttr, Is.Not.Null, $"{simpleName} must declare [assembly: Guid(...)].");
					Assert.That(guidAttr!.Value.ToLowerInvariant(), Is.EqualTo(ExpectedAssemblyGuids[simpleName]), $"{simpleName} TypeLib GUID mismatch.");

					var comVisible = asm.GetCustomAttribute<ComVisibleAttribute>();
					Assert.That(comVisible, Is.Not.Null);
					Assert.That(comVisible!.Value, Is.False, $"{simpleName} must declare [assembly: ComVisible(false)].");

					foreach (var reference in asm.GetReferencedAssemblies())
					{
						string refPkt = ToLowerHex(reference.GetPublicKeyToken());
						Assert.That(
							refPkt,
							Has.Length.EqualTo(16),
							$"{simpleName} references unsigned assembly '{reference.FullName}', which violates CLR NGEN strong-name binding.");
					}
				}
			});
		}

		[Test]
		public void CoreWpfAssembly_DeclaresNeutralResourcesLanguage_ResolvesResources_AndSingleSharedKeyFileExists()
		{
			var coreWpfAsm = typeof(DockingManager).Assembly;
			var nrl = coreWpfAsm.GetCustomAttribute<NeutralResourcesLanguageAttribute>();

			string repoRoot = FindRepositoryRoot();
			var snkFiles = Directory.GetFiles(Path.Combine(repoRoot, "source"), "*.snk", SearchOption.AllDirectories)
				.Where(p => p.IndexOf(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) < 0
					&& p.IndexOf(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) < 0)
				.Select(p => p.Substring(repoRoot.Length + 1).Replace('\\', '/'))
				.ToArray();

			Assert.Multiple(() =>
			{
				Assert.That(nrl, Is.Not.Null, "AvalonDox.dll must declare [NeutralResourcesLanguage].");
				Assert.That(nrl!.CultureName, Is.EqualTo("en-US"));
				Assert.That(nrl.Location, Is.EqualTo(UltimateResourceFallbackLocation.MainAssembly));

				Assert.That(AvalonDox.Properties.Resources.Document_Close, Is.Not.Null.And.Not.Empty,
					"AvalonDox.Properties.Resources manifest resource lookup must succeed.");

				Assert.That(
					snkFiles,
					Is.EqualTo(new[] { "source/Components/AvalonDox.snk" }),
					"Repository must contain exclusively source/Components/AvalonDox.snk with zero legacy sn.snk copies.");
			});
		}

		private static string ToLowerHex(byte[]? bytes)
		{
			if (bytes == null || bytes.Length == 0)
			{
				return string.Empty;
			}

			return BitConverter.ToString(bytes).Replace("-", string.Empty).ToLowerInvariant();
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