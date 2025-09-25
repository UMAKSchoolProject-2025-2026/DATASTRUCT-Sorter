using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    // Lightweight, owner-drawn grid for large arrays (no per-cell controls).
    // Draws only what is visible for performance and supports 10k+ cells smoothly.
    public sealed class VirtualArrayGrid : Control
    {
        private int[] _items = Array.Empty<int>();
        private Brush _cellBorderBrush = Brushes.Black;
        private Brush _bgBrush = Brushes.White;
        private Brush _finalBrush = new SolidBrush(Color.LightGreen);
        private bool _showFinalGreen;

        public int CellSize { get; set; } = 40;
        public int Spacing { get; set; } = 5;
        public int TopPadding { get; set; } = 12;
        public Padding ContentPadding { get; set; } = new Padding(0);

        public VirtualArrayGrid()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
        }

        public void SetItems(IList<int> items)
        {
            if (items == null) _items = Array.Empty<int>();
            else if (items is List<int> li) _items = li.ToArray();
            else
            {
                _items = new int[items.Count];
                for (int i = 0; i < items.Count; i++) _items[i] = items[i];
            }
            UpdateParentScrollArea();
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // Avoid default background painting to keep "transparent" effect.
            // We clear to the parent background explicitly in OnPaint.
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);

            int width = ClientSize.Width - ContentPadding.Horizontal;
            if (width <= 0 || _items.Length == 0) return;

            int step = CellSize + Spacing;
            int cellsPerRow = Math.Max(1, width / step);
            int totalRows = (_items.Length + cellsPerRow - 1) / cellsPerRow;

            // Scroll offset from parent panel
            var scroll = (Parent as ScrollableControl)?.AutoScrollPosition ?? Point.Empty;

            // Visible rows from clip
            int clipTop = Math.Max(0, e.ClipRectangle.Top - (TopPadding + ContentPadding.Top) - scroll.Y);
            int firstRow = Math.Max(0, clipTop / step);
            int clipBottom = e.ClipRectangle.Bottom - (TopPadding + ContentPadding.Top) - scroll.Y;
            int lastRow = Math.Min(totalRows - 1, Math.Max(0, clipBottom / step));

            for (int row = firstRow; row <= lastRow; row++)
            {
                int rowStartIndex = row * cellsPerRow;
                int rowEndIndex = Math.Min(_items.Length, rowStartIndex + cellsPerRow);
                int countInRow = rowEndIndex - rowStartIndex;
                int rowWidth = countInRow * step - Spacing;
                int offsetX = ContentPadding.Left + (width - rowWidth) / 2;

                int y = TopPadding + row * step + ContentPadding.Top + scroll.Y;

                for (int i = rowStartIndex; i < rowEndIndex; i++)
                {
                    int col = i - rowStartIndex;
                    int x = offsetX + col * step;

                    var rect = new Rectangle(x, y, CellSize, CellSize);

                    // Background
                    if (_showFinalGreen)
                        g.FillRectangle(_finalBrush, rect);
                    else
                        g.FillRectangle(_bgBrush, rect);

                    // Border
                    g.DrawRectangle(Pens.Black, rect);

                    // Text (fast text renderer)
                    TextRenderer.DrawText(
                        g,
                        _items[i].ToString(),
                        Font,
                        rect,
                        Color.Black,
                        TextFormatFlags.HorizontalCenter |
                        TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis);
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateParentScrollArea();
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            var sc = Parent as ScrollableControl;
            if (sc == null) return;

            int notches = e.Delta / SystemInformation.MouseWheelScrollDelta;
            int stepPx = Math.Max(10, CellSize + Spacing);
            int deltaY = -notches * stepPx; // wheel up -> scroll up

            var cur = sc.AutoScrollPosition; // negative values
            int newY = -cur.Y + deltaY;
            if (newY < 0) newY = 0;

            sc.AutoScrollPosition = new Point(0, newY);
        }

        private void UpdateParentScrollArea()
        {
            var sc = Parent as ScrollableControl;
            if (sc == null) return;

            int width = ClientSize.Width - ContentPadding.Horizontal;
            if (width <= 0 || _items.Length == 0)
            {
                sc.AutoScrollMinSize = Size.Empty;
                return;
            }

            int step = CellSize + Spacing;
            int cellsPerRow = Math.Max(1, width / step);
            int totalRows = (_items.Length + cellsPerRow - 1) / cellsPerRow;
            int contentHeight = TopPadding + totalRows * step + ContentPadding.Vertical;

            sc.AutoScrollMinSize = new Size(0, contentHeight);
        }

        public void ClearFinalHighlight()
        {
            _showFinalGreen = false;
            Invalidate();
        }

        public void ShowFinalHighlight()
        {
            _showFinalGreen = true;
            Invalidate();
        }
    }
}