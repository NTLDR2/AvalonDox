using System;

namespace AvalonDox.Themes.Type1Legacy
{
	/// <inheritdoc/>
	public class ExpressionLightTheme : Theme
	{
		/// <inheritdoc/>
		public override Uri GetResourceUri()
		{
			return new Uri(
				"/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/LightTheme.xaml",
				UriKind.Relative);
		}
	}
}