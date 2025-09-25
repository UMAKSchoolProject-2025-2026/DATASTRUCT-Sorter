using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics; // added
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private int arraySize = 0;
        private List<int> numbers = new List<int>();
        private List<Label> cellLabels = new List<Label>();
        private List<Label> sortedCellLabels = new List<Label>();
        private bool cancelRequested = false;
        private static readonly Random rng = new Random();

        private enum SortKind { Bubble, Selection, Insertion }
        private SortKind selectedSort = SortKind.Insertion;

        // P/Invoke to hide scrollbars on a Panel
        [DllImport("user32.dll")]
        private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);
        private const int SB_HORZ = 0;
        private const int SB_VERT = 1;
        private const int SB_BOTH = 3;

        private const int VirtualGridThreshold = 1000000; // temporarily force label-based UI so animation can run
        private VirtualArrayGrid unsortedCanvas;
        private VirtualArrayGrid sortedCanvas;
        private bool usingVirtualGrid;

        public Form1()
        {
            InitializeComponent();
            this.enterArraySizeInput.KeyDown += ArraySizeBox_KeyDown;
            this.enterNthElementInput.KeyDown += EnterNthElementInput_KeyDown;

            this.radioBubbleSort.CheckedChanged += RadioBubbleSort_CheckedChanged;
            this.radioSelectionSort.CheckedChanged += RadioSelectionSort_CheckedChanged;
            this.radioInsertionSort.CheckedChanged += RadioInsertionSort_CheckedChanged;
            this.radioInsertionSort.Checked = true;

            this.sortButton.Click += SortButton_Click;
            this.cancelSort.Click += CancelSort_Click;

            this.fillRandomNum.Click += FillRandNum_Click;

            unsortedArray.AutoScroll = true;
            if (unsortedArray is FlowLayoutPanel flp) flp.WrapContents = false;
            unsortedArray.Scroll += (s, e) => HideUnsortedScrollbars();
            unsortedArray.SizeChanged += (s, e) => HideUnsortedScrollbars();
            unsortedArray.ControlAdded += (s, e) => HideUnsortedScrollbars();
            unsortedArray.ControlRemoved += (s, e) => HideUnsortedScrollbars();
            unsortedArray.HandleCreated += (s, e) => HideUnsortedScrollbars();
            HideUnsortedScrollbars();

            sortedArray.AutoScroll = true;
            sortedArray.Scroll += (s, e) => HideSortedScrollbars();
            sortedArray.SizeChanged += (s, e) => HideSortedScrollbars();
            sortedArray.ControlAdded += (s, e) => HideSortedScrollbars();
            sortedArray.ControlRemoved += (s, e) => HideSortedScrollbars();
            sortedArray.HandleCreated += (s, e) => HideSortedScrollbars();
            HideSortedScrollbars();

            // Register panels for scroll-follow management (pause follow 10s on user scroll)
            ScrollFollowManager.RegisterPanel(unsortedArray);
            // Register sortedArray too if you add follow behavior there later:
            // ScrollFollowManager.RegisterPanel(sortedArray);
        }

        private void RadioBubbleSort_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBubbleSort.Checked) selectedSort = SortKind.Bubble;
        }

        private void RadioSelectionSort_CheckedChanged(object sender, EventArgs e)
        {
            if (radioSelectionSort.Checked) selectedSort = SortKind.Selection;
        }

        private void RadioInsertionSort_CheckedChanged(object sender, EventArgs e)
        {
            if (radioInsertionSort.Checked) selectedSort = SortKind.Insertion;
        }

        private void CancelSort_Click(object sender, EventArgs e)
        {
            cancelRequested = true;
        }

        private void HideUnsortedScrollbars()
        {
            if (unsortedArray.IsHandleCreated)
            {
                ShowScrollBar(unsortedArray.Handle, SB_BOTH, false);
            }
        }

        private void HideSortedScrollbars()
        {
            if (sortedArray.IsHandleCreated)
            {
                ShowScrollBar(sortedArray.Handle, SB_BOTH, false);
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { }
        private void radioButton3_CheckedChanged(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        // Centralized panel build for both arrays (now keeps progress bar visible for sorting)
        private void BuildPanels(int size)
        {
            arraySize = size;

            numbers.Clear();
            cellLabels.Clear();
            unsortedArray.Controls.Clear();

            sortedCellLabels.Clear();
            sortedArray.Controls.Clear();

            // If large, use virtualized drawing instead of 10k Label controls
            usingVirtualGrid = arraySize >= VirtualGridThreshold;

            int cellSize = 40;
            int spacing = 5;
            int topPadding = 12;

            sortProgressBar.Visible = true;
            setSortProgress(0);

            if (usingVirtualGrid)
            {
                // Unsorted virtual canvas
                unsortedCanvas = new VirtualArrayGrid
                {
                    Dock = DockStyle.Fill,
                    CellSize = cellSize,
                    Spacing = spacing,
                    TopPadding = topPadding,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                };
                unsortedArray.Controls.Add(unsortedCanvas);
                unsortedCanvas.SetItems(numbers);
                unsortedCanvas.ClearFinalHighlight();

                // Sorted virtual canvas
                sortedCanvas = new VirtualArrayGrid
                {
                    Dock = DockStyle.Fill,
                    CellSize = cellSize,
                    Spacing = spacing,
                    TopPadding = topPadding,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                };
                sortedArray.Controls.Add(sortedCanvas);
                sortedCanvas.SetItems(Array.Empty<int>());
                sortedCanvas.ClearFinalHighlight();

                // Keep the bar for sorting; reset to 0
                setSortProgress(0);
                return;
            }

            // SMALL/MEDIUM: original label-based layout (progress while rendering)
            long totalCells = (long)arraySize * 2;
            if (totalCells <= 0) totalCells = 1;
            long rendered = 0;

            // Unsorted panel layout
            int panelWidth = unsortedArray.ClientSize.Width;
            int cellsPerRow = Math.Max(1, panelWidth / (cellSize + spacing));
            int totalRows = (int)Math.Ceiling((double)arraySize / cellsPerRow);

            unsortedArray.SuspendLayout();
            for (int i = 0; i < arraySize; i++)
            {
                int row = i / cellsPerRow;
                int col = i % cellsPerRow;

                int rowWidth = cellsPerRow * (cellSize + spacing) - spacing;
                int offsetX = (panelWidth - rowWidth) / 2;

                Label cell = new Label();
                cell.Size = new Size(cellSize, cellSize);
                cell.Location = new Point(offsetX + col * (cellSize + spacing),
                                          topPadding + row * (cellSize + spacing));
                cell.BorderStyle = BorderStyle.FixedSingle;
                cell.TextAlign = ContentAlignment.MiddleCenter;
                cell.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                cell.AutoSize = false;
                cell.BackColor = Color.White;

                unsortedArray.Controls.Add(cell);
                cellLabels.Add(cell);

                rendered++;
                int pct = (int)Math.Min(100, (rendered * 100) / totalCells);
                setSortProgress(pct);
                Application.DoEvents();
            }
            unsortedArray.ResumeLayout();

            int contentHeight = topPadding + totalRows * (cellSize + spacing);
            unsortedArray.AutoScrollMinSize = new Size(0, contentHeight);
            HideUnsortedScrollbars();

            // Sorted panel layout
            int sortedWidth = sortedArray.ClientSize.Width;
            int sortedCellsPerRow = Math.Max(1, sortedWidth / (cellSize + spacing));
            int sortedRows = (int)Math.Ceiling((double)arraySize / sortedCellsPerRow);

            sortedArray.SuspendLayout();
            for (int i = 0; i < arraySize; i++)
            {
                int row = i / sortedCellsPerRow;
                int col = i % sortedCellsPerRow;

                int rowWidth = sortedCellsPerRow * (cellSize + spacing) - spacing;
                int offsetX = (sortedWidth - rowWidth) / 2;

                Label cell = new Label();
                cell.Size = new Size(cellSize, cellSize);
                cell.Location = new Point(offsetX + col * (cellSize + spacing),
                                          topPadding + row * (cellSize + spacing));
                cell.BorderStyle = BorderStyle.FixedSingle;
                cell.TextAlign = ContentAlignment.MiddleCenter;
                cell.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                cell.AutoSize = false;
                cell.BackColor = Color.White;

                sortedArray.Controls.Add(cell);
                sortedCellLabels.Add(cell);

                rendered++;
                int pct = (int)Math.Min(100, (rendered * 100) / totalCells);
                setSortProgress(pct);
                Application.DoEvents();
            }
            sortedArray.ResumeLayout();

            int sortedContentHeight = topPadding + sortedRows * (cellSize + spacing);
            sortedArray.AutoScrollMinSize = new Size(0, sortedContentHeight);
            HideSortedScrollbars();

            // Keep the bar for sorting; reset to 0
            setSortProgress(0);
        }

        // Array size input -> builds panels
        private void ArraySizeBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (int.TryParse(enterArraySizeInput.Text, out int size) && size > 0)
                {
                    BuildPanels(size);
                }
                e.SuppressKeyPress = true;
            }
        }

        // Fit text inside a label cell by shrinking font until it fits
        private void FitTextToCell(Label cell, string text)
        {
            int fontSize = Math.Max(6, cell.Height / 2);
            Font best = null;

            for (int sz = fontSize; sz >= 6; sz--)
            {
                var test = new Font("Segoe UI", sz, FontStyle.Bold);
                Size proposed = TextRenderer.MeasureText(text, test, new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.NoPadding);

                if (proposed.Width <= cell.Width - 4 && proposed.Height <= cell.Height - 4)
                {
                    best = test;
                    break;
                }

                test.Dispose();
            }

            if (best == null)
            {
                best = new Font("Segoe UI", 6, FontStyle.Bold);
            }

            var old = cell.Font;
            cell.Font = best;
            cell.Text = text;
            if (old != null && old != best) old.Dispose();
        }

        // Nth element input -> fills next available cell, fitting text to cell
        private void EnterNthElementInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (int.TryParse(enterNthElementInput.Text, out int value))
                {
                    if (numbers.Count < arraySize)
                    {
                        numbers.Add(value);
                        int index = numbers.Count - 1;
                        if (index >= 0 && index < cellLabels.Count)
                        {
                            var cell = cellLabels[index];
                            FitTextToCell(cell, value.ToString());
                        }
                    }
                    else
                    {
                        MessageBox.Show("Array already full!");
                    }
                    enterNthElementInput.Clear();
                }
                e.SuppressKeyPress = true; // prevents the 'ding' sound
            }
        }

        // Fill Random Numbers -> fills entire array immediately with 1..1000
        private void FillRandNum_Click(object sender, EventArgs e)
        {
            if (arraySize <= 0 || (!usingVirtualGrid && cellLabels.Count == 0))
            {
                if (int.TryParse(enterArraySizeInput.Text, out int size) && size > 0)
                {
                    BuildPanels(size);
                }
                else
                {
                    MessageBox.Show("Enter a valid array size first.");
                    return;
                }
            }

            numbers.Clear();
            for (int i = 0; i < arraySize; i++)
            {
                int val = rng.Next(1, 1001); // 1..1000 inclusive
                numbers.Add(val);

                if (!usingVirtualGrid && i < cellLabels.Count)
                {
                    FitTextToCell(cellLabels[i], val.ToString());
                    cellLabels[i].BackColor = Color.White;
                }
            }

            if (usingVirtualGrid)
            {
                unsortedCanvas.SetItems(numbers);
                unsortedCanvas.ClearFinalHighlight();
                sortedCanvas.SetItems(Array.Empty<int>());
                sortedCanvas.ClearFinalHighlight();
            }
            else
            {
                for (int i = 0; i < sortedCellLabels.Count; i++)
                {
                    sortedCellLabels[i].Text = string.Empty;
                    sortedCellLabels[i].BackColor = Color.White;
                }
            }
        }

        // Helper: read Skip Animation checkbox if present by name
        private bool IsSkipAnimationEnabled()
        {
            var cb = this.Controls.Find("skipAnimation", true).FirstOrDefault() as CheckBox
                  ?? this.Controls.Find("skipAnimationCheckBox", true).FirstOrDefault() as CheckBox
                  ?? this.Controls.Find("skipAnimationCheckbox", true).FirstOrDefault() as CheckBox;
            return cb != null && cb.Checked;
        }

        private static long EstimateSteps(SortKind kind, int n)
        {
            if (n <= 1) return 1;
            long comparisons = (long)n * (n - 1) / 2;
            switch (kind)
            {
                case SortKind.Bubble:
                    return Math.Max(1, comparisons * 2);
                case SortKind.Selection:
                    return Math.Max(1, comparisons + (n - 1));
                case SortKind.Insertion:
                    return Math.Max(1, comparisons + (n - 1));
                default:
                    return Math.Max(1, comparisons);
            }
        }

        // Add inside the Form1 class, near EstimateSteps
        private static long EstimateAverageSteps(SortKind kind, int n)
        {
            if (n <= 1) return 1;

            // Average operation counts (comparisons + moves) commonly used for pacing:
            // - Bubble: ~ n(n-1)/2 comparisons + ~ n(n-1)/4 swaps ≈ 0.75 n(n-1)
            // - Selection: ~ n(n-1)/2 comparisons + (n-1) swaps
            // - Insertion: ~ n(n-1)/4 shifts + ~ n(n-1)/4 comparisons ≈ 0.5 n(n-1)
            switch (kind)
            {
                case SortKind.Bubble:
                    return Math.Max(1, (long)Math.Ceiling(0.75 * n * (n - 1)));
                case SortKind.Selection:
                    return Math.Max(1, (long)Math.Ceiling(0.5 * n * (n - 1) + (n - 1)));
                case SortKind.Insertion:
                    return Math.Max(1, (long)Math.Ceiling(0.5 * n * (n - 1)));
                default:
                    return Math.Max(1, (long)Math.Ceiling(0.5 * n * (n - 1)));
            }
        }

        // Safely set progress (0..100)
        private void setSortProgress(int percent)
        {
            if (percent < 0) percent = 0;
            if (percent > 100) percent = 100;
            if (sortProgressBar.InvokeRequired)
                sortProgressBar.Invoke(new Action(() => sortProgressBar.Value = percent));
            else
                sortProgressBar.Value = percent;
        }

        // Helper: create a throttled progress step callback (~1% granularity) safe for background threads
        private Action CreateThrottledStepCallback(long totalSteps)
        {
            if (totalSteps <= 0) totalSteps = 1;
            long stepCount = 0;
            long stepPerPercent = Math.Max(1, totalSteps / 100);
            return () =>
            {
                long c = Interlocked.Increment(ref stepCount);
                if (c % stepPerPercent == 0 || c == totalSteps)
                {
                    int pct = (int)Math.Min(100, (c * 100) / totalSteps);
                    setSortProgress(pct);
                }
            };
        }

        // Sort button -> pick the selected algorithm and run (pacer removed)
        private async void SortButton_Click(object sender, EventArgs e)
        {
            if (numbers.Count < 2)
            {
                MessageBox.Show("Enter at least 2 numbers to sort.");
                return;
            }

            if (numbers.Count != arraySize)
            {
                var res = MessageBox.Show(
                    $"You entered {numbers.Count} of {arraySize} elements. Sort anyway?",
                    "Confirm Sort",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (res == DialogResult.No) return;
            }

            cancelRequested = false;
            ToggleSortingUi(true);

            if (!usingVirtualGrid)
            {
                for (int i = 0; i < cellLabels.Count; i++)
                    cellLabels[i].BackColor = Color.White;
                for (int i = 0; i < sortedCellLabels.Count; i++)
                {
                    sortedCellLabels[i].BackColor = Color.White;
                    sortedCellLabels[i].Text = string.Empty;
                }
            }
            else
            {
                unsortedCanvas.ClearFinalHighlight();
                sortedCanvas.SetItems(Array.Empty<int>());
                sortedCanvas.ClearFinalHighlight();
            }

            sortProgressBar.Visible = true;
            setSortProgress(0);

            bool wantsAnimation = !IsSkipAnimationEnabled();
            // Only animate if label-based cells exist
            bool doAnimation = wantsAnimation && cellLabels.Count > 0;

            if (wantsAnimation && !doAnimation && usingVirtualGrid)
            {
                MessageBox.Show(
                    "Animation is disabled when using the virtual grid (large arrays). " +
                    "Reduce the array size or increase VirtualGridThreshold to enable animation.",
                    "Animation Disabled",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            var sw = Stopwatch.StartNew(); // ADDED: time the whole sort for the final message

            try
            {
                int n = numbers.Count;
                const int FastSortThreshold = 2000;

                if (!doAnimation)
                {
                    // Data-only path (either user chose to skip or we're on virtual grid)
                    bool useFastSort = usingVirtualGrid || n >= FastSortThreshold;

                    if (useFastSort)
                    {
                        var originalStyle = sortProgressBar.Style;
                        sortProgressBar.Style = ProgressBarStyle.Marquee;
                        try
                        {
                            await Task.Run(() => numbers.Sort());
                        }
                        finally
                        {
                            sortProgressBar.Style = originalStyle;
                        }
                    }
                    else
                    {
                        long totalSteps = EstimateSteps(selectedSort, n);
                        if (totalSteps <= 0) totalSteps = 1;
                        Action stepCallback = CreateThrottledStepCallback(totalSteps);

                        await Task.Run(() =>
                        {
                            switch (selectedSort)
                            {
                                case SortKind.Bubble:
                                    new BubbleSortDataSorter().SortInPlace(numbers, () => cancelRequested, stepCallback);
                                    break;
                                case SortKind.Selection:
                                    new SelectionSortDataSorter().SortInPlace(numbers, () => cancelRequested, stepCallback);
                                    break;
                                case SortKind.Insertion:
                                    new InsertionSortShiftSorter().SortInPlace(numbers, () => cancelRequested, stepCallback);
                                    break;
                            }
                        });

                        // Update UI once
                        if (usingVirtualGrid)
                        {
                            unsortedCanvas.SetItems(numbers);
                            unsortedCanvas.ShowFinalHighlight();

                            sortedCanvas.SetItems(numbers);
                            sortedCanvas.ShowFinalHighlight();
                        }
                        else
                        {
                            for (int i = 0; i < numbers.Count && i < cellLabels.Count; i++)
                                FitTextToCell(cellLabels[i], numbers[i].ToString());
                        }
                    }
                }
                else
                {
                    // Animated visualizer (label-based UI) slowed to ~91x the baseline data-only duration
                    const int SlowdownFactor = 91;

                    // 1) Measure baseline on a copy (no UI), counting steps
                    long baselineSteps = 0;
                    long baselineMs = 0; // ensure initialized for CS0165
                    await Task.Run(() =>
                    {
                        var copy = new List<int>(numbers);
                        Action stepCounter = () => Interlocked.Increment(ref baselineSteps);
                        var swBase = Stopwatch.StartNew();
                        switch (selectedSort)
                        {
                            case SortKind.Bubble:
                                new BubbleSortDataSorter().SortInPlace(copy, () => false, stepCounter);
                                break;
                            case SortKind.Selection:
                                new SelectionSortDataSorter().SortInPlace(copy, () => false, stepCounter);
                                break;
                            case SortKind.Insertion:
                                new InsertionSortShiftSorter().SortInPlace(copy, () => false, stepCounter);
                                break;
                        }
                        swBase.Stop();
                        baselineMs = Math.Max(1, swBase.ElapsedMilliseconds);
                    });

                    // 2) Compute target total and per-step delay
                    long targetMs = baselineMs * SlowdownFactor;
                    long addedMs = Math.Max(0, targetMs - baselineMs);
                    int delayMs = baselineSteps > 0 ? (int)Math.Ceiling((double)addedMs / baselineSteps) : 1;

                    // 3) Progress based on baseline step count
                    long progressSteps = 0;
                    long stepPerPercent = Math.Max(1, baselineSteps / 100);
                    Action progressTick = () =>
                    {
                        long c = Interlocked.Increment(ref progressSteps);
                        if (c % stepPerPercent == 0 || c >= baselineSteps)
                        {
                            int pct = (int)Math.Min(100, (c * 100) / Math.Max(1, baselineSteps));
                            setSortProgress(pct);
                        }
                    };

                    // 4) Run the visualizer with computed delay
                    switch (selectedSort)
                    {
                        case SortKind.Bubble:
                            await new BubbleSortVisualizer().SortAsync(
                                numbers, cellLabels, FitTextToCell, () => cancelRequested, delayMs, progressTick);
                            break;
                        case SortKind.Selection:
                            await new SelectionSortVisualizer().SortAsync(
                                numbers, cellLabels, FitTextToCell, () => cancelRequested, delayMs, progressTick);
                            break;
                        case SortKind.Insertion:
                            await new InsertionSortVisualizer().SortAsync(
                                numbers, cellLabels, FitTextToCell, () => cancelRequested, delayMs, progressTick);
                            break;
                    }
                }
            }
            finally
            {
                if (!cancelRequested)
                {
                    if (!usingVirtualGrid)
                    {
                        for (int i = 0; i < numbers.Count && i < cellLabels.Count; i++)
                            cellLabels[i].BackColor = Color.LightGreen;

                        for (int i = 0; i < numbers.Count && i < sortedCellLabels.Count; i++)
                        {
                            FitTextToCell(sortedCellLabels[i], numbers[i].ToString());
                            sortedCellLabels[i].BackColor = Color.LightGreen;
                        }
                    }

                    setSortProgress(100);
                }

                ToggleSortingUi(false);

                if (!doAnimation) ScrollFollowManager.SetFollowEnabled(unsortedArray, true);

                sw.Stop();
                if (!cancelRequested)
                {
                    var t = sw.Elapsed;
                    MessageBox.Show($"Sorting took {t.Minutes} minute(s), {t.Seconds} second(s), {t.Milliseconds} millisecond(s).",
                        "Sorting Duration",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void ToggleSortingUi(bool isSorting)
        {
            sortButton.Enabled = !isSorting;
            cancelSort.Enabled = isSorting;
            enterArraySizeInput.Enabled = !isSorting;
            enterNthElementInput.Enabled = !isSorting;
            // Disable radios without changing the current selection
            radioBubbleSort.Enabled = !isSorting;
            radioSelectionSort.Enabled = !isSorting;
            radioInsertionSort.Enabled = !isSorting;
            UseWaitCursor = isSorting;
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
