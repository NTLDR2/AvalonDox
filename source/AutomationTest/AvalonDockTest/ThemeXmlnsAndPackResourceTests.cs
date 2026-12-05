namespace AvalonDockTest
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

	using AvalonDock;
	using AvalonDock.Themes;
	using AvalonDock.Themes.Type1Legacy;
	using AvalonDock.Themes.Type2Hybrid;
	using AvalonDock.Themes.Type3New;

	/// <summary>
	/// STA verification tests for fork <c>[XmlnsDefinition]</c> XAML mappings across all 4 theme/core assemblies
	/// and <c>pack://</c> PNG image decoding in <c>AvalonDock.Themes.Type1Legacy</c>.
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
				var legacyAttrs = Attribute.GetCustomAttributes(asm, typeof(XmlnsDefinitionAttribute))
					.OfType<XmlnsDefinitionAttribute>()
					.Where(a => string.Equals(a.XmlNamespace, "https://github.com/Dirkster99/AvalonDock", StringComparison.Ordinal))
					.ToList();
				Assert.That(
					legacyAttrs,
					Is.Empty,
					$"Assembly '{asm.GetName().Name}' must not retain legacy XmlnsDefinition mappings for https://github.com/Dirkster99/AvalonDock.");
			}

			Assert.Throws<XamlParseException>(() =>
				XamlReader.Parse(
					"<avalonDock:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
					"xmlns:avalonDock=\"https://github.com/Dirkster99/AvalonDock\" />"));

			var prefixedType1Core = (DockingManager)XamlReader.Parse(
				"<avalonDock:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
				"xmlns:avalonDock=\"https://github.com/NTLDR2/AvalonDock\">" +
				"<avalonDock:DockingManager.Theme><avalonDock:GenericTheme /></avalonDock:DockingManager.Theme>" +
				"</avalonDock:DockingManager>");
			Assert.That(prefixedType1Core.Theme, Is.TypeOf<GenericTheme>());

			var prefixedType1Pkg = (DockingManager)XamlReader.Parse(
				"<avalonDock:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
				"xmlns:avalonDock=\"https://github.com/NTLDR2/AvalonDock\">" +
				"<avalonDock:DockingManager.Theme><avalonDock:ExpressionDarkTheme /></avalonDock:DockingManager.Theme>" +
				"</avalonDock:DockingManager>");
			Assert.That(prefixedType1Pkg.Theme, Is.TypeOf<ExpressionDarkTheme>());

			var prefixedType2 = (DockingManager)XamlReader.Parse(
				"<avalonDock:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
				"xmlns:avalonDock=\"https://github.com/NTLDR2/AvalonDock\">" +
				"<avalonDock:DockingManager.Theme><avalonDock:Vs2013DarkTheme /></avalonDock:DockingManager.Theme>" +
				"</avalonDock:DockingManager>");
			Assert.That(prefixedType2.Theme, Is.TypeOf<Vs2013DarkTheme>());

			var prefixed2026 = (DockingManager)XamlReader.Parse(
				"<avalonDock:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
				"xmlns:avalonDock=\"https://github.com/NTLDR2/AvalonDock\">" +
				"<avalonDock:DockingManager.Theme><avalonDock:VS2026DarkTheme /></avalonDock:DockingManager.Theme>" +
				"</avalonDock:DockingManager>");
			Assert.That(prefixed2026.Theme, Is.TypeOf<VS2026DarkTheme>());

			var prefixed2015 = (DockingManager)XamlReader.Parse(
				"<avalonDock:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
				"xmlns:avalonDock=\"https://github.com/NTLDR2/AvalonDock\">" +
				"<avalonDock:DockingManager.Theme><avalonDock:VS2015LightTheme /></avalonDock:DockingManager.Theme>" +
				"</avalonDock:DockingManager>");
			Assert.That(prefixed2015.Theme, Is.TypeOf<VS2015LightTheme>());

			var unprefixedDefaultNs = (DockingManager)XamlReader.Parse(
				"<DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">" +
				"<DockingManager.Theme><VS2022BlueTheme /></DockingManager.Theme>" +
				"</DockingManager>");
			Assert.That(unprefixedDefaultNs.Theme, Is.TypeOf<VS2022BlueTheme>());

			var tempVsThemePath = Path.Combine(
				Path.GetTempPath(),
				"AvalonDockTest_XmlnsVsTheme_" + Guid.NewGuid().ToString("N") + ".vstheme");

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
					"<avalonDock:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
					"xmlns:avalonDock=\"https://github.com/NTLDR2/AvalonDock\" " +
					$"Theme=\"{{avalonDock:VsTheme Path={xamlSafePath}}}\" />");
				Assert.That(markupExtManager.Theme, Is.TypeOf<VsTheme>());
				var parsedVsTheme = (VsTheme)markupExtManager.Theme;
				Assert.That(
					parsedVsTheme.ThemeResourceDictionary[AvalonDock.Themes.Type3New.Themes.ResourceKeys.ControlAccentColorKey],
					Is.EqualTo(Color.FromRgb(0x10, 0xB9, 0x81)));

				var explicitClrNsManager = (DockingManager)XamlReader.Parse(
					"<avalonDock:DockingManager xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
					"xmlns:avalonDock=\"https://github.com/NTLDR2/AvalonDock\" " +
					"xmlns:vs=\"clr-namespace:AvalonDock.Themes.Type3New;assembly=AvalonDock.Themes.Type3New\" " +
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
				"pack://application:,,,/AvalonDock.Themes.Type1Legacy;component/Themes/Aero/Images/DockAnchorableLeft.png",
				"pack://application:,,,/AvalonDock.Themes.Type1Legacy;component/Themes/Aero/Images/DockPaneLargeEmpty.png",
				"pack://application:,,,/AvalonDock.Themes.Type1Legacy;component/Themes/Aero/Images/PinDocMenu_Black.png",
				"pack://application:,,,/AvalonDock.Themes.Type1Legacy;component/Themes/Expression/Images/PinMenu_Light.png",
				"pack://application:,,,/AvalonDock.Themes.Type1Legacy;component/Themes/Expression/Images/DockAnchorableTop.png",
				"pack://application:,,,/AvalonDock.Themes.Type1Legacy;component/Themes/Metro/Images/DockAnchorableRight.png",
				"pack://application:,,,/AvalonDock.Themes.Type1Legacy;component/Themes/Metro/Images/PinClose_Black.png",
				"pack://application:,,,/AvalonDock.Themes.Type1Legacy;component/Themes/VisualStudio2010-Blue/Images/PinDocMenu_Black.png",
				"pack://application:,,,/AvalonDock.Themes.Type1Legacy;component/Themes/VisualStudio2010-Blue/Images/DockPaneLargeEmpty.png",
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