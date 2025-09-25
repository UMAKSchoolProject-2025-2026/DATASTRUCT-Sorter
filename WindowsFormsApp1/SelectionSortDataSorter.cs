using System;
using System.Collections.Generic;

namespace WindowsFormsApp1
{
    // Data-only selection sort (no UI). Use when Skip Animation is ON.
    public sealed class SelectionSortDataSorter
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

                int minPosition = i;
                for (int j = i + 1; j < arraySize; j++)
                {
                    if (isCancelRequested?.Invoke() == true) return;

                    // comparison step
                    stepCallback?.Invoke();

                    if (arr[j] < arr[minPosition])
                        minPosition = j;
                }

                if (minPosition != i)
                {
                    int temp = arr[i];
                    arr[i] = arr[minPosition];
                    arr[minPosition] = temp;

                    // swap step
                    stepCallback?.Invoke();
                }
            }
        }
    }
}