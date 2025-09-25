using System;
using System.Collections.Generic;

namespace WindowsFormsApp1
{
    // Data-only bubble sort (no UI). Use when Skip Animation is ON.
    public sealed class BubbleSortDataSorter
    {
        public void SortInPlace(
            List<int> arr,
            Func<bool> isCancelRequested = null,
            Action stepCallback = null)
        {
            if (arr == null || arr.Count <= 1) return;
            int arraySize = arr.Count;

            for (int i = 0; i < arraySize - 1; i++)
            {
                if (isCancelRequested?.Invoke() == true) return;

                for (int j = 0; j < arraySize - i - 1; j++)
                {
                    if (isCancelRequested?.Invoke() == true) return;

                    // comparison step
                    stepCallback?.Invoke();

                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;

                        // swap step
                        stepCallback?.Invoke();
                    }
                }
            }
        }
    }
}