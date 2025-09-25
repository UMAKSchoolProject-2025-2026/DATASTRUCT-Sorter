using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    // Manages "follow active cell" scrolling with a 10s pause after user scroll,
    // plus a hard enable/disable switch (used when Skip Animation is on).
    public static class ScrollFollowManager
    {
        private sealed class PanelState
        {
            public bool Programmatic;
            public DateTime DisabledUntilUtc;
            public bool HardDisabled; // new: hard override
        }

        private static readonly Dictionary<ScrollableControl, PanelState> _states =
            new Dictionary<ScrollableControl, PanelState>();

        private static readonly TimeSpan DisableDuration = TimeSpan.FromSeconds(10);

        public static void RegisterPanel(ScrollableControl panel)
        {
            if (panel == null) return;
            if (_states.ContainsKey(panel)) return;

            _states[panel] = new PanelState();
            panel.Scroll += Panel_Scroll;
            panel.MouseWheel += Panel_MouseWheel;
        }

        // NEW: hard enable/disable follow for a given panel
        public static void SetFollowEnabled(ScrollableControl panel, bool enabled)
        {
            if (panel == null) return;
            var st = GetState(panel);
            st.HardDisabled = !enabled;
        }

        private static void Panel_MouseWheel(object sender, MouseEventArgs e)
        {
            var panel = sender as ScrollableControl;
            if (panel == null) return;

            var st = GetState(panel);
            if (!st.Programmatic)
                st.DisabledUntilUtc = DateTime.UtcNow + DisableDuration;
        }

        private static void Panel_Scroll(object sender, ScrollEventArgs e)
        {
            var panel = sender as ScrollableControl;
            if (panel == null) return;

            var st = GetState(panel);
            if (!st.Programmatic)
                st.DisabledUntilUtc = DateTime.UtcNow + DisableDuration;
        }

        private static PanelState GetState(ScrollableControl panel)
        {
            if (!_states.TryGetValue(panel, out var st))
            {
                st = new PanelState();
                _states[panel] = st;
            }
            return st;
        }

        public static bool ShouldFollow(ScrollableControl panel)
        {
            var st = GetState(panel);
            if (st.HardDisabled) return false; // honor hard disable
            return DateTime.UtcNow >= st.DisabledUntilUtc;
        }

        public static void ProgrammaticScrollTo(ScrollableControl panel, int x, int y)
        {
            var st = GetState(panel);
            try
            {
                st.Programmatic = true;
                panel.AutoScrollPosition = new Point(x, y);
            }
            finally
            {
                st.Programmatic = false;
            }
        }

        // Only adjust scroll if the cell is out of view. Honors padding.
        public static void ScrollIntoViewIfNeeded(Control cell, int topPadding = 12, int bottomPadding = 12)
        {
            if (cell == null) return;
            var panel = cell.Parent as ScrollableControl;
            if (panel == null) return;
            if (!ShouldFollow(panel)) return;

            int currentX = -panel.AutoScrollPosition.X;
            int currentY = -panel.AutoScrollPosition.Y;

            int visibleTop = currentY;
            int visibleBottom = currentY + panel.ClientSize.Height;

            int cellTop = cell.Top;
            int cellBottom = cell.Bottom;

            int newY = currentY;

            if (cellTop < visibleTop + topPadding)
                newY = Math.Max(0, cellTop - topPadding);
            else if (cellBottom > visibleBottom - bottomPadding)
                newY = Math.Max(0, cellBottom + bottomPadding - panel.ClientSize.Height);

            if (newY != currentY)
            {
                panel.SuspendLayout();
                ProgrammaticScrollTo(panel, currentX, newY);
                panel.ResumeLayout();
            }
        }
    }
}