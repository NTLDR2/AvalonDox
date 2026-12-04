using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using AvalonDock;
using AvalonDock.Core;
using AvalonDock.Core.Serialization.Dto;
using AvalonDock.Layout;
using AvalonDock.Mvvm;
using AvalonDock.Serialization;
using AvalonDock.Serializer.Xml;
using AvalonDockTest.TestHelpers;
using NUnit.Framework;
using UnitTests;

namespace AvalonDockTest
{
	/// <summary>
	/// End-to-end deterministic round-trip tests for <see cref="XmlLayoutSerializer"/> paired with the real
	/// <see cref="DockingManager"/> DTO mapper (<see cref="LayoutDtoMapper"/>).
	/// </summary>
	/// <remarks>
	/// Exercises real <c>LayoutRoot</c> ↔ <c>LayoutRootDto</c> ↔ XML persistence: 3-pass XML string
	/// idempotency, multi-tab <c>IsSelected</c> / <c>SelectedContentIndex</c> fidelity, split-pane
	/// <c>LastFocusedDocument</c> restoration, both floating window kinds, standalone detached window flags,
	/// <c>PreviousContainer</c> relinking, <see cref="UnresolvedContentHandling"/> (<c>Remove</c>, <c>Hide</c>,
	/// <c>Cancel</c>), and comma-decimal culture invariance.
	/// </remarks>
	[TestFixture]
	[Apartment(ApartmentState.STA)]
	public class XmlLayoutDtoMapperRoundTripTests
	{
		private static LayoutRoot BuildLayout()
		{
			var documentPane = new LayoutDocumentPane { ShowHeader = false };
			((ILayoutPaneSerializable)documentPane).Id = "docPane";
			documentPane.Children.Add(new LayoutDocument
			{
				Title = "Readme",
				ContentId = "readme",
				Description = "Docs",
				CanClose = false,
				CanMove = false,
				IsSelected = true,
			});

			var toolPane = new LayoutAnchorablePane { Name = "ToolsPane", DockWidth = new GridLength(220) };
			((ILayoutPaneSerializable)toolPane).Id = "toolsPane";
			toolPane.Children.Add(new LayoutAnchorable
			{
				Title = "Explorer",
				ContentId = "explorer",
				CanHide = false,
				CanClose = true,
				CanFloat = false,
				CanAutoHide = false,
				CanMove = false,
				CanShowOnHover = false,
				CanDockAsTabbedDocument = false,
			});

			var panel = new LayoutPanel(new LayoutDocumentPaneGroup(documentPane));
			panel.Children.Add(new LayoutAnchorablePaneGroup(toolPane));

			var layout = new LayoutRoot { RootPanel = panel };

			var group = new LayoutAnchorGroup();
			group.Children.Add(new LayoutAnchorable { Title = "Output", ContentId = "output" });
			layout.LeftSide.Children.Add(group);

			layout.Hidden.Add(new LayoutAnchorable { Title = "Hidden Tool", ContentId = "hiddenTool" });

			var floatingPane = new LayoutAnchorablePane();
			floatingPane.Children.Add(new LayoutAnchorable { Title = "Watch", ContentId = "watch" });
			layout.FloatingWindows.Add(new LayoutAnchorableFloatingWindow
			{
				RootPanel = new LayoutAnchorablePaneGroup(floatingPane),
			});

			return layout;
		}

		private static LayoutRoot BuildComplexWorkspaceLayout()
		{
			var leftDocPane = new LayoutDocumentPane { DockWidth = new GridLength(1.5, GridUnitType.Star), DockMinWidth = 140 };
			((ILayoutPaneSerializable)leftDocPane).Id = "leftDocPane";
			leftDocPane.Children.Add(new LayoutDocument { Title = "File A", ContentId = "docA", Description = "A" });
			leftDocPane.Children.Add(new LayoutDocument { Title = "File B", ContentId = "docB", Description = "B", CanMove = false });
			leftDocPane.Children.Add(new LayoutDocument { Title = "File C", ContentId = "docC", Description = "C", CanClose = false });
			leftDocPane.SelectedContentIndex = 1; // Non-zero selected tab!

			var rightDocPane = new LayoutDocumentPane
			{
				ShowHeader = false,
				DockWidth = new GridLength(2.5, GridUnitType.Star),
				DockMinHeight = 110,
			};
			((ILayoutPaneSerializable)rightDocPane).Id = "rightDocPane";
			var docD = new LayoutDocument
			{
				Title = "File D",
				ContentId = "docD",
				LastActivationTimeStamp = new DateTime(2026, 11, 29, 12, 30, 45),
			};
			var docE = new LayoutDocument
			{
				Title = "File E",
				ContentId = "docE",
				LastActivationTimeStamp = new DateTime(2026, 11, 29, 12, 31, 0),
			};
			var toolInDocPane = new LayoutAnchorable
			{
				Title = "Pinned Tool Tab",
				ContentId = "pinnedToolTab",
				CanDockAsTabbedDocument = true,
			};
			rightDocPane.Children.Add(docD);
			rightDocPane.Children.Add(docE);
			rightDocPane.Children.Add(toolInDocPane);
			rightDocPane.SelectedContentIndex = 2; // Tabbed anchorable selected inside DocumentPane!

			var docSplitGroup = new LayoutDocumentPaneGroup
			{
				Orientation = Orientation.Horizontal,
				DockHeight = new GridLength(3.0, GridUnitType.Star),
			};
			docSplitGroup.Children.Add(leftDocPane);
			docSplitGroup.Children.Add(rightDocPane);

			var rightToolsPane = new LayoutAnchorablePane
			{
				Name = "RightTools",
				DockWidth = new GridLength(280),
				DockMinWidth = 120,
			};
			((ILayoutPaneSerializable)rightToolsPane).Id = "rightToolsPane";
			rightToolsPane.Children.Add(new LayoutAnchorable { Title = "Solution Explorer", ContentId = "explorer" });
			rightToolsPane.Children.Add(new LayoutAnchorable { Title = "Properties", ContentId = "properties", AutoHideWidth = 310 });
			rightToolsPane.Children.Add(new LayoutAnchorable { Title = "Outline", ContentId = "outline", CanHide = false, CanClose = true });
			rightToolsPane.SelectedContentIndex = 2; // Non-zero selected anchorable tab!

			var upperHorizontal = new LayoutPanel
			{
				Orientation = Orientation.Horizontal,
				DockHeight = new GridLength(3.0, GridUnitType.Star),
			};
			upperHorizontal.Children.Add(docSplitGroup);
			upperHorizontal.Children.Add(new LayoutAnchorablePaneGroup(rightToolsPane) { DockWidth = new GridLength(280) });

			var bottomPane = new LayoutAnchorablePane
			{
				Name = "BottomTools",
				DockHeight = new GridLength(180),
				DockMinHeight = 80,
			};
			((ILayoutPaneSerializable)bottomPane).Id = "bottomToolsPane";
			bottomPane.Children.Add(new LayoutAnchorable { Title = "Error List", ContentId = "errors", AutoHideHeight = 220 });
			bottomPane.Children.Add(new LayoutAnchorable { Title = "Output", ContentId = "output" });
			bottomPane.SelectedContentIndex = 1;

			var outerVertical = new LayoutPanel
			{
				Orientation = Orientation.Vertical,
				CanDock = false,
			};
			outerVertical.Children.Add(upperHorizontal);
			outerVertical.Children.Add(new LayoutAnchorablePaneGroup(bottomPane) { DockHeight = new GridLength(180) });

			var layout = new LayoutRoot { RootPanel = outerVertical };

			// Mark docE in the secondary split pane as the layout's LastFocusedDocument,
			// then restore rightDocPane's selected tab to index 2 (pinnedToolTab).
			layout.ActiveContent = docE;
			docE.LastActivationTimeStamp = new DateTime(2026, 11, 29, 12, 31, 0);
			rightDocPane.SelectedContentIndex = 2;

			// Auto-hide groups on all 4 edges, including PreviousContainer linkage
			var leftGroup = new LayoutAnchorGroup();
			((ILayoutPaneSerializable)leftGroup).Id = "leftAutoGroup";
			((ILayoutPreviousContainer)leftGroup).PreviousContainer = rightToolsPane;
			leftGroup.Children.Add(new LayoutAnchorable { Title = "Toolbox", ContentId = "toolbox", AutoHideMinWidth = 180 });
			layout.LeftSide.Children.Add(leftGroup);

			var rightGroup = new LayoutAnchorGroup();
			((ILayoutPaneSerializable)rightGroup).Id = "rightAutoGroup";
			rightGroup.Children.Add(new LayoutAnchorable { Title = "Notifications", ContentId = "notifications" });
			layout.RightSide.Children.Add(rightGroup);

			var topGroup = new LayoutAnchorGroup();
			((ILayoutPaneSerializable)topGroup).Id = "topAutoGroup";
			topGroup.Children.Add(new LayoutAnchorable { Title = "Quick Find", ContentId = "quickFind" });
			layout.TopSide.Children.Add(topGroup);

			var bottomGroup = new LayoutAnchorGroup();
			((ILayoutPaneSerializable)bottomGroup).Id = "bottomAutoGroup";
			bottomGroup.Children.Add(new LayoutAnchorable { Title = "Terminal", ContentId = "terminal", AutoHideMinHeight = 150 });
			layout.BottomSide.Children.Add(bottomGroup);

			// Hidden tool + Detached standalone OS window tool
			var hiddenTool = new LayoutAnchorable
			{
				Title = "Bookmarks",
				ContentId = "bookmarks",
				PreviousContainerIndex = 1,
			};
			((ILayoutPreviousContainer)hiddenTool).PreviousContainer = rightToolsPane;
			layout.Hidden.Add(hiddenTool);

			var detachedTool = new LayoutAnchorable
			{
				Title = "Diagnostics Window",
				ContentId = "diagnosticsDetached",
				IsDetached = true,
				FloatingLeft = 140.5,
				FloatingTop = 180.25,
				FloatingWidth = 520,
				FloatingHeight = 410,
				PreviousContainerIndex = 0,
			};
			((ILayoutPreviousContainer)detachedTool).PreviousContainer = bottomPane;
			layout.Hidden.Add(detachedTool);

			// Floating Document Window (maximized + split) & Floating Anchorable Window
			var floatDocPane = new LayoutDocumentPane();
			((ILayoutPaneSerializable)floatDocPane).Id = "floatDocPane";
			floatDocPane.Children.Add(new LayoutDocument
			{
				Title = "Floated Spec",
				ContentId = "floatDoc1",
				FloatingLeft = 300,
				FloatingTop = 200,
				FloatingWidth = 900,
				FloatingHeight = 650,
				IsMaximized = true,
			});
			layout.FloatingWindows.Add(new LayoutDocumentFloatingWindow
			{
				RootPanel = new LayoutDocumentPaneGroup(floatDocPane)
				{
					FloatingLeft = 300,
					FloatingTop = 200,
					FloatingWidth = 900,
					FloatingHeight = 650,
					IsMaximized = true,
				},
			});

			var floatToolPane = new LayoutAnchorablePane();
			((ILayoutPaneSerializable)floatToolPane).Id = "floatToolPane";
			floatToolPane.Children.Add(new LayoutAnchorable { Title = "Watch 1", ContentId = "watch1" });
			floatToolPane.Children.Add(new LayoutAnchorable { Title = "Watch 2", ContentId = "watch2" });
			floatToolPane.SelectedContentIndex = 1;
			layout.FloatingWindows.Add(new LayoutAnchorableFloatingWindow
			{
				RootPanel = new LayoutAnchorablePaneGroup(floatToolPane)
				{
					FloatingLeft = 60.5,
					FloatingTop = 90.5,
					FloatingWidth = 420,
					FloatingHeight = 310,
				},
			});

			return layout;
		}

		private static string SerializeXml(LayoutRoot layout)
		{
			var source = new DockingManager { Layout = layout };
			using var stream = new MemoryStream();
			new XmlLayoutSerializer(source).Serialize(stream);
			return Encoding.UTF8.GetString(stream.ToArray());
		}

		private static LayoutRoot DeserializeXml(
			string xml,
			Action<LayoutSerializationCallbackEventArgs> callback = null,
			UnresolvedContentHandling handling = UnresolvedContentHandling.Remove)
		{
			var target = new DockingManager();
			var serializer = new XmlLayoutSerializer(target) { UnresolvedContentHandling = handling };
			serializer.LayoutSerializationCallback += (s, e) =>
			{
				if (callback != null)
					callback(e);
				else
					e.Content = new object();
			};

			using var input = new MemoryStream(Encoding.UTF8.GetBytes(xml));
			serializer.Deserialize(input);
			return target.Layout;
		}

		private static LayoutRoot RoundTripXml(LayoutRoot layout) =>
			DeserializeXml(SerializeXml(layout));

		private static List<string> Describe(LayoutRoot layout)
		{
			var lines = new List<string>();

			foreach (var element in layout.Descendents())
			{
				switch (element)
				{
					case LayoutAnchorable anchorable:
						lines.Add(
							$"Anchorable id={anchorable.ContentId} title={anchorable.Title} "
							+ $"selected={anchorable.IsSelected} detached={anchorable.IsDetached} "
							+ $"canHide={anchorable.CanHide} canClose={anchorable.CanClose} "
							+ $"canFloat={anchorable.CanFloat} canAutoHide={anchorable.CanAutoHide} "
							+ $"canMove={anchorable.CanMove} canShowOnHover={anchorable.CanShowOnHover} "
							+ $"canDockAsTabbedDocument={anchorable.CanDockAsTabbedDocument} "
							+ $"autoHideW={anchorable.AutoHideWidth} autoHideH={anchorable.AutoHideHeight} "
							+ $"autoHideMinWidth={anchorable.AutoHideMinWidth} autoHideMinHeight={anchorable.AutoHideMinHeight} "
							+ $"float=({anchorable.FloatingLeft},{anchorable.FloatingTop},{anchorable.FloatingWidth},{anchorable.FloatingHeight}) "
							+ $"prevId={((ILayoutPreviousContainer)anchorable).PreviousContainerId} prevIdx={anchorable.PreviousContainerIndex} "
							+ $"hidden={anchorable.IsHidden}");
						break;

					case LayoutDocument document:
						lines.Add(
							$"Document id={document.ContentId} title={document.Title} "
							+ $"description={document.Description} canClose={document.CanClose} "
							+ $"canMove={document.CanMove} selected={document.IsSelected} "
							+ $"lastFocused={document.IsLastFocusedDocument} max={document.IsMaximized} "
							+ $"float=({document.FloatingLeft},{document.FloatingTop},{document.FloatingWidth},{document.FloatingHeight})");
						break;

					case LayoutAnchorablePane anchorablePane:
						lines.Add(
							$"AnchorablePane id={((ILayoutPaneSerializable)anchorablePane).Id} "
							+ $"name={anchorablePane.Name} selIdx={anchorablePane.SelectedContentIndex} "
							+ $"widthStar={anchorablePane.DockWidth.IsStar} width={anchorablePane.DockWidth.Value} "
							+ $"heightStar={anchorablePane.DockHeight.IsStar} height={anchorablePane.DockHeight.Value} "
							+ $"minWidth={anchorablePane.DockMinWidth} minHeight={anchorablePane.DockMinHeight}");
						break;

					case LayoutDocumentPane documentPane:
						lines.Add(
							$"DocumentPane id={((ILayoutPaneSerializable)documentPane).Id} "
							+ $"showHeader={documentPane.ShowHeader} selIdx={documentPane.SelectedContentIndex} "
							+ $"widthStar={documentPane.DockWidth.IsStar} width={documentPane.DockWidth.Value}");
						break;

					case LayoutAnchorablePaneGroup anchorableGroup:
						lines.Add(
							$"AnchorablePaneGroup orientation={anchorableGroup.Orientation} "
							+ $"float=({anchorableGroup.FloatingLeft},{anchorableGroup.FloatingTop},{anchorableGroup.FloatingWidth},{anchorableGroup.FloatingHeight}) "
							+ $"max={anchorableGroup.IsMaximized}");
						break;

					case LayoutDocumentPaneGroup documentGroup:
						lines.Add(
							$"DocumentPaneGroup orientation={documentGroup.Orientation} "
							+ $"float=({documentGroup.FloatingLeft},{documentGroup.FloatingTop},{documentGroup.FloatingWidth},{documentGroup.FloatingHeight}) "
							+ $"max={documentGroup.IsMaximized}");
						break;

					case LayoutAnchorGroup anchorGroup:
						lines.Add(
							$"AnchorGroup id={((ILayoutPaneSerializable)anchorGroup).Id} "
							+ $"prevPane={(anchorGroup as ILayoutPreviousContainer).PreviousContainer is ILayoutPaneSerializable} "
							+ $"children={anchorGroup.Children.Count}");
						break;

					case LayoutAnchorSide anchorSide:
						lines.Add($"AnchorSide {anchorSide.Side} groups={anchorSide.Children.Count}");
						break;

					case LayoutPanel panelElement:
						lines.Add($"Panel orientation={panelElement.Orientation} canDock={panelElement.CanDock}");
						break;

					case LayoutAnchorableFloatingWindow anchorableFloating:
						lines.Add($"AnchorableFloatingWindow valid={anchorableFloating.IsValid}");
						break;

					case LayoutDocumentFloatingWindow documentFloating:
						lines.Add($"DocumentFloatingWindow valid={documentFloating.IsValid}");
						break;
				}
			}

			return lines;
		}

		[Test]
		public void XmlRoundTrip_RestoresIdempotentLayoutTree()
		{
			var firstPass = RoundTripXml(BuildLayout());
			var secondPass = RoundTripXml(firstPass);

			Assert.That(Describe(secondPass), Is.EqualTo(Describe(firstPass)));
		}

		[Test]
		public void XmlRoundTrip_KeepsHiddenList()
		{
			var viaXml = RoundTripXml(BuildLayout()).Hidden.Select(a => a.ContentId).OrderBy(id => id).ToArray();

			Assert.That(viaXml, Is.EqualTo(new[] { "hiddenTool" }));
		}

		[Test]
		public void XmlRoundTrip_KeepsSwitchedOffFlags()
		{
			var fromXml = RoundTripXml(BuildLayout()).Descendents()
				.OfType<LayoutAnchorable>().Single(a => a.ContentId == "explorer");

			Assert.That(
				Flags(fromXml),
				Is.EqualTo(new[] { false, false, false, false, false, false, true }),
				"CanHide, CanFloat, CanAutoHide, CanMove, CanShowOnHover and "
				+ "CanDockAsTabbedDocument were stored off and CanClose on.");
		}

		[TestCase(100.0)]
		[TestCase(240.0)]
		public void XmlRoundTrip_RestoresAutoHideMinimums(double stored)
		{
			var layout = BuildLayout();
			var anchorable = layout.Descendents().OfType<LayoutAnchorable>().Single(a => a.ContentId == "explorer");
			anchorable.AutoHideMinWidth = stored;
			anchorable.AutoHideMinHeight = stored;

			var restored = RoundTripXml(layout).Descendents()
				.OfType<LayoutAnchorable>().Single(a => a.ContentId == "explorer");

			Assert.That(new[] { restored.AutoHideMinWidth, restored.AutoHideMinHeight }, Is.EqualTo(new[] { stored, stored }));
		}

		[Test]
		public void ComplexWorkspace_ThreePassXmlRoundTrip_ProducesByteIdenticalXmlAndStructure()
		{
			var initial = BuildComplexWorkspaceLayout();

			var xmlPass1 = SerializeXml(initial);
			var restoredPass1 = DeserializeXml(xmlPass1);

			var xmlPass2 = SerializeXml(restoredPass1);
			var restoredPass2 = DeserializeXml(xmlPass2);

			var xmlPass3 = SerializeXml(restoredPass2);
			var restoredPass3 = DeserializeXml(xmlPass3);

			Assert.Multiple(() =>
			{
				Assert.That(xmlPass2, Is.EqualTo(xmlPass1), "Pass 2 XML must match Pass 1 XML character-for-character.");
				Assert.That(xmlPass3, Is.EqualTo(xmlPass2), "Pass 3 XML must match Pass 2 XML character-for-character.");
				Assert.That(Describe(restoredPass2), Is.EqualTo(Describe(restoredPass1)));
				Assert.That(Describe(restoredPass3), Is.EqualTo(Describe(restoredPass1)));
			});
		}

		[Test]
		public void MultiTabPanes_PreserveNonZeroSelectedTabIndex_WithoutDuplicateSelectedFlags()
		{
			var restored = RoundTripXml(BuildComplexWorkspaceLayout());

			var leftDocPane = restored.Descendents().OfType<LayoutDocumentPane>()
				.Single(p => ((ILayoutPaneSerializable)p).Id == "leftDocPane");
			var rightDocPane = restored.Descendents().OfType<LayoutDocumentPane>()
				.Single(p => ((ILayoutPaneSerializable)p).Id == "rightDocPane");
			var rightToolsPane = restored.Descendents().OfType<LayoutAnchorablePane>()
				.Single(p => ((ILayoutPaneSerializable)p).Id == "rightToolsPane");
			var floatToolPane = restored.Descendents().OfType<LayoutAnchorablePane>()
				.Single(p => ((ILayoutPaneSerializable)p).Id == "floatToolPane");

			Assert.Multiple(() =>
			{
				Assert.That(leftDocPane.SelectedContentIndex, Is.EqualTo(1));
				Assert.That(leftDocPane.SelectedContent?.ContentId, Is.EqualTo("docB"));
				Assert.That(leftDocPane.Children.Select(c => c.IsSelected), Is.EqualTo(new[] { false, true, false }));

				// LayoutAnchorable docked as tabbed document at index 2 of LayoutDocumentPane
				Assert.That(rightDocPane.SelectedContentIndex, Is.EqualTo(2));
				Assert.That(rightDocPane.SelectedContent?.ContentId, Is.EqualTo("pinnedToolTab"));
				Assert.That(rightDocPane.IndexOf(rightDocPane.Children[2]), Is.EqualTo(2));
				Assert.That(rightDocPane.Children.Select(c => c.IsSelected), Is.EqualTo(new[] { false, false, true }));

				Assert.That(rightToolsPane.SelectedContentIndex, Is.EqualTo(2));
				Assert.That(rightToolsPane.SelectedContent?.ContentId, Is.EqualTo("outline"));
				Assert.That(rightToolsPane.Children.Select(c => c.IsSelected), Is.EqualTo(new[] { false, false, true }));

				Assert.That(floatToolPane.SelectedContentIndex, Is.EqualTo(1));
				Assert.That(floatToolPane.SelectedContent?.ContentId, Is.EqualTo("watch2"));
				Assert.That(floatToolPane.Children.Select(c => c.IsSelected), Is.EqualTo(new[] { false, true }));
			});
		}

		[Test]
		public void SplitDocumentPanes_RestoreLastFocusedDocument_AndRouteNewDocumentsToRememberedSplitPane()
		{
			var docAObj = new object();
			var docDObj = new object();
			var docEObj = new object();
			var newDocObj = new object();

			var xml = SerializeXml(BuildComplexWorkspaceLayout());

			var docsSource = new ObservableCollection<object> { docAObj, docDObj, docEObj };
			var manager = new DockingManager { DocumentsSource = docsSource };
			var serializer = new XmlLayoutSerializer(manager);
			serializer.LayoutSerializationCallback += (_, e) =>
			{
				e.Content = e.Model.ContentId switch
				{
					"docA" => docAObj,
					"docD" => docDObj,
					"docE" => docEObj,
					_ => new object(),
				};
			};

			using (var reader = new StringReader(xml))
				serializer.Deserialize(reader);

			Assert.That(manager.Layout.LastFocusedDocument, Is.Not.Null,
				"LastFocusedDocument weak reference must be restored from IsLastFocusedDocument.");
			Assert.That(manager.Layout.LastFocusedDocument.ContentId, Is.EqualTo("docE"));

			// Adding a brand-new document via DocumentsSource must land in rightDocPane (docE's split pane), not pane 0.
			docsSource.Add(newDocObj);

			var rightDocPane = manager.Layout.Descendents().OfType<LayoutDocumentPane>()
				.Single(p => ((ILayoutPaneSerializable)p).Id == "rightDocPane");
			Assert.That(rightDocPane.Children.Any(c => ReferenceEquals(c.Content, newDocObj)), Is.True,
				"New document must open in the restored LastFocusedDocument split pane.");

			// Switching focus to docA must clear IsLastFocusedDocument on docE so two flags never accumulate.
			var docA = manager.Layout.Descendents().OfType<LayoutDocument>().Single(d => d.ContentId == "docA");
			manager.Layout.ActiveContent = docA;

			var focusedIds = manager.Layout.Descendents().OfType<LayoutContent>()
				.Where(c => c.IsLastFocusedDocument)
				.Select(c => c.ContentId)
				.ToArray();
			Assert.That(focusedIds, Is.EqualTo(new[] { "docA" }));
		}

		[Test]
		public void DocumentAndAnchorableFloatingWindows_PreserveBoundsAndMaximizedState()
		{
			var restored = RoundTripXml(BuildComplexWorkspaceLayout());

			var docFloating = restored.FloatingWindows.OfType<LayoutDocumentFloatingWindow>().Single();
			var anchFloating = restored.FloatingWindows.OfType<LayoutAnchorableFloatingWindow>().Single();
			var floatDoc = docFloating.Descendents().OfType<LayoutDocument>().Single();

			Assert.Multiple(() =>
			{
				Assert.That(docFloating.IsValid, Is.True);
				Assert.That(docFloating.RootPanel.IsMaximized, Is.True);
				Assert.That(docFloating.RootPanel.FloatingLeft, Is.EqualTo(300));
				Assert.That(docFloating.RootPanel.FloatingTop, Is.EqualTo(200));
				Assert.That(docFloating.RootPanel.FloatingWidth, Is.EqualTo(900));
				Assert.That(docFloating.RootPanel.FloatingHeight, Is.EqualTo(650));
				Assert.That(floatDoc.IsMaximized, Is.True);

				Assert.That(anchFloating.IsValid, Is.True);
				Assert.That(anchFloating.RootPanel.FloatingLeft, Is.EqualTo(60.5));
				Assert.That(anchFloating.RootPanel.FloatingTop, Is.EqualTo(90.5));
				Assert.That(anchFloating.RootPanel.FloatingWidth, Is.EqualTo(420));
				Assert.That(anchFloating.RootPanel.FloatingHeight, Is.EqualTo(310));
			});
		}

		[Test]
		public void HiddenAnchorable_AfterXmlRoundTrip_ShowsBackIntoRememberedPaneAndExactTabIndex()
		{
			var restored = RoundTripXml(BuildComplexWorkspaceLayout());
			var bookmarks = restored.Hidden.Single(a => a.ContentId == "bookmarks");

			bookmarks.Show();

			var rightToolsPane = restored.Descendents().OfType<LayoutAnchorablePane>()
				.Single(p => ((ILayoutPaneSerializable)p).Id == "rightToolsPane");

			Assert.Multiple(() =>
			{
				Assert.That(bookmarks.IsHidden, Is.False);
				Assert.That(bookmarks.Parent, Is.SameAs(rightToolsPane));
				Assert.That(rightToolsPane.Children.IndexOf(bookmarks), Is.EqualTo(1),
					"Bookmarks was hidden from index 1 and must re-insert at index 1.");
			});
		}

		[Test]
		public void PureDtoMapperRoundTrip_WithoutFixup_PreservesAnchorGroupPreviousContainerId()
		{
			var mapper = new LayoutDtoMapper();
			var dto = new LayoutRootDto
			{
				RootPanel = new LayoutPanelDto { Children = { new LayoutAnchorablePaneDto { Id = "toolsPane" } } },
				LeftSide = new LayoutAnchorSideDto
				{
					Children =
					{
						new LayoutAnchorGroupDto
						{
							Id = "grp1",
							PreviousContainerId = "toolsPane",
							Children = { new LayoutAnchorableDto { ContentId = "t1", Title = "T1" } },
						},
					},
				},
			};

			var mappedRoot = mapper.FromDto(dto);
			var remappedDto = mapper.ToDto(mappedRoot);

			Assert.That(remappedDto.LeftSide.Children.Single().PreviousContainerId, Is.EqualTo("toolsPane"));
		}

		[Test]
		public void UnresolvedFloatingDocument_PrunesZombieDocumentFloatingWindow_AndPreservesMainDocumentPane()
		{
			// Edge case: the ONLY LayoutDocumentPane in the stored XML lives inside a LayoutDocumentFloatingWindow,
			// and its document cannot be resolved on restore.
			var floatPane = new LayoutDocumentPane();
			floatPane.Children.Add(new LayoutDocument { Title = "Gone", ContentId = "goneDoc" });

			var toolPane = new LayoutAnchorablePane(new LayoutAnchorable { Title = "Explorer", ContentId = "explorer" });
			var rootPanel = new LayoutPanel { Orientation = Orientation.Horizontal };
			rootPanel.Children.Add(new LayoutAnchorablePaneGroup(toolPane));

			var layout = new LayoutRoot { RootPanel = rootPanel };
			layout.FloatingWindows.Add(new LayoutDocumentFloatingWindow
			{
				RootPanel = new LayoutDocumentPaneGroup(floatPane),
			});

			var xml = SerializeXml(layout);
			var restored = DeserializeXml(xml, e =>
			{
				if (e.Model.ContentId == "explorer")
					e.Content = new object();
				// "goneDoc" intentionally unresolved
			});

			var resavedXml = SerializeXml(restored);

			Assert.Multiple(() =>
			{
				Assert.That(restored.FloatingWindows, Is.Empty,
					"Empty LayoutDocumentFloatingWindow must be garbage-collected when its documents are unresolved.");
				Assert.That(
					restored.Descendents().OfType<LayoutDocumentPane>().Count(p => p.FindParent<LayoutDocumentFloatingWindow>() == null),
					Is.EqualTo(1),
					"Main window must retain a LayoutDocumentPane so new documents can still be opened.");
				Assert.That(resavedXml, Does.Not.Contain("LayoutDocumentFloatingWindow"));
				Assert.That(resavedXml, Does.Not.Contain("goneDoc"));
			});
		}

		[Test]
		public void UnresolvedAlreadyHiddenAndDetachedAnchorables_WithHideHandling_StayQuietlyParkedWithoutSideEffects()
		{
			var xml = SerializeXml(BuildComplexWorkspaceLayout());

			var restored = DeserializeXml(
				xml,
				e =>
				{
					// Leave "bookmarks" (already in Hidden) and "diagnosticsDetached" (in Hidden with IsDetached=true)
					// unresolved as lazy plugins, while resolving everything else.
					if (e.Model.ContentId != "bookmarks" && e.Model.ContentId != "diagnosticsDetached")
						e.Content = new object();
				},
				UnresolvedContentHandling.Hide);

			var bookmarks = restored.Hidden.Single(a => a.ContentId == "bookmarks");
			var diagnostics = restored.Hidden.Single(a => a.ContentId == "diagnosticsDetached");

			Assert.Multiple(() =>
			{
				Assert.That(bookmarks.IsSelected, Is.False, "Parking an already-hidden item must not set IsSelected.");
				Assert.That(bookmarks.IsActive, Is.False, "Parking an already-hidden item must not set IsActive.");
				Assert.That(bookmarks.LastActivationTimeStamp, Is.Null, "Parking must not stamp LastActivationTimeStamp.");

				Assert.That(diagnostics.IsDetached, Is.False,
					"Parking an unresolved detached plugin tool must clear IsDetached so no blank OS window opens.");
				Assert.That(diagnostics.IsSelected, Is.False);
				Assert.That(diagnostics.IsActive, Is.False);
			});

			// Late plugin supplies content and shows diagnostics back into bottomToolsPane at index 0
			var pluginVm = new object();
			diagnostics.Content = pluginVm;
			diagnostics.Show();

			var bottomPane = restored.Descendents().OfType<LayoutAnchorablePane>()
				.Single(p => ((ILayoutPaneSerializable)p).Id == "bottomToolsPane");
			Assert.That(diagnostics.Parent, Is.SameAs(bottomPane));
			Assert.That(bottomPane.Children.IndexOf(diagnostics), Is.EqualTo(0));
		}

		[Test]
		public void XmlRoundTrip_UnderCommaDecimalCulture_ProducesIdenticalInvariantXml()
		{
			var layout = BuildComplexWorkspaceLayout();
			var originalCulture = Thread.CurrentThread.CurrentCulture;
			var originalUiCulture = Thread.CurrentThread.CurrentUICulture;

			try
			{
				Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
				var xmlEnUs = SerializeXml(layout);

				Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
				Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");

				var restoredUnderFr = DeserializeXml(xmlEnUs);
				var xmlFrFr = SerializeXml(restoredUnderFr);

				Assert.Multiple(() =>
				{
					Assert.That(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator, Is.EqualTo(","));
					Assert.That(xmlFrFr, Is.EqualTo(xmlEnUs),
						"XML output must remain 100% culture-invariant even under comma-decimal locales.");
					Assert.That(xmlFrFr, Does.Contain("DockWidth=\"1.5*\""));
					Assert.That(xmlFrFr, Does.Contain("FloatingLeft=\"140.5\""));
				});
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = originalCulture;
				Thread.CurrentThread.CurrentUICulture = originalUiCulture;
			}
		}

		private static bool[] Flags(LayoutAnchorable anchorable) => new[]
		{
			anchorable.CanHide,
			anchorable.CanFloat,
			anchorable.CanAutoHide,
			anchorable.CanMove,
			anchorable.CanShowOnHover,
			anchorable.CanDockAsTabbedDocument,
			anchorable.CanClose,
		};
	}

	/// <summary>
	/// Hosted off-screen WPF window round-trip tests verifying live visual/windowing persistence invariants:
	/// <c>AllowFloatingWindows</c> / <c>AllowDetachedWindows</c> policy enforcement during <see cref="XmlLayoutSerializer"/>
	/// restore, standalone <c>DetachedAnchorableWindow</c> recreation vs. parked unresolved tools, and
	/// <see cref="ToggleDockingManager"/> 6-zone <see cref="IToolbox.IsOpen"/> reload reconciliation.
	/// </summary>
	[TestFixture]
	[Apartment(ApartmentState.STA)]
	public class XmlLayoutHostedPersistenceRoundTripTests : AutomationTestBase
	{
		private sealed class RoundTripToolbox : ToolboxBase
		{
			public RoundTripToolbox(string id, DockZone zone, bool isOpenByDefault)
			{
				Id = id;
				Title = id;
				Zone = zone;
				IsOpenByDefault = isOpenByDefault;
			}
		}

		[Test]
		public void XmlRestore_WithAllowFloatingWindowsFalse_DocksFloatingPanesBackToMainLayout()
		{
			var floatingModels = -1;
			var floatingVisuals = -1;
			var returnedToToolsPane = false;

			var failure = RunOnStaThread(() =>
			{
				var source = new DockingManager();
				var stays = new LayoutAnchorable { Title = "Stays", ContentId = "stays", Content = new Border() };
				var floated = new LayoutAnchorable { Title = "Floated", ContentId = "floated", Content = new Border() };
				var toolsPane = new LayoutAnchorablePane(stays);
				((ILayoutPaneSerializable)toolsPane).Id = "toolsPane";
				toolsPane.Children.Add(floated);

				var rootPanel = new LayoutPanel(new LayoutDocumentPaneGroup(new LayoutDocumentPane()));
				rootPanel.Children.Add(new LayoutAnchorablePaneGroup(toolsPane));
				source.Layout = new LayoutRoot { RootPanel = rootPanel };

				var sourceHost = HostInOffscreenWindow(source);
				string xml;
				try
				{
					floated.Float();
					PumpDispatcher();

					using var sw = new StringWriter();
					new XmlLayoutSerializer(source).Serialize(sw);
					xml = sw.ToString();
				}
				finally
				{
					sourceHost.Close();
				}

				var target = new DockingManager { AllowFloatingWindows = false };
				var targetHost = HostInOffscreenWindow(target);
				try
				{
					var serializer = new XmlLayoutSerializer(target);
					serializer.LayoutSerializationCallback += (_, e) => e.Content = new Border();
					using var sr = new StringReader(xml);
					serializer.Deserialize(sr);
					PumpDispatcher();

					floatingModels = target.Layout.FloatingWindows.Count;
					floatingVisuals = target.FloatingWindows.Count();
					var restoredToolsPane = target.Layout.Descendents().OfType<LayoutAnchorablePane>()
						.Single(p => ((ILayoutPaneSerializable)p).Id == "toolsPane");
					returnedToToolsPane = restoredToolsPane.Children.Select(c => c.ContentId)
						.SequenceEqual(new[] { "stays", "floated" });
				}
				finally
				{
					targetHost.Close();
				}
			});

			Assert.That(failure, Is.Null, failure?.ToString());
			Assert.Multiple(() =>
			{
				Assert.That(floatingModels, Is.Zero);
				Assert.That(floatingVisuals, Is.Zero);
				Assert.That(returnedToToolsPane, Is.True,
					"Floated anchorable must dock back into its PreviousContainer pane when AllowFloatingWindows is false.");
			});
		}

		[Test]
		public void XmlRoundTrip_DetachedAnchorableWindow_RestoresWhenAllowed_SuppressesWhenDisabled_AndSkipsUnresolvedParkedTool()
		{
			var detachedCountWhenAllowed = -1;
			var detachedCountWhenDisabled = -1;
			var detachedCountWhenUnresolvedParked = -1;
			var parkedStillInHidden = false;

			var failure = RunOnStaThread(() =>
			{
				var source = new DockingManager();
				var tool = new LayoutAnchorable
				{
					Title = "Inspector",
					ContentId = "inspector",
					Content = new Border(),
					FloatingLeft = SystemParameters.VirtualScreenLeft + 100,
					FloatingTop = SystemParameters.VirtualScreenTop + 100,
					FloatingWidth = 340,
					FloatingHeight = 260,
				};
				var pane = new LayoutAnchorablePane(tool);
				((ILayoutPaneSerializable)pane).Id = "inspectorPane";
				var rootPanel = new LayoutPanel(new LayoutDocumentPaneGroup(new LayoutDocumentPane()));
				rootPanel.Children.Add(new LayoutAnchorablePaneGroup(pane));
				source.Layout = new LayoutRoot { RootPanel = rootPanel };

				var sourceHost = HostInOffscreenWindow(source);
				string xml;
				try
				{
					source.DetachAnchorableToWindow(tool);
					PumpDispatcher();

					using var sw = new StringWriter();
					new XmlLayoutSerializer(source).Serialize(sw);
					xml = sw.ToString();
				}
				finally
				{
					source.ReattachAllDetachedAnchorables();
					sourceHost.Close();
				}

				// 1. Restore with AllowDetachedWindows = true -> recreates DetachedAnchorableWindow
				var allowedTarget = new DockingManager { AllowDetachedWindows = true };
				var allowedHost = HostInOffscreenWindow(allowedTarget);
				try
				{
					var serializer = new XmlLayoutSerializer(allowedTarget);
					serializer.LayoutSerializationCallback += (_, e) => e.Content = new Border();
					using var sr = new StringReader(xml);
					serializer.Deserialize(sr);
					PumpDispatcher();

					detachedCountWhenAllowed = allowedTarget.DetachedAnchorables.Count();
				}
				finally
				{
					allowedTarget.ReattachAllDetachedAnchorables();
					allowedHost.Close();
				}

				// 2. Restore with AllowDetachedWindows = false -> zero detached windows
				var disabledTarget = new DockingManager { AllowDetachedWindows = false };
				var disabledHost = HostInOffscreenWindow(disabledTarget);
				try
				{
					var serializer = new XmlLayoutSerializer(disabledTarget);
					serializer.LayoutSerializationCallback += (_, e) => e.Content = new Border();
					using var sr = new StringReader(xml);
					serializer.Deserialize(sr);
					PumpDispatcher();

					detachedCountWhenDisabled = disabledTarget.DetachedAnchorables.Count();
				}
				finally
				{
					disabledTarget.ReattachAllDetachedAnchorables();
					disabledHost.Close();
				}

				// 3. Restore with UnresolvedContentHandling.Hide and unresolved content -> parked quietly, zero blank windows
				var parkedTarget = new DockingManager { AllowDetachedWindows = true };
				var parkedHost = HostInOffscreenWindow(parkedTarget);
				try
				{
					var serializer = new XmlLayoutSerializer(parkedTarget)
					{
						UnresolvedContentHandling = UnresolvedContentHandling.Hide,
					};
					serializer.LayoutSerializationCallback += (_, _) => { /* plugin not loaded yet */ };
					using var sr = new StringReader(xml);
					serializer.Deserialize(sr);
					PumpDispatcher();

					detachedCountWhenUnresolvedParked = parkedTarget.DetachedAnchorables.Count();
					parkedStillInHidden = parkedTarget.Layout.Hidden.Any(a => a.ContentId == "inspector" && !a.IsDetached);
				}
				finally
				{
					parkedTarget.ReattachAllDetachedAnchorables();
					parkedHost.Close();
				}
			});

			Assert.That(failure, Is.Null, failure?.ToString());
			Assert.Multiple(() =>
			{
				Assert.That(detachedCountWhenAllowed, Is.EqualTo(1));
				Assert.That(detachedCountWhenDisabled, Is.Zero);
				Assert.That(detachedCountWhenUnresolvedParked, Is.Zero,
					"Unresolved parked tool must never spawn a blank DetachedAnchorableWindow.");
				Assert.That(parkedStillInHidden, Is.True);
			});
		}

		[Test]
		public void XmlRoundTrip_ToggleDockingManager_RestoresSavedOpenZonesWithoutReapplyingIsOpenByDefault()
		{
			var explorerOpenAfterRestore = true;
			var outputOpenAfterRestore = false;

			var failure = RunOnStaThread(() =>
			{
				// Explorer has IsOpenByDefault = true, Output has IsOpenByDefault = false.
				// User closes Explorer and opens Output, then saves layout.
				var explorer1 = new RoundTripToolbox("explorer", DockZone.LeftTop, isOpenByDefault: true);
				var output1 = new RoundTripToolbox("output", DockZone.BottomLeft, isOpenByDefault: false);
				var service1 = new DockLayoutService(new IToolbox[] { explorer1, output1 });

				var sourceManager = new ToggleDockingManager { DockLayout = service1.Layout };
				var sourceHost = HostInOffscreenWindow(sourceManager);
				string savedXml;
				try
				{
					explorer1.IsOpen = false;
					output1.IsOpen = true;
					PumpDispatcher();

					using var sw = new StringWriter();
					new XmlLayoutSerializer(sourceManager).Serialize(sw);
					savedXml = sw.ToString();
				}
				finally
				{
					sourceHost.Close();
				}

				// Fresh session: Explorer starts with IsOpenByDefault = true, Output with false;
				// loading the saved XML must honour the saved layout (Explorer closed, Output open).
				var explorer2 = new RoundTripToolbox("explorer", DockZone.LeftTop, isOpenByDefault: true);
				var output2 = new RoundTripToolbox("output", DockZone.BottomLeft, isOpenByDefault: false);
				var service2 = new DockLayoutService(new IToolbox[] { explorer2, output2 });

				var targetManager = new ToggleDockingManager { DockLayout = service2.Layout };
				var targetHost = HostInOffscreenWindow(targetManager);
				try
				{
					var serializer = new XmlLayoutSerializer(targetManager);
					serializer.LayoutSerializationCallback += (_, e) =>
					{
						if (e.Model.ContentId == "explorer") e.Content = explorer2;
						else if (e.Model.ContentId == "output") e.Content = output2;
					};

					using var sr = new StringReader(savedXml);
					serializer.Deserialize(sr);
					PumpDispatcher();

					explorerOpenAfterRestore = explorer2.IsOpen;
					outputOpenAfterRestore = output2.IsOpen;
				}
				finally
				{
					targetHost.Close();
				}
			});

			Assert.That(failure, Is.Null, failure?.ToString());
			Assert.Multiple(() =>
			{
				Assert.That(explorerOpenAfterRestore, Is.False,
					"IsOpenByDefault must not override a saved layout that collapsed Explorer.");
				Assert.That(outputOpenAfterRestore, Is.True,
					"Output was open in the saved layout and must reopen with IsOpen == true.");
			});
		}

		private static Window HostInOffscreenWindow(FrameworkElement manager)
		{
			var host = new Window
			{
				Content = manager,
				Width = 900,
				Height = 650,
				ShowInTaskbar = false,
				WindowStartupLocation = WindowStartupLocation.Manual,
				Left = SystemParameters.VirtualScreenLeft - 10000,
				Top = SystemParameters.VirtualScreenTop - 10000,
			};

			host.Show();
			PumpDispatcher();
			return host;
		}

		private static void PumpDispatcher()
		{
			var frame = new DispatcherFrame();
			Dispatcher.CurrentDispatcher.BeginInvoke(
				DispatcherPriority.Background,
				new Action(() => frame.Continue = false));
			Dispatcher.PushFrame(frame);
		}

		private Exception RunOnStaThread(Action action)
		{
			Exception failure = null;
			ThreadExecutor.RunCodeAsSTA(
				_are,
				() =>
				{
					try
					{
						action();
					}
					catch (Exception ex)
					{
						failure = ex;
					}
				});

			_are.WaitOne();
			return failure;
		}
	}
}