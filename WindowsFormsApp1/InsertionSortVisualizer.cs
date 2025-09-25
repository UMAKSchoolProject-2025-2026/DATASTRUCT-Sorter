using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class InsertionSortVisualizer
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

            for (int i = 1; i < n; i++)
            {
                if (isCancelRequested?.Invoke() == true) return;

                int key = arr[i];
                int j = i - 1;

                Highlight(cellLabels, i, Color.LightBlue);

                while (j >= 0 && arr[j] > key)
                {
                    if (isCancelRequested?.Invoke() == true) return;

                    arr[j + 1] = arr[j];
                    SafeSetText(cellLabels, j + 1, arr[j].ToString(), fitText);

                    Highlight(cellLabels, j, Color.LightCoral);
                    stepCallback?.Invoke();
                    if (delayMs > 0) await Task.Delay(delayMs).ConfigureAwait(true);

                    Highlight(cellLabels, j, Color.White);
                    j--;
                }

                arr[j + 1] = key;
                SafeSetText(cellLabels, j + 1, key.ToString(), fitText);

                for (int k = 0; k <= i && k < cellLabels.Count; k++)
                    Highlight(cellLabels, k, Color.LightGreen);

                stepCallback?.Invoke();
                if (delayMs > 0) await Task.Delay(delayMs).ConfigureAwait(true);
            }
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