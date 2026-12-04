// BOILERPLATE - application-owned glue bridging Caliburn.Micro and AvalonDock.Core (no separate BCIL package ships; Phase 3 in ROADMAP.md is cancelled).
// Sample-internal; not a supported NuGet API. Copy and adapt directly in your host application.
namespace AvalonDockCodeApp.Boilerplate
{
	/// <summary>
	/// Base class for screens hosted as AvalonDock documents in the tabbed editor area.
	/// </summary>
	public abstract class DocumentScreen : DockableScreen
	{
		private string _toolTip = string.Empty;

		/// <summary>
		/// Gets or sets the document tab tooltip text.
		/// </summary>
		public string ToolTip
		{
			get => _toolTip;
			set => Set(ref _toolTip, value ?? string.Empty);
		}
	}
}