namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.sorterTitle = new System.Windows.Forms.Label();
            this.radioBubbleSort = new System.Windows.Forms.RadioButton();
            this.radioSelectionSort = new System.Windows.Forms.RadioButton();
            this.radioInsertionSort = new System.Windows.Forms.RadioButton();
            this.sortingMethodPanel = new System.Windows.Forms.Panel();
            this.skipAnimation = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.enterArrayPanel = new System.Windows.Forms.Panel();
            this.fillRandomNum = new System.Windows.Forms.Button();
            this.cancelSort = new System.Windows.Forms.Button();
            this.sortButton = new System.Windows.Forms.Button();
            this.enterNthElementInput = new System.Windows.Forms.TextBox();
            this.enterNthElementLabel = new System.Windows.Forms.Label();
            this.enterArraySizeLabel = new System.Windows.Forms.Label();
            this.enterArraySizeInput = new System.Windows.Forms.TextBox();
            this.memberLabel = new System.Windows.Forms.Label();
            this.balase = new System.Windows.Forms.Label();
            this.canapi = new System.Windows.Forms.Label();
            this.capacia = new System.Windows.Forms.Label();
            this.orias = new System.Windows.Forms.Label();
            this.unsortedArray = new System.Windows.Forms.Panel();
            this.sortedArray = new System.Windows.Forms.Panel();
            this.sortProgressBar = new System.Windows.Forms.ProgressBar();
            this.sortingMethodPanel.SuspendLayout();
            this.enterArrayPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // sorterTitle
            // 
            this.sorterTitle.AutoSize = true;
            this.sorterTitle.BackColor = System.Drawing.Color.Transparent;
            this.sorterTitle.Font = new System.Drawing.Font("Arial Rounded MT Bold", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sorterTitle.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.sorterTitle.Location = new System.Drawing.Point(472, 9);
            this.sorterTitle.Name = "sorterTitle";
            this.sorterTitle.Size = new System.Drawing.Size(173, 55);
            this.sorterTitle.TabIndex = 1;
            this.sorterTitle.Text = "Sorter";
            this.sorterTitle.Click += new System.EventHandler(this.label1_Click);
            // 
            // radioBubbleSort
            // 
            this.radioBubbleSort.AutoSize = true;
            this.radioBubbleSort.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F);
            this.radioBubbleSort.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.radioBubbleSort.Location = new System.Drawing.Point(19, 51);
            this.radioBubbleSort.Name = "radioBubbleSort";
            this.radioBubbleSort.Size = new System.Drawing.Size(137, 26);
            this.radioBubbleSort.TabIndex = 2;
            this.radioBubbleSort.TabStop = true;
            this.radioBubbleSort.Text = "Bubble Sort";
            this.radioBubbleSort.UseVisualStyleBackColor = true;
            this.radioBubbleSort.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioSelectionSort
            // 
            this.radioSelectionSort.AutoSize = true;
            this.radioSelectionSort.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F);
            this.radioSelectionSort.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.radioSelectionSort.Location = new System.Drawing.Point(19, 78);
            this.radioSelectionSort.Name = "radioSelectionSort";
            this.radioSelectionSort.Size = new System.Drawing.Size(157, 26);
            this.radioSelectionSort.TabIndex = 3;
            this.radioSelectionSort.TabStop = true;
            this.radioSelectionSort.Text = "Selection Sort";
            this.radioSelectionSort.UseVisualStyleBackColor = true;
            // 
            // radioInsertionSort
            // 
            this.radioInsertionSort.AutoSize = true;
            this.radioInsertionSort.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioInsertionSort.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radioInsertionSort.Location = new System.Drawing.Point(19, 105);
            this.radioInsertionSort.Name = "radioInsertionSort";
            this.radioInsertionSort.Size = new System.Drawing.Size(152, 26);
            this.radioInsertionSort.TabIndex = 4;
            this.radioInsertionSort.TabStop = true;
            this.radioInsertionSort.Text = "Insertion Sort";
            this.radioInsertionSort.UseVisualStyleBackColor = true;
            this.radioInsertionSort.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // sortingMethodPanel
            // 
            this.sortingMethodPanel.BackColor = System.Drawing.Color.RoyalBlue;
            this.sortingMethodPanel.Controls.Add(this.skipAnimation);
            this.sortingMethodPanel.Controls.Add(this.label3);
            this.sortingMethodPanel.Controls.Add(this.radioInsertionSort);
            this.sortingMethodPanel.Controls.Add(this.radioSelectionSort);
            this.sortingMethodPanel.Controls.Add(this.radioBubbleSort);
            this.sortingMethodPanel.Location = new System.Drawing.Point(308, 443);
            this.sortingMethodPanel.Name = "sortingMethodPanel";
            this.sortingMethodPanel.Size = new System.Drawing.Size(178, 185);
            this.sortingMethodPanel.TabIndex = 5;
            // 
            // skipAnimation
            // 
            this.skipAnimation.AutoSize = true;
            this.skipAnimation.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.skipAnimation.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.skipAnimation.Location = new System.Drawing.Point(19, 151);
            this.skipAnimation.Name = "skipAnimation";
            this.skipAnimation.Size = new System.Drawing.Size(145, 22);
            this.skipAnimation.TabIndex = 5;
            this.skipAnimation.Text = "Skip Animation";
            this.skipAnimation.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F);
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(16, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Sorting Method";
            // 
            // enterArrayPanel
            // 
            this.enterArrayPanel.BackColor = System.Drawing.Color.RoyalBlue;
            this.enterArrayPanel.Controls.Add(this.fillRandomNum);
            this.enterArrayPanel.Controls.Add(this.cancelSort);
            this.enterArrayPanel.Controls.Add(this.sortButton);
            this.enterArrayPanel.Controls.Add(this.enterNthElementInput);
            this.enterArrayPanel.Controls.Add(this.enterNthElementLabel);
            this.enterArrayPanel.Controls.Add(this.enterArraySizeLabel);
            this.enterArrayPanel.Controls.Add(this.enterArraySizeInput);
            this.enterArrayPanel.Location = new System.Drawing.Point(502, 443);
            this.enterArrayPanel.Name = "enterArrayPanel";
            this.enterArrayPanel.Size = new System.Drawing.Size(315, 185);
            this.enterArrayPanel.TabIndex = 6;
            // 
            // fillRandomNum
            // 
            this.fillRandomNum.Location = new System.Drawing.Point(123, 152);
            this.fillRandomNum.Name = "fillRandomNum";
            this.fillRandomNum.Size = new System.Drawing.Size(77, 25);
            this.fillRandomNum.TabIndex = 10;
            this.fillRandomNum.Text = "Fill Array";
            this.fillRandomNum.UseVisualStyleBackColor = true;
            // 
            // cancelSort
            // 
            this.cancelSort.Location = new System.Drawing.Point(28, 152);
            this.cancelSort.Name = "cancelSort";
            this.cancelSort.Size = new System.Drawing.Size(80, 25);
            this.cancelSort.TabIndex = 9;
            this.cancelSort.Text = "Cancel";
            this.cancelSort.UseVisualStyleBackColor = true;
            this.cancelSort.Click += new System.EventHandler(this.button3_Click);
            // 
            // sortButton
            // 
            this.sortButton.Location = new System.Drawing.Point(216, 152);
            this.sortButton.Name = "sortButton";
            this.sortButton.Size = new System.Drawing.Size(77, 25);
            this.sortButton.TabIndex = 8;
            this.sortButton.Text = "Sort";
            this.sortButton.UseVisualStyleBackColor = true;
            // 
            // enterNthElementInput
            // 
            this.enterNthElementInput.Location = new System.Drawing.Point(31, 109);
            this.enterNthElementInput.Name = "enterNthElementInput";
            this.enterNthElementInput.Size = new System.Drawing.Size(264, 20);
            this.enterNthElementInput.TabIndex = 3;
            // 
            // enterNthElementLabel
            // 
            this.enterNthElementLabel.AutoSize = true;
            this.enterNthElementLabel.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F);
            this.enterNthElementLabel.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.enterNthElementLabel.Location = new System.Drawing.Point(24, 81);
            this.enterNthElementLabel.Name = "enterNthElementLabel";
            this.enterNthElementLabel.Size = new System.Drawing.Size(176, 22);
            this.enterNthElementLabel.TabIndex = 2;
            this.enterNthElementLabel.Text = "Enter {n} Element:";
            this.enterNthElementLabel.Click += new System.EventHandler(this.label4_Click);
            // 
            // enterArraySizeLabel
            // 
            this.enterArraySizeLabel.AutoSize = true;
            this.enterArraySizeLabel.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F);
            this.enterArraySizeLabel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.enterArraySizeLabel.Location = new System.Drawing.Point(25, 19);
            this.enterArraySizeLabel.Name = "enterArraySizeLabel";
            this.enterArraySizeLabel.Size = new System.Drawing.Size(166, 22);
            this.enterArraySizeLabel.TabIndex = 1;
            this.enterArraySizeLabel.Text = "Enter Array Size:";
            // 
            // enterArraySizeInput
            // 
            this.enterArraySizeInput.Location = new System.Drawing.Point(29, 48);
            this.enterArraySizeInput.Name = "enterArraySizeInput";
            this.enterArraySizeInput.Size = new System.Drawing.Size(264, 20);
            this.enterArraySizeInput.TabIndex = 0;
            // 
            // memberLabel
            // 
            this.memberLabel.AutoSize = true;
            this.memberLabel.BackColor = System.Drawing.Color.Transparent;
            this.memberLabel.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.memberLabel.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.memberLabel.Location = new System.Drawing.Point(305, 9);
            this.memberLabel.Name = "memberLabel";
            this.memberLabel.Size = new System.Drawing.Size(86, 18);
            this.memberLabel.TabIndex = 8;
            this.memberLabel.Text = "Members:";
            this.memberLabel.Click += new System.EventHandler(this.label5_Click);
            // 
            // balase
            // 
            this.balase.AutoSize = true;
            this.balase.BackColor = System.Drawing.Color.Transparent;
            this.balase.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.balase.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.balase.Location = new System.Drawing.Point(305, 30);
            this.balase.Name = "balase";
            this.balase.Size = new System.Drawing.Size(58, 20);
            this.balase.TabIndex = 9;
            this.balase.Text = "- Balase";
            // 
            // canapi
            // 
            this.canapi.AutoSize = true;
            this.canapi.BackColor = System.Drawing.Color.Transparent;
            this.canapi.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.canapi.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.canapi.Location = new System.Drawing.Point(304, 51);
            this.canapi.Name = "canapi";
            this.canapi.Size = new System.Drawing.Size(58, 20);
            this.canapi.TabIndex = 10;
            this.canapi.Text = "- Canapi";
            // 
            // capacia
            // 
            this.capacia.AutoSize = true;
            this.capacia.BackColor = System.Drawing.Color.Transparent;
            this.capacia.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capacia.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.capacia.Location = new System.Drawing.Point(369, 30);
            this.capacia.Name = "capacia";
            this.capacia.Size = new System.Drawing.Size(65, 20);
            this.capacia.TabIndex = 11;
            this.capacia.Text = "- Capacia";
            // 
            // orias
            // 
            this.orias.AutoSize = true;
            this.orias.BackColor = System.Drawing.Color.Transparent;
            this.orias.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orias.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.orias.Location = new System.Drawing.Point(369, 51);
            this.orias.Name = "orias";
            this.orias.Size = new System.Drawing.Size(48, 20);
            this.orias.TabIndex = 12;
            this.orias.Text = "- Orias";
            // 
            // unsortedArray
            // 
            this.unsortedArray.Location = new System.Drawing.Point(308, 85);
            this.unsortedArray.Name = "unsortedArray";
            this.unsortedArray.Size = new System.Drawing.Size(247, 338);
            this.unsortedArray.TabIndex = 13;
            // 
            // sortedArray
            // 
            this.sortedArray.Location = new System.Drawing.Point(568, 85);
            this.sortedArray.Name = "sortedArray";
            this.sortedArray.Size = new System.Drawing.Size(249, 338);
            this.sortedArray.TabIndex = 14;
            // 
            // sortProgressBar
            // 
            this.sortProgressBar.Location = new System.Drawing.Point(308, 429);
            this.sortProgressBar.Name = "sortProgressBar";
            this.sortProgressBar.Size = new System.Drawing.Size(509, 10);
            this.sortProgressBar.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.download__1_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1128, 638);
            this.Controls.Add(this.sortProgressBar);
            this.Controls.Add(this.sortedArray);
            this.Controls.Add(this.unsortedArray);
            this.Controls.Add(this.orias);
            this.Controls.Add(this.capacia);
            this.Controls.Add(this.canapi);
            this.Controls.Add(this.balase);
            this.Controls.Add(this.memberLabel);
            this.Controls.Add(this.enterArrayPanel);
            this.Controls.Add(this.sortingMethodPanel);
            this.Controls.Add(this.sorterTitle);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.sortingMethodPanel.ResumeLayout(false);
            this.sortingMethodPanel.PerformLayout();
            this.enterArrayPanel.ResumeLayout(false);
            this.enterArrayPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label sorterTitle;
        private System.Windows.Forms.RadioButton radioBubbleSort;
        private System.Windows.Forms.RadioButton radioSelectionSort;
        private System.Windows.Forms.RadioButton radioInsertionSort;
        private System.Windows.Forms.Panel sortingMethodPanel;
        private System.Windows.Forms.Panel enterArrayPanel;
        private System.Windows.Forms.Label enterArraySizeLabel;
        private System.Windows.Forms.TextBox enterArraySizeInput;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label enterNthElementLabel;
        private System.Windows.Forms.Button cancelSort;
        private System.Windows.Forms.Button sortButton;
        private System.Windows.Forms.TextBox enterNthElementInput;
        private System.Windows.Forms.Label memberLabel;
        private System.Windows.Forms.Label balase;
        private System.Windows.Forms.Label canapi;
        private System.Windows.Forms.Label capacia;
        private System.Windows.Forms.Label orias;
        private System.Windows.Forms.Panel unsortedArray;
        private System.Windows.Forms.Panel sortedArray;
        private System.Windows.Forms.CheckBox skipAnimation;
        private System.Windows.Forms.Button fillRandomNum;
        private System.Windows.Forms.ProgressBar sortProgressBar;
    }

    




}


