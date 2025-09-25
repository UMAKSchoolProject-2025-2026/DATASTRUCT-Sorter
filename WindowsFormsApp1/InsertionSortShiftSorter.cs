using System;
using System.Collections.Generic;

namespace WindowsFormsApp1
{
    // Shift-based insertion sort (no UI animations).
    public sealed class InsertionSortShiftSorter
    {
        // Sorts in-place. Optionally reports progress and supports cancellation.
        public void SortInPlace(
            List<int> arr,
            Func<bool> isCancelRequested = null,
            Action stepCallback = null)
        {
            if (arr == null || arr.Count <= 1) return;

            int arraySize = arr.Count;
            for (int i = 1; i < arraySize; i++)
            {
                if (isCancelRequested?.Invoke() == true) return;

                int key = arr[i];
                int j = i - 1;

                // Shift elements to the right until the spot for 'key' is found
                while (j >= 0 && arr[j] > key)
                {
                    if (isCancelRequested?.Invoke() == true) return;

                    arr[j + 1] = arr[j];
                    j--;

                    stepCallback?.Invoke(); // tick progress per shift
                }

                arr[j + 1] = key;
                stepCallback?.Invoke(); // tick progress per insertion
            }
        }
    }
}