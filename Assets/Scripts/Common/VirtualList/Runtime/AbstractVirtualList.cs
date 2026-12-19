// VirtualList
//
// Zach Kamsler
//
// Permission is hereby granted, free of charge, to any person obtaining
// a copy of this software and associated documentation files (the
// "Software"), to deal in the Software without restriction, including
// without limitation the rights to use, copy, modify, merge, publish,
// distribute, sublicense, and/or sell copies of the Software, and to
// permit persons to whom the Software is furnished to do so, subject to
// the following conditions:
//
// The above copyright notice and this permission notice shall be
// included in all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
// MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.
// IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY
// CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT,
// TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE
// SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace VirtualList
{
    public abstract class AbstractVirtualList : MonoBehaviour
    {
        /// <summary>驱动可见区域计算和滚动回调的组件。</summary>
        public ScrollRect scrollRect;
        /// <summary>单元格模板，允许按索引指定不同模板。</summary>
        public GameObject tilePrefab;
        /// <summary>可见范围两侧额外保留的单元格数量。</summary>
        [Min(0)] public int buffer;

        private Transform _poolParent;
        private Transform PoolParent
        {
            get
            {
                if (_poolParent == null)
                {
                    // Cells that are moved to the pool are reparented with the following.
                    // Because the following object is not active, reparenting has the effect
                    //   of disabling the component hierarchy of the cell moving to the pool.
                    var go = new GameObject("PoolParent", typeof(RectTransform));
                    go.SetActive(false);
                    _poolParent = go.transform;
                    _poolParent.SetParent(transform, false);
                }

                return _poolParent;
            }
        }

        /// <summary>与 ScrollRect 使用同一裁剪区域，未指定独立视口时使用自身矩形。</summary>
        protected RectTransform Viewport => scrollRect.viewport ? scrollRect.viewport : (RectTransform)scrollRect.transform;
        private Func<int> _getCount;
        private Action<Transform, int> _renderer;
        private Action<Transform> _onCreate;
        private Func<int, GameObject> _prefabAt;

        private readonly List<Cell> _pool = new List<Cell>();
        private int _poolCommits; // 已移到隐藏容器的单元格数量。

        // 已创建并绑定数据的单元格，分帧模式下可能少于目标范围。
        private readonly Dictionary<int, Cell> _activeCells = new Dictionary<int, Cell>();

        // 目标索引范围，含起点、不含终点。
        protected Vector2 _activeIndices = Vector2.zero;

        internal class Cell
        {
            public readonly GameObject View;//实例
            public readonly GameObject Prefab;//预制体
            public bool IsInit; // 是否初始化

            public Cell(GameObject view, GameObject prefab)
            {
                this.View = view;
                this.Prefab = prefab;
                this.IsInit = true;
            }
        }

        #region Public Methods
        // Sets the data source for the virtual list
        /// <summary>
        /// 初始化虚列表
        /// </summary>
        /// <param name="GetCount">获取数据数量的方法</param>
        /// <param name="Renderer">渲染Item的方法</param>
        /// <param name="OnCreate">初始化Item的方法</param>
        /// <param name="PrefabAt">若列表由不同Item组成，则需要提供获取模板的方法</param>
        public void SetRenderer(Func<int> GetCount, Action<Transform, int> Renderer,Action<Transform> OnCreate=null, Func<int, GameObject> PrefabAt = null,bool refreshImmediately=true)
        {
            _getCount = GetCount;
            _renderer = Renderer;
            _onCreate = OnCreate;
            _prefabAt = PrefabAt;
            if(refreshImmediately)
            Refresh();
        }

        /// <summary>解除数据源，保留已创建的单元格供下次使用。</summary>
        public void RemoveSource()
        {
            HideAll();
            SetRenderer(null, null, refreshImmediately: false);
            RecalculateContentSize();
            scrollRect.StopMovement();
            scrollRect.content.anchoredPosition = Vector2.zero;
        }

        /// <summary>绑定数据源并将指定索引移到视口中央。</summary>
        public void SetSourceAndCenterOn(int index, Func<int> GetCount, Action<Transform, int> Renderer,Action<Transform> OnCreate=null, Func<int, GameObject> PrefabAt = null,bool immediately=false)
        {
            _getCount = GetCount;
            _renderer = Renderer;
            _onCreate = OnCreate;
            _prefabAt = PrefabAt;
            RecalculateContentSize();
            // 跳转前清除惯性，避免上一帧的滚动速度将新数据源移出视口。
            scrollRect.StopMovement();
            scrollRect.content.anchoredPosition = GetCenteredScrollPosition(index);
            UpdateCellAll(immediately);
        }

        /// <summary>滚动到指定索引，立即模式同步完成可见项绑定。</summary>
        public void FocusOn(int index,bool immediately=false)
        {
            RecalculateContentSize();
            scrollRect.StopMovement();
            scrollRect.content.anchoredPosition = GetCenteredScrollPosition(index);
            if (immediately) UpdateCellAll(true);
            else UpdateCell(false);
        }

        /// <summary>重新计算内容尺寸，按分帧配置刷新可见项。</summary>
        public void Refresh()
        {
            RecalculateContentSize();
            UpdateCellAll(false);
        }

        /// <summary>立即刷新全部可见项。</summary>
        public void RefreshImmediately()
        {
            RecalculateContentSize();
            UpdateCellAll(true);
        }

        /// <summary>回收全部可见项并取消待执行的渲染。</summary>
        public void HideAll()
        {
            foreach (var VARIABLE in _activeCells.Values)
            {
                ReturnCellToPool(VARIABLE);
            }
            _activeCells.Clear();
            _activeIndices = Vector2.zero;
            CancelQueue();
            CommitToPool();
        }
        /// <summary>移除数据源，销毁活动项和缓存项。</summary>
        public void Clear()
        {
            CancelQueue();
            _getCount = null;
            _renderer = null;
            _onCreate = null;
            _prefabAt = null;
            foreach (var pair in _activeCells)
            {
                Object.Destroy(pair.Value.View);
            }
            _activeCells.Clear();
            _activeIndices = Vector2.zero;

            if (_poolParent != null)
            {
                Object.Destroy(_poolParent.gameObject);
                _poolParent = null;
            }
            _pool.Clear();
            _poolCommits = 0;
        }
        
        // 手动迭代可见单元格的方法 请谨慎使用
        public int StartIndex
        {
            get { return (int)_activeIndices.x; }
        }

        // 最后一个可见索引之后的索引
        public int EndIndex
        {
            get { return (int)_activeIndices.y; }
        }

        /// <summary>读取已创建的单元格，未渲染的索引返回空。</summary>
        public GameObject GetCell(int index)
        {
            _activeCells.TryGetValue(index, out var cell);
            return cell?.View;
        }
        
        internal Cell GetCellData(int index)
        {
            _activeCells.TryGetValue(index, out var cell);
            return cell;
        }

        /// <summary>按索引收集已经完成创建的可见项组件。</summary>
        public List<T> GetAllCell<T>()
        {
            var list = new List<T>();
            // 从列表起始索引到最后一个元素索引位置
            for (var index = StartIndex; index < EndIndex; index++)
            {
                if (_activeCells.TryGetValue(index, out var pair) && pair.View.TryGetComponent<T>(out var component))
                {
                    list.Add(component);
                }
            }

            return list;
        }

        #endregion

        /// <summary>在初始化时报告缺失的 Inspector 引用。</summary>
        protected virtual void Awake()
        {
            if (!scrollRect || !scrollRect.content)
            {
                Debug.LogError("虚列表需要绑定 ScrollRect 和 Content。", this);
            }

            if (tilePrefab == null)
            {
                Debug.LogError("虚列表需要指定 Tile Prefab。", this);
            }
        }

        /// <summary>监听滚动，按视口变化增量更新列表。</summary>
        protected virtual void Start()
        {
            scrollRect.onValueChanged.AddListener(OnScrollbarValue);
        }


        /// <summary>组件销毁后停止处理滚动和待渲染项。</summary>
        protected virtual void OnDestroy()
        {
            if (scrollRect) scrollRect.onValueChanged.RemoveListener(OnScrollbarValue);
            CancelQueue();
        }

        /// <summary>
        /// 计算Content的尺寸
        /// </summary>
        protected abstract void RecalculateContentSize();
        /// <summary>
        /// 根据index设置cell的位置
        /// </summary>
        /// <param name="cell"></param>
        /// <param name="index"></param>
        protected abstract void PositionCell(GameObject cell, int index);
        /// <summary>
        /// 返回起始位置index和末尾位置Index
        /// </summary>
        /// <param name="window"></param>
        /// <returns></returns>
        protected abstract Vector2 CalculateRawIndices(Rect window);
        /// <summary>
        /// 获取滚动到index的cell时，content的坐标
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public abstract Vector2 GetCenteredScrollPosition(int index);

        /// <summary>
        /// 获取激活的Cell的最小最大index
        /// </summary>
        /// <returns></returns>
        private Vector2 CalculateActiveIndices()
        {
            if (_getCount == null || _renderer == null)
                return Vector2.zero;

            var viewport = Viewport;
            var viewportSize = viewport.rect.size;
            // var viewPivot = viewport.pivot;
            var content = scrollRect.content;
            var anchoredPos = content.anchoredPosition;
            var rectSize = content.rect.size;
            var pivot = content.pivot;
            var contentLeft = -anchoredPos.x + (rectSize.x * pivot.x);
            var contentTop = anchoredPos.y + (rectSize.y * (1 - pivot.y));
            
            var contentPosition = new Vector2(contentLeft, contentTop);//计算content左上角的锚点坐标
            var raw = CalculateRawIndices(new Rect(contentPosition, viewportSize));

            int count = ItemCount();
            int min = (int)MathF.Min(raw.x, raw.y)-buffer; 
            int max = (int)MathF.Max(raw.x, raw.y)+buffer; 
            //需要约束一下content的坐标，防止content越界，计算刷新格子时scroll未激活，计算后激活，强制改变content位置，导致格子不显示
            int showCount = max - min;
            if (max > count)
            {
                max = count;
                min = max - showCount;
            }
            return new Vector2(Mathf.Max(0, min), Mathf.Max(0, max));
        }
        /// <summary>
        /// scroll value change 的委托
        /// </summary>
        /// <param name="scrollValue"></param>
        protected void OnScrollbarValue(Vector2 scrollValue)
        {
            UpdateCell(false);
        }
        /// <summary>
        /// 更新改变了的Cell
        /// </summary>
        private void UpdateCell(bool immediately)
        {
            if (scrollRect == null)
                return;

            Vector2 newActiveIndices = CalculateActiveIndices();

            if (_activeIndices == newActiveIndices)
                return;

            //Special case for no overlap
            if (_activeIndices.y <= newActiveIndices.x || _activeIndices.x >= newActiveIndices.y)
            {
                UpdateAllCell(immediately,newActiveIndices);
            }
            else
            {
                //Deactivate first
                for (int i = (int)_activeIndices.x; i < newActiveIndices.x; i++)
                    ActivateCell(i, false,immediately);
                for (int i = (int)_activeIndices.y - 1; i >= newActiveIndices.y; i--)
                    ActivateCell(i, false,immediately);

                //Then activate
                for (int i = (int)Mathf.Min(newActiveIndices.y, _activeIndices.x) - 1; i >= newActiveIndices.x; i--)
                    ActivateCell(i, true,immediately);
                for (int i = (int)Mathf.Max(newActiveIndices.x, _activeIndices.y); i < newActiveIndices.y; i++)
                    ActivateCell(i, true,immediately);

            }
            _activeIndices = newActiveIndices;
            CommitToPool();
        }

        /// <summary>
        /// 更新整个ScrollView
        /// </summary>
        private void UpdateCellAll(bool immediately)
        {
            CancelQueue();
            Vector2 newActiveIndices = CalculateActiveIndices();
            UpdateAllCell(immediately,newActiveIndices);
            _activeIndices = newActiveIndices;
            CommitToPool();
        }

        /// <summary>先回收离开视口的项，再按新范围渲染。</summary>
        private void UpdateAllCell(bool immediately, Vector2 newActiveIndices)
        {
            for (int i = (int)_activeIndices.x; i < _activeIndices.y; i++)
            {
                if (i < newActiveIndices.x || i >= newActiveIndices.y)
                {
                    ActivateCell(i, false,immediately);
                }
            }

            for (int i = (int)newActiveIndices.x; i < newActiveIndices.y; i++)
            {
                ActivateCell(i, true,immediately);
            }
        }

        private GameObject PrefabAt(int index)
        {
            if (_prefabAt != null)
            {
                return _prefabAt(index) ?? tilePrefab;
            }
            return tilePrefab;
        }
        // 仅延迟创建和渲染，离开视口的项立即回收，避免旧数据在下一帧闪现。
        private readonly List<int> _pending = new();
        /// <summary>每帧渲染数量。零表示立即渲染，小于一时每隔数帧渲染一项。</summary>
        [Min(0)] public float activeCountPerFrame;
        private CancellationTokenSource _activeQueueToken;

        /// <summary>切换数据源时使旧任务失效，防止它继续消费新队列。</summary>
        private void CancelQueue()
        {
            _pending.Clear();
            _activeQueueToken?.Cancel();
            _activeQueueToken = null;
        }

        /// <summary>按帧处理待显示索引，每批结束后将剩余的回收项移到隐藏容器。</summary>
        private async UniTask ActivateCellQueueAsync(CancellationTokenSource source)
        {
            var token = source.Token;
            try
            {
                while (_pending.Count > 0 && !token.IsCancellationRequested)
                {
                    if (activeCountPerFrame > 0 && activeCountPerFrame < 1)
                        await UniTask.DelayFrame((int)(1 / activeCountPerFrame), cancellationToken: token);
                    else
                        await UniTask.NextFrame(token);
                    int batch = activeCountPerFrame > 0 ? Mathf.CeilToInt(activeCountPerFrame) : _pending.Count;
                    while (batch-- > 0 && _pending.Count > 0 && !token.IsCancellationRequested)
                    {
                        int index = _pending[0];
                        _pending.RemoveAt(0);
                        ActivateCellImmediately(index, true);
                    }
                    if (!token.IsCancellationRequested) CommitToPool();
                }
            }
            finally
            {
                if (_activeQueueToken == source) _activeQueueToken = null;
                source.Dispose();
            }
        }

        /// <summary>按模板复用单元格，刷新时同步更新布局。</summary>
        private void ActivateCellImmediately(int index, bool activate)
        {
            Cell cell;
            _activeCells.TryGetValue(index, out cell);

            if (activate)
            {
                var prefab = PrefabAt(index);
                if (cell != null && cell.Prefab != prefab)
                {
                    ReturnCellToPool(cell);
                    cell = null;
                }
                if (cell == null)
                {
                    cell = GetCellFromPool(prefab);
                    _activeCells[index] = cell;
                }
                PositionCell(cell.View, index);
                if (_renderer != null)
                {
                    _renderer(cell.View.transform, index);
                    cell.IsInit = false;
                }
            }
            else if (cell != null)
            {
                ReturnCellToPool(cell);
                _activeCells.Remove(index);
            }
        }
        /// <summary>立即回收失效索引，按配置决定是否分帧渲染。</summary>
        private void ActivateCell(int index, bool activate, bool immediately)
        {
            if (!activate || activeCountPerFrame <= 0 || immediately)
            {
                _pending.Remove(index);
                ActivateCellImmediately(index, activate);
                return;
            }
            if (!_pending.Contains(index)) _pending.Add(index);
            if (_activeQueueToken != null) return;
            _activeQueueToken = new CancellationTokenSource();
            ActivateCellQueueAsync(_activeQueueToken).Forget();
        }

      

        /// <summary>从当前数据源读取总条数。</summary>
        protected int ItemCount()
        {
            return _getCount != null ? _getCount() : 0;
        }

        private Cell GetCellFromPool(GameObject prefab)
        {
            for (int i = _pool.Count - 1; i >= 0; --i)
            {
                var cell = _pool[i];
                if (cell.Prefab == prefab)
                {
                    _pool.RemoveAt(i);
                    if (i < _poolCommits)
                    {
                        _poolCommits -= 1;
                    }
                    return cell;
                }
            }
            GameObject inst = Instantiate(prefab);
            if (_onCreate != null)
                _onCreate(inst.transform);
            return new Cell(inst, prefab);
        }

        /// <summary>本轮更新中可直接复用刚离开视口的单元格。</summary>
        private void ReturnCellToPool(Cell pooledObject)
        {
            if (pooledObject == null)
                return;

            _pool.Add(pooledObject);
        }

        /// <summary>隐藏本轮没有被复用的单元格。</summary>
        private void CommitToPool()
        {
            if (_poolCommits == _pool.Count) return;
            var parent = PoolParent;
            for (int i = _poolCommits; i < _pool.Count; ++i)
            {
                var pooledObject = _pool[i].View;

                // @see the comments in the getter for PoolParent. The following
                //   effectively disables the component hierarchy of pooledObject.
                pooledObject.transform.SetParent(parent, false);
            }
            _poolCommits = _pool.Count;
        }

#if UNITY_EDITOR
        /// <summary>Inspector 中用于排版预览的条数。</summary>
        public ushort tempCount = 20;
        private readonly List<GameObject> _previewItems = new();
        private RectTransform _previewContent;
        private Vector2 _originalSize;

        /// <summary>标记预览层级，避免 UI 生成器绑定临时节点。</summary>
        public bool IsPreviewItem(Transform child) => _previewItems.Exists(item => item && child.IsChildOf(item.transform));

        /// <summary>仅移除本组件创建的预览项，并恢复预览前的内容尺寸。</summary>
        public void ClearPreview()
        {
            foreach (var item in _previewItems)
                if (item) DestroyImmediate(item);
            _previewItems.Clear();
            if (_previewContent) _previewContent.sizeDelta = _originalSize;
            _previewContent = null;
        }

        /// <summary>在编辑模式预览模板布局，保留场景中已有的子物体。</summary>
        public void PreviewLayout()
        {
            if (Application.isPlaying) return;
            ClearPreview();
            if (!scrollRect || !scrollRect.content || !tilePrefab)
                throw new InvalidOperationException("请先指定 ScrollRect、Content 和 Tile Prefab。");
            _previewContent = scrollRect.content;
            _originalSize = _previewContent.sizeDelta;
            var originalCount = _getCount;
            try
            {
                _getCount = () => tempCount;
                RecalculateContentSize();
                for (int i = 0; i < tempCount; i++)
                {
                    var cell = Instantiate(tilePrefab, _previewContent, false);
                    _previewItems.Add(cell);
                    cell.name = "Temporary Preview";
                    cell.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
                    PositionCell(cell, i);
                }
            }
            finally
            {
                _getCount = originalCount;
            }
        }
#endif
    }
}
