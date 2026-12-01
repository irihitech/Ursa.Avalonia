# Ursa.Avalonia 12.2 迁移记录


## Summary

基线为 `origin/main` 的 `68b7fbbc`，本地分支为 `feat/avalonia-12.2-static-token`。此次迁移升级 Avalonia 和 Semi，将控件的视觉参数移入语义资源，并为 Semi 的四个高对比度主题补全 Ursa 字典。

Light、Dark 和 HighContrast 各有 **63 个字典、711 个资源键**，索引、键归属和重复检查均通过。原有 463 个公开键均可解析。Light/Dark 的原有资源值逐项一致。严格要求 L2 只引用上游 L1 的例外逐键列于 Open Decisions。

| 提交 | 内容 |
| --- | --- |
| <code>ab05063f</code> | build(deps): upgrade to Avalonia 12.2 and Semi 12.2 beta 1 |
| <code>723181d0</code> | refactor(theme): reference Semi design tokens by their static keys |
| <code>8f78f835</code> | docs(theme): inventory control resources before refactoring |
| <code>20807e78</code> | refactor(theme): migrate anchor through clock to semantic resources |
| <code>186e69a7</code> | refactor(theme): share picker and dialog resources across variants |
| <code>1fdabca1</code> | refactor(theme): migrate form and icon controls to semantic resources |
| <code>729851a4</code> | refactor(theme): migrate icon actions and feedback controls to semantic resources |
| <code>baef5099</code> | refactor(theme): migrate navigation and data entry controls to semantic resources |
| <code>6e99dc58</code> | refactor(theme): migrate selection and loading indicators to semantic resources |
| <code>e734749c</code> | refactor(theme): migrate time controls and window chrome to semantic resources |
| <code>b71b319a</code> | refactor(theme): migrate tree selection and window templates to semantic resources |
| <code>2b7e725a</code> | refactor(theme): preserve motion and high-contrast control states |
| `HEAD` | chore(theme): verify the migration and record compatibility decisions |

本地最终差异由 `git diff origin/main --stat` 输出，含本报告。
<details><summary>逐文件差异统计</summary>


```text
 Directory.Packages.props                           |    4 +-
 MIGRATION-NOTES.md                                 | 1284 ++++++++++++++++++++
 demo/Directory.Build.targets                       |    4 -
 demo/Ursa.Demo.Android/Ursa.Demo.Android.csproj    |    2 +-
 .../Pages/TimelineDemo/TimelineDemo.axaml          |    3 +-
 src/Ursa.Themes.Semi/Controls/Anchor.axaml         |    8 +-
 src/Ursa.Themes.Semi/Controls/Avatar.axaml         |   10 +-
 src/Ursa.Themes.Semi/Controls/Badge.axaml          |    6 +-
 src/Ursa.Themes.Semi/Controls/Banner.axaml         |    4 +-
 src/Ursa.Themes.Semi/Controls/Breadcrumb.axaml     |    6 +-
 src/Ursa.Themes.Semi/Controls/ButtonGroup.axaml    |    6 +-
 src/Ursa.Themes.Semi/Controls/Calendar.axaml       |    6 +-
 src/Ursa.Themes.Semi/Controls/ClassSelector.axaml  |   20 +-
 src/Ursa.Themes.Semi/Controls/Clock.axaml          |   20 +-
 .../Controls/ControlClassesInput.axaml             |    4 +-
 .../Controls/DateOffsetPicker.axaml                |   24 +-
 .../Controls/DateOffsetRangePicker.axaml           |   34 +-
 src/Ursa.Themes.Semi/Controls/DatePicker.axaml     |   24 +-
 .../Controls/DateRangePicker.axaml                 |   30 +-
 .../Controls/DateTimeOffsetPicker.axaml            |   24 +-
 src/Ursa.Themes.Semi/Controls/DateTimePicker.axaml |   24 +-
 src/Ursa.Themes.Semi/Controls/Descriptions.axaml   |    4 +-
 src/Ursa.Themes.Semi/Controls/Dialog.axaml         |  100 +-
 src/Ursa.Themes.Semi/Controls/DialogShared.axaml   |   10 +-
 .../Controls/DisableContainer.axaml                |    4 +-
 src/Ursa.Themes.Semi/Controls/Divider.axaml        |    4 +-
 src/Ursa.Themes.Semi/Controls/Drawer.axaml         |   34 +-
 src/Ursa.Themes.Semi/Controls/Form.axaml           |   18 +-
 src/Ursa.Themes.Semi/Controls/IPv4Box.axaml        |   16 +-
 src/Ursa.Themes.Semi/Controls/IconButton.axaml     |   26 +-
 .../Controls/IconDropDownButton.axaml              |    4 +-
 src/Ursa.Themes.Semi/Controls/ImageViewer.axaml    |    2 +-
 .../Controls/KeyGestureInput.axaml                 |    8 +-
 src/Ursa.Themes.Semi/Controls/Loading.axaml        |   44 +-
 src/Ursa.Themes.Semi/Controls/MarkdownLine.axaml   |    2 +-
 src/Ursa.Themes.Semi/Controls/MessageBox.axaml     |   48 +-
 .../Controls/MultiAutoCompleteBox.axaml            |   12 +-
 src/Ursa.Themes.Semi/Controls/MultiComboBox.axaml  |   42 +-
 src/Ursa.Themes.Semi/Controls/NavMenu.axaml        |   57 +-
 src/Ursa.Themes.Semi/Controls/Notification.axaml   |  176 +--
 src/Ursa.Themes.Semi/Controls/NumPad.axaml         |   20 +-
 .../Controls/NumberDisplayer.axaml                 |    4 +-
 src/Ursa.Themes.Semi/Controls/NumericUpDown.axaml  |    8 +-
 src/Ursa.Themes.Semi/Controls/Pagination.axaml     |   22 +-
 src/Ursa.Themes.Semi/Controls/PathPicker.axaml     |   20 +-
 src/Ursa.Themes.Semi/Controls/PopConfirm.axaml     |    6 +-
 src/Ursa.Themes.Semi/Controls/QrCode.axaml         |    2 +-
 src/Ursa.Themes.Semi/Controls/RangeSlider.axaml    |   40 +-
 src/Ursa.Themes.Semi/Controls/Rating.axaml         |    4 +-
 src/Ursa.Themes.Semi/Controls/Resizer.axaml        |    4 +-
 src/Ursa.Themes.Semi/Controls/ScrollToButton.axaml |   20 +-
 src/Ursa.Themes.Semi/Controls/SelectionList.axaml  |    8 +-
 src/Ursa.Themes.Semi/Controls/SettingsCard.axaml   |   80 +-
 src/Ursa.Themes.Semi/Controls/Skeleton.axaml       |    4 +-
 src/Ursa.Themes.Semi/Controls/SplashWindow.axaml   |    4 +-
 src/Ursa.Themes.Semi/Controls/TagInput.axaml       |   22 +-
 src/Ursa.Themes.Semi/Controls/TimeBox.axaml        |   50 +-
 src/Ursa.Themes.Semi/Controls/TimePicker.axaml     |   50 +-
 .../Controls/TimeRangePicker.axaml                 |   40 +-
 src/Ursa.Themes.Semi/Controls/Timeline.axaml       |   34 +-
 src/Ursa.Themes.Semi/Controls/TitleBar.axaml       |    2 +-
 src/Ursa.Themes.Semi/Controls/Toast.axaml          |   72 +-
 src/Ursa.Themes.Semi/Controls/ToolBar.axaml        |   28 +-
 src/Ursa.Themes.Semi/Controls/TreeComboBox.axaml   |   34 +-
 .../Controls/TwoTonePathIcon.axaml                 |    6 +-
 src/Ursa.Themes.Semi/Controls/UrsaWindow.axaml     |   16 +-
 src/Ursa.Themes.Semi/Index.axaml                   |    1 -
 src/Ursa.Themes.Semi/LegacyIndex.axaml             |    1 -
 src/Ursa.Themes.Semi/Styles/Breadcrumb.axaml       |    6 +-
 src/Ursa.Themes.Semi/Styles/ButtonGroup.axaml      |    6 +-
 src/Ursa.Themes.Semi/Styles/PinCode.axaml          |    6 +-
 src/Ursa.Themes.Semi/Styles/Skeleton.axaml         |    6 +-
 src/Ursa.Themes.Semi/Styles/ToolBar.axaml          |   14 +-
 src/Ursa.Themes.Semi/Styles/UrsaWindow.axaml       |    4 +-
 src/Ursa.Themes.Semi/Themes/Dark/Anchor.axaml      |   31 +-
 src/Ursa.Themes.Semi/Themes/Dark/Avatar.axaml      |   59 +-
 src/Ursa.Themes.Semi/Themes/Dark/Badge.axaml       |   74 +-
 src/Ursa.Themes.Semi/Themes/Dark/Banner.axaml      |   38 +-
 src/Ursa.Themes.Semi/Themes/Dark/Breadcrumb.axaml  |   27 +-
 src/Ursa.Themes.Semi/Themes/Dark/ButtonGroup.axaml |  123 +-
 src/Ursa.Themes.Semi/Themes/Dark/Calendar.axaml    |    6 +
 .../Themes/Dark/ClassSelector.axaml                |   13 +
 src/Ursa.Themes.Semi/Themes/Dark/Clock.axaml       |   36 +-
 src/Ursa.Themes.Semi/Themes/Dark/Common.axaml      |   14 +
 .../Themes/Dark/ControlClassesInput.axaml          |    3 +
 src/Ursa.Themes.Semi/Themes/Dark/DatePicker.axaml  |   91 +-
 .../Themes/Dark/DateTimePicker.axaml               |    3 +
 .../Themes/Dark/Descriptions.axaml                 |   32 +-
 .../Themes/Dark/DesignPreview.axaml                |   26 +
 src/Ursa.Themes.Semi/Themes/Dark/Dialog.axaml      |   30 +-
 .../Themes/Dark/DialogShared.axaml                 |   41 +
 src/Ursa.Themes.Semi/Themes/Dark/Divider.axaml     |   24 +-
 src/Ursa.Themes.Semi/Themes/Dark/Drawer.axaml      |   10 +-
 src/Ursa.Themes.Semi/Themes/Dark/DualBadge.axaml   |  172 +--
 src/Ursa.Themes.Semi/Themes/Dark/Form.axaml        |   20 +-
 src/Ursa.Themes.Semi/Themes/Dark/IconButton.axaml  |    4 +
 .../Themes/Dark/IconDropDownButton.axaml           |    4 +
 src/Ursa.Themes.Semi/Themes/Dark/ImageViewer.axaml |    4 +
 .../Themes/Dark/KeyGestureInput.axaml              |    8 +
 src/Ursa.Themes.Semi/Themes/Dark/Loading.axaml     |   22 +-
 .../Themes/Dark/MarkdownLine.axaml                 |    5 +-
 src/Ursa.Themes.Semi/Themes/Dark/MessageBox.axaml  |    9 +-
 src/Ursa.Themes.Semi/Themes/Dark/Motion.axaml      |   37 +
 .../Themes/Dark/MultiAutoCompleteBox.axaml         |   13 +
 .../Themes/Dark/MultiComboBox.axaml                |   15 +
 .../Themes/Dark/NavigationMenu.axaml               |   71 +-
 .../Themes/Dark/Notification.axaml                 |    9 +
 .../Themes/Dark/NotificationShared.axaml           |   27 +-
 src/Ursa.Themes.Semi/Themes/Dark/NumPad.axaml      |    6 +
 .../Themes/Dark/NumericUpDown.axaml                |    7 +
 src/Ursa.Themes.Semi/Themes/Dark/Pagination.axaml  |   34 +-
 src/Ursa.Themes.Semi/Themes/Dark/PathPicker.axaml  |    9 +
 src/Ursa.Themes.Semi/Themes/Dark/Picker.axaml      |   21 +
 src/Ursa.Themes.Semi/Themes/Dark/PinCode.axaml     |    9 +
 src/Ursa.Themes.Semi/Themes/Dark/PopConfirm.axaml  |   29 +-
 src/Ursa.Themes.Semi/Themes/Dark/QrCode.axaml      |    5 +-
 src/Ursa.Themes.Semi/Themes/Dark/RangeSlider.axaml |   13 +
 src/Ursa.Themes.Semi/Themes/Dark/Rating.axaml      |   13 +-
 src/Ursa.Themes.Semi/Themes/Dark/Resizer.axaml     |    4 +
 .../Themes/Dark/ScrollToButton.axaml               |    9 +
 .../Themes/Dark/SegmentedInput.axaml               |    8 +
 src/Ursa.Themes.Semi/Themes/Dark/Selection.axaml   |    7 +
 .../Themes/Dark/SelectionList.axaml                |    9 +-
 .../Themes/Dark/SettingsCard.axaml                 |   20 +
 src/Ursa.Themes.Semi/Themes/Dark/Shimmer.axaml     |    5 +-
 src/Ursa.Themes.Semi/Themes/Dark/Skeleton.axaml    |   19 +-
 src/Ursa.Themes.Semi/Themes/Dark/TagInput.axaml    |   34 +-
 .../Themes/Dark/ThemeSelector.axaml                |    5 +
 src/Ursa.Themes.Semi/Themes/Dark/TimePicker.axaml  |   12 +
 .../Themes/Dark/TimeRangePicker.axaml              |   16 +
 src/Ursa.Themes.Semi/Themes/Dark/Timeline.axaml    |   41 +-
 src/Ursa.Themes.Semi/Themes/Dark/Toast.axaml       |   28 +-
 src/Ursa.Themes.Semi/Themes/Dark/ToolBar.axaml     |   33 +-
 .../Themes/Dark/TreeComboBox.axaml                 |   11 +
 .../Themes/Dark/TwoTonePathIcon.axaml              |   14 +-
 src/Ursa.Themes.Semi/Themes/Dark/UrsaWindow.axaml  |   19 +
 .../Themes/Dark/WindowChrome.axaml                 |    4 +
 src/Ursa.Themes.Semi/Themes/Dark/_index.axaml      |   32 +
 .../Themes/HighContrast/Anchor.axaml               |   20 +-
 .../Themes/HighContrast/Avatar.axaml               |   40 +
 .../Themes/HighContrast/Badge.axaml                |   53 +-
 .../Themes/HighContrast/Banner.axaml               |   34 +-
 .../Themes/HighContrast/Breadcrumb.axaml           |   26 +-
 .../Themes/HighContrast/ButtonGroup.axaml          |   93 +-
 .../Themes/HighContrast/Calendar.axaml             |    6 +
 .../Themes/HighContrast/ClassSelector.axaml        |   13 +
 .../Themes/HighContrast/Clock.axaml                |   36 +-
 .../Themes/HighContrast/Common.axaml               |   14 +
 .../Themes/HighContrast/ControlClassesInput.axaml  |    3 +
 .../Themes/HighContrast/DatePicker.axaml           |   87 +-
 .../Themes/HighContrast/DateTimePicker.axaml       |    3 +
 .../Themes/HighContrast/Descriptions.axaml         |   28 +
 .../Themes/HighContrast/DesignPreview.axaml        |   26 +
 .../Themes/HighContrast/Dialog.axaml               |   24 +-
 .../Themes/HighContrast/DialogShared.axaml         |   41 +
 .../Themes/HighContrast/Divider.axaml              |   24 +-
 .../Themes/HighContrast/Drawer.axaml               |   10 +-
 .../Themes/HighContrast/DualBadge.axaml            |  165 +++
 .../Themes/HighContrast/Form.axaml                 |   20 +-
 .../Themes/HighContrast/IconButton.axaml           |    4 +
 .../Themes/HighContrast/IconDropDownButton.axaml   |    4 +
 .../Themes/HighContrast/ImageViewer.axaml          |    4 +
 .../Themes/HighContrast/KeyGestureInput.axaml      |    8 +
 .../Themes/HighContrast/Loading.axaml              |   18 +
 .../Themes/HighContrast/MarkdownLine.axaml         |    4 +
 .../Themes/HighContrast/MessageBox.axaml           |    9 +-
 .../Themes/HighContrast/Motion.axaml               |   37 +
 .../Themes/HighContrast/MultiAutoCompleteBox.axaml |   13 +
 .../Themes/HighContrast/MultiComboBox.axaml        |   15 +
 .../Themes/HighContrast/NavigationMenu.axaml       |   71 +-
 .../Themes/HighContrast/Notification.axaml         |    9 +
 .../Themes/HighContrast/NotificationShared.axaml   |   14 +
 .../Themes/HighContrast/NumPad.axaml               |    6 +
 .../Themes/HighContrast/NumericUpDown.axaml        |    7 +
 .../Themes/HighContrast/Pagination.axaml           |   36 +-
 .../Themes/HighContrast/PathPicker.axaml           |    9 +
 .../Themes/HighContrast/Picker.axaml               |   21 +
 .../Themes/HighContrast/PinCode.axaml              |    9 +
 .../Themes/HighContrast/PopConfirm.axaml           |   23 +
 .../Themes/HighContrast/QrCode.axaml               |    5 +-
 .../Themes/HighContrast/RangeSlider.axaml          |   13 +
 .../Themes/HighContrast/Rating.axaml               |    9 +
 .../Themes/HighContrast/Resizer.axaml              |    4 +
 .../Themes/HighContrast/ScrollToButton.axaml       |    9 +
 .../Themes/HighContrast/SegmentedInput.axaml       |    8 +
 .../Themes/HighContrast/Selection.axaml            |    7 +
 .../Themes/HighContrast/SelectionList.axaml        |    9 +-
 .../Themes/HighContrast/SettingsCard.axaml         |   20 +
 .../Themes/HighContrast/Shimmer.axaml              |    4 +
 .../Themes/HighContrast/Skeleton.axaml             |   14 +
 .../Themes/HighContrast/TagInput.axaml             |   34 +-
 .../Themes/HighContrast/ThemeSelector.axaml        |    5 +
 .../Themes/HighContrast/TimePicker.axaml           |   12 +
 .../Themes/HighContrast/TimeRangePicker.axaml      |   16 +
 .../Themes/HighContrast/Timeline.axaml             |   37 +-
 .../Themes/HighContrast/Toast.axaml                |   24 +
 .../Themes/HighContrast/ToolBar.axaml              |   33 +-
 .../Themes/HighContrast/TreeComboBox.axaml         |   11 +
 .../Themes/HighContrast/TwoTonePathIcon.axaml      |   14 +-
 .../Themes/HighContrast/UrsaWindow.axaml           |   19 +
 .../Themes/HighContrast/WindowChrome.axaml         |    4 +
 .../Themes/HighContrast/_index.axaml               |   43 +
 src/Ursa.Themes.Semi/Themes/Light/Anchor.axaml     |   31 +-
 src/Ursa.Themes.Semi/Themes/Light/Avatar.axaml     |   59 +-
 src/Ursa.Themes.Semi/Themes/Light/Badge.axaml      |   74 +-
 src/Ursa.Themes.Semi/Themes/Light/Banner.axaml     |   38 +-
 src/Ursa.Themes.Semi/Themes/Light/Breadcrumb.axaml |   27 +-
 .../Themes/Light/ButtonGroup.axaml                 |  123 +-
 src/Ursa.Themes.Semi/Themes/Light/Calendar.axaml   |    6 +
 .../Themes/Light/ClassSelector.axaml               |   13 +
 src/Ursa.Themes.Semi/Themes/Light/Clock.axaml      |   36 +-
 src/Ursa.Themes.Semi/Themes/Light/Common.axaml     |   14 +
 .../Themes/Light/ControlClassesInput.axaml         |    3 +
 src/Ursa.Themes.Semi/Themes/Light/DatePicker.axaml |   91 +-
 .../Themes/Light/DateTimePicker.axaml              |    3 +
 .../Themes/Light/Descriptions.axaml                |   32 +-
 .../Themes/Light/DesignPreview.axaml               |   26 +
 src/Ursa.Themes.Semi/Themes/Light/Dialog.axaml     |   30 +-
 .../Themes/Light/DialogShared.axaml                |   41 +
 src/Ursa.Themes.Semi/Themes/Light/Divider.axaml    |   24 +-
 src/Ursa.Themes.Semi/Themes/Light/Drawer.axaml     |   10 +-
 src/Ursa.Themes.Semi/Themes/Light/DualBadge.axaml  |  172 +--
 src/Ursa.Themes.Semi/Themes/Light/Form.axaml       |   20 +-
 src/Ursa.Themes.Semi/Themes/Light/IconButton.axaml |    4 +
 .../Themes/Light/IconDropDownButton.axaml          |    4 +
 .../Themes/Light/ImageViewer.axaml                 |    4 +
 .../Themes/Light/KeyGestureInput.axaml             |    8 +
 src/Ursa.Themes.Semi/Themes/Light/Loading.axaml    |   22 +-
 .../Themes/Light/MarkdownLine.axaml                |    5 +-
 src/Ursa.Themes.Semi/Themes/Light/MessageBox.axaml |    9 +-
 src/Ursa.Themes.Semi/Themes/Light/Motion.axaml     |   37 +
 .../Themes/Light/MultiAutoCompleteBox.axaml        |   13 +
 .../Themes/Light/MultiComboBox.axaml               |   15 +
 .../Themes/Light/NavigationMenu.axaml              |   71 +-
 .../Themes/Light/Notification.axaml                |    9 +
 .../Themes/Light/NotificationShared.axaml          |   27 +-
 src/Ursa.Themes.Semi/Themes/Light/NumPad.axaml     |    6 +
 .../Themes/Light/NumericUpDown.axaml               |    7 +
 src/Ursa.Themes.Semi/Themes/Light/Pagination.axaml |   34 +-
 src/Ursa.Themes.Semi/Themes/Light/PathPicker.axaml |    9 +
 src/Ursa.Themes.Semi/Themes/Light/Picker.axaml     |   21 +
 src/Ursa.Themes.Semi/Themes/Light/PinCode.axaml    |    9 +
 src/Ursa.Themes.Semi/Themes/Light/PopConfirm.axaml |   29 +-
 src/Ursa.Themes.Semi/Themes/Light/QrCode.axaml     |    5 +-
 .../Themes/Light/RangeSlider.axaml                 |   13 +
 src/Ursa.Themes.Semi/Themes/Light/Rating.axaml     |   13 +-
 src/Ursa.Themes.Semi/Themes/Light/Resizer.axaml    |    4 +
 .../Themes/Light/ScrollToButton.axaml              |    9 +
 .../Themes/Light/SegmentedInput.axaml              |    8 +
 src/Ursa.Themes.Semi/Themes/Light/Selection.axaml  |    7 +
 .../Themes/Light/SelectionList.axaml               |    9 +-
 .../Themes/Light/SettingsCard.axaml                |   20 +
 src/Ursa.Themes.Semi/Themes/Light/Shimmer.axaml    |    5 +-
 src/Ursa.Themes.Semi/Themes/Light/Skeleton.axaml   |   19 +-
 src/Ursa.Themes.Semi/Themes/Light/TagInput.axaml   |   34 +-
 .../Themes/Light/ThemeSelector.axaml               |    5 +
 src/Ursa.Themes.Semi/Themes/Light/TimePicker.axaml |   12 +
 .../Themes/Light/TimeRangePicker.axaml             |   16 +
 src/Ursa.Themes.Semi/Themes/Light/Timeline.axaml   |   41 +-
 src/Ursa.Themes.Semi/Themes/Light/Toast.axaml      |   28 +-
 src/Ursa.Themes.Semi/Themes/Light/ToolBar.axaml    |   33 +-
 .../Themes/Light/TreeComboBox.axaml                |   11 +
 .../Themes/Light/TwoTonePathIcon.axaml             |   14 +-
 src/Ursa.Themes.Semi/Themes/Light/UrsaWindow.axaml |   19 +
 .../Themes/Light/WindowChrome.axaml                |    4 +
 src/Ursa.Themes.Semi/Themes/Light/_index.axaml     |   32 +
 src/Ursa.Themes.Semi/Themes/Shared/Anchor.axaml    |   20 +-
 src/Ursa.Themes.Semi/Themes/Shared/Avatar.axaml    |   41 +-
 src/Ursa.Themes.Semi/Themes/Shared/Badge.axaml     |   26 +-
 src/Ursa.Themes.Semi/Themes/Shared/Banner.axaml    |   26 +-
 .../Themes/Shared/ButtonGroup.axaml                |   25 +-
 .../Themes/Shared/DatePicker.axaml                 |   42 +-
 .../Themes/Shared/DateTimePicker.axaml             |   15 +-
 .../Themes/Shared/Descriptions.axaml               |   39 +-
 src/Ursa.Themes.Semi/Themes/Shared/Dialog.axaml    |   22 +-
 .../Themes/Shared/DialogShared.axaml               |   19 +-
 src/Ursa.Themes.Semi/Themes/Shared/Divider.axaml   |   25 +-
 src/Ursa.Themes.Semi/Themes/Shared/Drawer.axaml    |   18 +-
 src/Ursa.Themes.Semi/Themes/Shared/DualBadge.axaml |   22 +-
 .../Themes/Shared/IconButton.axaml                 |   15 +-
 .../Themes/Shared/MarkdownLine.axaml               |   15 +-
 .../Themes/Shared/MessageBox.axaml                 |   15 +-
 .../Themes/Shared/NavigationMenu.axaml             |   48 +-
 .../Themes/Shared/Notification.axaml               |   15 +-
 .../Themes/Shared/Pagination.axaml                 |   19 +-
 .../Themes/Shared/PopConfirm.axaml                 |   23 +-
 src/Ursa.Themes.Semi/Themes/Shared/Rating.axaml    |   18 +-
 src/Ursa.Themes.Semi/Themes/Shared/Resizer.axaml   |   16 +-
 .../Themes/Shared/ScrollToButton.axaml             |   15 +-
 src/Ursa.Themes.Semi/Themes/Shared/Skeleton.axaml  |   14 +-
 src/Ursa.Themes.Semi/Themes/Shared/TagInput.axaml  |   15 +-
 .../Themes/Shared/ThemeSelector.axaml              |   17 +-
 src/Ursa.Themes.Semi/Themes/Shared/Toast.axaml     |   29 +-
 src/Ursa.Themes.Semi/Themes/Shared/ToolBar.axaml   |   16 +-
 .../Themes/Shared/UrsaWindow.axaml                 |   16 +-
 src/Ursa.Themes.Semi/Themes/Shared/_index.axaml    |    4 +-
 src/Ursa.Themes.Semi/UrsaSemiTheme.axaml           |    1 -
 tests/Directory.Build.targets                      |    4 -
 .../Controls/ThemeResourceTests.cs                 |   75 ++
 299 files changed, 6228 insertions(+), 1899 deletions(-)
```

</details>

## Avalonia 12.0.2 → 12.2.0 changes

- `Directory.Packages.props` 将 Avalonia 包统一到 12.2.0，将 Semi.Avalonia 升至 12.2.0-beta1。移除了 demo、tests 的 `Directory.Build.targets` 中覆盖中心版本的属性组。ReactiveUI、Prism、DiagnosticsSupport 和各项目的目标框架矩阵沿用基线。
- 对比两版还原包的 XML API，`Avalonia.Controls.Chrome.WindowDrawnDecorations` 新增 `TitleBarDecorationsProperty`、`TitleBarDecorations` 及 Get/Set 附加属性访问器。现有 `UrsaWindow.OnLoaded` 取逻辑树中最右按钮的右边界，Windows Desktop 的右侧预留为 128 DIP，标题栏高度为 32 DIP。实际窗口中同时验证了嵌套的 UrsaView 和 8 个缩放手柄。已有 TitleBar 和 UrsaWindow 可继续使用原 API。
- Android Debug 在基线和升级后都能复现 `XALNS7015`，Mono.Cecil 读取 ReadyToRun 映像失败。把 Android 项目显式开启 ReadyToRun 的条件限定为非 Debug，Debug 使用常规 IL。完整解决方案已包含 Android、Browser 和 iOS 项目构建。

## Irihi.Avalonia.Shared workaround

`Irihi.Avalonia.Shared` 与 `Irihi.Avalonia.Shared.Contracts` 0.5.0 的发布包均通过编译和运行验证。保留原 PackageReference。Shared 源码克隆位置和修改文件清单均为空。尺寸组合使用此版本已有的 `ThicknessMixerExtension` 和 `CornerRadiusMixerExtension`。

## Static token migration

Semi.Avalonia 12.2.0-beta1 在 `Semi.Avalonia` 命名空间公开了 `SemiTokens` 和 `HighContrastTokens` 两个常量类。NuGet 包内的 IL 共定义 513 个字符串常量。举例来说，`SemiTokens.Red3` 的值仍是 `"SemiRed3"`，`HighContrastTokens.ColorWindowText` 的值仍是 `"SemiColorWindowText"`。使用 `xmlns:semi="using:Semi.Avalonia"` 后，AXAML 编译器可以检查成员名。

| 用途 | 旧写法 | 12.2.0-beta1 写法 |
| --- | --- | --- |
| Semi 定义 L1 时使用的字典键 | `x:Key="SemiRed3"` | `x:Key="{x:Static semi:SemiTokens.Red3}"` |
| Ursa 的 L2 别名 | `ResourceKey="SemiRed3"` | `ResourceKey="{x:Static semi:SemiTokens.Red3}"` |
| 高对比度别名 | `ResourceKey="SemiColorWindowText"` | `ResourceKey="{x:Static semi:HighContrastTokens.ColorWindowText}"` |
| 渐变色标 | `{StaticResource SemiRed4Color}` | `{StaticResource {x:Static semi:SemiTokens.Red4Color}}` |

`x:Static` 提供查找键。外层的 `StaticResource` 和 `DynamicResource` 各自保留原有查找行为。控件用 `{DynamicResource AvatarRedBackground}` 订阅语义资源时，切换主题仍会从新主题字典取值。外部应用按原字符串覆盖资源的方式继续有效。

本步骤迁移了 84 个 AXAML 文件中的 688 处引用，涉及 141 个不同常量。每个成员及字符串值都与目标包 `lib/net10.0/Semi.Avalonia.dll` 核对。图标几何仍使用包内公开的字符串资源键。NuGet 清单给出的源码提交是 `4cdff0223638e814ff82da770643e5f96ea3ce0d`，与 `v12.2.0-beta1` 标签一致。

Desktop Demo 在 Light、Dark、Aquatic、Desert、Dusk 和 NightSky 下共读出 15,746 个资源查询结果。迁移前后逐项比较，全部相同。完整构建零错误，201 个单元测试和 935 个无界面测试通过。

核对源码的临时克隆放在 %TEMP%/ursa122-sdk10201/Semi.Avalonia，使用 gh repo clone 取得相同标签。包内 IL 的字典添加指令另外核对了消费端使用的键。

## Token audit

附录 A 给出整改前每个 ControlTheme、独立 Style 和设计预览的资源与字面量。下表按控件合并同名样式文件。前两列统计整改前该控件不同的 L1 键和视觉字面量，整改后两项均为零。后两列统计控件引用的 Ursa 和 Semi 语义键。

| 控件 | 原 L1 | 原字面量 | 现 Ursa L2 | 现 Semi L2 | 亮 / 暗对照页 |
| --- | ---: | ---: | ---: | ---: | --- |
| <code>Anchor</code> | 0 | 2 | 13 | 0 | <code>Anchor</code> |
| <code>AutoCompleteBox</code> | 0 | 0 | 0 | 11 | <code>AutoCompleteBox</code> |
| <code>Avatar</code> | 0 | 5 | 41 | 0 | <code>Avatar</code> |
| <code>Badge</code> | 0 | 5 | 42 | 0 | <code>Badge</code> |
| <code>Banner</code> | 0 | 2 | 21 | 1 | <code>Banner</code> |
| <code>Breadcrumb</code> | 0 | 6 | 11 | 1 | <code>Breadcrumb</code> |
| <code>ButtonGroup</code> | 0 | 4 | 42 | 0 | <code>ButtonGroup</code> |
| <code>Calendar</code> | 0 | 3 | 52 | 1 | <code>DatePicker</code> |
| <code>ClassSelector</code> | 0 | 9 | 7 | 11 | <code>ClassSelector</code> |
| <code>Clock</code> | 0 | 8 | 13 | 0 | <code>Clock</code> |
| <code>ControlClassesInput</code> | 0 | 1 | 1 | 0 | <code>Class Input</code> |
| <code>DateOffsetPicker</code> | 0 | 8 | 7 | 23 | <code>DateOffsetPicker</code> |
| <code>DateOffsetRangePicker</code> | 0 | 11 | 9 | 22 | <code>DateOffsetRangePicker</code> |
| <code>DatePicker</code> | 0 | 8 | 7 | 23 | <code>DatePicker</code> |
| <code>DateRangePicker</code> | 0 | 10 | 8 | 22 | <code>DateRangePicker</code> |
| <code>DateTimeOffsetPicker</code> | 0 | 8 | 8 | 23 | <code>DateTimeOffsetPicker</code> |
| <code>DateTimePicker</code> | 0 | 8 | 8 | 23 | <code>DateTimePicker</code> |
| <code>Descriptions</code> | 0 | 2 | 21 | 0 | <code>Descriptions</code> |
| <code>Dialog</code> | 0 | 18 | 35 | 6 | <code>WindowDialog</code> |
| <code>DialogShared</code> | 0 | 3 | 2 | 3 | <code>WindowDialog</code> |
| <code>DisableContainer</code> | 0 | 1 | 1 | 0 | <code>DisableContainer</code> |
| <code>Divider</code> | 0 | 2 | 8 | 1 | <code>Divider</code> |
| <code>Drawer</code> | 0 | 10 | 14 | 1 | <code>Drawer</code> |
| <code>DualBadge</code> | 0 | 0 | 44 | 0 | <code>DualBadge</code> |
| <code>EnumSelector</code> | 0 | 0 | 0 | 0 | <code>EnumSelector</code> |
| <code>Form</code> | 0 | 7 | 8 | 2 | <code>Form</code> |
| <code>GroupBox</code> | 0 | 0 | 0 | 4 | <code>GroupBox</code> |
| <code>IPv4Box</code> | 0 | 3 | 3 | 14 | <code>IPv4Box</code> |
| <code>IconButton</code> | 1 | 5 | 5 | 85 | <code>IconButton</code> |
| <code>IconDropDownButton</code> | 0 | 1 | 2 | 1 | <code>IconButton</code> |
| <code>IconRepeatButton</code> | 0 | 0 | 0 | 0 | <code>IconButton</code> |
| <code>IconSplitButton</code> | 0 | 0 | 0 | 4 | <code>IconButton</code> |
| <code>IconToggleButton</code> | 0 | 0 | 0 | 61 | <code>IconButton</code> |
| <code>IconToggleSplitButton</code> | 0 | 0 | 0 | 10 | <code>IconButton</code> |
| <code>ImageViewer</code> | 1 | 0 | 1 | 0 | <code>ImageViewer</code> |
| <code>KeyGestureInput</code> | 0 | 5 | 5 | 16 | <code>KeyGestureInput</code> |
| <code>Loading</code> | 0 | 23 | 22 | 1 | <code>Loading</code> |
| <code>MarkdownLine</code> | 0 | 1 | 1 | 6 | <code>MarkdownLine</code> |
| <code>Marquee</code> | 0 | 0 | 0 | 0 | <code>Marquee</code> |
| <code>MessageBox</code> | 0 | 16 | 29 | 5 | <code>MessageBox</code> |
| <code>MultiAutoCompleteBox</code> | 0 | 4 | 5 | 13 | <code>MultiAutoCompleteBox</code> |
| <code>MultiComboBox</code> | 0 | 15 | 12 | 45 | <code>MultiComboBox</code> |
| <code>NavMenu</code> | 0 | 23 | 31 | 12 | <code>NavMenu</code> |
| <code>Notification</code> | 0 | 17 | 28 | 17 | <code>Notification</code> |
| <code>NumPad</code> | 0 | 8 | 4 | 4 | <code>NumPad</code> |
| <code>NumberDisplayer</code> | 0 | 1 | 1 | 0 | <code>NumberDisplayer</code> |
| <code>NumericUpDown</code> | 0 | 4 | 4 | 5 | <code>NumericUpDown</code> |
| <code>Pagination</code> | 0 | 10 | 21 | 2 | <code>Pagination</code> |
| <code>PathPicker</code> | 0 | 8 | 7 | 2 | <code>PathPicker</code> |
| <code>PinCode</code> | 0 | 3 | 3 | 11 | <code>PinCode</code> |
| <code>PopConfirm</code> | 0 | 2 | 22 | 0 | <code>PopConfirm</code> |
| <code>QrCode</code> | 0 | 3 | 4 | 0 | <code>QrCode</code> |
| <code>RangeSlider</code> | 0 | 9 | 6 | 12 | <code>RangeSlider</code> |
| <code>Rating</code> | 0 | 1 | 7 | 0 | <code>Rating</code> |
| <code>Resizer</code> | 0 | 1 | 3 | 0 | <code>WindowDialog</code> |
| <code>ScrollToButton</code> | 0 | 5 | 6 | 13 | <code>ScrollToButton</code> |
| <code>SelectionList</code> | 0 | 3 | 4 | 1 | <code>SelectionList</code> |
| <code>SettingsCard</code> | 12 | 24 | 24 | 10 | <code>SettingsCard</code> |
| <code>Shimmer</code> | 0 | 0 | 2 | 4 | <code>Shimmer</code> |
| <code>Skeleton</code> | 0 | 4 | 7 | 0 | <code>Skeleton</code> |
| <code>SplashWindow</code> | 0 | 1 | 1 | 0 | <code>Startup</code> |
| <code>TagInput</code> | 0 | 11 | 17 | 14 | <code>TagInput</code> |
| <code>ThemeSelector</code> | 0 | 0 | 3 | 0 | <code>ThemeToggler</code> |
| <code>TimeBox</code> | 0 | 6 | 5 | 12 | <code>TimeBox</code> |
| <code>TimePicker</code> | 0 | 14 | 11 | 23 | <code>TimePicker</code> |
| <code>TimeRangePicker</code> | 0 | 16 | 11 | 23 | <code>TimeRangePicker</code> |
| <code>Timeline</code> | 0 | 14 | 19 | 2 | <code>Timeline</code> |
| <code>TitleBar</code> | 0 | 1 | 1 | 0 | <code>Startup</code> |
| <code>Toast</code> | 0 | 13 | 34 | 4 | <code>Toast</code> |
| <code>ToolBar</code> | 1 | 14 | 14 | 2 | <code>ToolBar</code> |
| <code>TreeComboBox</code> | 0 | 15 | 14 | 45 | <code>TreeComboBox</code> |
| <code>TwoTonePathIcon</code> | 0 | 2 | 6 | 0 | <code>TwoTonePathIcon</code> |
| <code>UrsaView</code> | 0 | 0 | 2 | 4 | <code>Startup</code> |
| <code>UrsaWindow</code> | 0 | 8 | 10 | 11 | <code>Startup</code> |

HighContrast 原有 20 个控件字典，Light/Dark 原有 31 个。为基线已有亮暗资源补齐的 11 个文件为 <code>Avatar</code>、<code>Descriptions</code>、<code>DualBadge</code>、<code>Loading</code>、<code>MarkdownLine</code>、<code>NotificationShared</code>、<code>PopConfirm</code>、<code>Rating</code>、<code>Shimmer</code>、<code>Skeleton</code>、<code>Toast</code>。其余新文件随布局参数提取、共享资源归并及索引对齐一并增加。三个索引按相同顺序加载。原先仅在 HighContrast 存在的 `ButtonGroupSolidDisabledBorderBrush` 和 `ButtonGroupSolidDisabledForeground` 也已补入 Light/Dark。原有公开资源键 `ComboBoxPopupBorderMargin` 由 Semi 的同名资源提供。

`Themes/Shared/*.axaml` 的公开 URI 继续可用。主题入口直接加载对应变体的字典，旧的逐控件 Shared URI 将查找转入变体字典。

源码中的 `TryFindResource` 和 `DynamicResourceExtension` 检查覆盖整个 src。ShimmerAnimator 的 `TextControlForeground` 与 `SystemAccentColor` 是无主题回退。C# 中直接以 Semi L1 键取资源的位置为零。

### Reused Semi Resources

下列键均见于 12.2.0-beta1 包内编译字典的添加指令。每个键旁列出直接消费该键的控件。连同三套字典及其组合属性在内，共核对了 511 个不同的上游引用键。

**控件读取的语义值**

| Semi 资源键 | Ursa 控件 |
| --- | --- |
| <code>AutoCompleteBoxDefaultHeight</code> | <code>AutoCompleteBox</code>、<code>MultiAutoCompleteBox</code> |
| <code>AutoCompleteBoxPopupBackground</code> | <code>AutoCompleteBox</code>、<code>MultiAutoCompleteBox</code> |
| <code>AutoCompleteBoxPopupBorderBrush</code> | <code>AutoCompleteBox</code>、<code>MultiAutoCompleteBox</code> |
| <code>AutoCompleteBoxPopupBorderThickness</code> | <code>AutoCompleteBox</code>、<code>MultiAutoCompleteBox</code> |
| <code>AutoCompleteBoxPopupBoxShadow</code> | <code>AutoCompleteBox</code>、<code>MultiAutoCompleteBox</code> |
| <code>AutoCompleteBoxPopupCornerRadius</code> | <code>AutoCompleteBox</code>、<code>MultiAutoCompleteBox</code> |
| <code>AutoCompleteBoxPopupMargin</code> | <code>AutoCompleteBox</code>、<code>MultiAutoCompleteBox</code> |
| <code>AutoCompleteBoxPopupPadding</code> | <code>AutoCompleteBox</code>、<code>MultiAutoCompleteBox</code> |
| <code>AutoCompleteMaxDropdownHeight</code> | <code>AutoCompleteBox</code>、<code>MultiAutoCompleteBox</code> |
| <code>BorderCardBackground</code> | <code>Dialog</code>、<code>SettingsCard</code> |
| <code>BorderCardBorderBrush</code> | <code>GroupBox</code>、<code>SettingsCard</code> |
| <code>ButtonBorderThickness</code> | <code>IconButton</code> |
| <code>ButtonBorderlessBackground</code> | <code>IconButton</code> |
| <code>ButtonBorderlessBorderBrush</code> | <code>IconButton</code> |
| <code>ButtonCornerRadius</code> | <code>IconButton</code>、<code>Pagination</code>、<code>ScrollToButton</code> |
| <code>ButtonDefaultBackground</code> | <code>IconButton</code>、<code>NumPad</code>、<code>ScrollToButton</code> |
| <code>ButtonDefaultBorderBrush</code> | <code>IconButton</code> |
| <code>ButtonDefaultColorfulPrimaryForeground</code> | <code>IconButton</code>、<code>IconToggleSplitButton</code> |
| <code>ButtonDefaultDangerForeground</code> | <code>IconButton</code>、<code>IconToggleSplitButton</code> |
| <code>ButtonDefaultDisabledBorderBrush</code> | <code>IconButton</code> |
| <code>ButtonDefaultDisabledForeground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonDefaultFontSize</code> | <code>IconButton</code> |
| <code>ButtonDefaultFontWeight</code> | <code>IconButton</code> |
| <code>ButtonDefaultHeight</code> | <code>IconButton</code> |
| <code>ButtonDefaultPadding</code> | <code>IconButton</code>、<code>IconDropDownButton</code>、<code>PathPicker</code> |
| <code>ButtonDefaultPointeroverBackground</code> | <code>IconButton</code>、<code>NumPad</code>、<code>ScrollToButton</code> |
| <code>ButtonDefaultPointeroverBorderBrush</code> | <code>IconButton</code>、<code>ScrollToButton</code> |
| <code>ButtonDefaultPressedBackground</code> | <code>IconButton</code>、<code>NumPad</code>、<code>ScrollToButton</code> |
| <code>ButtonDefaultPressedBorderBrush</code> | <code>IconButton</code>、<code>ScrollToButton</code> |
| <code>ButtonDefaultPrimaryForeground</code> | <code>IconButton</code>、<code>IconToggleSplitButton</code>、<code>ScrollToButton</code> |
| <code>ButtonDefaultSecondaryForeground</code> | <code>IconButton</code>、<code>IconToggleSplitButton</code> |
| <code>ButtonDefaultSuccessForeground</code> | <code>IconButton</code>、<code>IconToggleSplitButton</code> |
| <code>ButtonDefaultTertiaryForeground</code> | <code>IconButton</code>、<code>IconToggleSplitButton</code> |
| <code>ButtonDefaultWarningForeground</code> | <code>IconButton</code>、<code>IconToggleSplitButton</code> |
| <code>ButtonLargeHeight</code> | <code>IconButton</code> |
| <code>ButtonLargePadding</code> | <code>IconButton</code> |
| <code>ButtonOutlineBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonOutlineBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonOutlineColorfulPrimaryBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonOutlineColorfulPrimaryForeground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonOutlineDangerBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonOutlinePointeroverBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonOutlinePressedBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonOutlineSuccessBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonOutlineWarningBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSmallHeight</code> | <code>IconButton</code> |
| <code>ButtonSmallPadding</code> | <code>IconButton</code> |
| <code>ButtonSolidColorfulPrimaryBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidColorfulPrimaryPointeroverBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidColorfulPrimaryPressedBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidColorfulTertiaryBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidColorfulTertiaryForeground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidColorfulTertiaryPointeroverBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidColorfulTertiaryPressedBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidDangerBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidDangerBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidDangerPointeroverBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidDangerPointeroverBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidDangerPressedBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidDangerPressedBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidDisabledBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidDisabledBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidDisabledForeground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidForeground</code> | <code>IconButton</code>、<code>IconSplitButton</code>、<code>IconToggleButton</code>、<code>IconToggleSplitButton</code>、<code>ScrollToButton</code> |
| <code>ButtonSolidPrimaryBackground</code> | <code>IconButton</code>、<code>IconSplitButton</code>、<code>IconToggleButton</code>、<code>IconToggleSplitButton</code>、<code>ScrollToButton</code> |
| <code>ButtonSolidPrimaryBorderBrush</code> | <code>IconButton</code>、<code>IconSplitButton</code>、<code>IconToggleButton</code>、<code>IconToggleSplitButton</code> |
| <code>ButtonSolidPrimaryPointeroverBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code>、<code>ScrollToButton</code> |
| <code>ButtonSolidPrimaryPointeroverBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code>、<code>ScrollToButton</code> |
| <code>ButtonSolidPrimaryPressedBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code>、<code>ScrollToButton</code> |
| <code>ButtonSolidPrimaryPressedBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code>、<code>ScrollToButton</code> |
| <code>ButtonSolidPrimaryPressedForeground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidSecondaryBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidSecondaryBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidSecondaryPointeroverBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidSecondaryPointeroverBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidSecondaryPressedBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidSecondaryPressedBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidSuccessBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidSuccessBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidSuccessPointeroverBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidSuccessPointeroverBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidSuccessPressedBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidSuccessPressedBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidTertiaryBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidTertiaryBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidTertiaryPointeroverBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidTertiaryPointeroverBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidTertiaryPressedBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidTertiaryPressedBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidWarningBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidWarningBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidWarningPointeroverBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidWarningPointeroverBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidWarningPressedBackground</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>ButtonSolidWarningPressedBorderBrush</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>CalendarCornerRadius</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code> |
| <code>CalendarDatePickerBackground</code> | <code>DateOffsetPicker</code>、<code>DatePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code> |
| <code>CalendarDatePickerBorderBrush</code> | <code>DateOffsetPicker</code>、<code>DatePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code> |
| <code>CalendarDatePickerBorderThickness</code> | <code>DateOffsetPicker</code>、<code>DatePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code> |
| <code>CalendarDatePickerCornerRadius</code> | <code>DateOffsetPicker</code>、<code>DatePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code> |
| <code>CalendarDatePickerDefaultHeight</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code> |
| <code>CalendarDatePickerDisabledBackground</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>TimePicker</code>、<code>TimeRangePicker</code> |
| <code>CalendarDatePickerDisabledIconForeground</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>TimePicker</code>、<code>TimeRangePicker</code> |
| <code>CalendarDatePickerFocusBorderBrush</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>TimePicker</code>、<code>TimeRangePicker</code> |
| <code>CalendarDatePickerForeground</code> | <code>DateOffsetPicker</code>、<code>DatePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code> |
| <code>CalendarDatePickerPointeroverBackground</code> | <code>DateOffsetPicker</code>、<code>DatePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>TimePicker</code> |
| <code>CalendarItemCalendarDayButtonForeground</code> | <code>Calendar</code> |
| <code>CaptionButtonCloseForeground</code> | <code>DialogShared</code>、<code>UrsaWindow</code> |
| <code>CaptionButtonClosePointeroverBackground</code> | <code>DialogShared</code>、<code>UrsaWindow</code> |
| <code>CaptionButtonClosePressedBackground</code> | <code>DialogShared</code>、<code>UrsaWindow</code> |
| <code>CheckBoxBoxGlyphHeight</code> | <code>ClassSelector</code>、<code>MultiComboBox</code> |
| <code>CheckBoxBoxGlyphWidth</code> | <code>ClassSelector</code>、<code>MultiComboBox</code> |
| <code>CheckBoxCardPointeroverBackground</code> | <code>SettingsCard</code> |
| <code>CheckBoxCardPressedBackground</code> | <code>SettingsCard</code> |
| <code>CodeFontFamily</code> | <code>MarkdownLine</code> |
| <code>ComboBoxDefaultHeight</code> | <code>ClassSelector</code>、<code>MultiComboBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>ComboBoxDisabledForeground</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxIconDefaultForeground</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxIconDisabledForeground</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxIconFocusForeground</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxIconPointeroverForeground</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxIconPressedForeground</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxIconWidth</code> | <code>MultiComboBox</code> |
| <code>ComboBoxItemBackground</code> | <code>ClassSelector</code>、<code>MultiComboBox</code> |
| <code>ComboBoxItemDefaultPadding</code> | <code>ClassSelector</code>、<code>MultiComboBox</code> |
| <code>ComboBoxItemPointeroverBackground</code> | <code>ClassSelector</code>、<code>MultiComboBox</code> |
| <code>ComboBoxItemPointeroverForeground</code> | <code>ClassSelector</code>、<code>MultiComboBox</code> |
| <code>ComboBoxItemPressedBackground</code> | <code>ClassSelector</code>、<code>MultiComboBox</code> |
| <code>ComboBoxItemPressedForeground</code> | <code>ClassSelector</code>、<code>MultiComboBox</code> |
| <code>ComboBoxLargeHeight</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxPopupBackground</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>MultiComboBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>ComboBoxPopupBorderBrush</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>MultiComboBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>ComboBoxPopupBorderMargin</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>MultiComboBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>ComboBoxPopupBorderPadding</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxPopupBorderThickness</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>MultiComboBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>ComboBoxPopupBoxCornerRadius</code> | <code>MultiComboBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>ComboBoxPopupBoxShadow</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>MultiComboBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>ComboBoxSelectorBackground</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxSelectorBorderBrush</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxSelectorCornerRadius</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxSelectorDefaultPadding</code> | <code>TreeComboBox</code> |
| <code>ComboBoxSelectorDisabledBackground</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxSelectorFocusBackground</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxSelectorFocusBorderBrush</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxSelectorPointeroverBackground</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxSelectorPointeroverBorderBrush</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxSelectorPressedBackground</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxSelectorPressedBorderBrush</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ComboBoxSmallHeight</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>ContentPageBackground</code> | <code>IconButton</code> |
| <code>DataValidationErrorsBackground</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>MultiComboBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>DataValidationErrorsPointeroverBackground</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>MultiComboBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>DataValidationErrorsPressedBackground</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>DataValidationErrorsSelectedBackground</code> | <code>MultiComboBox</code>、<code>PinCode</code>、<code>TreeComboBox</code> |
| <code>DataValidationErrorsSelectedBorderBrush</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>MultiComboBox</code>、<code>PinCode</code>、<code>RangeSlider</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>DateTimePickerSeparatorBackground</code> | <code>TimePicker</code>、<code>TimeRangePicker</code> |
| <code>DefaultFontFamily</code> | <code>Dialog</code>、<code>MessageBox</code>、<code>UrsaView</code>、<code>UrsaWindow</code> |
| <code>DefaultFontSize</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>Dialog</code>、<code>Divider</code>、<code>MessageBox</code>、<code>Timeline</code>、<code>UrsaView</code>、<code>UrsaWindow</code> |
| <code>DefaultFontWeight</code> | <code>NumPad</code>、<code>ToolBar</code> |
| <code>DefaultForeground</code> | <code>ToolBar</code> |
| <code>ExpanderContentForeground</code> | <code>PathPicker</code> |
| <code>ListBoxItemDisabledBackground</code> | <code>ClassSelector</code>、<code>MultiComboBox</code> |
| <code>ListBoxItemDisabledForeground</code> | <code>ClassSelector</code>、<code>MultiComboBox</code> |
| <code>ListBoxItemPointeroverBackground</code> | <code>NavMenu</code> |
| <code>ListBoxItemPointeroverForeground</code> | <code>NavMenu</code> |
| <code>ListBoxItemSelectedBackground</code> | <code>NavMenu</code> |
| <code>ListBoxItemSelectedDisabledBackground</code> | <code>MultiComboBox</code> |
| <code>ListBoxItemSelectedForeground</code> | <code>NavMenu</code> |
| <code>ListBoxItemSelectedPointeroverBackground</code> | <code>NavMenu</code> |
| <code>MenuFlyoutBackground</code> | <code>NavMenu</code> |
| <code>MenuFlyoutBorderBoxShadow</code> | <code>NavMenu</code> |
| <code>MenuFlyoutBorderBrush</code> | <code>NavMenu</code> |
| <code>MenuFlyoutBorderThickness</code> | <code>NavMenu</code> |
| <code>MenuFlyoutCornerRadius</code> | <code>NavMenu</code> |
| <code>MenuFlyoutPadding</code> | <code>NavMenu</code> |
| <code>NotificationCardBackground</code> | <code>Notification</code> |
| <code>NotificationCardBorderThickness</code> | <code>Notification</code> |
| <code>NotificationCardCornerRadius</code> | <code>Notification</code> |
| <code>NotificationCardErrorIconForeground</code> | <code>Notification</code>、<code>Toast</code> |
| <code>NotificationCardIconMargin</code> | <code>Notification</code> |
| <code>NotificationCardInformationIconForeground</code> | <code>Notification</code>、<code>Toast</code> |
| <code>NotificationCardMargin</code> | <code>Notification</code> |
| <code>NotificationCardMessageFontSize</code> | <code>Notification</code> |
| <code>NotificationCardMessageFontWeight</code> | <code>Notification</code> |
| <code>NotificationCardMessageForeground</code> | <code>Notification</code> |
| <code>NotificationCardMinWidth</code> | <code>Notification</code> |
| <code>NotificationCardSuccessIconForeground</code> | <code>Notification</code>、<code>Toast</code> |
| <code>NotificationCardTitleFontSize</code> | <code>Notification</code> |
| <code>NotificationCardTitleFontWeight</code> | <code>Notification</code> |
| <code>NotificationCardTitleForeground</code> | <code>Notification</code> |
| <code>NotificationCardTitleSpacing</code> | <code>Notification</code> |
| <code>NotificationCardWarningIconForeground</code> | <code>Notification</code>、<code>Toast</code> |
| <code>NumericUpDownCornerRadius</code> | <code>NumericUpDown</code> |
| <code>NumericUpDownDefaultHeight</code> | <code>NumericUpDown</code> |
| <code>NumericUpDownLargeHeight</code> | <code>NumericUpDown</code> |
| <code>NumericUpDownSmallHeight</code> | <code>NumericUpDown</code> |
| <code>RadiusCardCornerRadius</code> | <code>GroupBox</code>、<code>SettingsCard</code> |
| <code>SelectableTextBlockContextFlyout</code> | <code>Shimmer</code> |
| <code>SliderThumbDisabledBorderBrush</code> | <code>RangeSlider</code> |
| <code>SliderThumbHeight</code> | <code>RangeSlider</code> |
| <code>SliderThumbWidth</code> | <code>RangeSlider</code> |
| <code>SliderTickForeground</code> | <code>RangeSlider</code> |
| <code>SliderTickHorizontalHeight</code> | <code>RangeSlider</code> |
| <code>SliderTickVerticalWidth</code> | <code>RangeSlider</code> |
| <code>SliderTrackBackground</code> | <code>RangeSlider</code> |
| <code>SliderTrackDisabledBackground</code> | <code>RangeSlider</code> |
| <code>SliderTrackDisabledForeground</code> | <code>RangeSlider</code> |
| <code>SliderTrackForeground</code> | <code>RangeSlider</code> |
| <code>SliderTrackWidth</code> | <code>RangeSlider</code> |
| <code>SplitButtonSeparatorWidth</code> | <code>IconSplitButton</code> |
| <code>TextBlockCodeBackground</code> | <code>MarkdownLine</code> |
| <code>TextBlockDefaultForeground</code> | <code>Loading</code>、<code>MarkdownLine</code>、<code>SettingsCard</code> |
| <code>TextBlockFontSize</code> | <code>MarkdownLine</code>、<code>Shimmer</code> |
| <code>TextBlockQuaternaryForeground</code> | <code>NavMenu</code> |
| <code>TextBlockSecondaryForeground</code> | <code>SettingsCard</code> |
| <code>TextBlockSelectionBackground</code> | <code>MarkdownLine</code>、<code>Shimmer</code> |
| <code>TextBlockSelectionForeground</code> | <code>MarkdownLine</code>、<code>Shimmer</code> |
| <code>TextBlockTertiaryForeground</code> | <code>SettingsCard</code>、<code>Timeline</code> |
| <code>TextBlockTitleFontWeight</code> | <code>Banner</code>、<code>Breadcrumb</code>、<code>Dialog</code>、<code>Drawer</code>、<code>Form</code>、<code>MessageBox</code>、<code>Pagination</code>、<code>SelectionList</code>、<code>SettingsCard</code>、<code>TimeRangePicker</code> |
| <code>TextBlockTitleH5FontSize</code> | <code>Form</code> |
| <code>TextBoxBorderThickness</code> | <code>DateOffsetRangePicker</code>、<code>DateRangePicker</code>、<code>IPv4Box</code>、<code>KeyGestureInput</code>、<code>PinCode</code>、<code>TagInput</code>、<code>TimeBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code> |
| <code>TextBoxContentPadding</code> | <code>AutoCompleteBox</code>、<code>TagInput</code> |
| <code>TextBoxDefaultBackground</code> | <code>DateOffsetRangePicker</code>、<code>DateRangePicker</code>、<code>IPv4Box</code>、<code>KeyGestureInput</code>、<code>MultiAutoCompleteBox</code>、<code>PinCode</code>、<code>TagInput</code>、<code>TimeBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code> |
| <code>TextBoxDefaultBorderBrush</code> | <code>DateOffsetRangePicker</code>、<code>DateRangePicker</code>、<code>IPv4Box</code>、<code>KeyGestureInput</code>、<code>MultiAutoCompleteBox</code>、<code>PinCode</code>、<code>TagInput</code>、<code>TimeBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code> |
| <code>TextBoxDefaultCornerRadius</code> | <code>DateOffsetRangePicker</code>、<code>DateRangePicker</code>、<code>IPv4Box</code>、<code>KeyGestureInput</code>、<code>MultiAutoCompleteBox</code>、<code>PinCode</code>、<code>TagInput</code>、<code>TimeBox</code>、<code>TimePicker</code>、<code>TimeRangePicker</code> |
| <code>TextBoxDefaultHeight</code> | <code>IPv4Box</code>、<code>KeyGestureInput</code>、<code>PinCode</code>、<code>TagInput</code>、<code>TimeBox</code> |
| <code>TextBoxDisabledBackground</code> | <code>IPv4Box</code>、<code>KeyGestureInput</code>、<code>TimeBox</code> |
| <code>TextBoxDisabledBorderBrush</code> | <code>IPv4Box</code>、<code>KeyGestureInput</code>、<code>TimeBox</code> |
| <code>TextBoxDisabledForeground</code> | <code>IPv4Box</code>、<code>KeyGestureInput</code>、<code>TimeBox</code> |
| <code>TextBoxFocusBorderBrush</code> | <code>IPv4Box</code>、<code>KeyGestureInput</code>、<code>PinCode</code>、<code>TagInput</code>、<code>TimeBox</code> |
| <code>TextBoxForeground</code> | <code>DateOffsetRangePicker</code>、<code>DateRangePicker</code>、<code>TagInput</code>、<code>TimePicker</code>、<code>TimeRangePicker</code> |
| <code>TextBoxInnerForeground</code> | <code>KeyGestureInput</code>、<code>MultiAutoCompleteBox</code>、<code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>TextBoxLargeHeight</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>KeyGestureInput</code>、<code>PinCode</code>、<code>TimePicker</code>、<code>TimeRangePicker</code> |
| <code>TextBoxPlaceholderForeground</code> | <code>AutoCompleteBox</code>、<code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>KeyGestureInput</code>、<code>MultiComboBox</code>、<code>NumericUpDown</code>、<code>TagInput</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>TextBoxPointeroverBackground</code> | <code>IPv4Box</code>、<code>KeyGestureInput</code>、<code>PinCode</code>、<code>TagInput</code> |
| <code>TextBoxPointeroverBorderBrush</code> | <code>IPv4Box</code>、<code>KeyGestureInput</code>、<code>TagInput</code> |
| <code>TextBoxPressedBackground</code> | <code>KeyGestureInput</code> |
| <code>TextBoxSelectionBackground</code> | <code>IPv4Box</code>、<code>TagInput</code>、<code>TimeBox</code> |
| <code>TextBoxSelectionForeground</code> | <code>IPv4Box</code>、<code>TagInput</code>、<code>TimeBox</code> |
| <code>TextBoxSmallHeight</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>KeyGestureInput</code>、<code>PinCode</code>、<code>TimePicker</code>、<code>TimeRangePicker</code> |
| <code>TextBoxTextCaretBrush</code> | <code>IPv4Box</code>、<code>TagInput</code>、<code>TimeBox</code> |
| <code>ThicknessCardBorderThickness</code> | <code>GroupBox</code>、<code>SettingsCard</code> |
| <code>ThicknessCardPadding</code> | <code>GroupBox</code> |
| <code>TitleBarBackground</code> | <code>UrsaWindow</code> |
| <code>ToggleButtonPrimaryIndeterminateBorderBrush</code> | <code>IconToggleButton</code> |
| <code>ToggleButtonSecondaryIndeterminateBorderBrush</code> | <code>IconToggleButton</code> |
| <code>ToggleButtonTertiaryIndeterminateBorderBrush</code> | <code>IconToggleButton</code> |
| <code>TreeViewItemDefaultBackground</code> | <code>TreeComboBox</code> |
| <code>TreeViewItemDefaultForeground</code> | <code>TreeComboBox</code> |
| <code>TreeViewItemDisabledBackground</code> | <code>TreeComboBox</code> |
| <code>TreeViewItemDisabledForeground</code> | <code>TreeComboBox</code> |
| <code>TreeViewItemIconMargin</code> | <code>TreeComboBox</code> |
| <code>TreeViewItemPadding</code> | <code>TreeComboBox</code> |
| <code>TreeViewItemPointeroverBackground</code> | <code>TreeComboBox</code> |
| <code>TreeViewItemPressedBackground</code> | <code>TreeComboBox</code> |
| <code>TreeViewItemSelectedBackground</code> | <code>TreeComboBox</code> |
| <code>TreeViewItemSelectedDisabledBackground</code> | <code>TreeComboBox</code> |
| <code>TreeViewItemSelectedForeground</code> | <code>TreeComboBox</code> |
| <code>WindowBackground</code> | <code>UrsaWindow</code> |
| <code>WindowBorderBrush</code> | <code>UrsaWindow</code> |
| <code>WindowBorderShadow</code> | <code>UrsaWindow</code> |
| <code>WindowDefaultBackground</code> | <code>Dialog</code>、<code>MessageBox</code>、<code>UrsaView</code>、<code>UrsaWindow</code> |
| <code>WindowDefaultForeground</code> | <code>Dialog</code>、<code>MessageBox</code>、<code>UrsaView</code>、<code>UrsaWindow</code> |

**命名的模板、控件主题及图标资源**

| Semi 资源键 | Ursa 控件 |
| --- | --- |
| <code>AdornerLayerBorder</code> | <code>IconButton</code>、<code>IconToggleButton</code> |
| <code>BorderlessButton</code> | <code>Calendar</code>、<code>ToolBar</code> |
| <code>CalendarDatePickerIconGlyph</code> | <code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code> |
| <code>CalendarItemNextIconGlyph</code> | <code>Calendar</code> |
| <code>CalendarItemPreviousIconGlyph</code> | <code>Calendar</code> |
| <code>CaptionButton</code> | <code>DialogShared</code>、<code>UrsaWindow</code> |
| <code>CardBorder</code> | <code>Descriptions</code>、<code>Dialog</code>、<code>Drawer</code>、<code>MessageBox</code>、<code>SelectionList</code>、<code>ToolBar</code> |
| <code>ComboBoxIcon</code> | <code>MultiComboBox</code>、<code>TreeComboBox</code> |
| <code>DateTimePickerItem</code> | <code>TimePicker</code> |
| <code>DropDownButtonIconGlyph</code> | <code>IconDropDownButton</code> |
| <code>ExpanderIcon</code> | <code>PathPicker</code>、<code>SettingsCard</code> |
| <code>GroupBox</code> | <code>Banner</code> |
| <code>IconButtonClearData</code> | <code>AutoCompleteBox</code>、<code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>KeyGestureInput</code>、<code>MultiComboBox</code>、<code>NumericUpDown</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>InnerIconButton</code> | <code>AutoCompleteBox</code>、<code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>KeyGestureInput</code>、<code>MultiComboBox</code>、<code>NumericUpDown</code>、<code>TagInput</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>TreeComboBox</code> |
| <code>InnerPathIcon</code> | <code>Badge</code>、<code>Banner</code>、<code>Breadcrumb</code>、<code>ClassSelector</code>、<code>DateOffsetPicker</code>、<code>DateOffsetRangePicker</code>、<code>DatePicker</code>、<code>DateRangePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>Dialog</code>、<code>DualBadge</code>、<code>IconButton</code>、<code>IconDropDownButton</code>、<code>IconSplitButton</code>、<code>MessageBox</code>、<code>MultiComboBox</code>、<code>NavMenu</code>、<code>Notification</code>、<code>Pagination</code>、<code>PathPicker</code>、<code>PopConfirm</code>、<code>ScrollToButton</code>、<code>SettingsCard</code>、<code>TimePicker</code>、<code>TimeRangePicker</code>、<code>Toast</code>、<code>TreeComboBox</code> |
| <code>LooklessTextBox</code> | <code>DateOffsetPicker</code>、<code>DatePicker</code>、<code>DateTimeOffsetPicker</code>、<code>DateTimePicker</code>、<code>TimePicker</code> |
| <code>MenuCheckGlyph</code> | <code>ClassSelector</code>、<code>MultiComboBox</code> |
| <code>MenuItemExpandIconGlyph</code> | <code>SettingsCard</code> |
| <code>NonErrorTextBox</code> | <code>NumericUpDown</code> |
| <code>NotificationCardErrorIconPathData</code> | <code>Notification</code>、<code>Toast</code> |
| <code>NotificationCardInformationIconPathData</code> | <code>Notification</code>、<code>Toast</code> |
| <code>NotificationCardSuccessIconPathData</code> | <code>Notification</code>、<code>Toast</code> |
| <code>NotificationCardWarningIconPathData</code> | <code>Notification</code>、<code>Toast</code> |
| <code>SemiIconBell</code> | <code>SettingsCard</code> |
| <code>SemiIconDownload</code> | <code>DualBadge</code> |
| <code>SemiIconGithubLogo</code> | <code>SettingsCard</code> |
| <code>SemiIconLock</code> | <code>Badge</code> |
| <code>SemiIconSemiLogo</code> | <code>SettingsCard</code> |
| <code>SliderThumbTheme</code> | <code>RangeSlider</code> |
| <code>SolidButton</code> | <code>Dialog</code>、<code>Drawer</code>、<code>MessageBox</code>、<code>PopConfirm</code> |
| <code>SplitButtonIconGlyph</code> | <code>IconSplitButton</code> |
| <code>SplitButtonSpinner</code> | <code>NumericUpDown</code> |
| <code>TagLabel</code> | <code>KeyGestureInput</code> |
| <code>TimePickerIconGlyph</code> | <code>TimePicker</code>、<code>TimeRangePicker</code> |
| <code>ToggleButtonTreeViewItemIconButton</code> | <code>TreeComboBox</code> |
| <code>WindowCloseIconGlyph</code> | <code>Dialog</code>、<code>DialogShared</code>、<code>MessageBox</code>、<code>UrsaWindow</code> |
| <code>WindowCollapseGlyph</code> | <code>UrsaWindow</code> |
| <code>WindowExpandGlyph</code> | <code>UrsaWindow</code> |
| <code>WindowMaximizeGlyph</code> | <code>UrsaWindow</code> |
| <code>WindowMinimizeGlyph</code> | <code>UrsaWindow</code> |
| <code>WindowRestoreGlyph</code> | <code>UrsaWindow</code> |

**Ursa 字典直接采用的上游图形和系统颜色，右列为字典名**

| Semi 资源键 | Ursa 控件 |
| --- | --- |
| <code>ButtonFaceColor</code> | <code>ButtonGroup</code>、<code>DualBadge</code> |
| <code>ButtonTextColor</code> | <code>Skeleton</code> |
| <code>GrayTextColor</code> | <code>Anchor</code>、<code>Skeleton</code> |
| <code>HighlightColor</code> | <code>DualBadge</code>、<code>Shimmer</code> |
| <code>HotlightColor</code> | <code>Anchor</code> |
| <code>SemiIconAlertCircle</code> | <code>Banner</code>、<code>DialogShared</code> |
| <code>SemiIconAlertTriangle</code> | <code>Banner</code>、<code>DialogShared</code> |
| <code>SemiIconCalendarClock</code> | <code>DateTimePicker</code> |
| <code>SemiIconChevronLeft</code> | <code>Pagination</code> |
| <code>SemiIconChevronRight</code> | <code>Pagination</code> |
| <code>SemiIconChevronUp</code> | <code>NavigationMenu</code>、<code>ScrollToButton</code> |
| <code>SemiIconClose</code> | <code>Banner</code>、<code>TagInput</code> |
| <code>SemiIconContrast</code> | <code>ThemeSelector</code> |
| <code>SemiIconDoubleChevronLeft</code> | <code>DatePicker</code>、<code>Pagination</code> |
| <code>SemiIconDoubleChevronRight</code> | <code>DatePicker</code>、<code>Pagination</code> |
| <code>SemiIconHelpCircle</code> | <code>DialogShared</code> |
| <code>SemiIconInfoCircle</code> | <code>Banner</code>、<code>DialogShared</code> |
| <code>SemiIconMoon</code> | <code>ThemeSelector</code> |
| <code>SemiIconMore</code> | <code>Pagination</code> |
| <code>SemiIconStar</code> | <code>Rating</code> |
| <code>SemiIconSun</code> | <code>ThemeSelector</code> |
| <code>SemiIconTickCircle</code> | <code>Banner</code>、<code>DialogShared</code> |
| <code>WindowTextColor</code> | <code>Anchor</code>、<code>Shimmer</code> |

图标几何、控件主题和模板有独立的资源类型。仅五个设计预览引用带 Semi 前缀的命名图形，分别为 `SemiIconBell`、`SemiIconDownload`、`SemiIconGithubLogo`、`SemiIconLock` 和 `SemiIconSemiLogo`。其余以控件操作命名的字形直接复用窗口关闭、菜单勾选和展开等上游资源。

### 验证

- 每个控件的整改状态分别构建 Desktop Demo 和运行 935 个原有 Headless 测试。各批完整构建和测试通过后才提交。对并行执行的用例使用各自的输出目录，并校验测试程序集目录中主题 DLL 与当次 Desktop 使用的 DLL 的 SHA-256 相同。
- 最终完整方案为 201 个单元测试、937 个无界面测试全部通过，跳过 0 个。新增两项回归测试，分别验证同一 Avatar 实例切换六种主题、窗口覆盖及恢复，以及旧 Shared URI 上的公开尺寸键。默认 SDK 在仓库根目录执行完整清理后重新编译，零错误。按编号、来源、项目及消息去重，基线与最终构建各有 11 个相同的诊断，新增为零。
- Windows Desktop 使用实际 Demo 入口导航并观察亮暗界面。Calendar、Dialog、SplashWindow、UrsaView、TitleBar 及重设尺寸手柄另用实际控件和独立窗口验证。74 项逐控件对照中，62 项的 Demo 内容区在亮暗两套截图上均逐像素相同。时钟、动画、实时数据与示例选择会使截图随时间变化。Demo 的资源解析错误为零，示例的 `MvvmSupport` 空值绑定诊断在原基线也可复现。使用原生窗口另外打开了 Drawer、MessageBox、Notification、Toast 和 PopConfirm。以 12.2 静态键迁移提交再次对照这五种弹层，MessageBox 的亮暗截图均逐像素一致，其余八张整窗截图的平均通道差为 0.052–0.294（0–255）。四种高对比度各检查 16 个演示页。
- 逐项比较 553 处原始视觉属性在亮暗主题下的实际资源取值，1,106 次比较全部相等。固定数据后再将 Timeline 示例附加到窗口，其 Light / Dark 截图与静态键迁移提交逐像素相同。Demo 中唯一查无定义的 Semi 键是 `SemiGray6Color`，现通过包内常量 `SemiTokens.Grey6Color` 引用实际拼写。

| 运行主题 | 原有键可读取数 | 迁移后可读取数 | 既有值变化数 | 查询异常 |
| --- | ---: | ---: | ---: | ---: |
| Light | 2613 | 2864 | 0 | 0 |
| Dark | 2613 | 2864 | 0 | 0 |
| Aquatic | 2630 | 2879 | 153 | 0 |
| Desert | 2630 | 2879 | 155 | 0 |
| Dusk | 2630 | 2879 | 155 | 0 |
| NightSky | 2630 | 2879 | 155 | 0 |

用 SDK 10.0.201 和根目录默认 SDK 11.0.100 分别构建后，17,244 项资源查询结果逐项相同。从全量干净构建的原生 Desktop 可执行文件启动后，确认主窗口可见，标准输出和标准错误均为空。运行时对比包括资源类型、纯色画刷的颜色和透明度及渐变色标。高对比度旧值的变化来自补齐字典后取用该变体的系统配色。按 WCAG 相对亮度公式计算，红色 Avatar 的前景与底色对比度在 Aquatic、Desert、Dusk、NightSky 中分别为 7.89、7.00、7.33、7.96。

在仓库根目录运行以下标准库 Python 脚本，可以复核文件、索引、跨变体逐文件的键集合及重复项。

```python
from collections import Counter
from pathlib import Path
import xml.etree.ElementTree as ET

themes = Path("src/Ursa.Themes.Semi/Themes")
xkey = "{http://schemas.microsoft.com/winfx/2006/xaml}Key"
baseline = None
for variant in ("Light", "Dark", "HighContrast"):
    directory = themes / variant
    keys = {}
    for path in directory.glob("*.axaml"):
        if path.name == "_index.axaml":
            continue
        names = [entry.attrib[xkey] for entry in ET.parse(path).getroot() if xkey in entry.attrib]
        assert len(names) == len(set(names)), path
        keys[path.name] = set(names)
    index = ET.parse(directory / "_index.axaml")
    includes = [entry.attrib["Source"] for entry in index.findall(".//{*}ResourceInclude")]
    assert Counter(includes) == Counter(keys.keys()), (variant, "index")
    assert includes == sorted(includes), (variant, "index order")
    all_keys = [k for names in keys.values() for k in names]
    assert len(all_keys) == len(set(all_keys)), (variant, "duplicate resource")
    if baseline is None:
        baseline = keys
    assert keys == baseline, (variant, "dictionary contents")
    print(variant, len(keys), "dictionaries,", len(all_keys), "keys")
```


```text
Light 63 dictionaries, 711 keys
Dark 63 dictionaries, 711 keys
HighContrast 63 dictionaries, 711 keys
```


## Doc Discrepancies

从目标包 README 的 Online Demo 链接进入的站点，其 `llms.txt` 和 token 清单均标注 12.1.0.2。清单展示字符串资源键，目标包另有可编译检查的静态成员。技能文档记录的 Eureka 版本也早于目标包。迁移以还原后的 DLL 为准。[站点版本声明](https://irihitech.github.io/Semi.Avalonia/llms.txt) · [站点 token 清单](https://irihitech.github.io/Semi.Avalonia/skills/semi-avalonia/reference/tokens.md)

在指定基线 68b7fbbc 实际计数，Light 有 32 个 AXAML 文件，HighContrast 有 21 个，均包含索引。任务说明中的 HighContrast 估计数为 18。Eureka 的 12.1.0.2 版本来自任务说明。本次未取得可直接查询的 Eureka 服务，具体键和签名均已向 NuGet DLL 核对。

## Open Decisions

1. **工作树与构建 SDK。** 用户原工作树带有未跟踪的计划文件。将该工作树切回 main，迁移放在从已核对的 main 创建的干净关联工作树。基线中未找到根目录 AGENTS.md，采用任务正文列明的约束。本机根 `global.json` 的 `10.0.0/latestMajor` 会选入更新 SDK，验收从指定 .NET SDK 10.0.201 的临时目录对 `Ursa.slnx` 执行完整 build/test，安装对应 Android、iOS 和 wasm-tools 工作负载。另为该机默认 SDK 11.0.100 补装 wasm-tools-net10 与 ios，并在功能分支根目录运行默认 dotnet clean、dotnet build、dotnet test。SDK 与工作负载的安装只影响本机环境。验收后已清理临时目录，含只读包文件的剩余内容已移入 Windows 回收站。
2. **资源契约。** 保留原有资源名，包括 `Calender*` 拼写。旧 Shared 路径继续解析尺寸，也能访问该控件的变体资源。现有应用可继续在窗口或控件字典按原键覆盖。资源覆盖的动态切换由新增测试验证。
3. **高对比度。** 强调底色与文字按 Highlight / HighlightText 配对，普通底色与内容使用 Window / WindowText，状态和边框复用 Hotlight、ButtonFace、ButtonText 及 GrayText。Avatar 使用 Highlight / HighlightText。DualBadge 的中性徽标标题使用 ButtonFace / ButtonText，值区采用突出显示色。ImageViewer 背景取 Window，Timeline 连接线取 WindowText。Rating 的空星、Skeleton 占位和 Shimmer 底色也选用可在背景上辨认的系统色。SettingsCard 的说明中，最弱文字在高对比度独立指向 WindowText，以保留可读性。
4. **Demo 页面布局。** 升级前后，Windows Timeline 示例首项在同尺寸主窗口中的纵坐标由约 182.67 变为 170.67 DIP。该差异在 12.2 进行控件 token 整改前就已出现。固定示例数据，单独承载同一 Timeline 页面后，重构前后逐像素一致。保留新版宿主布局，继续沿用原有 Timeline 尺寸。
5. **缺少同类型、同语义的 L1。** 保留原尺寸、动效、类型和显式公开覆盖点。上游间距档位为 0、2、4、8、12、16、20、24、32、40，圆角档位为 3、6、12、9999。某些复合内边距可用包内 double 构造，其余有值超出档位。下表逐键记录直接值和理由。每个值都已移入三套变体字典。上游后续若发布同义同值且类型相符的 token，可直接替换对应键的定义，调用方继续使用现有 Ursa 键。

| 文件 / 资源 | 来源 | 类型 | 仍有直接值的变体及内容 | 选择理由 |
| --- | --- | --- | --- | --- |
| <code>Avatar</code> / <code>AvatarCircleCornerRadius</code> | 原有公开键 | <code>CornerRadius</code> | Light/Dark/HighContrast <code>100</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>Avatar</code> / <code>AvatarExtraExtraSmallFontSize</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>10</code> | 字号超出上游排版档位。 |
| <code>Avatar</code> / <code>AvatarExtraLargeFontSize</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>64</code> | 字号超出上游排版档位。 |
| <code>Avatar</code> / <code>AvatarExtraLargeWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>128</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Avatar</code> / <code>AvatarExtraSmallFontSize</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>10</code> | 字号超出上游排版档位。 |
| <code>Avatar</code> / <code>AvatarLargeWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>72</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Avatar</code> / <code>AvatarMediumWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>48</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Avatar</code> / <code>AvatarPadding</code> | 从模板提取 | <code>Thickness</code> | Light/Dark/HighContrast <code>3</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>Badge</code> / <code>BadgeCornerPosition</code> | 原有公开键 | <code>CornerPosition</code> | Light/Dark/HighContrast <code>TopRight</code> | Ursa 的角标定位枚举。 |
| <code>Badge</code> / <code>BadgeCornerRadius</code> | 原有公开键 | <code>CornerRadius</code> | Light/Dark/HighContrast <code>100</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>Badge</code> / <code>BadgeMinHeight</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>18</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Badge</code> / <code>BadgeMinWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>18</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Banner</code> / <code>BannerBorderBrush</code> | 原有公开键 | <code>SolidColorBrush</code> | Light/Dark <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>ButtonGroup</code> / <code>ButtonGroupDefaultBorderBrush</code> | 原有公开键 | <code>SolidColorBrush</code> | Light/Dark <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>ButtonGroup</code> / <code>ButtonGroupDefaultDisabledBorderBrush</code> | 原有公开键 | <code>SolidColorBrush</code> | Light/Dark <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>ButtonGroup</code> / <code>ButtonGroupDefaultPointeroverBorderBrush</code> | 原有公开键 | <code>SolidColorBrush</code> | Light/Dark <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>ButtonGroup</code> / <code>ButtonGroupDefaultPressedBorderBrush</code> | 原有公开键 | <code>SolidColorBrush</code> | Light/Dark/HighContrast <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>Clock</code> / <code>ClockHubStrokeThickness</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>3</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Common</code> / <code>ControlHiddenOpacity</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Common</code> / <code>ControlTransparentBrush</code> | 从模板提取 | <code>Brush</code> | Light/Dark/HighContrast <code>Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>Common</code> / <code>ControlTransparentColor</code> | 从模板提取 | <code>Color</code> | Light/Dark/HighContrast <code>Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>Common</code> / <code>ControlVisibleOpacity</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>1</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>ControlClassesInput</code> / <code>ControlClassesInputWidth</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>200</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>DatePicker</code> / <code>CalenderDayBackground</code> | 原有公开键 | <code>SolidColorBrush</code> | Light/Dark/HighContrast <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>DatePicker</code> / <code>CalenderDayBlackoutBackground</code> | 原有公开键 | <code>SolidColorBrush</code> | HighContrast <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>DatePicker</code> / <code>CalenderDayBlackoutTodayBackground</code> | 原有公开键 | <code>SolidColorBrush</code> | HighContrast <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>DatePicker</code> / <code>CalenderDayBorderBrush</code> | 原有公开键 | <code>SolidColorBrush</code> | Light/Dark/HighContrast <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>DatePicker</code> / <code>CalenderViewBackground</code> | 原有公开键 | <code>SolidColorBrush</code> | Light/Dark/HighContrast <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>DatePicker</code> / <code>CalenderViewMinHeight</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>260</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>DatePicker</code> / <code>CalenderViewMinWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>260</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>DatePicker</code> / <code>CalenderYearBackground</code> | 原有公开键 | <code>SolidColorBrush</code> | Light/Dark/HighContrast <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>DatePicker</code> / <code>CalenderYearBorderBrush</code> | 原有公开键 | <code>SolidColorBrush</code> | Light/Dark/HighContrast <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>Descriptions</code> / <code>DescriptionsValueLargeMargin</code> | 原有公开键 | <code>Thickness</code> | Light/Dark/HighContrast <code>0 0 80 0</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>Descriptions</code> / <code>DescriptionsValueMediumMargin</code> | 原有公开键 | <code>Thickness</code> | Light/Dark/HighContrast <code>0 0 60 0</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>Descriptions</code> / <code>DescriptionsValueSmallMargin</code> | 原有公开键 | <code>Thickness</code> | Light/Dark/HighContrast <code>0 0 48 0</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>DesignPreview</code> / <code>DesignPreviewButtonMinWidth</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>140</code> | 设计预览的原始画布或示例布局尺寸。 |
| <code>DesignPreview</code> / <code>DesignPreviewDetailMargin</code> | 从模板提取 | <code>Thickness</code> | Light/Dark/HighContrast <code>52,16</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>DesignPreview</code> / <code>DesignPreviewDetailSpacing</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>6</code> | 设计预览的原始画布或示例布局尺寸。 |
| <code>DesignPreview</code> / <code>DesignPreviewExpandedHeight</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>400</code> | 设计预览的原始画布或示例布局尺寸。 |
| <code>DesignPreview</code> / <code>DesignPreviewExpandedWidth</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>600</code> | 设计预览的原始画布或示例布局尺寸。 |
| <code>DesignPreview</code> / <code>DesignPreviewListMaxHeight</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>200</code> | 设计预览的原始画布或示例布局尺寸。 |
| <code>DesignPreview</code> / <code>DesignPreviewNarrowWidth</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>100</code> | 设计预览的原始画布或示例布局尺寸。 |
| <code>DesignPreview</code> / <code>DesignPreviewRoomyPadding</code> | 从模板提取 | <code>Thickness</code> | Light/Dark/HighContrast <code>10</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>DesignPreview</code> / <code>DesignPreviewRowSpacing</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>10</code> | 设计预览的原始画布或示例布局尺寸。 |
| <code>DesignPreview</code> / <code>DesignPreviewSettingsWidth</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>420</code> | 设计预览的原始画布或示例布局尺寸。 |
| <code>DesignPreview</code> / <code>DesignPreviewStandardHeight</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>300</code> | 设计预览的原始画布或示例布局尺寸。 |
| <code>DesignPreview</code> / <code>DesignPreviewStandardWidth</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>300</code> | 设计预览的原始画布或示例布局尺寸。 |
| <code>DesignPreview</code> / <code>DesignPreviewWideWidth</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>500</code> | 设计预览的原始画布或示例布局尺寸。 |
| <code>Dialog</code> / <code>DialogArrangeBringForwardGlyph</code> | 原有公开键 | <code>StreamGeometry</code> | Light/Dark/HighContrast <code>图形路径</code> | 原有公开矢量图元，保留路径形状。 |
| <code>Dialog</code> / <code>DialogArrangeBringToFrontGlyph</code> | 原有公开键 | <code>StreamGeometry</code> | Light/Dark/HighContrast <code>图形路径</code> | 原有公开矢量图元，保留路径形状。 |
| <code>Dialog</code> / <code>DialogArrangeSendBackwardGlyph</code> | 原有公开键 | <code>StreamGeometry</code> | Light/Dark/HighContrast <code>图形路径</code> | 原有公开矢量图元，保留路径形状。 |
| <code>Dialog</code> / <code>DialogArrangeSendToBackGlyph</code> | 原有公开键 | <code>StreamGeometry</code> | Light/Dark/HighContrast <code>图形路径</code> | 原有公开矢量图元，保留路径形状。 |
| <code>Dialog</code> / <code>DialogMinHeight</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>48</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Dialog</code> / <code>DialogMinWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>48</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Dialog</code> / <code>OverlayDialogMaskBrush</code> | 原有公开键 | <code>SolidColorBrush</code> | HighContrast <code>Opacity=0.5 / Color={StaticResource {x:Static semi:SemiTokens.BlackColor}}</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>DialogShared</code> / <code>DialogBodyPadding</code> | 从模板提取 | <code>Thickness</code> | Light/Dark/HighContrast <code>48 24</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>Drawer</code> / <code>DrawerMinHeight</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>96</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Drawer</code> / <code>DrawerMinWidth</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>96</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>DualBadge</code> / <code>DualBadgeDefaultHeaderBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatAmberBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatBlueBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatCyanBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatGreenBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatGreyBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatIndigoBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatLightBlueBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatLightGreenBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatLimeBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatOrangeBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatPinkBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatPurpleBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatRedBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatTealBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatVioletBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeFlatYellowBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgeForTheBadgePadding</code> | 原有公开键 | <code>Thickness</code> | Light/Dark/HighContrast <code>12 6</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>DualBadge</code> / <code>DualBadgePlasticAmberBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticBlueBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticCyanBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticGreenBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticGreyBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticHeaderBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticIndigoBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticLightBlueBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticLightGreenBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticLimeBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticOrangeBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticPinkBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticPurpleBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticRedBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticTealBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticVioletBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>DualBadge</code> / <code>DualBadgePlasticYellowBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,0% → 0%,100% @ 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>Form</code> / <code>FormGroupHeaderMargin</code> | 从模板提取 | <code>Thickness</code> | Light/Dark/HighContrast <code>0,28,0,0</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>Loading</code> / <code>LoadingAngle</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>50</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Loading</code> / <code>LoadingContentBlurEffect</code> | 从模板提取 | <code>IEffect</code> | Light/Dark/HighContrast <code>blur(5)</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Loading</code> / <code>LoadingDefaultStrokeThickness</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>3</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Loading</code> / <code>LoadingGradientEndOffset</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>1</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Loading</code> / <code>LoadingGradientMiddleOffset</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0.8</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Loading</code> / <code>LoadingGradientStartOffset</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0.4</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Loading</code> / <code>LoadingLargeStrokeThickness</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>5</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Loading</code> / <code>LoadingSmallIconSize</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>14</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Loading</code> / <code>LoadingStartAngle</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Loading</code> / <code>LoadingSweepAngle</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>300</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>MessageBox</code> / <code>MessageBoxScrollViewerMaxHeight</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>300</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>MessageBox</code> / <code>MessageBoxWindowContentMaxWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>320</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Motion</code> / <code>BadgeTransformOrigin</code> | 从模板提取 | <code>RelativePoint</code> | Light/Dark/HighContrast <code>.5,.5</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>ControlMotionEndCue</code> | 从模板提取 | <code>Cue</code> | Light/Dark/HighContrast <code>100%</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>ControlMotionFastDelay</code> | 从模板提取 | <code>TimeSpan</code> | Light/Dark/HighContrast <code>00:00:00.100</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>ControlMotionFastDuration</code> | 从模板提取 | <code>TimeSpan</code> | Light/Dark/HighContrast <code>00:00:00.100</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>ControlMotionLongDuration</code> | 从模板提取 | <code>TimeSpan</code> | Light/Dark/HighContrast <code>00:00:00.250</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>ControlMotionOvershootCue</code> | 从模板提取 | <code>Cue</code> | Light/Dark/HighContrast <code>70%</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>ControlMotionShimmerDuration</code> | 从模板提取 | <code>TimeSpan</code> | Light/Dark/HighContrast <code>00:00:01.400</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>ControlMotionShortDuration</code> | 从模板提取 | <code>TimeSpan</code> | Light/Dark/HighContrast <code>00:00:00.150</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>ControlMotionSlowDuration</code> | 从模板提取 | <code>TimeSpan</code> | Light/Dark/HighContrast <code>00:00:00.300</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>ControlMotionSpinDuration</code> | 从模板提取 | <code>TimeSpan</code> | Light/Dark/HighContrast <code>00:00:00.600</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>ControlMotionStandardDuration</code> | 从模板提取 | <code>TimeSpan</code> | Light/Dark/HighContrast <code>00:00:00.200</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>ControlMotionStartCue</code> | 从模板提取 | <code>Cue</code> | Light/Dark/HighContrast <code>0%</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>DialogRestingTransform</code> | 从模板提取 | <code>TransformOperations</code> | Light/Dark/HighContrast <code>scale(1.0)</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>IconButtonRestingTransform</code> | 从模板提取 | <code>TransformOperations</code> | Light/Dark/HighContrast <code>none</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>IconHalfTurnTransform</code> | 从模板提取 | <code>TransformOperations</code> | Light/Dark/HighContrast <code>rotate(180deg)</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>IconQuarterTurnTransform</code> | 从模板提取 | <code>TransformOperations</code> | Light/Dark/HighContrast <code>rotate(90deg)</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>IconThreeQuarterTurnTransform</code> | 从模板提取 | <code>TransformOperations</code> | Light/Dark/HighContrast <code>rotate(270deg)</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>LoadingRotationEndAngle</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>360</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>LoadingRotationStartAngle</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>NavMenuCollapsedLayoutTransform</code> | 从模板提取 | <code>TransformOperations</code> | Light/Dark/HighContrast <code>scale(1,0.001)</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>NavigationItemsTransformOrigin</code> | 从模板提取 | <code>RelativePoint</code> | Light/Dark/HighContrast <code>0.5,0</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>NotificationCollapsedScaleY</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>NotificationExpandedScaleY</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>1</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>NotificationMotionEnterSpline</code> | 从模板提取 | <code>KeySpline</code> | Light/Dark/HighContrast <code>0.62,0.63,0,1.13</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>NotificationMotionExitSpline</code> | 从模板提取 | <code>KeySpline</code> | Light/Dark/HighContrast <code>0.22,0.57,0.02,1.2</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>NotificationNegativeTranslateX</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>-500</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>NotificationNegativeTranslateY</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>-100</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>NotificationPositiveTranslateX</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>500</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>NotificationPositiveTranslateY</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>100</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>NotificationRestingTranslateX</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>NotificationRestingTranslateY</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>RatingPointerOverTransform</code> | 从模板提取 | <code>TransformOperations</code> | Light/Dark/HighContrast <code>scale(1.1)</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>SettingsCardChevronTransformOrigin</code> | 从模板提取 | <code>RelativePoint</code> | Light/Dark/HighContrast <code>50%,50%</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>Motion</code> / <code>SettingsCardExpandedChevronTransform</code> | 从模板提取 | <code>TransformOperations</code> | Light/Dark/HighContrast <code>rotate(-180deg)</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>MultiAutoCompleteBox</code> / <code>MultiAutoCompleteBoxRootBorderMinHeight</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>30</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>MultiComboBox</code> / <code>MultiComboBoxMaxDropDownHeight</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>300</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>MultiComboBox</code> / <code>MultiComboBoxMaxSelectionBoxHeight</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>270</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>NavigationMenu</code> / <code>NavMenuToolTipShowDelay</code> | 从模板提取 | <code>Int32</code> | Light/Dark/HighContrast <code>0</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>NavigationMenu</code> / <code>NavigationMenuClosedWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>80</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>NavigationMenu</code> / <code>NavigationMenuExpandWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>260</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>NavigationMenu</code> / <code>NavigationMenuItemCollapsedOpacity</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>0</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>NumPad</code> / <code>NumPadKeySize</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>54</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Pagination</code> / <code>PaginationButtonDefaultBackground</code> | 原有公开键 | <code>SolidColorBrush</code> | Light/Dark <code>Color=Transparent</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>Pagination</code> / <code>PaginationQuickJumpInputWidth</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>50</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Picker</code> / <code>PickerPopupHorizontalOffset</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>-4</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>PinCode</code> / <code>PinCodeSmallItemMargin</code> | 从模板提取 | <code>Thickness</code> | Light/Dark/HighContrast <code>0 0 6 0</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>PopConfirm</code> / <code>PopConfirmBorderMaxWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>400</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>PopConfirm</code> / <code>PopConfirmPopupMargin</code> | 从模板提取 | <code>Thickness</code> | Light/Dark/HighContrast <code>0 25 0 0</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>RangeSlider</code> / <code>RangeSliderTrackCornerRadius</code> | 从模板提取 | <code>CornerRadius</code> | Light/Dark/HighContrast <code>100</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>Rating</code> / <code>RatingCharacterMargin</code> | 原有公开键 | <code>Thickness</code> | Light/Dark/HighContrast <code>3 4</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>Resizer</code> / <code>ResizerThumbHeight</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>6</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Resizer</code> / <code>ResizerThumbWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>6</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Selection</code> / <code>SelectionIndicatorUnselectedOpacity</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0.3</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>SettingsCard</code> / <code>SettingsCardDisabledOpacity</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0.55</code> | 目标包缺少同类型的动效、透明度或坐标档位。 |
| <code>SettingsCard</code> / <code>SettingsCardMinHeight</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>44</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>SettingsCard</code> / <code>SettingsCardPadding</code> | 从模板提取 | <code>Thickness</code> | Light/Dark/HighContrast <code>16,10</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>Shimmer</code> / <code>ShimmerBaseColor</code> | 原有公开键 | <code>Color</code> | Light <code>#9E1C1F23</code><br>Dark <code>#9EF9F9F9</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>Skeleton</code> / <code>SkeletonEndAnimationBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,100% → 100%,100% @ 0, 1, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>Skeleton</code> / <code>SkeletonStartAnimationBackground</code> | 原有公开键 | <code>LinearGradientBrush</code> | Light/Dark/HighContrast <code>0%,100% → 100%,100% @ 0, 0, 1</code> | 保留渐变方向及各色标的偏移。各色标颜色取自包内颜色资源。 |
| <code>TagInput</code> / <code>ClosableTagBorder</code> | 原有公开键 | <code>SolidColorBrush</code> | Light/Dark <code>Opacity=0.7 / Color={StaticResource {x:Static semi:SemiTokens.Grey2Color}}</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>TagInput</code> / <code>TagInputRootBorderMinHeight</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>30</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>TimePicker</code> / <code>TimePickerColumnSeparatorWidth</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0.5</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>TimePicker</code> / <code>TimePickerPresenterMaxHeight</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>300</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>TimePicker</code> / <code>TimePickerSelectorMinWidth</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>64</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Timeline</code> / <code>TimelineDefaultIconFill</code> | 从模板提取 | <code>SolidColorBrush</code> | Light/Dark <code>Color={x:Static Colors.Gray}</code> | 保留颜色、透明度及原有画刷类型。目标包缺少等效的组合。 |
| <code>Toast</code> / <code>ToastCardContentMaxWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>450</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Toast</code> / <code>ToastCardIconHeight</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>18</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>Toast</code> / <code>ToastCardIconWidth</code> | 原有公开键 | <code>Double</code> | Light/Dark/HighContrast <code>18</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>ToolBar</code> / <code>ToolBarHorizontalMoreGlyph</code> | 原有公开键 | <code>StreamGeometry</code> | Light/Dark/HighContrast <code>图形路径</code> | 原有公开矢量图元，保留路径形状。 |
| <code>ToolBar</code> / <code>ToolBarVerticalMoreGlyph</code> | 原有公开键 | <code>StreamGeometry</code> | Light/Dark/HighContrast <code>图形路径</code> | 原有公开矢量图元，保留路径形状。 |
| <code>TwoTonePathIcon</code> / <code>TwoTonePathIconStrokeThickness</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0.4</code> | 目标包缺少等效的该部件尺寸或布局度量。 |
| <code>UrsaWindow</code> / <code>UrsaWindowMacTitleBarPadding</code> | 原有公开键 | <code>Thickness</code> | Light/Dark/HighContrast <code>72,0,0,0</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>UrsaWindow</code> / <code>UrsaWindowMargin</code> | 从模板提取 | <code>Thickness</code> | Light/Dark/HighContrast <code>0 36 0 0</code> | 目标包缺少同语义且各边/角完全相同的尺寸组合。 |
| <code>WindowChrome</code> / <code>WindowChromeExtendedTitleBarHeightHint</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>1</code> | 原生窗口 chrome 使用的高度提示，有特定平台含义。 |
| <code>WindowChrome</code> / <code>WindowChromeHiddenTitleBarHeightHint</code> | 从模板提取 | <code>Double</code> | Light/Dark/HighContrast <code>0</code> | 原生窗口 chrome 使用的高度提示，有特定平台含义。 |

渐变的方向和色标位置属于原始渐变数据。模板中的网格行列编号、跨度、比例网格、键盘次序、枚举、布尔值和设计示例内容表达结构或行为。控件与样式中的颜色、字号、Thickness、CornerRadius 以及函数形式的布局变换、渲染变换和效果字面量均为零。

## Not done / Risks

- 上表共有 181 个包含直接值或复合数据的键，是严格 L2 单向别名要求的剩余例外。Semi 目标版本没有相同语义和类型的 token。改变档位会改变既有外观或公开资源的求值结果。
- 实机外观验证在 Windows 完成。Android、Browser、iOS 已编译。macOS 原生窗口交通灯、Linux 窗口装饰及移动平台上的实际渲染仍需对应平台验证。Semi 的高对比度验证覆盖 Aquatic、Desert、Dusk 和 NightSky。
- 本次依赖声明仍指向 Semi 的测试版。基线既有的重复本地化资源警告 MSB3568 与 Android 工作负载警告 XA1040 仍可出现。

## 附录 A · 整改前的逐主题盘点

基线为静态键迁移提交 `723181d0`。每行覆盖一个 ControlTheme、独立 Style 或设计预览。L2 列登记控件已经引用的语义键。最后一列保留模板、几何和其他基础设施引用，便于区分资源的用途。字面量按属性和值列出，同一行中的重复使用合并。

收尾复核把过渡时长、关键帧、坐标和函数形式的变换/效果也纳入字面量列。

| 文件及主题 | 直接引用 L1 | 视觉字面量 | 已引用 L2 | 模板、图标及其他资源 |
| --- | --- | --- | --- | --- |
| <code>Controls/Anchor.axaml</code><br><code>{x:Type u:Anchor}</code> | — | <code>Background=Transparent</code>、<code>Fill=Transparent</code> | <code>AnchorPipeBackground</code>、<code>AnchorPipeWidth</code> | — |
| <code>Controls/Anchor.axaml</code><br><code>{x:Type u:AnchorItem}</code> | — | <code>Background=Transparent</code> | <code>AnchorDefaultHeight</code>、<code>AnchorForeground</code>、<code>AnchorIndent</code>、<code>AnchorPipeCornerRadius</code>、<code>AnchorPipeSelectedBackground</code>、<code>AnchorPipeSelectedPrimaryBackground</code>、<code>AnchorPipeSelectedTertiaryBackground</code>、<code>AnchorPipeWidth</code>、<code>AnchorSelectedForeground</code>、<code>AnchorSmallFontSize</code>、<code>AnchorSmallHeight</code> | — |
| <code>Controls/AutoCompleteBox.axaml</code><br><code>{x:Type u:AutoCompleteBox}</code> | — | — | <code>AutoCompleteBoxDefaultHeight</code>、<code>AutoCompleteBoxPopupBackground</code>、<code>AutoCompleteBoxPopupBorderBrush</code>、<code>AutoCompleteBoxPopupBorderThickness</code>、<code>AutoCompleteBoxPopupBoxShadow</code>、<code>AutoCompleteBoxPopupCornerRadius</code>、<code>AutoCompleteBoxPopupMargin</code>、<code>AutoCompleteBoxPopupPadding</code>、<code>AutoCompleteMaxDropdownHeight</code>、<code>TextBoxContentPadding</code>、<code>TextBoxPlaceholderForeground</code> | <code>IconButtonClearData</code>、<code>InnerIconButton</code> |
| <code>Controls/Avatar.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code>、<code>Padding=10</code>、<code>Padding=4</code>、<code>Spacing=8</code> | — | — |
| <code>Controls/Avatar.axaml</code><br><code>{x:Type u:Avatar}</code> | — | <code>Padding=3</code> | <code>AvatarAmberBackground</code>、<code>AvatarBlueBackground</code>、<code>AvatarCircleCornerRadius</code>、<code>AvatarCyanBackground</code>、<code>AvatarDefaultFontSize</code>、<code>AvatarDefaultWidth</code>、<code>AvatarExtraExtraSmallFontSize</code>、<code>AvatarExtraExtraSmallWidth</code>、<code>AvatarExtraLargeFontSize</code>、<code>AvatarExtraLargeSquareCornerRadius</code>、<code>AvatarExtraLargeWidth</code>、<code>AvatarExtraSmallFontSize</code>、<code>AvatarExtraSmallWidth</code>、<code>AvatarFontWeight</code>、<code>AvatarForeground</code>、<code>AvatarGreenBackground</code>、<code>AvatarGreyBackground</code>、<code>AvatarIndigoBackground</code>、<code>AvatarLargeFontSize</code>、<code>AvatarLargeSquareCornerRadius</code>、<code>AvatarLargeWidth</code>、<code>AvatarLightBlueBackground</code>、<code>AvatarLightGreenBackground</code>、<code>AvatarLimeBackground</code>、<code>AvatarMediumFontSize</code>、<code>AvatarMediumWidth</code>、<code>AvatarOrangeBackground</code>、<code>AvatarPinkBackground</code>、<code>AvatarPurpleBackground</code>、<code>AvatarRedBackground</code>、<code>AvatarSmallFontSize</code>、<code>AvatarSmallWidth</code>、<code>AvatarSquareCornerRadius</code>、<code>AvatarTealBackground</code>、<code>AvatarVioletBackground</code>、<code>AvatarYellowBackground</code> | — |
| <code>Controls/Badge.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code>、<code>Spacing=10</code>、<code>Width=300</code> | — | <code>InnerPathIcon</code>、<code>SemiIconLock</code> |
| <code>Controls/Badge.axaml</code><br><code>{x:Type u:Badge}</code> | — | <code>Padding=0</code>、<code>RenderTransformOrigin=.5,.5</code> | <code>BadgeBorderBrush</code>、<code>BadgeBorderThickness</code>、<code>BadgeContentForeground</code>、<code>BadgeCornerPosition</code>、<code>BadgeCornerRadius</code>、<code>BadgeDangerBadgeBackground</code>、<code>BadgeDotHeight</code>、<code>BadgeDotWidth</code>、<code>BadgeFontSize</code>、<code>BadgeForeground</code>、<code>BadgeInvertedBadgeBackground</code>、<code>BadgeInvertedDangerBadgeForeground</code>、<code>BadgeInvertedPrimaryBadgeForeground</code>、<code>BadgeInvertedSecondaryBadgeForeground</code>、<code>BadgeInvertedSuccessBadgeForeground</code>、<code>BadgeInvertedTertiaryBadgeForeground</code>、<code>BadgeInvertedWarningBadgeForeground</code>、<code>BadgeLightDangerBadgeBackground</code>、<code>BadgeLightDangerBadgeForeground</code>、<code>BadgeLightPrimaryBadgeBackground</code>、<code>BadgeLightPrimaryBadgeForeground</code>、<code>BadgeLightSecondaryBadgeBackground</code>、<code>BadgeLightSecondaryBadgeForeground</code>、<code>BadgeLightSuccessBadgeBackground</code>、<code>BadgeLightSuccessBadgeForeground</code>、<code>BadgeLightTertiaryBadgeBackground</code>、<code>BadgeLightTertiaryBadgeForeground</code>、<code>BadgeLightWarningBadgeBackground</code>、<code>BadgeLightWarningBadgeForeground</code>、<code>BadgeMinHeight</code>、<code>BadgeMinWidth</code>、<code>BadgePadding</code>、<code>BadgePrimaryBadgeBackground</code>、<code>BadgeSecondaryBadgeBackground</code>、<code>BadgeSuccessBadgeBackground</code>、<code>BadgeTertiaryBadgeBackground</code>、<code>BadgeWarningBadgeBackground</code> | — |
| <code>Controls/Banner.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Width=500</code> | — | <code>GroupBox</code> |
| <code>Controls/Banner.axaml</code><br><code>{x:Type u:Banner}</code> | — | <code>Spacing=2</code> | <code>BannerBorderBrush</code>、<code>BannerBorderPadding</code>、<code>BannerBorderThickness</code>、<code>BannerCloseButtonMargin</code>、<code>BannerCornerRadius</code>、<code>BannerErrorBackground</code>、<code>BannerErrorBorderBrush</code>、<code>BannerErrorIconGeometry</code>、<code>BannerIconMargin</code>、<code>BannerInformationBackground</code>、<code>BannerInformationBorderBrush</code>、<code>BannerInformationIconGeometry</code>、<code>BannerSuccessBackground</code>、<code>BannerSuccessBorderBrush</code>、<code>BannerSuccessIconGeometry</code>、<code>BannerTitleFontSize</code>、<code>BannerWarningBackground</code>、<code>BannerWarningBorderBrush</code>、<code>BannerWarningIconGeometry</code>、<code>TextBlockTitleFontWeight</code> | <code>InnerPathIcon</code>、<code>OverlayCloseButton</code> |
| <code>Controls/Breadcrumb.axaml</code><br><code>{x:Type u:Breadcrumb}</code> | — | — | — | — |
| <code>Controls/Breadcrumb.axaml</code><br><code>{x:Type u:BreadcrumbItem}</code> | — | <code>Background=Transparent</code>、<code>Margin=0 0 4 0</code>、<code>Margin=4 0</code> | <code>BreadcrumbItemForeground</code>、<code>BreadcrumbItemLastForeground</code>、<code>BreadcrumbItemPointeroverForeground</code>、<code>BreadcrumbItemPressedForeground</code>、<code>BreadcrumbItemSeparatorForeground</code>、<code>TextBlockTitleFontWeight</code> | <code>InnerPathIcon</code> |
| <code>Controls/ButtonGroup.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code> | — | — |
| <code>Controls/ButtonGroup.axaml</code><br><code>{x:Type u:ButtonGroup}</code> | — | — | <code>ButtonGroupCornerRadius</code>、<code>ButtonGroupDefaultBackground</code> | <code>ButtonGroupItemTheme</code> |
| <code>Controls/ButtonGroup.axaml</code><br><code>ButtonGroupItemTheme</code> | — | <code>Background=Transparent</code>、<code>Width=1</code> | <code>ButtonGroupDefaultFontWeight</code>、<code>ButtonGroupDefaultMinHeight</code>、<code>ButtonGroupDefaultPadding</code>、<code>ButtonGroupSeparatorForeground</code>、<code>ButtonGroupSeparatorHeight</code> | — |
| <code>Controls/Calendar.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Height=400</code>、<code>Width=600</code> | — | — |
| <code>Controls/Calendar.axaml</code><br><code>{x:Type u:DatePickerCalendarDayButton}</code> | — | — | <code>CalendarDayInRangeForeground</code>、<code>CalendarItemCalendarDayButtonForeground</code>、<code>CalenderDayBackground</code>、<code>CalenderDayBlackoutBackground</code>、<code>CalenderDayBlackoutForeground</code>、<code>CalenderDayBlackoutTodayBackground</code>、<code>CalenderDayBorderBrush</code>、<code>CalenderDayBorderThickness</code>、<code>CalenderDayCornerRadius</code>、<code>CalenderDayEndDateCornerRadius</code>、<code>CalenderDayInRangeBackground</code>、<code>CalenderDayInRangeCornerRadius</code>、<code>CalenderDayMargin</code>、<code>CalenderDayMinHeight</code>、<code>CalenderDayMinWidth</code>、<code>CalenderDayNoBorderThickness</code>、<code>CalenderDayNotCurrentMonthForeground</code>、<code>CalenderDayPointeroverBackground</code>、<code>CalenderDayPressedBackground</code>、<code>CalenderDayPreviewStartEndDateBackground</code>、<code>CalenderDayPreviewStartEndDatePressedBackground</code>、<code>CalenderDaySelectedBackground</code>、<code>CalenderDaySelectedForeground</code>、<code>CalenderDaySelectedPointeroverBackground</code>、<code>CalenderDaySelectedPressedBackground</code>、<code>CalenderDayStartDateCornerRadius</code>、<code>CalenderDayStartEndDateBackground</code>、<code>CalenderDayStartEndDateBorderBrush</code>、<code>CalenderDayStartEndDateInRangeBackground</code>、<code>CalenderDayStartEndDatePointeroverBackground</code>、<code>CalenderDayStartEndDatePressedBackground</code>、<code>CalenderDayTodayBackground</code>、<code>CalenderDayTodayForeground</code> | — |
| <code>Controls/Calendar.axaml</code><br><code>{x:Type u:DatePickerCalendarYearButton}</code> | — | — | <code>CalenderYearBackground</code>、<code>CalenderYearBorderBrush</code>、<code>CalenderYearBorderThickness</code>、<code>CalenderYearCornerRadius</code>、<code>CalenderYearMargin</code>、<code>CalenderYearMinHeight</code>、<code>CalenderYearMinWidth</code>、<code>CalenderYearPointeroverBackground</code>、<code>CalenderYearPressedBackground</code>、<code>CalenderYearSelectedBackground</code>、<code>CalenderYearSelectedBorderThickness</code>、<code>CalenderYearSelectedForeground</code>、<code>CalenderYearSelectedPointeroverBackground</code> | — |
| <code>Controls/Calendar.axaml</code><br><code>{x:Type u:DatePickerCalendarView}</code> | — | <code>Margin=0,0,0,16</code> | <code>CalendarViewFastBackwardGlyph</code>、<code>CalendarViewFastForwardGlyph</code>、<code>CalenderViewMinHeight</code>、<code>CalenderViewMinWidth</code> | <code>BorderlessButton</code>、<code>BorderlessIconButton</code>、<code>CalendarItemNextIconGlyph</code>、<code>CalendarItemPreviousIconGlyph</code>、<code>DatePickerViewBackground</code> |
| <code>Controls/ClassSelector.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Width=300</code> | — | — |
| <code>Controls/ClassSelector.axaml</code><br><code>{x:Type u:ClassSelector}</code> | — | — | — | <code>{x:Type u:MultiComboBox}</code> |
| <code>Controls/ClassSelector.axaml</code><br><code>{x:Type u:ClassSelectorGroup}</code> | — | <code>FontWeight=SemiBold</code>、<code>Margin=0 4</code>、<code>Margin=12 4</code> | — | — |
| <code>Controls/ClassSelector.axaml</code><br><code>{x:Type u:ClassSelectorItem}</code> | — | <code>Margin=0 0 8 0</code>、<code>MinHeight=32</code>、<code>Opacity=0</code>、<code>Opacity=1</code>、<code>Padding=12 8</code> | <code>CheckBoxBoxGlyphHeight</code>、<code>CheckBoxBoxGlyphWidth</code>、<code>ComboBoxItemBackground</code>、<code>ComboBoxItemPointeroverBackground</code>、<code>ComboBoxItemPointeroverForeground</code>、<code>ComboBoxItemPressedBackground</code>、<code>ComboBoxItemPressedForeground</code>、<code>ListBoxItemDisabledBackground</code>、<code>ListBoxItemDisabledForeground</code> | <code>InnerPathIcon</code>、<code>SemiIconTick</code> |
| <code>Controls/Clock.axaml</code><br><code>{x:Type u:Clock}</code> | — | <code>CornerRadius=4</code>、<code>CornerRadius=8</code>、<code>Height=20</code>、<code>StrokeThickness=3</code>、<code>Width=16</code>、<code>Width=20</code>、<code>Width=4</code>、<code>Width=8</code> | <code>ClockArborFill</code>、<code>ClockArborStroke</code>、<code>ClockHandBrush</code>、<code>ClockHourTickForeground</code>、<code>ClockMinuteTickForeground</code> | — |
| <code>Controls/ControlClassesInput.axaml</code><br><code>{x:Type u:ControlClassesInput}</code> | — | <code>Width=200</code> | — | — |
| <code>Controls/DateOffsetPicker.axaml</code><br><code>{x:Type u:DateOffsetPicker}</code> | — | <code>Background=Transparent</code>、<code>BorderBrush=Transparent</code>、<code>BorderThickness=0</code>、<code>HorizontalOffset=-4</code>、<code>Margin=8</code>、<code>Margin=8,0</code>、<code>Padding=8</code>、<code>Padding=8 0</code> | <code>CalendarCornerRadius</code>、<code>CalendarDatePickerBackground</code>、<code>CalendarDatePickerBorderBrush</code>、<code>CalendarDatePickerBorderThickness</code>、<code>CalendarDatePickerCornerRadius</code>、<code>CalendarDatePickerDefaultHeight</code>、<code>CalendarDatePickerDisabledBackground</code>、<code>CalendarDatePickerDisabledIconForeground</code>、<code>CalendarDatePickerFocusBorderBrush</code>、<code>CalendarDatePickerForeground</code>、<code>CalendarDatePickerPointeroverBackground</code>、<code>ComboBoxPopupBackground</code>、<code>ComboBoxPopupBorderBrush</code>、<code>ComboBoxPopupBorderMargin</code>、<code>ComboBoxPopupBorderThickness</code>、<code>ComboBoxPopupBoxShadow</code>、<code>DataValidationErrorsBackground</code>、<code>DataValidationErrorsPointeroverBackground</code>、<code>DataValidationErrorsSelectedBorderBrush</code>、<code>DefaultFontSize</code>、<code>TextBoxLargeHeight</code>、<code>TextBoxPlaceholderForeground</code>、<code>TextBoxSmallHeight</code> | <code>CalendarDatePickerIconGlyph</code>、<code>IconButtonClearData</code>、<code>InnerIconButton</code>、<code>InnerPathIcon</code>、<code>LooklessTextBox</code>、<code>STRING_DATE_TIME_CONFIRM</code> |
| <code>Controls/DateOffsetRangePicker.axaml</code><br><code>{x:Type u:DateOffsetRangePicker}</code> | — | <code>Background=Transparent</code>、<code>BorderBrush=Transparent</code>、<code>BorderThickness=0</code>、<code>CornerRadius=0</code>、<code>HorizontalOffset=-4</code>、<code>Margin=8</code>、<code>Margin=8,0</code>、<code>Margin=8,0,8,8</code>、<code>Margin=8,8,8,0</code>、<code>MinHeight=32</code>、<code>Padding=8</code> | <code>CalendarCornerRadius</code>、<code>CalendarDatePickerDisabledBackground</code>、<code>CalendarDatePickerDisabledIconForeground</code>、<code>CalendarDatePickerFocusBorderBrush</code>、<code>ComboBoxPopupBackground</code>、<code>ComboBoxPopupBorderBrush</code>、<code>ComboBoxPopupBorderMargin</code>、<code>ComboBoxPopupBorderThickness</code>、<code>ComboBoxPopupBoxShadow</code>、<code>DataValidationErrorsBackground</code>、<code>DataValidationErrorsPointeroverBackground</code>、<code>DataValidationErrorsSelectedBorderBrush</code>、<code>DefaultFontSize</code>、<code>TextBoxBorderThickness</code>、<code>TextBoxDefaultBackground</code>、<code>TextBoxDefaultBorderBrush</code>、<code>TextBoxDefaultCornerRadius</code>、<code>TextBoxForeground</code>、<code>TextBoxLargeHeight</code>、<code>TextBoxPlaceholderForeground</code>、<code>TextBoxSmallHeight</code> | <code>CalendarDatePickerIconGlyph</code>、<code>IconButtonClearData</code>、<code>InnerIconButton</code>、<code>InnerPathIcon</code> |
| <code>Controls/DatePicker.axaml</code><br><code>{x:Type u:DatePickerBase}</code> | — | <code>Background=Transparent</code>、<code>BorderBrush=Transparent</code>、<code>BorderThickness=0</code>、<code>HorizontalOffset=-4</code>、<code>Margin=8</code>、<code>Margin=8,0</code>、<code>Padding=8</code>、<code>Padding=8 0</code> | <code>CalendarCornerRadius</code>、<code>CalendarDatePickerBackground</code>、<code>CalendarDatePickerBorderBrush</code>、<code>CalendarDatePickerBorderThickness</code>、<code>CalendarDatePickerCornerRadius</code>、<code>CalendarDatePickerDefaultHeight</code>、<code>CalendarDatePickerDisabledBackground</code>、<code>CalendarDatePickerDisabledIconForeground</code>、<code>CalendarDatePickerFocusBorderBrush</code>、<code>CalendarDatePickerForeground</code>、<code>CalendarDatePickerPointeroverBackground</code>、<code>ComboBoxPopupBackground</code>、<code>ComboBoxPopupBorderBrush</code>、<code>ComboBoxPopupBorderMargin</code>、<code>ComboBoxPopupBorderThickness</code>、<code>ComboBoxPopupBoxShadow</code>、<code>DataValidationErrorsBackground</code>、<code>DataValidationErrorsPointeroverBackground</code>、<code>DataValidationErrorsSelectedBorderBrush</code>、<code>DefaultFontSize</code>、<code>TextBoxLargeHeight</code>、<code>TextBoxPlaceholderForeground</code>、<code>TextBoxSmallHeight</code> | <code>CalendarDatePickerIconGlyph</code>、<code>IconButtonClearData</code>、<code>InnerIconButton</code>、<code>InnerPathIcon</code>、<code>LooklessTextBox</code>、<code>STRING_DATE_TIME_CONFIRM</code> |
| <code>Controls/DateRangePicker.axaml</code><br><code>{x:Type u:DateRangePickerBase}</code> | — | <code>Background=Transparent</code>、<code>BorderBrush=Transparent</code>、<code>BorderThickness=0</code>、<code>HorizontalOffset=-4</code>、<code>Margin=8</code>、<code>Margin=8,0</code>、<code>Margin=8,0,8,8</code>、<code>Margin=8,8,8,0</code>、<code>MinHeight=32</code>、<code>Padding=8</code> | <code>CalendarCornerRadius</code>、<code>CalendarDatePickerDisabledBackground</code>、<code>CalendarDatePickerDisabledIconForeground</code>、<code>CalendarDatePickerFocusBorderBrush</code>、<code>ComboBoxPopupBackground</code>、<code>ComboBoxPopupBorderBrush</code>、<code>ComboBoxPopupBorderMargin</code>、<code>ComboBoxPopupBorderThickness</code>、<code>ComboBoxPopupBoxShadow</code>、<code>DataValidationErrorsBackground</code>、<code>DataValidationErrorsPointeroverBackground</code>、<code>DataValidationErrorsSelectedBorderBrush</code>、<code>DefaultFontSize</code>、<code>TextBoxBorderThickness</code>、<code>TextBoxDefaultBackground</code>、<code>TextBoxDefaultBorderBrush</code>、<code>TextBoxDefaultCornerRadius</code>、<code>TextBoxForeground</code>、<code>TextBoxLargeHeight</code>、<code>TextBoxPlaceholderForeground</code>、<code>TextBoxSmallHeight</code> | <code>CalendarDatePickerIconGlyph</code>、<code>IconButtonClearData</code>、<code>InnerIconButton</code>、<code>InnerPathIcon</code> |
| <code>Controls/DateTimeOffsetPicker.axaml</code><br><code>{x:Type u:DateTimeOffsetPicker}</code> | — | <code>Background=Transparent</code>、<code>BorderBrush=Transparent</code>、<code>BorderThickness=0</code>、<code>HorizontalOffset=-4</code>、<code>Margin=8</code>、<code>Margin=8 0</code>、<code>Padding=8</code>、<code>Padding=8 0</code> | <code>CalendarCornerRadius</code>、<code>CalendarDatePickerBackground</code>、<code>CalendarDatePickerBorderBrush</code>、<code>CalendarDatePickerBorderThickness</code>、<code>CalendarDatePickerCornerRadius</code>、<code>CalendarDatePickerDefaultHeight</code>、<code>CalendarDatePickerDisabledBackground</code>、<code>CalendarDatePickerDisabledIconForeground</code>、<code>CalendarDatePickerFocusBorderBrush</code>、<code>CalendarDatePickerForeground</code>、<code>CalendarDatePickerPointeroverBackground</code>、<code>ComboBoxPopupBackground</code>、<code>ComboBoxPopupBorderBrush</code>、<code>ComboBoxPopupBorderMargin</code>、<code>ComboBoxPopupBorderThickness</code>、<code>ComboBoxPopupBoxShadow</code>、<code>DataValidationErrorsBackground</code>、<code>DataValidationErrorsPointeroverBackground</code>、<code>DataValidationErrorsSelectedBorderBrush</code>、<code>DateTimePickerGlyph</code>、<code>DefaultFontSize</code>、<code>TextBoxLargeHeight</code>、<code>TextBoxPlaceholderForeground</code>、<code>TextBoxSmallHeight</code> | <code>IconButtonClearData</code>、<code>InnerIconButton</code>、<code>InnerPathIcon</code>、<code>LooklessTextBox</code>、<code>STRING_DATE_TIME_CONFIRM</code> |
| <code>Controls/DateTimePicker.axaml</code><br><code>{x:Type u:DateTimePickerBase}</code> | — | <code>Background=Transparent</code>、<code>BorderBrush=Transparent</code>、<code>BorderThickness=0</code>、<code>HorizontalOffset=-4</code>、<code>Margin=8</code>、<code>Margin=8 0</code>、<code>Padding=8</code>、<code>Padding=8 0</code> | <code>CalendarCornerRadius</code>、<code>CalendarDatePickerBackground</code>、<code>CalendarDatePickerBorderBrush</code>、<code>CalendarDatePickerBorderThickness</code>、<code>CalendarDatePickerCornerRadius</code>、<code>CalendarDatePickerDefaultHeight</code>、<code>CalendarDatePickerDisabledBackground</code>、<code>CalendarDatePickerDisabledIconForeground</code>、<code>CalendarDatePickerFocusBorderBrush</code>、<code>CalendarDatePickerForeground</code>、<code>CalendarDatePickerPointeroverBackground</code>、<code>ComboBoxPopupBackground</code>、<code>ComboBoxPopupBorderBrush</code>、<code>ComboBoxPopupBorderMargin</code>、<code>ComboBoxPopupBorderThickness</code>、<code>ComboBoxPopupBoxShadow</code>、<code>DataValidationErrorsBackground</code>、<code>DataValidationErrorsPointeroverBackground</code>、<code>DataValidationErrorsSelectedBorderBrush</code>、<code>DateTimePickerGlyph</code>、<code>DefaultFontSize</code>、<code>TextBoxLargeHeight</code>、<code>TextBoxPlaceholderForeground</code>、<code>TextBoxSmallHeight</code> | <code>IconButtonClearData</code>、<code>InnerIconButton</code>、<code>InnerPathIcon</code>、<code>LooklessTextBox</code>、<code>STRING_DATE_TIME_CONFIRM</code> |
| <code>Controls/Descriptions.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code>、<code>Spacing=20</code> | — | <code>CardBorder</code> |
| <code>Controls/Descriptions.axaml</code><br><code>{x:Type u:Descriptions}</code> | — | — | — | — |
| <code>Controls/Descriptions.axaml</code><br><code>{x:Type u:DescriptionsItem}</code> | — | — | <code>DescriptionsItemMargin</code>、<code>DescriptionsKeyLargeFontSize</code>、<code>DescriptionsKeyLargeMargin</code>、<code>DescriptionsKeyMediumFontSize</code>、<code>DescriptionsKeyMediumMargin</code>、<code>DescriptionsKeyPadding</code>、<code>DescriptionsKeyPlainMargin</code>、<code>DescriptionsKeySmallFontSize</code>、<code>DescriptionsKeySmallMargin</code>、<code>DescriptionsKeyTextForeground</code>、<code>DescriptionsLineHeight</code>、<code>DescriptionsValueFontWeight</code>、<code>DescriptionsValueLargeFontSize</code>、<code>DescriptionsValueLargeMargin</code>、<code>DescriptionsValueMediumFontSize</code>、<code>DescriptionsValueMediumMargin</code>、<code>DescriptionsValueSmallFontSize</code>、<code>DescriptionsValueSmallMargin</code>、<code>DescriptionsValueTextForeground</code> | — |
| <code>Controls/Dialog.axaml</code><br><code>{x:Type u:OverlayDialogHost}</code> | — | — | <code>OverlayDialogMaskBrush</code> | — |
| <code>Controls/Dialog.axaml</code><br><code>{x:Type u:CustomDialogControl}</code> | — | <code>Background=Transparent</code>、<code>CornerRadius=0</code>、<code>Duration=0.2</code>、<code>Margin=0</code>、<code>Margin=0,24,24,0</code>、<code>Padding=0</code>、<code>RenderTransform=scale(1.0)</code> | <code>BorderCardBackground</code>、<code>DialogArrangeBringForwardGlyph</code>、<code>DialogArrangeBringToFrontGlyph</code>、<code>DialogArrangeSendBackwardGlyph</code>、<code>DialogArrangeSendToBackGlyph</code>、<code>DialogBackground</code>、<code>DialogCornerRadius</code>、<code>DialogMinHeight</code>、<code>DialogMinWidth</code> | <code>CardBorder</code>、<code>InnerPathIcon</code>、<code>OverlayCloseButton</code>、<code>STRING_MENU_BRING_FORWARD</code>、<code>STRING_MENU_BRING_TO_FRONT</code>、<code>STRING_MENU_DIALOG_CLOSE</code>、<code>STRING_MENU_SEND_BACKWARD</code>、<code>STRING_MENU_SEND_TO_BACK</code>、<code>SemiIconClose</code> |
| <code>Controls/Dialog.axaml</code><br><code>{x:Type u:StandardDialogControl}</code> | — | <code>Background=Transparent</code>、<code>CornerRadius=0</code>、<code>Duration=0.2</code>、<code>FontSize=16</code>、<code>Margin=0</code>、<code>Margin=0,24,0,0</code>、<code>Margin=0,24,24,0</code>、<code>Margin=24 24 0 0</code>、<code>Margin=24,0,24,24</code>、<code>Margin=24,24,8,0</code>、<code>Margin=24,8</code>、<code>Margin=8,0,0,0</code>、<code>Padding=0</code> | <code>BorderCardBackground</code>、<code>DialogArrangeBringForwardGlyph</code>、<code>DialogArrangeBringToFrontGlyph</code>、<code>DialogArrangeSendBackwardGlyph</code>、<code>DialogArrangeSendToBackGlyph</code>、<code>DialogBackground</code>、<code>DialogBoxShadow</code>、<code>DialogCornerRadius</code>、<code>DialogErrorIconForeground</code>、<code>DialogErrorIconGlyph</code>、<code>DialogInfoIconForeground</code>、<code>DialogInformationIconGlyph</code>、<code>DialogMinHeight</code>、<code>DialogMinWidth</code>、<code>DialogQuestionIconForeground</code>、<code>DialogQuestionIconGlyph</code>、<code>DialogSuccessIconForeground</code>、<code>DialogSuccessIconGlyph</code>、<code>DialogWarningIconForeground</code>、<code>DialogWarningIconGlyph</code>、<code>TextBlockTitleFontWeight</code> | <code>CardBorder</code>、<code>InnerPathIcon</code>、<code>OverlayCloseButton</code>、<code>STRING_MENU_BRING_FORWARD</code>、<code>STRING_MENU_BRING_TO_FRONT</code>、<code>STRING_MENU_DIALOG_CANCEL</code>、<code>STRING_MENU_DIALOG_CLOSE</code>、<code>STRING_MENU_DIALOG_NO</code>、<code>STRING_MENU_DIALOG_OK</code>、<code>STRING_MENU_DIALOG_YES</code>、<code>STRING_MENU_SEND_BACKWARD</code>、<code>STRING_MENU_SEND_TO_BACK</code>、<code>SemiIconClose</code>、<code>SolidButton</code> |
| <code>Controls/Dialog.axaml</code><br><code>{x:Type u:CustomDialogWindow}</code> | — | <code>Background=Transparent</code>、<code>ExtendClientAreaTitleBarHeightHint=1</code>、<code>FontSize=14</code>、<code>Margin=0,24,24,0</code>、<code>Margin=24,24,0,0</code>、<code>Padding=48 24</code> | <code>DefaultFontFamily</code>、<code>DefaultFontSize</code>、<code>DialogBackground</code>、<code>DialogMinHeight</code>、<code>DialogMinWidth</code>、<code>TextBlockTitleFontWeight</code>、<code>WindowDefaultBackground</code>、<code>WindowDefaultForeground</code> | <code>CloseButton</code> |
| <code>Controls/Dialog.axaml</code><br><code>{x:Type u:StandardDialogWindow}</code> | — | <code>Background=Transparent</code>、<code>ExtendClientAreaTitleBarHeightHint=1</code>、<code>FontSize=16</code>、<code>Margin=0,24,0,0</code>、<code>Margin=0,24,24,0</code>、<code>Margin=24 24 0 0</code>、<code>Margin=24,0,24,24</code>、<code>Margin=24,24,8,0</code>、<code>Margin=24,8</code>、<code>Margin=8,0,0,0</code>、<code>Padding=48 24</code> | <code>DefaultFontFamily</code>、<code>DefaultFontSize</code>、<code>DialogBackground</code>、<code>DialogErrorIconForeground</code>、<code>DialogErrorIconGlyph</code>、<code>DialogInfoIconForeground</code>、<code>DialogInformationIconGlyph</code>、<code>DialogMinHeight</code>、<code>DialogMinWidth</code>、<code>DialogQuestionIconForeground</code>、<code>DialogQuestionIconGlyph</code>、<code>DialogSuccessIconForeground</code>、<code>DialogSuccessIconGlyph</code>、<code>DialogWarningIconForeground</code>、<code>DialogWarningIconGlyph</code>、<code>TextBlockTitleFontWeight</code>、<code>WindowDefaultBackground</code>、<code>WindowDefaultForeground</code> | <code>CloseButton</code>、<code>InnerPathIcon</code>、<code>STRING_MENU_DIALOG_CANCEL</code>、<code>STRING_MENU_DIALOG_NO</code>、<code>STRING_MENU_DIALOG_OK</code>、<code>STRING_MENU_DIALOG_YES</code>、<code>SolidButton</code> |
| <code>Controls/DialogShared.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code> | — | <code>CloseButton</code>、<code>OverlayCloseButton</code> |
| <code>Controls/DialogShared.axaml</code><br><code>OverlayCloseButton</code> | — | <code>Height=24</code>、<code>Width=24</code> | — | <code>CaptionButton</code>、<code>SemiIconClose</code> |
| <code>Controls/DialogShared.axaml</code><br><code>CloseButton</code> | — | — | <code>CaptionButtonCloseForeground</code>、<code>CaptionButtonClosePointeroverBackground</code>、<code>CaptionButtonClosePressedBackground</code> | <code>OverlayCloseButton</code> |
| <code>Controls/DisableContainer.axaml</code><br><code>{x:Type u:DisableContainer}</code> | — | <code>Background=Transparent</code> | — | — |
| <code>Controls/Divider.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Spacing=20</code> | — | — |
| <code>Controls/Divider.axaml</code><br><code>DividerLeftLine</code> | — | — | <code>DividerBorderBrush</code>、<code>SizeDividerLeftMinWidth</code>、<code>SizeDividerWidth</code> | — |
| <code>Controls/Divider.axaml</code><br><code>DividerRightLine</code> | — | — | <code>DividerBorderBrush</code>、<code>SizeDividerRightMinWidth</code>、<code>SizeDividerWidth</code> | — |
| <code>Controls/Divider.axaml</code><br><code>{x:Type u:Divider}</code> | — | <code>FontSize=14</code> | <code>DividerBorderBrush</code>、<code>SizeDividerVerticalHeight</code>、<code>SizeDividerWidth</code>、<code>ThicknessDividerTextMargin</code>、<code>ThicknessDividerVerticalMargin</code> | <code>DividerLeftLine</code>、<code>DividerRightLine</code> |
| <code>Controls/Drawer.axaml</code><br><code>{x:Type u:CustomDrawerControl}</code> | — | <code>Background=Transparent</code>、<code>Margin=0,24,24,0</code>、<code>MinHeight=96</code>、<code>MinWidth=96</code>、<code>Padding=0</code> | <code>DrawerBackground</code>、<code>DrawerBorderThickness</code>、<code>DrawerCornerRadius</code>、<code>DrawerMargin</code> | <code>CardBorder</code>、<code>OverlayCloseButton</code> |
| <code>Controls/Drawer.axaml</code><br><code>{x:Type u:StandardDrawerControl}</code> | — | <code>FontSize=16</code>、<code>Margin=0,24,24,0</code>、<code>Margin=24,0,24,24</code>、<code>Margin=24,24,0,0</code>、<code>Margin=24,8</code>、<code>Margin=8,0,0,0</code>、<code>MinHeight=96</code>、<code>MinWidth=96</code>、<code>Padding=0</code> | <code>DrawerBackground</code>、<code>DrawerBorderThickness</code>、<code>DrawerCornerRadius</code>、<code>DrawerMargin</code>、<code>TextBlockTitleFontWeight</code> | <code>CardBorder</code>、<code>OverlayCloseButton</code>、<code>STRING_MENU_DIALOG_CANCEL</code>、<code>STRING_MENU_DIALOG_NO</code>、<code>STRING_MENU_DIALOG_OK</code>、<code>STRING_MENU_DIALOG_YES</code>、<code>SolidButton</code> |
| <code>Controls/DualBadge.axaml</code><br><code>Design.PreviewWith</code> | — | — | — | <code>SemiIconDownload</code> |
| <code>Controls/DualBadge.axaml</code><br><code>{x:Type u:DualBadge}</code> | — | — | <code>DualBadgeDefaultCornerRadius</code>、<code>DualBadgeDefaultFontSize</code>、<code>DualBadgeDefaultForeground</code>、<code>DualBadgeDefaultHeaderBackground</code>、<code>DualBadgeDefaultHeaderForeground</code>、<code>DualBadgeDefaultIconForeground</code>、<code>DualBadgeDefaultPadding</code>、<code>DualBadgeFlatAmberBackground</code>、<code>DualBadgeFlatBlueBackground</code>、<code>DualBadgeFlatCyanBackground</code>、<code>DualBadgeFlatGreenBackground</code>、<code>DualBadgeFlatGreyBackground</code>、<code>DualBadgeFlatIndigoBackground</code>、<code>DualBadgeFlatLightBlueBackground</code>、<code>DualBadgeFlatLightGreenBackground</code>、<code>DualBadgeFlatLimeBackground</code>、<code>DualBadgeFlatOrangeBackground</code>、<code>DualBadgeFlatPinkBackground</code>、<code>DualBadgeFlatPurpleBackground</code>、<code>DualBadgeFlatRedBackground</code>、<code>DualBadgeFlatSquareCornerRadius</code>、<code>DualBadgeFlatTealBackground</code>、<code>DualBadgeFlatVioletBackground</code>、<code>DualBadgeFlatYellowBackground</code>、<code>DualBadgeForTheBadgeCornerRadius</code>、<code>DualBadgeForTheBadgePadding</code>、<code>DualBadgePlasticAmberBackground</code>、<code>DualBadgePlasticBlueBackground</code>、<code>DualBadgePlasticCyanBackground</code>、<code>DualBadgePlasticGreenBackground</code>、<code>DualBadgePlasticGreyBackground</code>、<code>DualBadgePlasticHeaderBackground</code>、<code>DualBadgePlasticIndigoBackground</code>、<code>DualBadgePlasticLightBlueBackground</code>、<code>DualBadgePlasticLightGreenBackground</code>、<code>DualBadgePlasticLimeBackground</code>、<code>DualBadgePlasticOrangeBackground</code>、<code>DualBadgePlasticPadding</code>、<code>DualBadgePlasticPinkBackground</code>、<code>DualBadgePlasticPurpleBackground</code>、<code>DualBadgePlasticRedBackground</code>、<code>DualBadgePlasticTealBackground</code>、<code>DualBadgePlasticVioletBackground</code>、<code>DualBadgePlasticYellowBackground</code> | <code>InnerPathIcon</code> |
| <code>Controls/EnumSelector.axaml</code><br><code>{x:Type u:EnumSelector}</code> | — | — | — | — |
| <code>Controls/Form.axaml</code><br><code>{x:Type u:Form}</code> | — | — | — | — |
| <code>Controls/Form.axaml</code><br><code>{x:Type u:FormGroup}</code> | — | <code>FontSize=18</code>、<code>Height=1</code>、<code>Margin=0,28,0,0</code>、<code>Margin=0,8</code> | <code>FormGroupForeground</code>、<code>TextBlockTitleFontWeight</code> | — |
| <code>Controls/Form.axaml</code><br><code>{x:Type u:FormItem}</code> | — | <code>Background=Transparent</code>、<code>Margin=0 8</code>、<code>Margin=0,0,0,4</code> | <code>FormAsteriskForeground</code>、<code>TextBlockTitleFontWeight</code> | — |
| <code>Controls/GroupBox.axaml</code><br><code>{x:Type u:UrsaGroupBox}</code> | — | — | <code>BorderCardBorderBrush</code>、<code>RadiusCardCornerRadius</code>、<code>ThicknessCardBorderThickness</code>、<code>ThicknessCardPadding</code> | — |
| <code>Controls/IconButton.axaml</code><br><code>文件级资源</code> | — | — | <code>IconButtonInnerSpacing</code> | <code>InnerPathIcon</code> |
| <code>Controls/IconButton.axaml</code><br><code>Design.PreviewWith</code> | <code>SemiColorBackground0</code> | <code>ItemSpacing=16</code>、<code>Spacing=16</code> | — | <code>BorderlessIconButton</code>、<code>OutlineIconButton</code>、<code>SolidIconButton</code> |
| <code>Controls/IconButton.axaml</code><br><code>Style Label</code> | — | <code>MinWidth=140</code> | — | — |
| <code>Controls/IconButton.axaml</code><br><code>BaseIconButton</code> | — | <code>Padding=0</code>、<code>RenderTransform=none</code> | <code>ButtonBorderThickness</code>、<code>ButtonCornerRadius</code>、<code>ButtonDefaultBackground</code>、<code>ButtonDefaultBorderBrush</code>、<code>ButtonDefaultColorfulPrimaryForeground</code>、<code>ButtonDefaultDangerForeground</code>、<code>ButtonDefaultDisabledBorderBrush</code>、<code>ButtonDefaultDisabledForeground</code>、<code>ButtonDefaultFontSize</code>、<code>ButtonDefaultFontWeight</code>、<code>ButtonDefaultHeight</code>、<code>ButtonDefaultPadding</code>、<code>ButtonDefaultPointeroverBackground</code>、<code>ButtonDefaultPointeroverBorderBrush</code>、<code>ButtonDefaultPressedBackground</code>、<code>ButtonDefaultPressedBorderBrush</code>、<code>ButtonDefaultPrimaryForeground</code>、<code>ButtonDefaultSecondaryForeground</code>、<code>ButtonDefaultSuccessForeground</code>、<code>ButtonDefaultTertiaryForeground</code>、<code>ButtonDefaultWarningForeground</code>、<code>ButtonLargeHeight</code>、<code>ButtonLargePadding</code>、<code>ButtonSmallHeight</code>、<code>ButtonSmallPadding</code> | — |
| <code>Controls/IconButton.axaml</code><br><code>BaseSolidIconButton</code> | — | — | <code>ButtonSolidColorfulPrimaryBackground</code>、<code>ButtonSolidColorfulPrimaryPointeroverBackground</code>、<code>ButtonSolidColorfulPrimaryPressedBackground</code>、<code>ButtonSolidColorfulTertiaryBackground</code>、<code>ButtonSolidColorfulTertiaryForeground</code>、<code>ButtonSolidColorfulTertiaryPointeroverBackground</code>、<code>ButtonSolidColorfulTertiaryPressedBackground</code>、<code>ButtonSolidDangerBackground</code>、<code>ButtonSolidDangerBorderBrush</code>、<code>ButtonSolidDangerPointeroverBackground</code>、<code>ButtonSolidDangerPointeroverBorderBrush</code>、<code>ButtonSolidDangerPressedBackground</code>、<code>ButtonSolidDangerPressedBorderBrush</code>、<code>ButtonSolidDisabledBackground</code>、<code>ButtonSolidDisabledBorderBrush</code>、<code>ButtonSolidDisabledForeground</code>、<code>ButtonSolidForeground</code>、<code>ButtonSolidPrimaryBackground</code>、<code>ButtonSolidPrimaryBorderBrush</code>、<code>ButtonSolidPrimaryPointeroverBackground</code>、<code>ButtonSolidPrimaryPointeroverBorderBrush</code>、<code>ButtonSolidPrimaryPressedBackground</code>、<code>ButtonSolidPrimaryPressedBorderBrush</code>、<code>ButtonSolidPrimaryPressedForeground</code>、<code>ButtonSolidSecondaryBackground</code>、<code>ButtonSolidSecondaryBorderBrush</code>、<code>ButtonSolidSecondaryPointeroverBackground</code>、<code>ButtonSolidSecondaryPointeroverBorderBrush</code>、<code>ButtonSolidSecondaryPressedBackground</code>、<code>ButtonSolidSecondaryPressedBorderBrush</code>、<code>ButtonSolidSuccessBackground</code>、<code>ButtonSolidSuccessBorderBrush</code>、<code>ButtonSolidSuccessPointeroverBackground</code>、<code>ButtonSolidSuccessPointeroverBorderBrush</code>、<code>ButtonSolidSuccessPressedBackground</code>、<code>ButtonSolidSuccessPressedBorderBrush</code>、<code>ButtonSolidTertiaryBackground</code>、<code>ButtonSolidTertiaryBorderBrush</code>、<code>ButtonSolidTertiaryPointeroverBackground</code>、<code>ButtonSolidTertiaryPointeroverBorderBrush</code>、<code>ButtonSolidTertiaryPressedBackground</code>、<code>ButtonSolidTertiaryPressedBorderBrush</code>、<code>ButtonSolidWarningBackground</code>、<code>ButtonSolidWarningBorderBrush</code>、<code>ButtonSolidWarningPointeroverBackground</code>、<code>ButtonSolidWarningPointeroverBorderBrush</code>、<code>ButtonSolidWarningPressedBackground</code>、<code>ButtonSolidWarningPressedBorderBrush</code> | <code>AdornerLayerBorder</code>、<code>BaseIconButton</code> |
| <code>Controls/IconButton.axaml</code><br><code>BaseOutlineIconButton</code> | — | — | <code>ButtonDefaultDisabledForeground</code>、<code>ButtonOutlineBackground</code>、<code>ButtonOutlineBorderBrush</code>、<code>ButtonOutlineColorfulPrimaryBorderBrush</code>、<code>ButtonOutlineColorfulPrimaryForeground</code>、<code>ButtonOutlineDangerBorderBrush</code>、<code>ButtonOutlinePointeroverBackground</code>、<code>ButtonOutlinePressedBackground</code>、<code>ButtonOutlineSuccessBorderBrush</code>、<code>ButtonOutlineWarningBorderBrush</code> | <code>BaseIconButton</code> |
| <code>Controls/IconButton.axaml</code><br><code>BaseBorderlessIconButton</code> | — | — | <code>ButtonBorderlessBackground</code>、<code>ButtonBorderlessBorderBrush</code>、<code>ButtonDefaultDisabledForeground</code> | <code>BaseIconButton</code> |
| <code>Controls/IconButton.axaml</code><br><code>{x:Type u:IconButton}</code> | — | — | — | <code>BaseIconButton</code>、<code>IconButtonTemplate</code> |
| <code>Controls/IconButton.axaml</code><br><code>SolidIconButton</code> | — | — | — | <code>BaseSolidIconButton</code>、<code>IconButtonTemplate</code> |
| <code>Controls/IconButton.axaml</code><br><code>OutlineIconButton</code> | — | — | — | <code>BaseOutlineIconButton</code>、<code>IconButtonTemplate</code> |
| <code>Controls/IconButton.axaml</code><br><code>BorderlessIconButton</code> | — | — | — | <code>BaseBorderlessIconButton</code>、<code>IconButtonTemplate</code> |
| <code>Controls/IconDropDownButton.axaml</code><br><code>文件级资源</code> | — | — | <code>IconButtonInnerSpacing</code> | <code>DropDownButtonIconGlyph</code>、<code>InnerPathIcon</code> |
| <code>Controls/IconDropDownButton.axaml</code><br><code>{x:Type u:IconDropDownButton}</code> | — | <code>MinWidth=0</code> | <code>ButtonDefaultPadding</code> | <code>BaseIconButton</code>、<code>IconDropDownButtonTemplate</code> |
| <code>Controls/IconDropDownButton.axaml</code><br><code>SolidIconDropDownButton</code> | — | — | — | <code>BaseSolidIconButton</code>、<code>IconDropDownButtonTemplate</code> |
| <code>Controls/IconDropDownButton.axaml</code><br><code>OutlineIconDropDownButton</code> | — | — | — | <code>BaseOutlineIconButton</code>、<code>IconDropDownButtonTemplate</code> |
| <code>Controls/IconDropDownButton.axaml</code><br><code>BorderlessIconDropDownButton</code> | — | — | — | <code>BaseBorderlessIconButton</code>、<code>IconDropDownButtonTemplate</code> |
| <code>Controls/IconRepeatButton.axaml</code><br><code>{x:Type u:IconRepeatButton}</code> | — | — | — | <code>BaseIconButton</code>、<code>IconButtonTemplate</code> |
| <code>Controls/IconRepeatButton.axaml</code><br><code>SolidIconRepeatButton</code> | — | — | — | <code>BaseSolidIconButton</code>、<code>IconButtonTemplate</code> |
| <code>Controls/IconRepeatButton.axaml</code><br><code>OutlineIconRepeatButton</code> | — | — | — | <code>BaseOutlineIconButton</code>、<code>IconButtonTemplate</code> |
| <code>Controls/IconRepeatButton.axaml</code><br><code>BorderlessIconRepeatButton</code> | — | — | — | <code>BaseBorderlessIconButton</code>、<code>IconButtonTemplate</code> |
| <code>Controls/IconSplitButton.axaml</code><br><code>文件级资源</code> | — | — | <code>SplitButtonSeparatorWidth</code> | <code>InnerPathIcon</code>、<code>SplitButtonIconGlyph</code> |
| <code>Controls/IconSplitButton.axaml</code><br><code>{x:Type u:IconSplitButton}</code> | — | — | — | <code>BaseIconButton</code>、<code>IconSplitButtonTemplate</code>、<code>{x:Type u:IconButton}</code> |
| <code>Controls/IconSplitButton.axaml</code><br><code>SolidIconSplitButton</code> | — | — | <code>ButtonSolidForeground</code>、<code>ButtonSolidPrimaryBackground</code>、<code>ButtonSolidPrimaryBorderBrush</code> | <code>IconSplitButtonTemplate</code>、<code>SolidIconButton</code>、<code>{x:Type u:IconSplitButton}</code> |
| <code>Controls/IconSplitButton.axaml</code><br><code>OutlineIconSplitButton</code> | — | — | — | <code>IconSplitButtonTemplate</code>、<code>OutlineIconButton</code>、<code>{x:Type u:IconSplitButton}</code> |
| <code>Controls/IconSplitButton.axaml</code><br><code>BorderlessIconSplitButton</code> | — | — | — | <code>BorderlessIconButton</code>、<code>IconSplitButtonTemplate</code>、<code>{x:Type u:IconSplitButton}</code> |
| <code>Controls/IconToggleButton.axaml</code><br><code>{x:Type u:IconToggleButton}</code> | — | — | <code>ButtonDefaultDisabledForeground</code>、<code>ButtonOutlineBackground</code>、<code>ButtonOutlineBorderBrush</code>、<code>ButtonOutlineColorfulPrimaryBorderBrush</code>、<code>ButtonOutlineColorfulPrimaryForeground</code>、<code>ButtonOutlineDangerBorderBrush</code>、<code>ButtonOutlinePointeroverBackground</code>、<code>ButtonOutlinePressedBackground</code>、<code>ButtonOutlineSuccessBorderBrush</code>、<code>ButtonOutlineWarningBorderBrush</code>、<code>ButtonSolidColorfulPrimaryBackground</code>、<code>ButtonSolidColorfulPrimaryPointeroverBackground</code>、<code>ButtonSolidColorfulPrimaryPressedBackground</code>、<code>ButtonSolidColorfulTertiaryBackground</code>、<code>ButtonSolidColorfulTertiaryForeground</code>、<code>ButtonSolidColorfulTertiaryPointeroverBackground</code>、<code>ButtonSolidColorfulTertiaryPressedBackground</code>、<code>ButtonSolidDangerBackground</code>、<code>ButtonSolidDangerBorderBrush</code>、<code>ButtonSolidDangerPointeroverBackground</code>、<code>ButtonSolidDangerPointeroverBorderBrush</code>、<code>ButtonSolidDangerPressedBackground</code>、<code>ButtonSolidDangerPressedBorderBrush</code>、<code>ButtonSolidDisabledBackground</code>、<code>ButtonSolidDisabledBorderBrush</code>、<code>ButtonSolidDisabledForeground</code>、<code>ButtonSolidForeground</code>、<code>ButtonSolidPrimaryBackground</code>、<code>ButtonSolidPrimaryBorderBrush</code>、<code>ButtonSolidPrimaryPointeroverBackground</code>、<code>ButtonSolidPrimaryPointeroverBorderBrush</code>、<code>ButtonSolidPrimaryPressedBackground</code>、<code>ButtonSolidPrimaryPressedBorderBrush</code>、<code>ButtonSolidPrimaryPressedForeground</code>、<code>ButtonSolidSecondaryBackground</code>、<code>ButtonSolidSecondaryBorderBrush</code>、<code>ButtonSolidSecondaryPointeroverBackground</code>、<code>ButtonSolidSecondaryPointeroverBorderBrush</code>、<code>ButtonSolidSecondaryPressedBackground</code>、<code>ButtonSolidSecondaryPressedBorderBrush</code>、<code>ButtonSolidSuccessBackground</code>、<code>ButtonSolidSuccessBorderBrush</code>、<code>ButtonSolidSuccessPointeroverBackground</code>、<code>ButtonSolidSuccessPointeroverBorderBrush</code>、<code>ButtonSolidSuccessPressedBackground</code>、<code>ButtonSolidSuccessPressedBorderBrush</code>、<code>ButtonSolidTertiaryBackground</code>、<code>ButtonSolidTertiaryBorderBrush</code>、<code>ButtonSolidTertiaryPointeroverBackground</code>、<code>ButtonSolidTertiaryPointeroverBorderBrush</code>、<code>ButtonSolidTertiaryPressedBackground</code>、<code>ButtonSolidTertiaryPressedBorderBrush</code>、<code>ButtonSolidWarningBackground</code>、<code>ButtonSolidWarningBorderBrush</code>、<code>ButtonSolidWarningPointeroverBackground</code>、<code>ButtonSolidWarningPointeroverBorderBrush</code>、<code>ButtonSolidWarningPressedBackground</code>、<code>ButtonSolidWarningPressedBorderBrush</code>、<code>ToggleButtonPrimaryIndeterminateBorderBrush</code>、<code>ToggleButtonSecondaryIndeterminateBorderBrush</code>、<code>ToggleButtonTertiaryIndeterminateBorderBrush</code> | <code>AdornerLayerBorder</code>、<code>BaseIconButton</code>、<code>IconButtonTemplate</code> |
| <code>Controls/IconToggleSplitButton.axaml</code><br><code>{x:Type u:IconToggleSplitButton}</code> | — | — | <code>ButtonDefaultColorfulPrimaryForeground</code>、<code>ButtonDefaultDangerForeground</code>、<code>ButtonDefaultPrimaryForeground</code>、<code>ButtonDefaultSecondaryForeground</code>、<code>ButtonDefaultSuccessForeground</code>、<code>ButtonDefaultTertiaryForeground</code>、<code>ButtonDefaultWarningForeground</code>、<code>ButtonSolidForeground</code>、<code>ButtonSolidPrimaryBackground</code>、<code>ButtonSolidPrimaryBorderBrush</code> | <code>BaseIconButton</code>、<code>IconSplitButtonTemplate</code>、<code>OutlineIconButton</code>、<code>SolidIconButton</code>、<code>{x:Type u:IconButton}</code> |
| <code>Controls/ImageViewer.axaml</code><br><code>{x:Type u:ImageViewer}</code> | <code>SemiGrey1</code> | — | — | — |
| <code>Controls/IPv4Box.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code> | — | — |
| <code>Controls/IPv4Box.axaml</code><br><code>{x:Type u:IPv4Box}</code> | — | <code>Margin=0,4</code>、<code>MinWidth=8</code> | <code>TextBoxBorderThickness</code>、<code>TextBoxDefaultBackground</code>、<code>TextBoxDefaultBorderBrush</code>、<code>TextBoxDefaultCornerRadius</code>、<code>TextBoxDefaultHeight</code>、<code>TextBoxDisabledBackground</code>、<code>TextBoxDisabledBorderBrush</code>、<code>TextBoxDisabledForeground</code>、<code>TextBoxFocusBorderBrush</code>、<code>TextBoxPointeroverBackground</code>、<code>TextBoxPointeroverBorderBrush</code>、<code>TextBoxSelectionBackground</code>、<code>TextBoxSelectionForeground</code>、<code>TextBoxTextCaretBrush</code> | <code>IPv4BoxMenuFlyout</code>、<code>IPv4BoxPressedBackground</code> |
| <code>Controls/KeyGestureInput.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=0 16 0 0</code>、<code>Margin=20</code>、<code>Width=300</code> | — | — |
| <code>Controls/KeyGestureInput.axaml</code><br><code>{x:Type u:KeyGestureInput}</code> | — | <code>Padding=8 0</code>、<code>Spacing=4</code> | <code>TextBoxBorderThickness</code>、<code>TextBoxDefaultBackground</code>、<code>TextBoxDefaultBorderBrush</code>、<code>TextBoxDefaultCornerRadius</code>、<code>TextBoxDefaultHeight</code>、<code>TextBoxDisabledBackground</code>、<code>TextBoxDisabledBorderBrush</code>、<code>TextBoxDisabledForeground</code>、<code>TextBoxFocusBorderBrush</code>、<code>TextBoxInnerForeground</code>、<code>TextBoxLargeHeight</code>、<code>TextBoxPlaceholderForeground</code>、<code>TextBoxPointeroverBackground</code>、<code>TextBoxPointeroverBorderBrush</code>、<code>TextBoxPressedBackground</code>、<code>TextBoxSmallHeight</code> | <code>IconButtonClearData</code>、<code>InnerIconButton</code>、<code>STRING_KEY_GESTURE_INPUT_PLACEHOLDER</code>、<code>STRING_KEY_GESTURE_INPUT_PLACEHOLDER_FOCUSED</code>、<code>TagLabel</code> |
| <code>Controls/Loading.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code> | — | — |
| <code>Controls/Loading.axaml</code><br><code>{x:Type u:LoadingIcon}</code> | — | <code>Angle=50</code>、<code>Color=Transparent</code>、<code>Cue=0%</code>、<code>Cue=100%</code>、<code>Duration=0:0:0.6</code>、<code>Height=14</code>、<code>Height=20</code>、<code>Height=32</code>、<code>Offset=0.4</code>、<code>Offset=0.8</code>、<code>Offset=1.0</code>、<code>RotateTransform.Angle=0.0</code>、<code>RotateTransform.Angle=360.0</code>、<code>StartAngle=0</code>、<code>StrokeThickness=2</code>、<code>StrokeThickness=3</code>、<code>StrokeThickness=5</code>、<code>SweepAngle=300</code>、<code>Width=14</code>、<code>Width=20</code>、<code>Width=32</code> | <code>LoadingIconForeground</code> | — |
| <code>Controls/Loading.axaml</code><br><code>{x:Type u:Loading}</code> | — | — | <code>LoadingMaskBackground</code> | — |
| <code>Controls/Loading.axaml</code><br><code>{x:Type u:LoadingContainer}</code> | — | <code>Effect=blur(5)</code> | <code>LoadingMaskBackground</code>、<code>TextBlockDefaultForeground</code> | — |
| <code>Controls/MarkdownLine.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code> | — | — |
| <code>Controls/MarkdownLine.axaml</code><br><code>{x:Type u:MarkdownLine}</code> | — | — | <code>CodeFontFamily</code>、<code>TextBlockCodeBackground</code>、<code>TextBlockDefaultForeground</code>、<code>TextBlockFontSize</code>、<code>TextBlockSelectionBackground</code>、<code>TextBlockSelectionForeground</code> | — |
| <code>Controls/Marquee.axaml</code><br><code>{x:Type u:Marquee}</code> | — | — | — | — |
| <code>Controls/MessageBox.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code> | — | — |
| <code>Controls/MessageBox.axaml</code><br><code>{x:Type u:MessageBoxWindow}</code> | — | <code>Background=Transparent</code>、<code>ExtendClientAreaTitleBarHeightHint=1</code>、<code>FontSize=16</code>、<code>Margin=0,0,8,0</code>、<code>Margin=24,0,24,24</code>、<code>Margin=24,24,24,0</code>、<code>MaxHeight=300</code>、<code>Padding=48 24</code>、<code>Spacing=8</code> | <code>DefaultFontFamily</code>、<code>DefaultFontSize</code>、<code>DialogErrorIconForeground</code>、<code>DialogErrorIconGlyph</code>、<code>DialogExclamationIconForeground</code>、<code>DialogInfoIconForeground</code>、<code>DialogInformationIconGlyph</code>、<code>DialogQuestionIconForeground</code>、<code>DialogQuestionIconGlyph</code>、<code>DialogSuccessIconForeground</code>、<code>DialogSuccessIconGlyph</code>、<code>DialogWarningIconForeground</code>、<code>DialogWarningIconGlyph</code>、<code>MessageBoxBackground</code>、<code>MessageBoxWindowContentMaxWidth</code>、<code>TextBlockTitleFontWeight</code>、<code>WindowDefaultBackground</code>、<code>WindowDefaultForeground</code> | <code>CloseButton</code>、<code>InnerPathIcon</code>、<code>STRING_MENU_DIALOG_CANCEL</code>、<code>STRING_MENU_DIALOG_NO</code>、<code>STRING_MENU_DIALOG_OK</code>、<code>STRING_MENU_DIALOG_YES</code>、<code>SolidButton</code> |
| <code>Controls/MessageBox.axaml</code><br><code>{x:Type u:MessageBoxControl}</code> | — | <code>Background=Transparent</code>、<code>CornerRadius=6</code>、<code>FontSize=16</code>、<code>Margin=0,24,0,0</code>、<code>Margin=0,24,24,0</code>、<code>Margin=24 24 0 0</code>、<code>Margin=24,0,24,24</code>、<code>Margin=24,24,8,0</code>、<code>MaxHeight=300</code>、<code>Padding=0</code>、<code>Padding=48 24</code>、<code>Spacing=8</code> | <code>DialogErrorIconForeground</code>、<code>DialogErrorIconGlyph</code>、<code>DialogExclamationIconForeground</code>、<code>DialogInfoIconForeground</code>、<code>DialogInformationIconGlyph</code>、<code>DialogQuestionIconForeground</code>、<code>DialogQuestionIconGlyph</code>、<code>DialogSuccessIconForeground</code>、<code>DialogSuccessIconGlyph</code>、<code>DialogWarningIconForeground</code>、<code>DialogWarningIconGlyph</code>、<code>MessageBoxBackground</code>、<code>MessageBoxWindowContentMaxWidth</code>、<code>TextBlockTitleFontWeight</code> | <code>CardBorder</code>、<code>InnerPathIcon</code>、<code>OverlayCloseButton</code>、<code>STRING_MENU_DIALOG_CANCEL</code>、<code>STRING_MENU_DIALOG_CLOSE</code>、<code>STRING_MENU_DIALOG_NO</code>、<code>STRING_MENU_DIALOG_OK</code>、<code>STRING_MENU_DIALOG_YES</code>、<code>SemiIconClose</code>、<code>SolidButton</code> |
| <code>Controls/MultiAutoCompleteBox.axaml</code><br><code>{x:Type u:MultiAutoCompleteBox}</code> | — | <code>Margin=8,0</code>、<code>Margin=8,0,0,0</code>、<code>MinHeight=30</code>、<code>MinWidth=24</code> | <code>AutoCompleteBoxDefaultHeight</code>、<code>AutoCompleteBoxPopupBackground</code>、<code>AutoCompleteBoxPopupBorderBrush</code>、<code>AutoCompleteBoxPopupBorderThickness</code>、<code>AutoCompleteBoxPopupBoxShadow</code>、<code>AutoCompleteBoxPopupCornerRadius</code>、<code>AutoCompleteBoxPopupMargin</code>、<code>AutoCompleteBoxPopupPadding</code>、<code>AutoCompleteMaxDropdownHeight</code>、<code>TextBoxDefaultBackground</code>、<code>TextBoxDefaultBorderBrush</code>、<code>TextBoxDefaultCornerRadius</code>、<code>TextBoxInnerForeground</code> | <code>TagInputTextBoxTheme</code> |
| <code>Controls/MultiComboBox.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Height=300</code>、<code>Width=300</code> | — | — |
| <code>Controls/MultiComboBox.axaml</code><br><code>{x:Type u:MultiComboBox}</code> | — | <code>Background=Transparent</code>、<code>BorderBrush=Transparent</code>、<code>BorderThickness=1</code>、<code>Margin=8,0</code>、<code>MaxDropDownHeight=300</code>、<code>MaxSelectionBoxHeight=270</code>、<code>MinHeight=32</code>、<code>Opacity=0.3</code>、<code>Padding=12 4</code> | <code>ComboBoxDisabledForeground</code>、<code>ComboBoxIconDefaultForeground</code>、<code>ComboBoxIconDisabledForeground</code>、<code>ComboBoxIconFocusForeground</code>、<code>ComboBoxIconPointeroverForeground</code>、<code>ComboBoxIconPressedForeground</code>、<code>ComboBoxIconWidth</code>、<code>ComboBoxLargeHeight</code>、<code>ComboBoxPopupBackground</code>、<code>ComboBoxPopupBorderBrush</code>、<code>ComboBoxPopupBorderMargin</code>、<code>ComboBoxPopupBorderPadding</code>、<code>ComboBoxPopupBorderThickness</code>、<code>ComboBoxPopupBoxCornerRadius</code>、<code>ComboBoxPopupBoxShadow</code>、<code>ComboBoxSelectorBackground</code>、<code>ComboBoxSelectorBorderBrush</code>、<code>ComboBoxSelectorCornerRadius</code>、<code>ComboBoxSelectorDisabledBackground</code>、<code>ComboBoxSelectorFocusBackground</code>、<code>ComboBoxSelectorFocusBorderBrush</code>、<code>ComboBoxSelectorPointeroverBackground</code>、<code>ComboBoxSelectorPointeroverBorderBrush</code>、<code>ComboBoxSelectorPressedBackground</code>、<code>ComboBoxSelectorPressedBorderBrush</code>、<code>ComboBoxSmallHeight</code>、<code>DataValidationErrorsBackground</code>、<code>DataValidationErrorsPointeroverBackground</code>、<code>DataValidationErrorsPressedBackground</code>、<code>DataValidationErrorsSelectedBackground</code>、<code>DataValidationErrorsSelectedBorderBrush</code>、<code>TextBoxInnerForeground</code>、<code>TextBoxPlaceholderForeground</code> | <code>ComboBoxDropdownContentMargin</code>、<code>ComboBoxIcon</code>、<code>IconButtonClearData</code>、<code>InnerIconButton</code>、<code>InnerPathIcon</code> |
| <code>Controls/MultiComboBox.axaml</code><br><code>{x:Type u:MultiComboBoxItem}</code> | — | <code>Margin=0 0 8 0</code>、<code>MinHeight=32</code>、<code>Opacity=0</code>、<code>Opacity=1</code>、<code>Padding=12 8</code> | <code>CheckBoxBoxGlyphHeight</code>、<code>CheckBoxBoxGlyphWidth</code>、<code>ComboBoxItemBackground</code>、<code>ComboBoxItemPointeroverBackground</code>、<code>ComboBoxItemPointeroverForeground</code>、<code>ComboBoxItemPressedBackground</code>、<code>ComboBoxItemPressedForeground</code>、<code>ListBoxItemDisabledBackground</code>、<code>ListBoxItemDisabledForeground</code>、<code>ListBoxItemSelectedDisabledBackground</code> | <code>InnerPathIcon</code>、<code>SemiIconTick</code> |
| <code>Controls/MultiComboBox.axaml</code><br><code>{x:Type u:MultiComboBoxSelectedItemList}</code> | — | — | — | — |
| <code>Controls/NavMenu.axaml</code><br><code>文件级资源</code> | — | <code>Background=Transparent</code>、<code>CornerRadius=4</code>、<code>Delay=0.1</code>、<code>Duration=0.15</code>、<code>Duration=0.2</code>、<code>Duration=0.25</code>、<code>Margin=0,4,0,0</code>、<code>Margin=4,0, 8 0</code>、<code>MinHeight=32</code>、<code>Opacity=1</code>、<code>Padding=0,8, 8, 8</code>、<code>Padding=8</code>、<code>RenderTransformOrigin=0.5,0</code> | <code>MenuFlyoutBackground</code>、<code>MenuFlyoutBorderBoxShadow</code>、<code>MenuFlyoutBorderBrush</code>、<code>MenuFlyoutBorderThickness</code>、<code>MenuFlyoutCornerRadius</code>、<code>MenuFlyoutPadding</code>、<code>NavigationMenuItemExpandIconForeground</code>、<code>NavigationMenuItemExpandIconGlyph</code>、<code>NavigationMenuItemFlyoutMargin</code> | <code>InnerPathIcon</code> |
| <code>Controls/NavMenu.axaml</code><br><code>{x:Type u:NavMenu}</code> | — | <code>SubMenuIndent=24</code> | — | <code>NavMenuWidthAnimationGenerator</code> |
| <code>Controls/NavMenu.axaml</code><br><code>{x:Type u:NavMenuItem}</code> | — | <code>Background=Transparent</code>、<code>Height=0</code>、<code>LayoutTransform=scale(1,0.001)</code>、<code>Margin=0 8</code>、<code>Opacity=0</code>、<code>Opacity=0.0</code>、<code>RenderTransform=rotate(180deg)</code>、<code>RenderTransform=rotate(90deg)</code>、<code>ToolTip.ShowDelay=0</code>、<code>Width=12</code> | <code>ListBoxItemPointeroverBackground</code>、<code>ListBoxItemPointeroverForeground</code>、<code>ListBoxItemSelectedBackground</code>、<code>ListBoxItemSelectedForeground</code>、<code>ListBoxItemSelectedPointeroverBackground</code>、<code>NavigationMenuItemSeparatorBorderForeground</code>、<code>NavigationMenuSeparatorBorderHeight</code>、<code>NavigationMenuSeparatorBorderMargin</code>、<code>NavigationMenuSeparatorHeaderFontSize</code>、<code>NavigationMenuSeparatorHeaderMargin</code>、<code>NavigationMenuSeparatorMargin</code>、<code>TextBlockQuaternaryForeground</code> | <code>DefaultNavMenuItemTemplate</code> |
| <code>Controls/Notification.axaml</code><br><code>{x:Type u:WindowNotificationManager}</code> | — | <code>Margin=0</code> | — | — |
| <code>Controls/Notification.axaml</code><br><code>{x:Type u:NotificationCard}</code> | — | <code>Cue=0%</code>、<code>Cue=100%</code>、<code>Cue=70%</code>、<code>Duration=0:0:0.15</code>、<code>Duration=0:0:0.3</code>、<code>KeySpline=0.62,0.63,0,1.13</code>、<code>Opacity=0</code>、<code>Opacity=1</code>、<code>ScaleTransform.ScaleY=0</code>、<code>ScaleTransform.ScaleY=1</code>、<code>TranslateTransform.X=-500</code>、<code>TranslateTransform.X=0</code>、<code>TranslateTransform.X=500</code>、<code>TranslateTransform.Y=-100</code>、<code>TranslateTransform.Y=0</code>、<code>TranslateTransform.Y=100</code> | <code>NotificationCardBackground</code>、<code>NotificationCardBorderThickness</code>、<code>NotificationCardBoxShadows</code>、<code>NotificationCardCornerRadius</code>、<code>NotificationCardErrorIconForeground</code>、<code>NotificationCardIconMargin</code>、<code>NotificationCardInformationIconForeground</code>、<code>NotificationCardLightBackground</code>、<code>NotificationCardLightErrorBackground</code>、<code>NotificationCardLightErrorBorderBrush</code>、<code>NotificationCardLightInformationBackground</code>、<code>NotificationCardLightInformationBorderBrush</code>、<code>NotificationCardLightSuccessBackground</code>、<code>NotificationCardLightSuccessBorderBrush</code>、<code>NotificationCardLightWarningBackground</code>、<code>NotificationCardLightWarningBorderBrush</code>、<code>NotificationCardMargin</code>、<code>NotificationCardMessageFontSize</code>、<code>NotificationCardMessageFontWeight</code>、<code>NotificationCardMessageForeground</code>、<code>NotificationCardMinWidth</code>、<code>NotificationCardPadding</code>、<code>NotificationCardSuccessIconForeground</code>、<code>NotificationCardTitleFontSize</code>、<code>NotificationCardTitleFontWeight</code>、<code>NotificationCardTitleForeground</code>、<code>NotificationCardTitleSpacing</code>、<code>NotificationCardWarningIconForeground</code> | <code>InnerPathIcon</code>、<code>NotificationCardErrorIconPathData</code>、<code>NotificationCardInformationIconPathData</code>、<code>NotificationCardSuccessIconPathData</code>、<code>NotificationCardWarningIconPathData</code>、<code>OverlayCloseButton</code> |
| <code>Controls/NumberDisplayer.axaml</code><br><code>{x:Type u:NumberDisplayerBase}</code> | — | <code>Duration=0:0:0.2</code> | — | — |
| <code>Controls/NumericUpDown.axaml</code><br><code>{x:Type u:NumericUpDown}</code> | — | <code>Background=Transparent</code>、<code>CornerRadius=0</code>、<code>Margin=0,0,8,0</code>、<code>MinWidth=0</code> | <code>NumericUpDownCornerRadius</code>、<code>NumericUpDownDefaultHeight</code>、<code>NumericUpDownLargeHeight</code>、<code>NumericUpDownSmallHeight</code>、<code>TextBoxPlaceholderForeground</code> | <code>IconButtonClearData</code>、<code>InnerIconButton</code>、<code>NonErrorTextBox</code>、<code>SplitButtonSpinner</code> |
| <code>Controls/NumPad.axaml</code><br><code>{x:Type u:NumPad}</code> | — | <code>FontWeight=Regular</code>、<code>Height=54</code>、<code>Margin=1</code>、<code>MinHeight=54</code>、<code>MinWidth=54</code>、<code>Padding=0</code>、<code>Width=54</code> | — | — |
| <code>Controls/NumPad.axaml</code><br><code>{x:Type u:NumPadButton}</code> | — | <code>CornerRadius=3</code> | <code>ButtonDefaultBackground</code>、<code>ButtonDefaultPointeroverBackground</code>、<code>ButtonDefaultPressedBackground</code> | — |
| <code>Controls/Pagination.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code> | — | — |
| <code>Controls/Pagination.axaml</code><br><code>{x:Type u:Pagination}</code> | — | <code>Margin=4,0</code>、<code>Width=50</code> | <code>PaginationBackwardGlyph</code>、<code>PaginationButtonIconForeground</code>、<code>PaginationForwardGlyph</code> | <code>InnerPathIcon</code>、<code>STRING_PAGINATION_JUMP_TO</code>、<code>STRING_PAGINATION_PAGE</code> |
| <code>Controls/Pagination.axaml</code><br><code>TinyPagination</code> | — | <code>Margin=8,0</code> | <code>PaginationBackwardGlyph</code>、<code>PaginationButtonIconForeground</code>、<code>PaginationForwardGlyph</code> | <code>InnerPathIcon</code> |
| <code>Controls/Pagination.axaml</code><br><code>{x:Type u:PaginationButton}</code> | — | <code>BorderBrush=Transparent</code>、<code>BorderThickness=1</code>、<code>CornerRadius=3</code>、<code>MinHeight=32</code>、<code>MinWidth=32</code>、<code>Padding=4</code> | <code>PaginationButtonDefaultBackground</code>、<code>PaginationButtonDefaultForeground</code>、<code>PaginationButtonIconForeground</code>、<code>PaginationButtonPointeroverBackground</code>、<code>PaginationButtonPressedBackground</code>、<code>PaginationButtonSelectedBackground</code>、<code>PaginationButtonSelectedForeground</code>、<code>PaginationFastBackwardGlyph</code>、<code>PaginationFastForwardGlyph</code>、<code>PaginationMoreGlyph</code>、<code>TextBlockTitleFontWeight</code> | <code>InnerPathIcon</code> |
| <code>Controls/PathPicker.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code>、<code>Width=300</code> | — | — |
| <code>Controls/PathPicker.axaml</code><br><code>{x:Type u:PathPicker}</code> | — | <code>CornerRadius=3</code>、<code>Margin=0 0 0 1</code>、<code>Margin=1 0 0 0</code> | — | — |
| <code>Controls/PathPicker.axaml</code><br><code>ButtonPathPicker</code> | — | — | — | — |
| <code>Controls/PathPicker.axaml</code><br><code>ListPathPicker</code> | — | <code>CornerRadius=3</code> | — | <code>INTERNAL_PathPickerExpander</code> |
| <code>Controls/PathPicker.axaml</code><br><code>INTERNAL_PathPickerExpander</code> | — | <code>Duration=0.1</code>、<code>Margin=1,0,0,0</code>、<code>RenderTransform=rotate(180deg)</code> | <code>ExpanderContentForeground</code> | <code>ExpanderContentMargin</code>、<code>ExpanderIcon</code>、<code>INTERNAL_PathPickerExpanderHeaderToggleButtonTheme</code>、<code>InnerPathIcon</code>、<code>ToggleButtonDefaultBackground</code> |
| <code>Controls/PathPicker.axaml</code><br><code>INTERNAL_PathPickerExpanderHeaderToggleButtonTheme</code> | — | — | <code>ButtonDefaultPadding</code> | — |
| <code>Controls/PinCode.axaml</code><br><code>{x:Type u:PinCodeItem}</code> | — | — | <code>DataValidationErrorsSelectedBackground</code>、<code>DataValidationErrorsSelectedBorderBrush</code>、<code>TextBoxBorderThickness</code>、<code>TextBoxDefaultBackground</code>、<code>TextBoxDefaultBorderBrush</code>、<code>TextBoxDefaultCornerRadius</code>、<code>TextBoxDefaultHeight</code>、<code>TextBoxFocusBorderBrush</code>、<code>TextBoxLargeHeight</code>、<code>TextBoxPointeroverBackground</code>、<code>TextBoxSmallHeight</code> | — |
| <code>Controls/PinCode.axaml</code><br><code>{x:Type u:PinCodeCollection}</code> | — | — | — | — |
| <code>Controls/PinCode.axaml</code><br><code>{x:Type u:PinCode}</code> | — | — | — | — |
| <code>Controls/PinCode.axaml</code><br><code>u:PinCodeItem</code> | — | — | — | <code>{x:Type u:PinCodeItem}</code> |
| <code>Controls/PopConfirm.axaml</code><br><code>{x:Type u:PopConfirm}</code> | — | <code>Margin=0 25 0 0</code>、<code>Spacing=8</code> | <code>BannerErrorBorderBrush</code>、<code>BannerErrorIconGeometry</code>、<code>BannerInformationBorderBrush</code>、<code>BannerInformationIconGeometry</code>、<code>BannerSuccessBorderBrush</code>、<code>BannerSuccessIconGeometry</code>、<code>BannerWarningBorderBrush</code>、<code>BannerWarningIconGeometry</code>、<code>PopConfirmBackground</code>、<code>PopConfirmBorderBoxShadows</code>、<code>PopConfirmBorderBrush</code>、<code>PopConfirmBorderCornerRadius</code>、<code>PopConfirmBorderMargin</code>、<code>PopConfirmBorderMaxWidth</code>、<code>PopConfirmBorderPadding</code>、<code>PopConfirmBorderThickness</code>、<code>PopConfirmContentForeground</code>、<code>PopConfirmIconMargin</code>、<code>PopConfirmTitleFontSize</code>、<code>PopConfirmTitleFontWeight</code> | <code>InnerPathIcon</code>、<code>OverlayCloseButton</code>、<code>STRING_MENU_DIALOG_CANCEL</code>、<code>STRING_MENU_DIALOG_OK</code>、<code>SolidButton</code> |
| <code>Controls/QrCode.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Foreground=White</code>、<code>Height=300</code>、<code>Width=300</code> | — | — |
| <code>Controls/QrCode.axaml</code><br><code>{x:Type u:QRCode}</code> | — | — | <code>QrCodeForeground</code> | — |
| <code>Controls/RangeSlider.axaml</code><br><code>{x:Type u:RangeSlider}</code> | — | <code>Background=Transparent</code>、<code>CornerRadius=100</code>、<code>Height=16</code>、<code>Margin=0,0,0,4</code>、<code>Margin=0,0,4,0</code>、<code>Margin=0,4,0,0</code>、<code>Margin=4,0,0,0</code>、<code>TrackWidth=4</code>、<code>Width=16</code> | <code>DataValidationErrorsSelectedBorderBrush</code>、<code>SliderThumbDisabledBorderBrush</code>、<code>SliderTickForeground</code>、<code>SliderTickHorizontalHeight</code>、<code>SliderTickVerticalWidth</code>、<code>SliderTrackBackground</code>、<code>SliderTrackDisabledBackground</code>、<code>SliderTrackDisabledForeground</code>、<code>SliderTrackForeground</code> | <code>SliderContainerBackground</code>、<code>SliderThumbTheme</code> |
| <code>Controls/Rating.axaml</code><br><code>{x:Type u:RatingCharacter}</code> | — | <code>RenderTransform=scale(1.1)</code> | <code>RatingCharacterBackground</code>、<code>RatingCharacterMargin</code>、<code>RatingStarIconGlyph</code> | — |
| <code>Controls/Rating.axaml</code><br><code>{x:Type u:Rating}</code> | — | — | <code>RatingCharacterForeground</code>、<code>RatingDefaultSize</code>、<code>RatingSmallSize</code>、<code>RatingStarIconGlyph</code> | — |
| <code>Controls/Resizer.axaml</code><br><code>{x:Type u:WindowResizerThumb}</code> | — | <code>Background=Transparent</code> | — | — |
| <code>Controls/Resizer.axaml</code><br><code>{x:Type u:DialogResizerThumb}</code> | — | <code>Background=Transparent</code> | — | — |
| <code>Controls/Resizer.axaml</code><br><code>{x:Type u:DialogResizer}</code> | — | — | <code>ResizerThumbHeight</code>、<code>ResizerThumbWidth</code> | — |
| <code>Controls/Resizer.axaml</code><br><code>{x:Type u:WindowResizer}</code> | — | — | <code>ResizerThumbHeight</code>、<code>ResizerThumbWidth</code> | — |
| <code>Controls/ScrollToButton.axaml</code><br><code>{x:Type u:ScrollToButton}</code> | — | <code>Margin=0, 0, 16, 16</code>、<code>Margin=8</code>、<code>RenderTransform=rotate(180deg)</code>、<code>RenderTransform=rotate(270deg)</code>、<code>RenderTransform=rotate(90deg)</code> | <code>ButtonCornerRadius</code>、<code>ButtonDefaultBackground</code>、<code>ButtonDefaultPointeroverBackground</code>、<code>ButtonDefaultPointeroverBorderBrush</code>、<code>ButtonDefaultPressedBackground</code>、<code>ButtonDefaultPressedBorderBrush</code>、<code>ButtonDefaultPrimaryForeground</code>、<code>ScrollToButtonIconGlyph</code> | <code>InnerPathIcon</code> |
| <code>Controls/ScrollToButton.axaml</code><br><code>PrimaryScrollToButton</code> | — | <code>Margin=0, 0, 16, 16</code>、<code>Margin=8</code>、<code>RenderTransform=rotate(180deg)</code>、<code>RenderTransform=rotate(270deg)</code>、<code>RenderTransform=rotate(90deg)</code> | <code>ButtonCornerRadius</code>、<code>ButtonSolidForeground</code>、<code>ButtonSolidPrimaryBackground</code>、<code>ButtonSolidPrimaryPointeroverBackground</code>、<code>ButtonSolidPrimaryPointeroverBorderBrush</code>、<code>ButtonSolidPrimaryPressedBackground</code>、<code>ButtonSolidPrimaryPressedBorderBrush</code>、<code>ScrollToButtonIconGlyph</code> | <code>InnerPathIcon</code> |
| <code>Controls/SelectionList.axaml</code><br><code>{x:Type u:SelectionList}</code> | — | <code>Background=Transparent</code>、<code>Margin=2</code> | <code>SelectionListIndicatorBackground</code> | <code>CardBorder</code> |
| <code>Controls/SelectionList.axaml</code><br><code>{x:Type u:SelectionListItem}</code> | — | <code>Background=Transparent</code>、<code>Padding=8</code> | <code>TextBlockTitleFontWeight</code> | — |
| <code>Controls/SettingsCard.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code>、<code>Margin=52,16</code>、<code>Spacing=16</code>、<code>Spacing=6</code>、<code>Width=420</code> | — | <code>SemiIconBell</code>、<code>SemiIconGithubLogo</code>、<code>SemiIconSemiLogo</code>、<code>Test</code> |
| <code>Controls/SettingsCard.axaml</code><br><code>{x:Type u:SettingsCardGroup}</code> | <code>SemiColorText1</code>、<code>SemiFontWeightBold</code>、<code>SemiSpacingExtraTight</code>、<code>SemiSpacingTight</code> | <code>FontSize=12</code> | — | — |
| <code>Controls/SettingsCard.axaml</code><br><code>{x:Type u:SettingsCard}</code> | <code>SemiBorderRadiusMedium</code>、<code>SemiColorBackground1</code>、<code>SemiColorBorder</code>、<code>SemiColorFill0</code>、<code>SemiColorFill1</code>、<code>SemiColorText0</code>、<code>SemiColorText2</code>、<code>SemiColorText3</code> | <code>Background=Transparent</code>、<code>BorderThickness=0</code>、<code>BorderThickness=0,1,0,0</code>、<code>BorderThickness=1</code>、<code>CornerRadius=0</code>、<code>Duration=0.25</code>、<code>FontSize=12</code>、<code>Height=20</code>、<code>Margin=0,0,12,0</code>、<code>Margin=0,0,16,0</code>、<code>MinHeight=44</code>、<code>Opacity=0.55</code>、<code>Padding=16,10</code>、<code>RenderTransform=rotate(-180deg)</code>、<code>RenderTransformOrigin=50%,50%</code>、<code>Spacing=12</code>、<code>Spacing=2</code>、<code>Spacing=8</code>、<code>Width=20</code> | — | <code>InnerPathIcon</code>、<code>SemiIconChevronDown</code>、<code>SemiIconChevronRight</code> |
| <code>Controls/Shimmer.axaml</code><br><code>{x:Type u:ShimmerText}</code> | — | — | <code>ShimmerBaseColor</code>、<code>ShimmerHighlightColor</code> | — |
| <code>Controls/Shimmer.axaml</code><br><code>{x:Type u:ShimmerSelectableText}</code> | — | — | <code>SelectableTextBlockContextFlyout</code>、<code>ShimmerBaseColor</code>、<code>ShimmerHighlightColor</code>、<code>TextBlockFontSize</code>、<code>TextBlockSelectionBackground</code>、<code>TextBlockSelectionForeground</code> | — |
| <code>Controls/Skeleton.axaml</code><br><code>{x:Type u:Skeleton}</code> | — | <code>Background=Transparent</code> | <code>SkeletonDefaultBackground</code> | — |
| <code>Controls/SplashWindow.axaml</code><br><code>{x:Type u:SplashWindow}</code> | — | <code>ExtendClientAreaTitleBarHeightHint=0</code> | — | <code>{x:Type Window}</code> |
| <code>Controls/TagInput.axaml</code><br><code>{x:Type u:TagInput}</code> | — | <code>MinHeight=24</code>、<code>MinHeight=30</code>、<code>TrailingWrapWidth=24</code> | <code>TextBoxBorderThickness</code>、<code>TextBoxContentPadding</code>、<code>TextBoxDefaultBackground</code>、<code>TextBoxDefaultBorderBrush</code>、<code>TextBoxDefaultCornerRadius</code>、<code>TextBoxDefaultHeight</code>、<code>TextBoxFocusBorderBrush</code>、<code>TextBoxPlaceholderForeground</code>、<code>TextBoxPointeroverBackground</code>、<code>TextBoxPointeroverBorderBrush</code> | <code>TagInputTextBoxTheme</code> |
| <code>Controls/TagInput.axaml</code><br><code>TagInputTextBoxTheme</code> | — | — | <code>TextBoxDefaultBackground</code>、<code>TextBoxDefaultBorderBrush</code>、<code>TextBoxForeground</code>、<code>TextBoxSelectionBackground</code>、<code>TextBoxSelectionForeground</code>、<code>TextBoxTextCaretBrush</code> | — |
| <code>Controls/TagInput.axaml</code><br><code>{x:Type u:ClosableTag}</code> | — | <code>BorderThickness=1</code>、<code>CornerRadius=3</code>、<code>FontSize=12</code>、<code>Height=12</code>、<code>Margin=1</code>、<code>Margin=4,0,0,0</code>、<code>Padding=8,4,4,4</code>、<code>Width=12</code> | <code>ClosableTagBackground</code>、<code>ClosableTagBorder</code>、<code>ClosableTagCloseButtonForeground</code>、<code>ClosableTagCloseButtonPointeroverForeground</code>、<code>ClosableTagCloseButtonPressedForeground</code>、<code>ClosableTagCloseIconGlyph</code>、<code>ClosableTagForeground</code> | <code>InnerIconButton</code> |
| <code>Controls/ThemeSelector.axaml</code><br><code>{x:Type u:ThemeToggleButton}</code> | — | — | <code>ThemeSelectorButtonDarkGlyph</code>、<code>ThemeSelectorButtonDefaultGlyph</code>、<code>ThemeSelectorButtonLightGlyph</code> | <code>BorderlessIconButton</code>、<code>STRING_THEME_TOGGLE_DARK</code>、<code>STRING_THEME_TOGGLE_LIGHT</code>、<code>STRING_THEME_TOGGLE_SYSTEM</code> |
| <code>Controls/TimeBox.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Margin=20</code> | — | — |
| <code>Controls/TimeBox.axaml</code><br><code>{x:Type u:TimeBox}</code> | — | <code>Background=Transparent</code>、<code>BorderBrush=Transparent</code>、<code>BorderThickness=0</code>、<code>Margin=0,4</code>、<code>MinWidth=8</code> | <code>TextBoxBorderThickness</code>、<code>TextBoxDefaultBackground</code>、<code>TextBoxDefaultBorderBrush</code>、<code>TextBoxDefaultCornerRadius</code>、<code>TextBoxDefaultHeight</code>、<code>TextBoxDisabledBackground</code>、<code>TextBoxDisabledBorderBrush</code>、<code>TextBoxDisabledForeground</code>、<code>TextBoxFocusBorderBrush</code>、<code>TextBoxSelectionBackground</code>、<code>TextBoxSelectionForeground</code>、<code>TextBoxTextCaretBrush</code> | — |
| <code>Controls/Timeline.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Spacing=20</code>、<code>Width=100</code> | — | — |
| <code>Controls/Timeline.axaml</code><br><code>{x:Type u:Timeline}</code> | — | — | — | — |
| <code>Controls/Timeline.axaml</code><br><code>{x:Type u:TimelineItem}</code> | — | <code>Fill=Gray</code>、<code>Fill=Transparent</code>、<code>FontSize=12</code>、<code>FontSize=14</code>、<code>Height=12</code>、<code>Margin=8</code>、<code>Margin=8 2 8 12</code>、<code>Margin=8,2</code>、<code>Margin=8,4</code>、<code>TextElement.FontSize=12</code>、<code>Width=12</code>、<code>Width=2</code> | <code>TextBlockTertiaryForeground</code>、<code>TimelineDefaultDotFill</code>、<code>TimelineErrorDotFill</code>、<code>TimelineHeaderForeground</code>、<code>TimelineLineBrush</code>、<code>TimelineOngoingDotFill</code>、<code>TimelineSuccessDotFill</code>、<code>TimelineWarningDotFill</code> | <code>FormatConverter</code> |
| <code>Controls/TimePicker.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Height=300</code> | — | — |
| <code>Controls/TimePicker.axaml</code><br><code>{x:Type u:TimePickerPresenter}</code> | — | <code>ItemHeight=32</code>、<code>Margin=0,8</code>、<code>MaxHeight=300</code>、<code>MinWidth=64</code>、<code>Width=0.5</code> | <code>DateTimePickerSeparatorBackground</code> | <code>DateTimePickerItem</code> |
| <code>Controls/TimePicker.axaml</code><br><code>{x:Type u:TimePickerBase}</code> | — | <code>Background=Transparent</code>、<code>BorderBrush=Transparent</code>、<code>CornerRadius=6</code>、<code>Margin=8</code>、<code>Margin=8,0</code>、<code>Margin=8,0,8,8</code>、<code>Margin=8,8,8,0</code>、<code>MinHeight=32</code> | <code>CalendarDatePickerDisabledBackground</code>、<code>CalendarDatePickerDisabledIconForeground</code>、<code>CalendarDatePickerFocusBorderBrush</code>、<code>CalendarDatePickerPointeroverBackground</code>、<code>ComboBoxPopupBackground</code>、<code>ComboBoxPopupBorderBrush</code>、<code>ComboBoxPopupBorderMargin</code>、<code>ComboBoxPopupBorderThickness</code>、<code>ComboBoxPopupBoxShadow</code>、<code>DataValidationErrorsBackground</code>、<code>DataValidationErrorsPointeroverBackground</code>、<code>DataValidationErrorsSelectedBorderBrush</code>、<code>TextBoxBorderThickness</code>、<code>TextBoxDefaultBackground</code>、<code>TextBoxDefaultBorderBrush</code>、<code>TextBoxDefaultCornerRadius</code>、<code>TextBoxForeground</code>、<code>TextBoxLargeHeight</code>、<code>TextBoxPlaceholderForeground</code>、<code>TextBoxSmallHeight</code> | <code>IconButtonClearData</code>、<code>InnerIconButton</code>、<code>InnerPathIcon</code>、<code>LooklessTextBox</code>、<code>STRING_DATE_TIME_CONFIRM</code>、<code>TimePickerIconGlyph</code> |
| <code>Controls/TimeRangePicker.axaml</code><br><code>{x:Type u:TimeRangePickerBase}</code> | — | <code>Background=Transparent</code>、<code>BorderBrush=Transparent</code>、<code>BorderThickness=1</code>、<code>CornerRadius=0</code>、<code>CornerRadius=3 0 0 3</code>、<code>CornerRadius=6</code>、<code>Height=1</code>、<code>Margin=0,16</code>、<code>Margin=0,4</code>、<code>Margin=8</code>、<code>Margin=8 0</code>、<code>Margin=8,0</code>、<code>Margin=8,0,8,8</code>、<code>Margin=8,8,8,0</code>、<code>MinHeight=32</code>、<code>Width=1</code> | <code>CalendarDatePickerDisabledBackground</code>、<code>CalendarDatePickerDisabledIconForeground</code>、<code>CalendarDatePickerFocusBorderBrush</code>、<code>ComboBoxPopupBackground</code>、<code>ComboBoxPopupBorderBrush</code>、<code>ComboBoxPopupBorderMargin</code>、<code>ComboBoxPopupBorderThickness</code>、<code>ComboBoxPopupBoxShadow</code>、<code>DataValidationErrorsBackground</code>、<code>DataValidationErrorsPointeroverBackground</code>、<code>DataValidationErrorsSelectedBorderBrush</code>、<code>DateTimePickerSeparatorBackground</code>、<code>TextBlockTitleFontWeight</code>、<code>TextBoxBorderThickness</code>、<code>TextBoxDefaultBackground</code>、<code>TextBoxDefaultBorderBrush</code>、<code>TextBoxDefaultCornerRadius</code>、<code>TextBoxForeground</code>、<code>TextBoxLargeHeight</code>、<code>TextBoxPlaceholderForeground</code>、<code>TextBoxSmallHeight</code> | <code>IconButtonClearData</code>、<code>InnerIconButton</code>、<code>InnerPathIcon</code>、<code>STRING_DATE_TIME_CONFIRM</code>、<code>STRING_DATE_TIME_END_TIME</code>、<code>STRING_DATE_TIME_START_TIME</code>、<code>TimePickerIconGlyph</code> |
| <code>Controls/TitleBar.axaml</code><br><code>{x:Type u:TitleBar}</code> | — | <code>Background=Transparent</code> | — | — |
| <code>Controls/Toast.axaml</code><br><code>{x:Type u:WindowToastManager}</code> | — | <code>Margin=0</code> | — | — |
| <code>Controls/Toast.axaml</code><br><code>{x:Type u:ToastCard}</code> | — | <code>Cue=0%</code>、<code>Cue=100%</code>、<code>Cue=70%</code>、<code>Duration=0:0:0.15</code>、<code>Duration=0:0:0.3</code>、<code>KeySpline=0.22,0.57,0.02,1.2</code>、<code>Opacity=0</code>、<code>Opacity=1</code>、<code>ScaleTransform.ScaleY=0</code>、<code>ScaleTransform.ScaleY=1</code>、<code>TranslateTransform.Y=-100</code>、<code>TranslateTransform.Y=0</code> | <code>NotificationCardBoxShadows</code>、<code>NotificationCardErrorIconForeground</code>、<code>NotificationCardInformationIconForeground</code>、<code>NotificationCardLightBackground</code>、<code>NotificationCardLightErrorBackground</code>、<code>NotificationCardLightErrorBorderBrush</code>、<code>NotificationCardLightInformationBackground</code>、<code>NotificationCardLightInformationBorderBrush</code>、<code>NotificationCardLightSuccessBackground</code>、<code>NotificationCardLightSuccessBorderBrush</code>、<code>NotificationCardLightWarningBackground</code>、<code>NotificationCardLightWarningBorderBrush</code>、<code>NotificationCardSuccessIconForeground</code>、<code>NotificationCardWarningIconForeground</code>、<code>ToastCardBackground</code>、<code>ToastCardBorderThickness</code>、<code>ToastCardContentFontWeight</code>、<code>ToastCardContentForeground</code>、<code>ToastCardContentMargin</code>、<code>ToastCardContentMaxWidth</code>、<code>ToastCardCornerRadius</code>、<code>ToastCardIconMargin</code>、<code>ToastCardMargin</code>、<code>ToastCardMinHeight</code>、<code>ToastCardPadding</code> | <code>InnerPathIcon</code>、<code>NotificationCardErrorIconPathData</code>、<code>NotificationCardInformationIconPathData</code>、<code>NotificationCardSuccessIconPathData</code>、<code>NotificationCardWarningIconPathData</code>、<code>OverlayCloseButton</code> |
| <code>Controls/ToolBar.axaml</code><br><code>ToolBarExpandToggleButton</code> | — | <code>Background=Transparent</code> | — | — |
| <code>Controls/ToolBar.axaml</code><br><code>{x:Type u:ToolBar}</code> | — | <code>Background=Transparent</code>、<code>CornerRadius=4</code>、<code>Height=12</code>、<code>Margin=0 8</code>、<code>Margin=8,0</code>、<code>Padding=0 8</code>、<code>Padding=2</code>、<code>Padding=8,0</code>、<code>Width=12</code> | <code>ToolBarHeaderForeground</code>、<code>ToolBarHorizontalMoreGlyph</code>、<code>ToolBarVerticalMoreGlyph</code> | <code>CardBorder</code>、<code>ToolBarExpandToggleButton</code> |
| <code>Controls/ToolBar.axaml</code><br><code>{x:Type u:ToolBarSeparator}</code> | — | <code>Height=1</code>、<code>Margin=4</code>、<code>Width=1</code> | <code>ToolBarSeparatorForeground</code> | — |
| <code>Controls/TreeComboBox.axaml</code><br><code>文件级资源</code> | — | <code>Indent=20</code> | — | — |
| <code>Controls/TreeComboBox.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Height=300</code>、<code>MaxHeight=200</code>、<code>Width=300</code> | — | — |
| <code>Controls/TreeComboBox.axaml</code><br><code>{x:Type u:TreeComboBox}</code> | — | <code>BorderBrush=Transparent</code>、<code>BorderThickness=1</code>、<code>Margin=0,0,8,0</code>、<code>Margin=8 0</code>、<code>Margin=8,0,0,0</code>、<code>Margin=8,0,8,8</code>、<code>Margin=8,8,8,0</code>、<code>Opacity=0.3</code> | <code>ComboBoxDefaultHeight</code>、<code>ComboBoxDisabledForeground</code>、<code>ComboBoxIconDefaultForeground</code>、<code>ComboBoxIconDisabledForeground</code>、<code>ComboBoxIconFocusForeground</code>、<code>ComboBoxIconPointeroverForeground</code>、<code>ComboBoxIconPressedForeground</code>、<code>ComboBoxLargeHeight</code>、<code>ComboBoxPopupBackground</code>、<code>ComboBoxPopupBorderBrush</code>、<code>ComboBoxPopupBorderMargin</code>、<code>ComboBoxPopupBorderPadding</code>、<code>ComboBoxPopupBorderThickness</code>、<code>ComboBoxPopupBoxCornerRadius</code>、<code>ComboBoxPopupBoxShadow</code>、<code>ComboBoxSelectorBackground</code>、<code>ComboBoxSelectorBorderBrush</code>、<code>ComboBoxSelectorCornerRadius</code>、<code>ComboBoxSelectorDefaultPadding</code>、<code>ComboBoxSelectorDisabledBackground</code>、<code>ComboBoxSelectorFocusBackground</code>、<code>ComboBoxSelectorFocusBorderBrush</code>、<code>ComboBoxSelectorPointeroverBackground</code>、<code>ComboBoxSelectorPointeroverBorderBrush</code>、<code>ComboBoxSelectorPressedBackground</code>、<code>ComboBoxSelectorPressedBorderBrush</code>、<code>ComboBoxSmallHeight</code>、<code>DataValidationErrorsBackground</code>、<code>DataValidationErrorsPointeroverBackground</code>、<code>DataValidationErrorsPressedBackground</code>、<code>DataValidationErrorsSelectedBackground</code>、<code>DataValidationErrorsSelectedBorderBrush</code>、<code>TextBoxInnerForeground</code>、<code>TextBoxPlaceholderForeground</code> | <code>ComboBoxIcon</code>、<code>IconButtonClearData</code>、<code>InnerIconButton</code>、<code>InnerPathIcon</code> |
| <code>Controls/TreeComboBox.axaml</code><br><code>{x:Type u:TreeComboBoxItem}</code> | — | <code>CornerRadius=3</code>、<code>MinHeight=32</code>、<code>Opacity=0</code> | <code>TreeViewItemDefaultBackground</code>、<code>TreeViewItemDefaultForeground</code>、<code>TreeViewItemDisabledBackground</code>、<code>TreeViewItemDisabledForeground</code>、<code>TreeViewItemIconMargin</code>、<code>TreeViewItemPadding</code>、<code>TreeViewItemPointeroverBackground</code>、<code>TreeViewItemPressedBackground</code>、<code>TreeViewItemSelectedBackground</code>、<code>TreeViewItemSelectedDisabledBackground</code>、<code>TreeViewItemSelectedForeground</code> | <code>LeftMarginConverter</code>、<code>ToggleButtonTreeViewItemIconButton</code> |
| <code>Controls/TwoTonePathIcon.axaml</code><br><code>{x:Type u:TwoTonePathIcon}</code> | — | <code>Background=Transparent</code>、<code>StrokeThickness=0.4</code> | <code>TwoTonePathIconActiveForeground</code>、<code>TwoTonePathIconActiveStrokeBrush</code>、<code>TwoTonePathIconForeground</code>、<code>TwoTonePathIconStrokeBrush</code> | <code>IconElementThemeHeight</code>、<code>IconElementThemeWidth</code> |
| <code>Controls/UrsaView.axaml</code><br><code>{x:Type u:UrsaView}</code> | — | — | <code>DefaultFontFamily</code>、<code>DefaultFontSize</code>、<code>TitleBarMinHeight</code>、<code>UrsaWindowTitleBarPadding</code>、<code>WindowDefaultBackground</code>、<code>WindowDefaultForeground</code> | — |
| <code>Controls/UrsaWindow.axaml</code><br><code>{x:Type u:UrsaWindow}</code> | — | <code>Background=Transparent</code>、<code>TitleBarBackground=Transparent</code> | <code>DefaultFontFamily</code>、<code>DefaultFontSize</code>、<code>TitleBarMinHeight</code>、<code>UrsaWindowMacTitleBarPadding</code>、<code>UrsaWindowTitleBarPadding</code>、<code>WindowDefaultBackground</code>、<code>WindowDefaultForeground</code> | <code>KEY_URSAWINDOW_DRAWN_DECORATIONS</code> |
| <code>Controls/UrsaWindow.axaml</code><br><code>{x:Static u:UrsaWindow.KEY_URSAWINDOW_DRAWN_DECORATIONS}</code> | — | <code>DefaultFrameThickness=4</code>、<code>DefaultTitleBarHeight=32</code>、<code>Margin=0,1,1,0</code>、<code>Margin=1,1,1,0</code>、<code>Margin=12,0,0,0</code> | <code>CaptionButtonCloseForeground</code>、<code>CaptionButtonClosePointeroverBackground</code>、<code>CaptionButtonClosePressedBackground</code>、<code>TitleBarBackground</code>、<code>WindowBackground</code>、<code>WindowBorderBrush</code>、<code>WindowBorderShadow</code> | <code>CaptionButton</code>、<code>WindowCloseIconGlyph</code>、<code>WindowCollapseGlyph</code>、<code>WindowExpandGlyph</code>、<code>WindowMaximizeGlyph</code>、<code>WindowMinimizeGlyph</code>、<code>WindowRestoreGlyph</code> |
| <code>Styles/Breadcrumb.axaml</code><br><code>Style u&#124;Breadcrumb.Small u&#124;BreadcrumbItem /template/ ContentPresenter</code> | — | <code>FontSize=12</code>、<code>Margin=0 0 2 0</code>、<code>Margin=2 0</code> | — | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Design.PreviewWith</code> | — | <code>Padding=20</code> | — | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Borderless</code> | — | <code>Background=Transparent</code> | — | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Large Button</code> | — | — | <code>ButtonGroupLargeMinHeight</code>、<code>ButtonGroupLargePadding</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Small Button</code> | — | — | <code>ButtonGroupSmallMinHeight</code>、<code>ButtonGroupSmallPadding</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup Button:pointerover</code> | — | — | <code>ButtonGroupDefaultPointeroverBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup Button:pressed</code> | — | — | <code>ButtonGroupDefaultPressedBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Primary Button</code> | — | — | <code>ButtonGroupDefaultPrimaryForeground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Secondary Button</code> | — | — | <code>ButtonGroupDefaultSecondaryForeground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Tertiary Button</code> | — | — | <code>ButtonGroupDefaultTertiaryForeground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Success Button</code> | — | — | <code>ButtonGroupDefaultSuccessForeground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Warning Button</code> | — | — | <code>ButtonGroupDefaultWarningForeground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Danger Button</code> | — | — | <code>ButtonGroupDefaultDangerForeground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid.Primary</code> | — | — | <code>ButtonGroupSolidPrimaryBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid.Secondary</code> | — | — | <code>ButtonGroupSolidSecondaryBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid.Tertiary</code> | — | — | <code>ButtonGroupSolidTertiaryBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid.Success</code> | — | — | <code>ButtonGroupSolidSuccessBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid.Warning</code> | — | — | <code>ButtonGroupSolidWarningBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid.Danger</code> | — | — | <code>ButtonGroupSolidDangerBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid Button</code> | — | <code>Background=Transparent</code> | <code>ButtonGroupSolidForeground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid.Primary Button</code> | — | — | <code>ButtonGroupSolidPrimaryPointeroverBackground</code>、<code>ButtonGroupSolidPrimaryPressedBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid.Secondary Button</code> | — | — | <code>ButtonGroupSolidSecondaryPointeroverBackground</code>、<code>ButtonGroupSolidSecondaryPressedBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid.Tertiary Button</code> | — | — | <code>ButtonGroupSolidTertiaryPointeroverBackground</code>、<code>ButtonGroupSolidTertiaryPressedBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid.Success Button</code> | — | — | <code>ButtonGroupSolidSuccessPointeroverBackground</code>、<code>ButtonGroupSolidSuccessPressedBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid.Warning Button</code> | — | — | <code>ButtonGroupSolidWarningPointeroverBackground</code>、<code>ButtonGroupSolidWarningPressedBackground</code> | — |
| <code>Styles/ButtonGroup.axaml</code><br><code>Style u&#124;ButtonGroup.Solid.Danger Button</code> | — | — | <code>ButtonGroupSolidDangerPointeroverBackground</code>、<code>ButtonGroupSolidDangerPressedBackground</code> | — |
| <code>Styles/PinCode.axaml</code><br><code>Style u&#124;PinCode</code> | — | <code>Margin=0 0 8 0</code> | — | — |
| <code>Styles/PinCode.axaml</code><br><code>Style u&#124;PinCode.Small</code> | — | <code>Margin=0 0 6 0</code> | — | — |
| <code>Styles/PinCode.axaml</code><br><code>Style u&#124;PinCode.Large</code> | — | <code>Margin=0 0 12 0</code> | — | — |
| <code>Styles/Skeleton.axaml</code><br><code>Style u&#124;Skeleton[IsActive=True][IsLoading=True] /template/ iri&#124;PureRectangle#PART_ActiveBorder</code> | — | <code>Cue=0%</code>、<code>Cue=100%</code>、<code>Duration=0:0:1.4</code> | <code>SkeletonEndAnimationBackground</code>、<code>SkeletonStartAnimationBackground</code> | — |
| <code>Styles/TimeBox.axaml</code><br><code>Style u&#124;TimeBox /template/ Border#PART_HourBorder:pointerover</code> | — | — | — | <code>TimeBoxPointeroverBackground</code> |
| <code>Styles/TimeBox.axaml</code><br><code>Style u&#124;TimeBox /template/ Border#PART_MinuteBorder:pointerover</code> | — | — | — | <code>TimeBoxPointeroverBackground</code> |
| <code>Styles/TimeBox.axaml</code><br><code>Style u&#124;TimeBox /template/ Border#PART_SecondBorder:pointerover</code> | — | — | — | <code>TimeBoxPointeroverBackground</code> |
| <code>Styles/TimeBox.axaml</code><br><code>Style u&#124;TimeBox /template/ Border#PART_MilliSecondBorder:pointerover</code> | — | — | — | <code>TimeBoxPointeroverBackground</code> |
| <code>Styles/ToolBar.axaml</code><br><code>Style u&#124;ToolBar Button</code> | <code>SemiColorText0</code> | <code>FontWeight=Regular</code> | — | <code>BorderlessButton</code> |
| <code>Styles/ToolBar.axaml</code><br><code>Style u&#124;ToolBar CheckBox</code> | — | <code>Margin=8 0</code> | — | — |
| <code>Styles/ToolBar.axaml</code><br><code>Style u&#124;ToolBar ToggleButton</code> | <code>SemiColorText0</code> | <code>Background=Transparent</code>、<code>FontWeight=Regular</code> | — | — |
| <code>Styles/UrsaView.axaml</code><br><code>Style :is(u&#124;UrsaView)</code> | — | — | — | <code>{x:Type u:UrsaView}</code> |
| <code>Styles/UrsaWindow.axaml</code><br><code>Style :is(u&#124;UrsaWindow)[ExtendClientAreaToDecorationsHint=True] u&#124;WindowNotificationManager</code> | — | <code>Margin=0 36 0 0</code> | — | — |
| <code>Styles/UrsaWindow.axaml</code><br><code>Style :is(u&#124;UrsaWindow)[ExtendClientAreaToDecorationsHint=True] u&#124;WindowToastManager</code> | — | <code>Margin=0 36 0 0</code> | — | — |

Light 和 Dark 各有 31 个控件字典，HighContrast 有 20 个。各自另有一个索引。逐文件缺少的 11 个 HighContrast 字典为 <code>Avatar.axaml</code>、<code>Descriptions.axaml</code>、<code>DualBadge.axaml</code>、<code>Loading.axaml</code>、<code>MarkdownLine.axaml</code>、<code>NotificationShared.axaml</code>、<code>PopConfirm.axaml</code>、<code>Rating.axaml</code>、<code>Shimmer.axaml</code>、<code>Skeleton.axaml</code>、<code>Toast.axaml</code>。
