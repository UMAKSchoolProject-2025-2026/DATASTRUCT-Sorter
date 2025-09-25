using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class SelectionSortVisualizer
    {
        // Removed pacer. Uses simple delay and a progress step callback.
        public async Task SortAsync(
            List<int> arr,
            IList<Label> cellLabels,
            Action<Label, string> fitText,
            Func<bool> isCancelRequested,
            int delayMs = 25,
            Action stepCallback = null)
        {
            int n = arr?.Count ?? 0;
            if (arr == null || cellLabels == null || n == 0) return;

            for (int i = 0; i < n - 1; i++)
            {
                if (isCancelRequested?.Invoke() == true) return;

                int minIdx = i;

                // mark frontier
                Highlight(cellLabels, i, Color.LightBlue);

                for (int j = i + 1; j < n; j++)
                {
                    if (isCancelRequested?.Invoke() == true) return;

                    // compare
                    Highlight(cellLabels, j, Color.LightCoral);
                    stepCallback?.Invoke();
                    if (delayMs > 0) await Task.Delay(delayMs).ConfigureAwait(true);

                    if (arr[j] < arr[minIdx])
                    {
                        if (minIdx != i) Highlight(cellLabels, minIdx, Color.White);
                        minIdx = j;
                        Highlight(cellLabels, minIdx, Color.Khaki);
                    }

                    // reset compare color
                    Highlight(cellLabels, j, Color.White);
                }

                if (minIdx != i)
                {
                    // swap
                    int tmp = arr[i];
                    arr[i] = arr[minIdx];
                    arr[minIdx] = tmp;

                    SafeSetText(cellLabels, i, arr[i].ToString(), fitText);
                    SafeSetText(cellLabels, minIdx, arr[minIdx].ToString(), fitText);
                    stepCallback?.Invoke();
                }

                // mark as sorted
                Highlight(cellLabels, i, Color.LightGreen);
                if (delayMs > 0) await Task.Delay(delayMs).ConfigureAwait(true);
            }

            if (n - 1 >= 0) Highlight(cellLabels, n - 1, Color.LightGreen);
        }

        private static void SafeSetText(IList<Label> labels, int index, string text, Action<Label, string> fitText)
        {
            if (index >= 0 && index < labels.Count && labels[index] != null)
            {
                if (fitText != null)
                    fitText(labels[index], text);
                else
                    labels[index].Text = text;
            }
        }

        private static void Highlight(IList<Label> labels, int index, Color color)
        {
            if (index >= 0 && index < labels.Count && labels[index] != null)
                labels[index].BackColor = color;
        }
    }
}