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

using UnityEngine;

namespace VirtualList
{
    public class VirtualVerticalList : AbstractVirtualList
    {
        public RectOffset padding = new RectOffset();
        public float cellSize = 100;
        public float spacing;

        /// <summary>根据行高、间距和边距设置内容高度。</summary>
        protected override void RecalculateContentSize()
        {
            int primary = ItemCount();
            float size = padding.vertical + cellSize * primary + Mathf.Max(0, primary - 1) * spacing;
            scrollRect.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
        }

        /// <summary>从上到下排列并横向拉伸单元格。</summary>
        protected override void PositionCell(GameObject cell, int index)
        {
            var trans = cell.GetComponent<RectTransform>();
            trans.SetParent(scrollRect.content, false);

            float primaryPos = index * (cellSize + spacing) + padding.top;

            trans.anchorMin = new Vector2(0, 1); // left-top
            trans.anchorMax = new Vector2(1, 1); // right-top
            trans.sizeDelta = new Vector2(-padding.horizontal, cellSize);
            trans.pivot = new Vector2(0f, 1f); // anchor to top-left
            trans.anchoredPosition = new Vector2(padding.left, -primaryPos);
        }

        /// <summary>按视口下边缘向上取整，包含部分可见的末行。</summary>
        protected override Vector2 CalculateRawIndices(Rect window)
        {
            var pos = window.position;
            var size = window.size;

            float pad = padding.top;
            float lowestPosVisible = pos.y - pad;
            float highestPosVisible = pos.y - pad + size.y;
            float rowSize = cellSize + spacing;

            int min = (int)(lowestPosVisible / rowSize);
            int max = Mathf.CeilToInt(highestPosVisible / rowSize);
            return new Vector2(min, max);
        }

        /// <summary>计算居中位置，短列表保持在顶部。</summary>
        public override Vector2 GetCenteredScrollPosition(int index)
        {
            float primaryPos = index * (cellSize + spacing) + padding.top;
            var rect = Viewport.rect;
            float offset = primaryPos - ((rect.size.y - cellSize) * 0.5f);
            return new Vector2(0, Mathf.Clamp(offset, 0, Mathf.Max(0, scrollRect.content.rect.size.y - rect.size.y)));
        }
    }
}
