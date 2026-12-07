using System.Windows;
using AvalonDox.FrameWorklessMVVMTestApp.Services;

namespace AvalonDox.FrameWorklessMVVMTestApp
{
	/// <summary>
	/// Application composition root for <c>FrameWorklessMVVMTestApp</c>.
	/// </summary>
	public partial class App : Application
	{
		/// <inheritdoc/>
		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			var workspace = new Workspace(
				new WpfFileDialogService(),
				new WpfDocumentClosePromptService(),
				layoutPersistenceService: null,
				aboutDialogService: new WpfAboutDialogService());

			var mainWindow = new MainWindow(workspace);
			MainWindow = mainWindow;
			mainWindow.Show();
		}
	}
}