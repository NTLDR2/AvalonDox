#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using AvalonDock;
using AvalonDock.Controls;
using AvalonDock.Layout;
using AvalonDock.Themes.Type1Legacy;
using NUnit.Framework;

namespace AvalonDockTest
{
	/// <summary>
	/// Regression tests for <see cref="VisualStudio2010BlueTheme"/> anchorable / tool-panel host templates:
	/// verifies that docked, multi-tabbed, non-virtualizing (<c>IsVirtualizingAnchorable = false</c>),
	/// undocked/floating, auto-hide flyout, and <see cref="ToggleDockingManager"/> tool panels use
	/// <see cref="SystemColors.ControlBrushKey"/> and <see cref="SystemColors.ControlTextBrushKey"/>
	/// rather than exposing the dark navy diagonal workspace stipple.
	/// </summary>
	[TestFixture]
	[Apartment(ApartmentState.STA)]
	public class VisualStudio2010BlueAnchorableTemplateTests
	{
		private static readonly Color ExpectedSlateBlueFrame = Color.FromRgb(0x3D, 0x52, 0x77);

		private Window? _host;
		private DockingManager? _manager;

		[TearDown]
		public void TearDown()
		{
			if (_manager != null)
			{
				if (_manager.AnchorableContextMenu != null)
				{
					_manager.AnchorableContextMenu.IsOpen = false;
				}

				if (_manager.DocumentContextMenu != null)
				{
					_manager.DocumentContextMenu.IsOpen = false;
				}

				foreach (var floatingWindow in _manager.FloatingWindows.ToArray())
				{
					floatingWindow.Close();
				}
			}

			_host?.Close();
			_host = null;
			_manager = null;
		}

		[TestCase(true)]
		[TestCase(false)]
		public void AnchorablePane_DockedAndMultiTabbed_UsesSystemControlSurfaceAndPreservesDarkNavyBottomTabStrip(bool isVirtualizingAnchorable)
		{
			var manager = CreateHostedManager(isVirtualizingAnchorable);

			// Simulate a dark outer shell Window setting White Foreground: DockingManager and tool panels must still keep dark ControlText.
			_host!.Foreground = Brushes.White;

			var fileStatsLabel = new TextBlock { Text = "Status: Saved on disk" };
			var recentGroupBox = new GroupBox { Header = "Open Documents", Content = new ListBox() };
			var tool1 = new LayoutAnchorable { Title = "File Stats", ContentId = "stats", Content = new Grid { Children = { fileStatsLabel } } };
			var tool2 = new LayoutAnchorable { Title = "Recent & Open Files", ContentId = "recent", Content = recentGroupBox };

			var toolPane = new LayoutAnchorablePane { DockWidth = new GridLength(260) };
			toolPane.Children.Add(tool1);
			manager.Layout.RootPanel.Children.Add(toolPane);

			ShowAndPump();
			tool1.IsActive = true;
			Pump();

			var paneControl = Descendants(manager).OfType<LayoutAnchorablePaneControl>().Single();
			var contentPanel = GetTemplateBorder(paneControl, "ContentPanel");
			var anchorableControl = Descendants(paneControl).OfType<LayoutAnchorableControl>().First();
			var anchorableBorder = GetTemplateBorder(anchorableControl, "Bd");

			var expectedControlSurface = SystemColors.ControlBrush.Color;
			var expectedControlText = SystemColors.ControlTextBrush.Color;

			Assert.Multiple(() =>
			{
				Assert.That(contentPanel.Background, Is.Not.InstanceOf<DrawingBrush>(),
					"Docked tool pane ContentPanel must never expose DockingManager's dark navy diagonal stipple DrawingBrush.");
				Assert.That(GetSolidColor(contentPanel.Background), Is.EqualTo(expectedControlSurface),
					"Docked tool pane ContentPanel must use SystemColors.ControlBrushKey.");
				Assert.That(GetSolidColor(fileStatsLabel.Foreground), Is.EqualTo(expectedControlText),
					"Unthemed TextBlock inside a tool pane must inherit SystemColors.ControlTextBrushKey even when the host Window Foreground is White.");
				Assert.That(GetSolidColor(anchorableBorder.BorderBrush), Is.EqualTo(ExpectedSlateBlueFrame));
				Assert.That(anchorableBorder.BorderThickness, Is.EqualTo(new Thickness(1, 0, 1, 1)));
			});

			// Add second tool to the same pane so bottom tool tabs (Row 1) become visible
			toolPane.Children.Add(tool2);
			tool1.IsSelected = true;
			Pump();

			var bottomTabs = Descendants(paneControl).OfType<TabItem>().ToArray();
			Assert.That(bottomTabs, Has.Length.EqualTo(2));

			var selectedBottomTab = bottomTabs.Single(t => t.IsSelected);
			var unselectedBottomTab = bottomTabs.Single(t => !t.IsSelected);

			Assert.Multiple(() =>
			{
				Assert.That(GetSolidColor(selectedBottomTab.Background), Is.EqualTo(expectedControlSurface),
					"Selected bottom tool tab must match ContentPanel's SystemColors.ControlBrushKey surface.");
				Assert.That(GetSolidColor(selectedBottomTab.Foreground), Is.EqualTo(expectedControlText));
				Assert.That(GetSolidColor(selectedBottomTab.BorderBrush), Is.EqualTo(ExpectedSlateBlueFrame));
				Assert.That(GetSolidColor(unselectedBottomTab.Background), Is.EqualTo(Colors.Transparent),
					"Unselected bottom tool tab stays transparent over the dark navy backdrop.");
				Assert.That(GetSolidColor(unselectedBottomTab.Foreground), Is.EqualTo(Colors.White),
					"Unselected bottom tool tab keeps crisp white text over the dark navy backdrop.");
			});
		}

		[Test]
		public void FloatingAnchorableWindow_SingleTool_UsesSystemControlSurfaceAndCollapsesSinglePaneInnerBorder()
		{
			var manager = CreateHostedManager();
			var floatedLabel = new TextBlock { Text = "Buffer: 16 lines, 625 chars" };
			var tool1 = new LayoutAnchorable { Title = "File Stats", ContentId = "floatStats", Content = new Grid { Children = { floatedLabel } } };
			var tool2 = new LayoutAnchorable { Title = "Stay Docked Tool", ContentId = "dockedTool", Content = new Grid() };

			var toolPane = new LayoutAnchorablePane();
			toolPane.Children.Add(tool1);
			toolPane.Children.Add(tool2);
			manager.Layout.RootPanel.Children.Add(toolPane);

			ShowAndPump();
			tool1.Float();
			Pump();

			var floatingControl = manager.FloatingWindows.OfType<LayoutAnchorableFloatingWindowControl>().SingleOrDefault();
			Assert.That(floatingControl, Is.Not.Null, "Expected a LayoutAnchorableFloatingWindowControl after Float().");

			var floatedPaneControl = Ancestors(floatedLabel).OfType<LayoutAnchorablePaneControl>().Single();
			var floatedContentPanel = GetTemplateBorder(floatedPaneControl, "ContentPanel");
			var floatedAnchorableControl = Ancestors(floatedLabel).OfType<LayoutAnchorableControl>().Single();
			var floatedAnchorableBorder = GetTemplateBorder(floatedAnchorableControl, "Bd");

			Assert.Multiple(() =>
			{
				Assert.That(floatedContentPanel.Background, Is.Not.InstanceOf<DrawingBrush>(),
					"Undocked/floated tool pane must never reach back to DockingManager's dark navy diagonal stipple.");
				Assert.That(GetSolidColor(floatedContentPanel.Background), Is.EqualTo(SystemColors.ControlBrush.Color),
					"Undocked/floated tool pane ContentPanel must use SystemColors.ControlBrushKey.");
				Assert.That(GetSolidColor(floatedLabel.Foreground), Is.EqualTo(SystemColors.ControlTextBrush.Color),
					"Unthemed text inside an undocked/floated tool pane must inherit SystemColors.ControlTextBrushKey.");
				Assert.That(floatedAnchorableBorder.BorderThickness, Is.EqualTo(new Thickness(0)),
					"Single-pane floating tool window should collapse inner Bd border because WindowBorder already frames it.");
			});
		}

		[Test]
		public void AutoHideWindow_StyleAndAnchorableStyle_UseSystemControlSurfaceAndOnePixelFrame()
		{
			var manager = CreateHostedManager();
			var flyoutLabel = new TextBlock { Text = "Auto-Hide Tool Content" };
			var anchorable = new LayoutAnchorable { Title = "File Stats", ContentId = "ahStats", Content = new Grid { Children = { flyoutLabel } } };
			manager.Layout.RootPanel.Children.Add(new LayoutAnchorablePane(anchorable));

			ShowAndPump();

			var autoHideStyle = manager.FindResource(typeof(LayoutAutoHideWindowControl)) as Style;
			Assert.That(autoHideStyle, Is.Not.Null, "VisualStudio2010-Blue must define a Style for LayoutAutoHideWindowControl.");

			var anchorableStyle = autoHideStyle!.Setters
				.OfType<Setter>()
				.FirstOrDefault(s => s.Property == LayoutAutoHideWindowControl.AnchorableStyleProperty)?.Value as Style;
			Assert.That(anchorableStyle, Is.Not.Null, "LayoutAutoHideWindowControl style should provide an AnchorableStyle.");

			var autoHideControl = Descendants(manager).OfType<LayoutAutoHideWindowControl>().First();

			var flyoutHost = new Window
			{
				Left = -20000,
				Top = -20000,
				Width = 300,
				Height = 200,
				ShowInTaskbar = false,
				ShowActivated = false,
				WindowStyle = WindowStyle.None,
			};

			try
			{
				flyoutHost.Resources.MergedDictionaries.Add(new ResourceDictionary
				{
					Source = new VisualStudio2010BlueTheme().GetResourceUri(),
				});

				var hostedControl = new LayoutAnchorableControl { Model = anchorable, Style = anchorableStyle };
				flyoutHost.Content = hostedControl;
				flyoutHost.Show();
				Pump();

				var hostedBorder = GetTemplateBorder(hostedControl, "Bd");

				Assert.Multiple(() =>
				{
					Assert.That(GetSolidColor(autoHideControl.Background), Is.EqualTo(SystemColors.ControlBrush.Color),
						"LayoutAutoHideWindowControl background must use SystemColors.ControlBrushKey, never dark navy BaseColor5.");
					Assert.That(GetSolidColor(hostedControl.Foreground), Is.EqualTo(SystemColors.ControlTextBrush.Color));
					Assert.That(GetSolidColor(hostedBorder.BorderBrush), Is.EqualTo(ExpectedSlateBlueFrame));
					Assert.That(hostedBorder.BorderThickness, Is.EqualTo(new Thickness(1)));
				});
			}
			finally
			{
				flyoutHost.Close();
			}
		}

		[Test]
		public void ToggleDockingManager_VisualStudio2010Blue_UsesSystemControlSurfaceOnOpenedToolbox()
		{
			var toggleManager = new ToggleDockingManager
			{
				Theme = new VisualStudio2010BlueTheme(),
			};
			_manager = toggleManager;

			var label = new TextBlock { Text = "Toggle Sidebar Tool Body" };
			var tool = new LayoutAnchorable { Title = "Explorer", ContentId = "toggleTool", Content = new Grid { Children = { label } } };
			var toolPane = new LayoutAnchorablePane(tool);
			toggleManager.Layout.RootPanel.Children.Add(toolPane);

			_host = new Window
			{
				Left = -20000,
				Top = -20000,
				Width = 900,
				Height = 600,
				ShowInTaskbar = false,
				ShowActivated = false,
				WindowStyle = WindowStyle.None,
				Content = toggleManager,
			};

			ShowAndPump();

			// Toggle open from the auto-hidden sidebar stripe
			tool.ToggleAutoHide();
			Pump();

			var anchorableControl = Ancestors(label).OfType<LayoutAnchorableControl>().Single();
			var anchorableBorder = GetTemplateBorder(anchorableControl, "Bd");

			Assert.Multiple(() =>
			{
				Assert.That(anchorableControl.Background, Is.Not.InstanceOf<DrawingBrush>(),
					"ToggleAnchorablePaneControlStyle must not paint DockingManager's dark navy stipple behind tool content.");
				Assert.That(GetSolidColor(anchorableControl.Background), Is.EqualTo(SystemColors.ControlBrush.Color));
				Assert.That(GetSolidColor(label.Foreground), Is.EqualTo(SystemColors.ControlTextBrush.Color));
				Assert.That(GetSolidColor(anchorableBorder.BorderBrush), Is.EqualTo(ExpectedSlateBlueFrame));
				Assert.That(anchorableBorder.BorderThickness, Is.EqualTo(new Thickness(1)));
			});
		}

		private DockingManager CreateHostedManager(bool isVirtualizingAnchorable = true)
		{
			_manager = new DockingManager
			{
				Theme = new VisualStudio2010BlueTheme(),
				IsVirtualizingAnchorable = isVirtualizingAnchorable,
			};

			_host = new Window
			{
				Left = -20000,
				Top = -20000,
				Width = 900,
				Height = 600,
				ShowInTaskbar = false,
				ShowActivated = false,
				WindowStyle = WindowStyle.None,
				UseLayoutRounding = true,
				SnapsToDevicePixels = true,
				Content = _manager,
			};

			return _manager;
		}

		private void ShowAndPump()
		{
			_host!.Show();
			Pump();
		}

		private static Border GetTemplateBorder(Control control, string partName)
		{
			var border = control.Template?.FindName(partName, control) as Border;
			Assert.That(border, Is.Not.Null, $"Expected Border template part '{partName}' on {control.GetType().Name}.");
			return border!;
		}

		private static Color? GetSolidColor(Brush? brush)
			=> (brush as SolidColorBrush)?.Color;

		private static IEnumerable<DependencyObject> Ancestors(DependencyObject element)
		{
			var current = VisualTreeHelper.GetParent(element);
			while (current != null)
			{
				yield return current;
				current = VisualTreeHelper.GetParent(current);
			}
		}

		private static IEnumerable<DependencyObject> Descendants(DependencyObject root)
		{
			int count = VisualTreeHelper.GetChildrenCount(root);
			for (int i = 0; i < count; i++)
			{
				var child = VisualTreeHelper.GetChild(root, i);
				yield return child;
				foreach (var descendant in Descendants(child))
				{
					yield return descendant;
				}
			}
		}

		private static void Pump()
		{
			var frame = new DispatcherFrame();
			Dispatcher.CurrentDispatcher.BeginInvoke(
				DispatcherPriority.ApplicationIdle,
				new Action(() => frame.Continue = false));
			Dispatcher.PushFrame(frame);
		}
	}
}