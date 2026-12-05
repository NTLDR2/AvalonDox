namespace AvalonDockTest.TestHelpers
{
	using System;
	using System.Diagnostics;
	using System.Linq;
	using System.Threading;
	using System.Windows;
	using System.Windows.Threading;

	/// <summary>
	/// Hosts a shared singleton WPF <see cref="TestApp"/> and STA <see cref="Dispatcher"/> across all
	/// <see cref="AutomationTestBase"/> fixtures within the active test <see cref="AppDomain"/>.
	/// Torn down once at assembly completion via <see cref="ShutdownOnAppDomainUnload"/> so NUnit's
	/// child <see cref="AppDomain"/> unloads cleanly without hanging or throwing
	/// <c>NUnitEngineUnloadException</c>.
	/// </summary>
	public class TestHost
	{
		private TestApp app;
		private readonly Thread appThread;
		private readonly AutoResetEvent gate = new AutoResetEvent(false);

		private static TestHost testHost;

		public static void Initialize()
		{
			if (testHost == null)
			{
				testHost = new TestHost();
			}
		}

		/// <summary>
		/// Shuts down the shared <see cref="TestApp"/> dispatcher and joins <see cref="appThread"/>
		/// once all fixtures in a child test <see cref="AppDomain"/> have completed.
		/// </summary>
		public static void ShutdownOnAppDomainUnload()
		{
			if (testHost == null || AppDomain.CurrentDomain.IsDefaultAppDomain())
			{
				return;
			}

			var host = Interlocked.Exchange(ref testHost, null);
			if (host == null)
			{
				return;
			}

			try
			{
				var dispatcher = host.app?.Dispatcher;
				if (dispatcher != null && !dispatcher.HasShutdownFinished)
				{
					if (!dispatcher.HasShutdownStarted)
					{
						try
						{
							dispatcher.Invoke(() =>
							{
								var openWindows = host.app?.Windows?.OfType<Window>().ToList();
								if (openWindows != null)
								{
									foreach (var window in openWindows)
									{
										try
										{
											window.Close();
										}
										catch
										{
										}
									}
								}
							});
						}
						catch
						{
						}

						dispatcher.BeginInvokeShutdown(DispatcherPriority.Send);
					}
				}

				host.appThread?.Join(TimeSpan.FromSeconds(5));
			}
			catch (Exception e)
			{
				Debug.WriteLine(e.Message);
			}
			finally
			{
				host.gate.Dispose();
			}
		}

		private TestHost()
		{
			try
			{
				appThread = new Thread(StartDispatcher);
				appThread.IsBackground = true;
				appThread.SetApartmentState(ApartmentState.STA);
				appThread.Start();

				gate.WaitOne();
			}
			catch (Exception e)
			{
				Debug.WriteLine(e.Message);
			}
		}

		private void StartDispatcher()
		{
			app = new TestApp { ShutdownMode = ShutdownMode.OnExplicitShutdown };
			app.Exit += (sender, args) =>
				{
					var message = $"Exit TestApp with Thread.CurrentThread: {Thread.CurrentThread.ManagedThreadId}" +
								  $" and Current.Dispatcher.Thread: {Application.Current?.Dispatcher?.Thread?.ManagedThreadId}";
					Debug.WriteLine(message);

				};
			app.Startup += (sender, args) =>
				{
					var message = $"Start TestApp with Thread.CurrentThread: {Thread.CurrentThread.ManagedThreadId}" +
								  $" and Current.Dispatcher.Thread: {Application.Current?.Dispatcher?.Thread?.ManagedThreadId}";
					Debug.WriteLine(message);
					gate.Set();
				};
			app.Run();
		}

		/// <summary>
		/// Await this method in every test that should run on the UI thread.
		/// </summary>
		public static SwitchContextToUiThreadAwaiter SwitchToAppThread()
		{
			return new SwitchContextToUiThreadAwaiter(testHost.app.Dispatcher);
		}
	}
}
