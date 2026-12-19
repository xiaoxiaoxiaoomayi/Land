# 通用模块接入

通用脚本放在 `Assets/Scripts/Common`。示例中的 `label`、`manager`、`pool` 和 Prefab 引用由使用方提供。场景按需挂载组件。

## 事件和红点

引入 `Gin.Event`，订阅与派发使用相同的编号和参数类型。支持 0 到 8 个参数。建议在 `OnEnable` 注册，在 `OnDisable` 注销。分发期间修改监听从下次分发生效。语言模块占用编号 `1000000` 和 `1001000`。

```csharp
EventRegister<int>.Register(42, OnMailChanged);
EventDispatcher<int>.Dispatch(42, 3);
EventRegister<int>.UnRegister(42, OnMailChanged);
```

把 `UI_RedPoint` 挂在常驻节点上，`Point` 指向独立的红点子物体，`Node Name` 填 `Main.Mail`。下例执行后父节点数量为 5，两个叶子都归零时红点隐藏。父节点只汇总，列表复用时用 `RegisterEvent(path)` 换绑。

```csharp
RedPointSystem.Instance.SetRedPointNum("Main.Mail.Unread", 3);
RedPointSystem.Instance.SetRedPointNum("Main.Mail.Reward", 2);
```

## 多语言

引入 `Gin.Language`。`Assets/Resources/Localization` 中的 `zhcn.json` 和 `en.json` 各含 3 条示例。新增语言时，按 `LanguageEnum` 名称建立 JSON 文件，保持各语言的正整数 ID 一致、唯一，格式参数使用 `{0}` 等占位符。默认简体中文。

```csharp
label.Bind(3, 15);
LanguageManager.Instance.ChangeLanguage(LanguageEnum.en);
string ok = LGM.Get(1);
```

`Bind` 用于 TMP 和 UGUI Text，切换语言会自动刷新。固定文案也可在文本节点挂 `LanguageGlobalText` 并指定 ID。需要切换字体时，把 `DefaultFonts.asset` 拖入 `Font Table`。可通过 `Create > UI > Language Font Table` 为汉仪等样式单独创建字体和材质映射。

## 窗口和控件生成

1. 在 Canvas 下创建铺满屏幕的空节点并挂 `UIManager`。窗口根节点命名为 `Bag_MainUI` 等以大写字母开头的类名。
2. 给子节点命名，如 `_btn_close`、`_tmp_title`、`_img_icon`、`_loopList_items`、`_uiPar_fx`。对应组件必须存在，字段名在窗口内唯一。
3. 选中窗口根节点，执行 `GameObject > Create UI Tools > Create UI Script`。编译完成后手动挂上生成的同名脚本，保存为 Prefab。
4. 在 `Assets/Scripts/UI/Bag_MainUI.cs` 中重写 `OnOpen(object args)` 和 `OnClose()`。首次绑定由 `.Bindings.cs` 中的 `Awake` 负责。层级变动后重新生成，只更新绑定文件。

```csharp
var window = manager.OpenUI(bagPrefab);
manager.CloseUI(window);
```

同一 Prefab 复用一个实例。`Full Screen` 遮挡同层更早的窗口。返回操作调用 `manager.EscapeUI()`，默认作用于 `common` 层。其他层显式传入 `ui_sortLayer`。

## VirtualList 虚列表

`Assets/Scripts/Common/VirtualList` 保留了 `VirtualList` 命名空间。纵向、横向、网格分别使用 `VirtualVerticalList`、`VirtualHorizontalList`、`VirtualGridList`。

1. 在 Scroll View 的 Content 上挂对应组件，绑定 `Scroll Rect` 和带 RectTransform 的 `Tile Prefab`。Content 的锚点和轴心设在左上角，沿非滚动方向按需拉伸。列表自己控制尺寸和布局。
2. 设置 `Cell Size`、`Spacing` 和 `Padding`。网格的 `Axis` 对应滚动方向，`Limit` 表示每排数量。可用 `Preview Layout` 预览，`Clear Preview` 恢复。
3. 将 Content 命名为 `_vList_items`，运行 `Create UI Script` 后，生成的 `vList_items` 字段类型为 `VirtualList.AbstractVirtualList`。SuperScrollView 继续使用 `_loopList_`。

```csharp
vList_items.SetRenderer(() => items.Count, (cell, index) =>
{
    cell.GetComponentInChildren<TMPro.TMP_Text>().text = items[index].ToString();
});
```

数据变更后调用 `Refresh()`，跳转到指定索引用 `FocusOn(index, immediately: true)`。`Active Count Per Frame` 为 0 时同步刷新，大于 0 时按帧渲染，`RefreshImmediately()` 可立即完成当前视口刷新。`RemoveSource()` 解绑并保留缓存，`Clear()` 释放缓存。

## 其他列表、交互和特效

- `Assets/Plugins/SuperScrollView` 包含 `LoopListView2`、`LoopGridView` 和 `LoopStaggeredGridView`。配置 ScrollRect、Content 和行 Prefab 后，调用 `InitListView`，在回调中用 `NewListViewItem` 取得并刷新行。
- `ButtonClickComponent.AddListeners` 替换整组左右中键和连按监听。`LongPressButton` 的延迟和间隔单位是毫秒。`UIPointerScaleTween` 控制悬停缩放，`UI.UIRayPenetration` 转发遮罩点击。
- `Packages/com.coffee.ui-effect` 为原项目 UIEffect 5.5.2。给 Image 或 TMP 文本挂 `UIEffect` 后在 Inspector 配置。已包含 Unity 6 版 TMP Shader，无需再次导入 TMP 支持示例。

## 对象池

在场景节点上挂 `Common.Pooling.PoolManager`，使用 Prefab 注册一次。租用时恢复本地位置、旋转和缩放，业务状态由调用方重置。所有实例归还后可调用 `RemoveObjectPoolByName` 释放池。

```csharp
pool.Create("coin", coinPrefab, 10);
var coin = pool.Get("coin", parent);
pool.Recycle("coin", coin);
```

窗口管理、控件生成和对象池使用精简接口。旧项目的业务控制器、资源包加载、业务红点路径及翻译库未接入。
