using System;

namespace AvalonDox.Themes.Type1Legacy
{
	/// <inheritdoc/>
	public class GenericTheme : Theme
	{
		/// <inheritdoc/>
		public override Uri GetResourceUri()
		{
			return new Uri("/AvalonDox;component/Themes/generic.xaml", UriKind.Relative);
		}
	}
}