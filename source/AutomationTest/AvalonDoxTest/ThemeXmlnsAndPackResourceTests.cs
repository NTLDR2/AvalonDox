namespace AvalonDoxTest
{
	using System;
	using System.IO;
	using System.Linq;
	using System.Text;
	using System.Threading;
	using System.Windows.Controls;
	using System.Windows.Markup;
	using System.Windows.Media;
	using System.Windows.Media.Imaging;

	using NUnit.Framework;

	using AvalonDox;
	using AvalonDox.Themes;
	using AvalonDox.Themes.Type1Legacy;
	using AvalonDox.Themes.Type2Hybrid;
	using AvalonDox.Themes.Type3New;

	/// <summary>
	/// STA verification tests for fork <c>[XmlnsDefinition]</c> XAML mappings across all 4 theme/core assemblies
	/// and <c>pack://</c> PNG image decoding in <c>AvalonDox.Themes.Type1Legacy</c>.
	/// </summary>
	[TestFixture]
	[Apartment(ApartmentState.STA)]
	public class ThemeXmlnsAndPackResourceTests
	{
		[Test]
		public void XmlnsDefinitions_ResolveAllFourThemeAssemblies_AndRejectLegacyUri()
		{
			_ = new Border();
			_ = typeof(DockingManager).Assembly;
			_ = typeof(ExpressionDarkTheme).Assembly;
			_ = typeof(Vs2013DarkTheme).Assembly;
			_ = typeof(VS2026DarkTheme).Assembly;

			var assembliesToVerify = new[]
			{
				typeof(DockingManager).Assembly,
				typeof(ExpressionDarkTheme).Assembly,
				typeof(Vs2013DarkTheme).Assembly,
				typeof(VS2026DarkTheme).Assembly,
			};
			foreach (var asm in assembliesToVerify)
			{
				var xmlnsDefs = Attribute.GetCustomAttributes(asm, typeof(XmlnsDefinitionAttribute))
					.OfType<XmlnsDefinitionAttribute>()
					.ToList();
				Assert.That(xmlnsDefs, Is.Not.Empty, $"Assembly '{asm.GetName().Name}' must declare XmlnsDefinition attributes.");
				Assert.That(
					xmlnsDefs.Select(a => a.XmlNamespace).Distinct(StringComparer.Ordinal),
					Is.EqualTo(new[] { "https://github.com/NTLDR2/AvalonDox" }),
					$"Assembly '{asm.GetName().Name}' must expose exclusively https://github.com/NTLDR2/AvalonDox (no Dirkster99/AvalonDock, NTLDR2/AvalonDock, or presentation default xmlns).");

				var prefixes = Attribute.GetCustomAttributes(asm, typeof(XmlnsPrefixAttribute))
					.OfType<XmlnsPrefixAttribute>()
					.ToList();
				Assert.That(prefixes, Has.Count.EqualTo(1));
				Assert.That(prefixes[0].XmlNamespace, Is.EqualTo("https://github.com/NTLDR2/AvalonDox"));
				Assert.That(prefixes[0].Prefix, Is.EqualTo("avalonDox"));
			}

			Assert.Throws<XamlParseException>(() =>
				XamlReader.Parse(
					"<avalonDox:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
					"xmlns:avalonDox=\"https://github.com/Dirkster99/AvalonDock\" />"));

			Assert.Throws<XamlParseException>(() =>
				XamlReader.Parse(
					"<avalonDox:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
					"xmlns:avalonDox=\"https://github.com/NTLDR2/AvalonDock\" />"));

			Assert.Throws<XamlParseException>(() =>
				XamlReader.Parse(
					"<DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" />"));

			var prefixedType1Core = (DockingManager)XamlReader.Parse(
				"<avalonDox:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
				"xmlns:avalonDox=\"https://github.com/NTLDR2/AvalonDox\">" +
				"<avalonDox:DockingManager.Theme><avalonDox:GenericTheme /></avalonDox:DockingManager.Theme>" +
				"</avalonDox:DockingManager>");
			Assert.That(prefixedType1Core.Theme, Is.TypeOf<GenericTheme>());

			var prefixedType1Pkg = (DockingManager)XamlReader.Parse(
				"<avalonDox:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
				"xmlns:avalonDox=\"https://github.com/NTLDR2/AvalonDox\">" +
				"<avalonDox:DockingManager.Theme><avalonDox:ExpressionDarkTheme /></avalonDox:DockingManager.Theme>" +
				"</avalonDox:DockingManager>");
			Assert.That(prefixedType1Pkg.Theme, Is.TypeOf<ExpressionDarkTheme>());

			var prefixedType2 = (DockingManager)XamlReader.Parse(
				"<avalonDox:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
				"xmlns:avalonDox=\"https://github.com/NTLDR2/AvalonDox\">" +
				"<avalonDox:DockingManager.Theme><avalonDox:Vs2013DarkTheme /></avalonDox:DockingManager.Theme>" +
				"</avalonDox:DockingManager>");
			Assert.That(prefixedType2.Theme, Is.TypeOf<Vs2013DarkTheme>());

			var prefixed2026 = (DockingManager)XamlReader.Parse(
				"<avalonDox:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
				"xmlns:avalonDox=\"https://github.com/NTLDR2/AvalonDox\">" +
				"<avalonDox:DockingManager.Theme><avalonDox:VS2026DarkTheme /></avalonDox:DockingManager.Theme>" +
				"</avalonDox:DockingManager>");
			Assert.That(prefixed2026.Theme, Is.TypeOf<VS2026DarkTheme>());

			var prefixed2015 = (DockingManager)XamlReader.Parse(
				"<avalonDox:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
				"xmlns:avalonDox=\"https://github.com/NTLDR2/AvalonDox\">" +
				"<avalonDox:DockingManager.Theme><avalonDox:VS2015LightTheme /></avalonDox:DockingManager.Theme>" +
				"</avalonDox:DockingManager>");
			Assert.That(prefixed2015.Theme, Is.TypeOf<VS2015LightTheme>());

			var prefixed2022 = (DockingManager)XamlReader.Parse(
				"<avalonDox:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
				"xmlns:avalonDox=\"https://github.com/NTLDR2/AvalonDox\">" +
				"<avalonDox:DockingManager.Theme><avalonDox:VS2022BlueTheme /></avalonDox:DockingManager.Theme>" +
				"</avalonDox:DockingManager>");
			Assert.That(prefixed2022.Theme, Is.TypeOf<VS2022BlueTheme>());

			var tempVsThemePath = Path.Combine(
				Path.GetTempPath(),
				"AvalonDoxTest_XmlnsVsTheme_" + Guid.NewGuid().ToString("N") + ".vstheme");

			try
			{
				const string vsThemeXml =
					"<Themes>" +
					"<Theme Name=\"CustomXmlnsTest\">" +
					"<Category Name=\"Environment\">" +
					"<Color Name=\"FileTabSelectedBorder\"><Background Type=\"CT_RAW\" Source=\"FF10B981\" /></Color>" +
					"</Category>" +
					"</Theme>" +
					"</Themes>";
				File.WriteAllText(tempVsThemePath, vsThemeXml, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				var xamlSafePath = tempVsThemePath.Replace('\\', '/');

				var markupExtManager = (DockingManager)XamlReader.Parse(
					"<avalonDox:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
					"xmlns:avalonDox=\"https://github.com/NTLDR2/AvalonDox\" " +
					$"Theme=\"{{avalonDox:VsTheme Path={xamlSafePath}}}\" />");
				Assert.That(markupExtManager.Theme, Is.TypeOf<VsTheme>());
				var parsedVsTheme = (VsTheme)markupExtManager.Theme;
				Assert.That(
					parsedVsTheme.ThemeResourceDictionary[AvalonDox.Themes.Type3New.Themes.ResourceKeys.ControlAccentColorKey],
					Is.EqualTo(Color.FromRgb(0x10, 0xB9, 0x81)));

				var explicitClrNsManager = (DockingManager)XamlReader.Parse(
					"<avalonDox:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
					"xmlns:avalonDox=\"https://github.com/NTLDR2/AvalonDox\" " +
					"xmlns:vs=\"clr-namespace:AvalonDox.Themes.Type3New;assembly=AvalonDox.Themes.Type3New\" " +
					$"Theme=\"{{vs:VsTheme Path={xamlSafePath}}}\" />");
				Assert.That(explicitClrNsManager.Theme, Is.TypeOf<VsTheme>());
			}
			finally
			{
				if (File.Exists(tempVsThemePath))
					File.Delete(tempVsThemePath);
			}
		}

		[Test]
		public void Type1Legacy_PackImageResources_DecodeCleanly()
		{
			_ = new Border();
			_ = typeof(AeroTheme).Assembly;

			var samplePackImages = new[]
			{
				"pack://application:,,,/AvalonDox.Themes.Type1Legacy;component/Themes/Aero/Images/DockAnchorableLeft.png",
				"pack://application:,,,/AvalonDox.Themes.Type1Legacy;component/Themes/Aero/Images/DockPaneLargeEmpty.png",
				"pack://application:,,,/AvalonDox.Themes.Type1Legacy;component/Themes/Aero/Images/PinDocMenu_Black.png",
				"pack://application:,,,/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/Images/PinMenu_Light.png",
				"pack://application:,,,/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/Images/DockAnchorableTop.png",
				"pack://application:,,,/AvalonDox.Themes.Type1Legacy;component/Themes/Metro/Images/DockAnchorableRight.png",
				"pack://application:,,,/AvalonDox.Themes.Type1Legacy;component/Themes/Metro/Images/PinClose_Black.png",
				"pack://application:,,,/AvalonDox.Themes.Type1Legacy;component/Themes/VisualStudio2010-Blue/Images/PinDocMenu_Black.png",
				"pack://application:,,,/AvalonDox.Themes.Type1Legacy;component/Themes/VisualStudio2010-Blue/Images/DockPaneLargeEmpty.png",
			};

			foreach (var packUri in samplePackImages)
			{
				var bmp = new BitmapImage(new Uri(packUri, UriKind.Absolute));
				Assert.That(bmp.PixelWidth, Is.GreaterThan(0), $"Failed to decode PNG width for {packUri}.");
				Assert.That(bmp.PixelHeight, Is.GreaterThan(0), $"Failed to decode PNG height for {packUri}.");
			}
		}
	}
}