namespace spore
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            addCreaturesButton = new Button();
            numCreaturesLabel = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            creaturesListBox = new ListBox();
            creaturesLabel = new Label();
            yearsLabel = new Label();
            numYearsLabel = new Label();
            speedUpButton = new Button();
            speedDownButton = new Button();
            pauseButton = new Button();
            checkboxCustomData = new CheckBox();
            nameTextBox = new TextBox();
            nameLabel = new Label();
            deathChanceLabel = new Label();
            deathChanceTextBox = new TextBox();
            toolTip1 = new ToolTip(components);
            birthRateTextBox = new TextBox();
            numCreaturesToAddDropdown = new ComboBox();
            addCreaturesLabel = new Label();
            birthRateLabel = new Label();
            SuspendLayout();
            // 
            // addCreaturesButton
            // 
            addCreaturesButton.Location = new Point(35, 147);
            addCreaturesButton.Margin = new Padding(2);
            addCreaturesButton.Name = "addCreaturesButton";
            addCreaturesButton.Size = new Size(81, 45);
            addCreaturesButton.TabIndex = 0;
            addCreaturesButton.Text = "Add";
            addCreaturesButton.UseVisualStyleBackColor = true;
            addCreaturesButton.Click += addCreaturesButton_Click;
            // 
            // numCreaturesLabel
            // 
            numCreaturesLabel.AutoSize = true;
            numCreaturesLabel.Location = new Point(79, 93);
            numCreaturesLabel.Margin = new Padding(2, 0, 2, 0);
            numCreaturesLabel.Name = "numCreaturesLabel";
            numCreaturesLabel.Size = new Size(78, 32);
            numCreaturesLabel.TabIndex = 1;
            numCreaturesLabel.Text = "label1";
            // 
            // timer1
            // 
            timer1.Interval = 500;
            timer1.Tick += timer1_Tick;
            // 
            // creaturesListBox
            // 
            creaturesListBox.FormattingEnabled = true;
            creaturesListBox.Location = new Point(373, 9);
            creaturesListBox.Margin = new Padding(2);
            creaturesListBox.Name = "creaturesListBox";
            creaturesListBox.Size = new Size(641, 676);
            creaturesListBox.TabIndex = 2;
            // 
            // creaturesLabel
            // 
            creaturesLabel.AutoSize = true;
            creaturesLabel.Location = new Point(193, 94);
            creaturesLabel.Margin = new Padding(2, 0, 2, 0);
            creaturesLabel.Name = "creaturesLabel";
            creaturesLabel.Size = new Size(111, 32);
            creaturesLabel.TabIndex = 3;
            creaturesLabel.Text = "creatures";
            // 
            // yearsLabel
            // 
            yearsLabel.AutoSize = true;
            yearsLabel.Location = new Point(20, 15);
            yearsLabel.Margin = new Padding(2, 0, 2, 0);
            yearsLabel.Name = "yearsLabel";
            yearsLabel.Size = new Size(58, 32);
            yearsLabel.TabIndex = 4;
            yearsLabel.Text = "Year";
            // 
            // numYearsLabel
            // 
            numYearsLabel.AutoSize = true;
            numYearsLabel.Location = new Point(79, 15);
            numYearsLabel.Margin = new Padding(2, 0, 2, 0);
            numYearsLabel.Name = "numYearsLabel";
            numYearsLabel.Size = new Size(37, 32);
            numYearsLabel.TabIndex = 5;
            numYearsLabel.Text = "-1";
            // 
            // speedUpButton
            // 
            speedUpButton.Location = new Point(158, 18);
            speedUpButton.Margin = new Padding(2);
            speedUpButton.Name = "speedUpButton";
            speedUpButton.Size = new Size(44, 45);
            speedUpButton.TabIndex = 6;
            speedUpButton.Text = "+";
            speedUpButton.UseVisualStyleBackColor = true;
            speedUpButton.Click += speedUpButton_Click;
            // 
            // speedDownButton
            // 
            speedDownButton.Location = new Point(206, 18);
            speedDownButton.Margin = new Padding(2);
            speedDownButton.Name = "speedDownButton";
            speedDownButton.Size = new Size(44, 45);
            speedDownButton.TabIndex = 7;
            speedDownButton.Text = "-";
            speedDownButton.UseVisualStyleBackColor = true;
            speedDownButton.Click += speedDownButton_Click;
            // 
            // pauseButton
            // 
            pauseButton.Location = new Point(263, 15);
            pauseButton.Margin = new Padding(2);
            pauseButton.Name = "pauseButton";
            pauseButton.Size = new Size(94, 45);
            pauseButton.TabIndex = 12;
            pauseButton.Text = "Pause";
            pauseButton.UseVisualStyleBackColor = true;
            pauseButton.Click += pauseButton_Click;
            // 
            // checkboxCustomData
            // 
            checkboxCustomData.AutoSize = true;
            checkboxCustomData.Location = new Point(35, 453);
            checkboxCustomData.Name = "checkboxCustomData";
            checkboxCustomData.Size = new Size(289, 36);
            checkboxCustomData.TabIndex = 13;
            checkboxCustomData.Text = "Use custom attributes?";
            toolTip1.SetToolTip(checkboxCustomData, "On: Use attributes below\r\nOff: Use a random built-in");
            checkboxCustomData.UseVisualStyleBackColor = true;
            checkboxCustomData.CheckedChanged += checkboxCustomData_CheckedChanged;
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(146, 495);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(180, 39);
            nameTextBox.TabIndex = 14;
            toolTip1.SetToolTip(nameTextBox, "The creature's name");
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(35, 498);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(78, 32);
            nameLabel.TabIndex = 15;
            nameLabel.Text = "Name";
            // 
            // deathChanceLabel
            // 
            deathChanceLabel.AutoSize = true;
            deathChanceLabel.Location = new Point(35, 588);
            deathChanceLabel.Name = "deathChanceLabel";
            deathChanceLabel.Size = new Size(105, 32);
            deathChanceLabel.TabIndex = 16;
            deathChanceLabel.Text = "Death %";
            toolTip1.SetToolTip(deathChanceLabel, "\r\n");
            // 
            // deathChanceTextBox
            // 
            deathChanceTextBox.Location = new Point(146, 585);
            deathChanceTextBox.Name = "deathChanceTextBox";
            deathChanceTextBox.Size = new Size(180, 39);
            deathChanceTextBox.TabIndex = 17;
            toolTip1.SetToolTip(deathChanceTextBox, "An expression giving the chance of death.\r\nUse the `age` variable to get the creature's age.");
            // 
            // birthRateTextBox
            // 
            birthRateTextBox.Location = new Point(146, 540);
            birthRateTextBox.Name = "birthRateTextBox";
            birthRateTextBox.Size = new Size(180, 39);
            birthRateTextBox.TabIndex = 18;
            toolTip1.SetToolTip(birthRateTextBox, "Birth rate, currently unused");
            // 
            // numCreaturesToAddDropdown
            // 
            numCreaturesToAddDropdown.FormattingEnabled = true;
            numCreaturesToAddDropdown.Items.AddRange(new object[] { "1", "10", "100", "1000", "10000" });
            numCreaturesToAddDropdown.Location = new Point(121, 150);
            numCreaturesToAddDropdown.Name = "numCreaturesToAddDropdown";
            numCreaturesToAddDropdown.Size = new Size(111, 40);
            numCreaturesToAddDropdown.TabIndex = 13;
            numCreaturesToAddDropdown.Text = "1";
            numCreaturesToAddDropdown.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // addCreaturesLabel
            // 
            addCreaturesLabel.AutoSize = true;
            addCreaturesLabel.Location = new Point(238, 153);
            addCreaturesLabel.Name = "addCreaturesLabel";
            addCreaturesLabel.Size = new Size(125, 32);
            addCreaturesLabel.TabIndex = 14;
            addCreaturesLabel.Text = "creature(s)";
            // 
            // birthRateLabel
            // 
            birthRateLabel.AutoSize = true;
            birthRateLabel.Location = new Point(34, 543);
            birthRateLabel.Name = "birthRateLabel";
            birthRateLabel.Size = new Size(91, 32);
            birthRateLabel.TabIndex = 19;
            birthRateLabel.Text = "Birth %";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1019, 695);
            Controls.Add(birthRateLabel);
            Controls.Add(birthRateTextBox);
            Controls.Add(nameLabel);
            Controls.Add(numCreaturesToAddDropdown);
            Controls.Add(deathChanceTextBox);
            Controls.Add(deathChanceLabel);
            Controls.Add(addCreaturesLabel);
            Controls.Add(nameTextBox);
            Controls.Add(checkboxCustomData);
            Controls.Add(pauseButton);
            Controls.Add(speedDownButton);
            Controls.Add(speedUpButton);
            Controls.Add(numYearsLabel);
            Controls.Add(yearsLabel);
            Controls.Add(creaturesLabel);
            Controls.Add(creaturesListBox);
            Controls.Add(numCreaturesLabel);
            Controls.Add(addCreaturesButton);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button addCreaturesButton;
        private Label numCreaturesLabel;
        private System.Windows.Forms.Timer timer1;
        private ListBox creaturesListBox;
        private Label creaturesLabel;
        private Label yearsLabel;
        private Label numYearsLabel;
        private Button speedUpButton;
        private Button speedDownButton;
        private Button pauseButton;
        private ComboBox numCreaturesToAddDropdown;
        private Label nameLabel;
        private CheckBox checkboxCustomData;
        private TextBox nameTextBox;
        private Label addCreaturesLabel;
        private Label deathChanceLabel;
        private TextBox deathChanceTextBox;
        private ToolTip toolTip1;
        private TextBox birthRateTextBox;
        private Label birthRateLabel;
    }
}
