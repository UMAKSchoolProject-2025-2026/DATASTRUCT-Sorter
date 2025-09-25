using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class BubbleSortVisualizer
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

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (isCancelRequested?.Invoke() == true) return;

                    // compare
                    Highlight(cellLabels, j, Color.LightCoral);
                    Highlight(cellLabels, j + 1, Color.LightCoral);
                    stepCallback?.Invoke();
                    if (delayMs > 0) await Task.Delay(delayMs).ConfigureAwait(true);

                    if (arr[j] > arr[j + 1])
                    {
                        // swap
                        int tmp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = tmp;

                        SafeSetText(cellLabels, j, arr[j].ToString(), fitText);
                        SafeSetText(cellLabels, j + 1, arr[j + 1].ToString(), fitText);

                        Highlight(cellLabels, j, Color.Khaki);
                        Highlight(cellLabels, j + 1, Color.Khaki);
                        stepCallback?.Invoke();
                        if (delayMs > 0) await Task.Delay(delayMs).ConfigureAwait(true);
                    }

                    Highlight(cellLabels, j, Color.White);
                    Highlight(cellLabels, j + 1, Color.White);
                }

                Highlight(cellLabels, n - i - 1, Color.LightGreen);
            }

            for (int k = 0; k < n && k < cellLabels.Count; k++)
                Highlight(cellLabels, k, Color.LightGreen);
        }

        private static void SafeSetText(IList<Label> labels, int index, string text, Action<Label, string> fitText)
        {
            if (index >= 0 && index < labels.Count && labels[index] != null)
            {
                if (fitText != null) fitText(labels[index], text);
                else labels[index].Text = text;
            }
        }

        private static void Highlight(IList<Label> labels, int index, Color color)
        {
            if (index >= 0 && index < labels.Count && labels[index] != null)
                labels[index].BackColor = color;
        }
    }
}