using System;

namespace AvalonDox.Themes.Type1Legacy
{
	/// <inheritdoc/>
	public class MetroTheme : Theme
	{
		/// <inheritdoc/>
		public override Uri GetResourceUri()
		{
			return new Uri(
				"/AvalonDox.Themes.Type1Legacy;component/Themes/Metro/Theme.xaml",
				UriKind.Relative);
		}
	}
}