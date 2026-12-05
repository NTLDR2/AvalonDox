#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using AvalonDock;
using AvalonDock.Controls;
using AvalonDock.Layout;
using AvalonDock.Themes.Type1Legacy;
using NUnit.Framework;

namespace AvalonDockTest
{
	/// <summary>
	/// Regression tests for <see cref="VisualStudio2010BlueTheme"/> document pane templates:
	/// verifies that <c>ContentPanel</c> remains pure white (<c>#FFFFFFFF</c>) across active,
	/// inactive last-focused, split-group, non-virtualizing (<c>IsVirtualizingDocument = false</c>),
	/// headerless, and floating-window states while the <c>3 px</c> <c>HeaderAccentBorder</c> in
	/// <c>Grid.Row="0"</c> renders the classic VS2010 gold / silver-blue / slate-blue accent strip.
	/// </summary>
	[TestFixture]
	[Apartment(ApartmentState.STA)]
	public class VisualStudio2010BlueThemeTemplateTests
	{
		private static readonly Color ExpectedWhiteSurface = Colors.White;
		private static readonly Color ExpectedBlackForeground = Colors.Black;
		private static readonly Color ExpectedActiveGold = Color.FromRgb(0xFF, 0xE8, 0xA6);
		private static readonly Color ExpectedInactiveSilverBlue = Color.FromRgb(0xCE, 0xD4, 0xDF);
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

		[Test]
		public void DocumentPane_ActiveInactiveAndSplitStates_KeepContentPanelWhiteAndTransitionHeaderAccentBar()
		{
			var manager = CreateHostedManager();
			var docA = new LayoutDocument { Title = "Swatch Sheet", ContentId = "docA", Content = new Grid() };
			var docB = new LayoutDocument { Title = "Secondary Doc", ContentId = "docB", Content = new Grid() };
			var tool = new LayoutAnchorable { Title = "Auditor Tool", ContentId = "tool1", Content = new Border() };

			var paneA = new LayoutDocumentPane(docA);
			var paneB = new LayoutDocumentPane(docB);
			var docGroup = new LayoutDocumentPaneGroup { Orientation = Orientation.Horizontal };
			docGroup.Children.Add(paneA);
			docGroup.Children.Add(paneB);
			var toolPane = new LayoutAnchorablePane(tool) { DockWidth = new GridLength(200) };

			manager.Layout.RootPanel.Children.Clear();
			manager.Layout.RootPanel.Orientation = Orientation.Horizontal;
			manager.Layout.RootPanel.Children.Add(docGroup);
			manager.Layout.RootPanel.Children.Add(toolPane);

			ShowAndPump();

			docA.IsActive = true;
			Pump();

			var paneControls = Descendants(manager).OfType<LayoutDocumentPaneControl>().ToArray();
			Assert.That(paneControls, Has.Length.EqualTo(2), "Expected two split LayoutDocumentPaneControl instances.");

			var paneAControl = paneControls.Single(c => ReferenceEquals(c.Model, paneA));
			var paneBControl = paneControls.Single(c => ReferenceEquals(c.Model, paneB));

			var contentPanelA = GetTemplateBorder(paneAControl, "ContentPanel");
			var accentBorderA = GetTemplateBorder(paneAControl, "HeaderAccentBorder");
			var contentPanelB = GetTemplateBorder(paneBControl, "ContentPanel");
			var accentBorderB = GetTemplateBorder(paneBControl, "HeaderAccentBorder");

			// 1. Active state on Pane A + unfocused split-selected state on Pane B
			Assert.Multiple(() =>
			{
				Assert.That(docA.IsActive, Is.True);
				Assert.That(docA.IsLastFocusedDocument, Is.True);
				Assert.That(docB.IsSelected, Is.True);
				Assert.That(docB.IsActive, Is.False);
				Assert.That(docB.IsLastFocusedDocument, Is.False);

				Assert.That(GetSolidColor(contentPanelA.Background), Is.EqualTo(ExpectedWhiteSurface),
					"Active document ContentPanel must stay pure white (#FFFFFFFF), never bright yellow (#FFE8A6).");
				Assert.That(GetSolidColor(contentPanelA.BorderBrush), Is.EqualTo(ExpectedSlateBlueFrame));
				Assert.That(contentPanelA.BorderThickness, Is.EqualTo(new Thickness(1, 0, 1, 1)));
				Assert.That(GetSolidColor(accentBorderA.Background), Is.EqualTo(ExpectedActiveGold),
					"Active document HeaderAccentBorder must show VS2010 gold (#FFE8A6).");
				Assert.That(accentBorderA.ActualHeight, Is.EqualTo(3.0).Within(0.01));

				Assert.That(GetSolidColor(contentPanelB.Background), Is.EqualTo(ExpectedWhiteSurface),
					"Secondary split document pane ContentPanel must also stay pure white (#FFFFFFFF).");
				Assert.That(GetSolidColor(accentBorderB.Background), Is.EqualTo(ExpectedSlateBlueFrame),
					"Secondary split document pane HeaderAccentBorder must show slate-blue (#3D5277).");
			});

			// Pixel-level RenderTargetBitmap audit on Pane A (with a transparent Grid document content):
			// interior pixels must be pure white (#FFFFFFFF), while the 3px header accent strip above ContentPanel is #FFE8A6.
			AssertRenderedPaneColors(paneAControl, contentPanelA, accentBorderA, ExpectedActiveGold, ExpectedWhiteSurface);

			// 2. Activate docked tool window -> docA becomes inactive last-focused document
			tool.IsActive = true;
			Pump();

			Assert.Multiple(() =>
			{
				Assert.That(docA.IsActive, Is.False);
				Assert.That(docA.IsLastFocusedDocument, Is.True);
				Assert.That(GetSolidColor(contentPanelA.Background), Is.EqualTo(ExpectedWhiteSurface),
					"Inactive last-focused ContentPanel must remain pure white (#FFFFFFFF), never #CED4DF.");
				Assert.That(GetSolidColor(accentBorderA.Background), Is.EqualTo(ExpectedInactiveSilverBlue),
					"Inactive last-focused HeaderAccentBorder must transition to silver-blue (#CED4DF).");
				Assert.That(GetSolidColor(contentPanelB.Background), Is.EqualTo(ExpectedWhiteSurface));
				Assert.That(GetSolidColor(accentBorderB.Background), Is.EqualTo(ExpectedSlateBlueFrame));
			});

			AssertRenderedPaneColors(paneAControl, contentPanelA, accentBorderA, ExpectedInactiveSilverBlue, ExpectedWhiteSurface);
		}

		[Test]
		public void DocumentPane_NonVirtualizingMode_PreservesWhiteContentPanelAndHeaderAccentBar()
		{
			var manager = CreateHostedManager(isVirtualizingDocument: false);
			var view1 = new Grid { Children = { new TextBlock { Text = "Doc One" } } };
			var view2 = new Grid { Children = { new TextBlock { Text = "Doc Two" } } };
			var doc1 = new LayoutDocument { Title = "Doc 1", ContentId = "nv1", Content = view1 };
			var doc2 = new LayoutDocument { Title = "Doc 2", ContentId = "nv2", Content = view2 };

			var docPane = manager.Layout.Descendents().OfType<LayoutDocumentPane>().First();
			docPane.Children.Add(doc1);
			docPane.Children.Add(doc2);

			ShowAndPump();

			doc1.IsActive = true;
			Pump();

			var paneControl = Descendants(manager).OfType<LayoutDocumentPaneControl>().First();
			var contentPanel = GetTemplateBorder(paneControl, "ContentPanel");
			var accentBorder = GetTemplateBorder(paneControl, "HeaderAccentBorder");

			Assert.Multiple(() =>
			{
				Assert.That(paneControl.IsVirtualiting, Is.False);
				Assert.That(contentPanel.Child, Is.InstanceOf<Grid>(),
					"TabControlEx with IsVirtualizingDocument=false should swap ContentPanel.Child to ItemsHolderPanel.");
				Assert.That(GetSolidColor(contentPanel.Background), Is.EqualTo(ExpectedWhiteSurface),
					"Non-virtualizing TabControlEx swap must not clobber the white ContentPanel surface.");
				Assert.That(GetSolidColor(accentBorder.Background), Is.EqualTo(ExpectedActiveGold));
			});

			doc2.IsActive = true;
			Pump();

			var itemsHolder = (Grid)contentPanel.Child;
			var materializedModels = itemsHolder.Children
				.OfType<ContentPresenter>()
				.Where(cp => cp.Content != null)
				.Select(cp => cp.Content)
				.ToArray();

			Assert.Multiple(() =>
			{
				Assert.That(materializedModels, Is.EquivalentTo(new object[] { doc1, doc2 }),
					"Both document models must remain materialized inside ItemsHolderPanel.");
				Assert.That(PresentationSource.FromVisual(view1), Is.Not.Null,
					"Unselected view1 must remain attached to the visual tree when IsVirtualizingDocument=false.");
				Assert.That(PresentationSource.FromVisual(view2), Is.Not.Null,
					"Selected view2 must be attached to the visual tree.");
				Assert.That(GetSolidColor(contentPanel.Background), Is.EqualTo(ExpectedWhiteSurface));
				Assert.That(GetSolidColor(accentBorder.Background), Is.EqualTo(ExpectedActiveGold));
			});
		}

		[Test]
		public void DocumentPane_EmptyChildrenCount_CollapsesContentPanelAndAccentBarToRevealWorkspaceBackground()
		{
			var manager = CreateHostedManager();
			var docPane = manager.Layout.Descendents().OfType<LayoutDocumentPane>().First();
			var doc = new LayoutDocument { Title = "Transient Doc", ContentId = "tempDoc", Content = new Grid() };
			docPane.Children.Add(doc);

			ShowAndPump();
			doc.IsActive = true;
			Pump();

			var paneControl = Descendants(manager).OfType<LayoutDocumentPaneControl>().First();
			var contentPanel = GetTemplateBorder(paneControl, "ContentPanel");
			var accentBorder = GetTemplateBorder(paneControl, "HeaderAccentBorder");
			var menuButton = paneControl.Template.FindName("MenuDropDownButton", paneControl) as UIElement;

			Assert.Multiple(() =>
			{
				Assert.That(manager.Background, Is.InstanceOf<DrawingBrush>(),
					"DockingManager should carry the VS2010 textured navy DrawingBrush (BaseColor1).");
				Assert.That(contentPanel.Visibility, Is.EqualTo(Visibility.Visible));
				Assert.That(accentBorder.Visibility, Is.EqualTo(Visibility.Visible));
				Assert.That(menuButton?.Visibility, Is.EqualTo(Visibility.Visible));
			});

			doc.Close();
			Pump();

			Assert.Multiple(() =>
			{
				Assert.That(docPane.ChildrenCount, Is.EqualTo(0));
				Assert.That(contentPanel.Visibility, Is.EqualTo(Visibility.Collapsed),
					"Empty document pane must collapse ContentPanel so the VS2010 navy stipple background is visible.");
				Assert.That(accentBorder.Visibility, Is.EqualTo(Visibility.Collapsed));
				Assert.That(menuButton?.Visibility, Is.EqualTo(Visibility.Collapsed));
			});

			var reopened = new LayoutDocument { Title = "Reopened Doc", ContentId = "reopenedDoc", Content = new Grid() };
			docPane.Children.Add(reopened);
			reopened.IsActive = true;
			Pump();

			Assert.Multiple(() =>
			{
				Assert.That(contentPanel.Visibility, Is.EqualTo(Visibility.Visible));
				Assert.That(accentBorder.Visibility, Is.EqualTo(Visibility.Visible));
				Assert.That(GetSolidColor(contentPanel.Background), Is.EqualTo(ExpectedWhiteSurface));
				Assert.That(GetSolidColor(accentBorder.Background), Is.EqualTo(ExpectedActiveGold));
			});
		}

		[Test]
		public void DocumentPane_ShowHeader_ControlsTabStripVisibilityAndFourSidedContentPanelBorder()
		{
			var manager = CreateHostedManager();
			var docPane = manager.Layout.Descendents().OfType<LayoutDocumentPane>().First();
			var doc = new LayoutDocument { Title = "Header Toggle Doc", Content = new Grid() };
			docPane.Children.Add(doc);
			docPane.ShowHeader = false;

			ShowAndPump();
			doc.IsActive = true;
			Pump();

			var paneControl = Descendants(manager).OfType<LayoutDocumentPaneControl>().First();
			var tabPanel = Descendants(paneControl).OfType<DocumentPaneTabPanel>().First();
			var headerGrid = (Grid)VisualTreeHelper.GetParent(tabPanel);
			var contentPanel = GetTemplateBorder(paneControl, "ContentPanel");

			Assert.Multiple(() =>
			{
				Assert.That(headerGrid.Visibility, Is.EqualTo(Visibility.Collapsed));
				Assert.That(contentPanel.BorderThickness, Is.EqualTo(new Thickness(1)),
					"Headerless document pane should frame ContentPanel with a 1px border on all 4 sides.");
				Assert.That(GetSolidColor(contentPanel.Background), Is.EqualTo(ExpectedWhiteSurface));
			});

			docPane.ShowHeader = true;
			Pump();

			Assert.Multiple(() =>
			{
				Assert.That(headerGrid.Visibility, Is.EqualTo(Visibility.Visible));
				Assert.That(contentPanel.BorderThickness, Is.EqualTo(new Thickness(1, 0, 1, 1)));
			});
		}

		[Test]
		public void DocumentPane_SelectedTabAlignment_MeetsHeaderAccentBarWithoutOverhangingIntoContentPanel()
		{
			var manager = CreateHostedManager();
			var docPane = manager.Layout.Descendents().OfType<LayoutDocumentPane>().First();
			var doc1 = new LayoutDocument { Title = "Selected Tab", Content = new Grid() };
			var doc2 = new LayoutDocument { Title = "Unselected Tab", Content = new Grid() };
			docPane.Children.Add(doc1);
			docPane.Children.Add(doc2);

			ShowAndPump();
			doc1.IsActive = true;
			Pump();

			var paneControl = Descendants(manager).OfType<LayoutDocumentPaneControl>().First();
			var contentPanel = GetTemplateBorder(paneControl, "ContentPanel");
			var accentBorder = GetTemplateBorder(paneControl, "HeaderAccentBorder");

			var tabItems = Descendants(paneControl).OfType<TabItem>().ToArray();
			Assert.That(tabItems, Has.Length.EqualTo(2));

			var selectedTab = tabItems.Single(t => t.IsSelected);
			var unselectedTab = tabItems.Single(t => !t.IsSelected);

			var selectedTabBounds = GetBoundsRelativeTo(selectedTab, paneControl);
			var unselectedTabBounds = GetBoundsRelativeTo(unselectedTab, paneControl);
			var accentBounds = GetBoundsRelativeTo(accentBorder, paneControl);
			var contentBounds = GetBoundsRelativeTo(contentPanel, paneControl);

			var selectedText = Descendants(selectedTab).OfType<TextBlock>().First();
			var unselectedText = Descendants(unselectedTab).OfType<TextBlock>().First();
			var selectedTextBounds = GetBoundsRelativeTo(selectedText, paneControl);
			var unselectedTextBounds = GetBoundsRelativeTo(unselectedText, paneControl);

			Assert.Multiple(() =>
			{
				Assert.That(accentBounds.Left, Is.EqualTo(contentBounds.Left + contentPanel.BorderThickness.Left).Within(0.01),
					"HeaderAccentBorder left edge must align with ContentPanel's inner client edge (no 1px left overhang).");
				Assert.That(accentBounds.Right, Is.EqualTo(contentBounds.Right - contentPanel.BorderThickness.Right).Within(0.01),
					"HeaderAccentBorder right edge must align with ContentPanel's inner client edge (no 1px right overhang).");
				Assert.That(selectedTabBounds.Left, Is.EqualTo(accentBounds.Left).Within(0.01),
					"First selected tab left edge must align flush with HeaderAccentBorder left edge.");
				Assert.That(unselectedTabBounds.Bottom, Is.EqualTo(accentBounds.Top).Within(0.5),
					"Unselected tabs should rest cleanly on top of the 3px HeaderAccentBorder.");
				Assert.That(selectedTabBounds.Bottom, Is.EqualTo(accentBounds.Bottom).Within(0.5),
					"Selected tab should overlap the 3px HeaderAccentBorder down to the exact bottom of Row 0.");
				Assert.That(selectedTabBounds.Bottom, Is.EqualTo(contentBounds.Top).Within(0.5),
					"Selected tab must not overhang past Row 0 into the white ContentPanel.");
				Assert.That(selectedTextBounds.Top, Is.EqualTo(unselectedTextBounds.Top).Within(0.5),
					"Selected and unselected tab titles must stay on the same vertical baseline without jumping.");
			});
		}

		[Test]
		public void FloatingDocumentWindow_InheritsBlackForegroundInsideWhiteDocumentPane()
		{
			var manager = CreateHostedManager();
			var docPane = manager.Layout.Descendents().OfType<LayoutDocumentPane>().First();
			var unthemedLabel = new TextBlock { Text = "Readable Floating Text" };
			var doc1 = new LayoutDocument { Title = "Stay Docked", Content = new Grid() };
			var doc2 = new LayoutDocument { Title = "Floated Doc", Content = new Grid { Children = { unthemedLabel } } };
			docPane.Children.Add(doc1);
			docPane.Children.Add(doc2);

			ShowAndPump();
			doc2.Float();
			Pump();

			var floatingControl = manager.FloatingWindows.OfType<LayoutDocumentFloatingWindowControl>().SingleOrDefault();
			Assert.That(floatingControl, Is.Not.Null, "Expected a LayoutDocumentFloatingWindowControl after Float().");

			var floatedPaneControl = Ancestors(unthemedLabel).OfType<LayoutDocumentPaneControl>().Single();
			var floatedContentPanel = GetTemplateBorder(floatedPaneControl, "ContentPanel");

			Assert.Multiple(() =>
			{
				Assert.That(GetSolidColor(floatingControl!.Foreground), Is.EqualTo(Colors.White),
					"LayoutDocumentFloatingWindowControl keeps white Foreground for its dark slate-blue title bar.");
				Assert.That(GetSolidColor(floatedContentPanel.Background), Is.EqualTo(ExpectedWhiteSurface),
					"Floated LayoutDocumentPaneControl ContentPanel must be white (#FFFFFFFF).");
				Assert.That(GetSolidColor(unthemedLabel.Foreground), Is.EqualTo(ExpectedBlackForeground),
					"Unthemed text inside a floated document must inherit black (#FF000000), never white-on-white.");
			});
		}

		private DockingManager CreateHostedManager(bool isVirtualizingDocument = true)
		{
			_manager = new DockingManager
			{
				Theme = new VisualStudio2010BlueTheme(),
				IsVirtualizingDocument = isVirtualizingDocument,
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

		private static void AssertRenderedPaneColors(
			LayoutDocumentPaneControl paneControl,
			Border contentPanel,
			Border accentBorder,
			Color expectedAccent,
			Color expectedSurface)
		{
			paneControl.UpdateLayout();
			int width = Math.Max(1, (int)Math.Floor(paneControl.ActualWidth));
			int height = Math.Max(1, (int)Math.Floor(paneControl.ActualHeight));

			var rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
			var dv = new DrawingVisual();
			using (var dc = dv.RenderOpen())
			{
				dc.DrawRectangle(new VisualBrush(paneControl) { Stretch = Stretch.None }, null, new Rect(0, 0, width, height));
			}

			rtb.Render(dv);

			int stride = width * 4;
			var pixels = new byte[height * stride];
			rtb.CopyPixels(pixels, stride, 0);

			Color ReadPixel(int x, int y)
			{
				int offset = (y * stride) + (x * 4);
				return Color.FromArgb(pixels[offset + 3], pixels[offset + 2], pixels[offset + 1], pixels[offset]);
			}

			var accentBounds = GetBoundsRelativeTo(accentBorder, paneControl);
			var contentBounds = GetBoundsRelativeTo(contentPanel, paneControl);

			// Sample HeaderAccentBorder to the right of the tab headers (near right-middle of the pane)
			int accentSampleX = Math.Min(width - 30, Math.Max(10, (int)(width * 0.75)));
			int accentSampleY = (int)Math.Floor(accentBounds.Top + (accentBounds.Height / 2.0));
			Assert.That(ReadPixel(accentSampleX, accentSampleY), Is.EqualTo(expectedAccent),
				$"Rendered pixel on HeaderAccentBorder at ({accentSampleX},{accentSampleY}) did not match expected accent color.");

			// Sample multiple points across the interior of ContentPanel
			int[] sampleXs = { 20, width / 2, width - 20 };
			int[] sampleYs =
			{
				(int)Math.Ceiling(contentBounds.Top) + 4,
				(int)(contentBounds.Top + (contentBounds.Height / 2.0)),
				(int)Math.Floor(contentBounds.Bottom) - 4,
			};

			foreach (int sx in sampleXs)
			{
				foreach (int sy in sampleYs)
				{
					Assert.That(ReadPixel(sx, sy), Is.EqualTo(expectedSurface),
						$"Rendered interior pixel at ({sx},{sy}) inside ContentPanel must be pure white (#FFFFFFFF).");
				}
			}
		}

		private static Border GetTemplateBorder(Control control, string partName)
		{
			var border = control.Template?.FindName(partName, control) as Border;
			Assert.That(border, Is.Not.Null, $"Expected Border template part '{partName}' on {control.GetType().Name}.");
			return border!;
		}

		private static Color? GetSolidColor(Brush? brush)
			=> (brush as SolidColorBrush)?.Color;

		private static Rect GetBoundsRelativeTo(FrameworkElement element, Visual ancestor)
		{
			var transform = element.TransformToAncestor(ancestor);
			return transform.TransformBounds(new Rect(0, 0, element.ActualWidth, element.ActualHeight));
		}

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