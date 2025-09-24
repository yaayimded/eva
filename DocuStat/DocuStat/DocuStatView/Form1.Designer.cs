namespace DocuStatView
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
            menuStrip = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            openFieldDialog = new ToolStripMenuItem();
            countWordsMenuItem = new ToolStripMenuItem();
            textBox = new TextBox();
            listBox = new ListBox();
            characterCount = new Label();
            characterCount2 = new Label();
            sentenceCount = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBoxIgnoredWords = new TextBox();
            numericUpDownLength = new NumericUpDown();
            numericUpDownOccurence = new NumericUpDown();
            menuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLength).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownOccurence).BeginInit();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(800, 24);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { openFieldDialog, countWordsMenuItem });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(37, 20);
            toolStripMenuItem1.Text = "File";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // openFieldDialog
            // 
            openFieldDialog.Name = "openFieldDialog";
            openFieldDialog.Size = new Size(142, 22);
            openFieldDialog.Text = "Open file";
            // 
            // countWordsMenuItem
            // 
            countWordsMenuItem.Name = "countWordsMenuItem";
            countWordsMenuItem.Size = new Size(142, 22);
            countWordsMenuItem.Text = "Count words";
            // 
            // textBox
            // 
            textBox.Location = new Point(9, 29);
            textBox.Multiline = true;
            textBox.Name = "textBox";
            textBox.ReadOnly = true;
            textBox.ScrollBars = ScrollBars.Vertical;
            textBox.Size = new Size(423, 292);
            textBox.TabIndex = 1;
            // 
            // listBox
            // 
            listBox.FormattingEnabled = true;
            listBox.ItemHeight = 15;
            listBox.Location = new Point(444, 29);
            listBox.Name = "listBox";
            listBox.Size = new Size(349, 289);
            listBox.TabIndex = 2;
            // 
            // characterCount
            // 
            characterCount.AutoSize = true;
            characterCount.Location = new Point(11, 336);
            characterCount.Name = "characterCount";
            characterCount.Size = new Size(95, 15);
            characterCount.TabIndex = 3;
            characterCount.Text = "Character count:";
            // 
            // characterCount2
            // 
            characterCount2.AutoSize = true;
            characterCount2.Location = new Point(8, 367);
            characterCount2.Name = "characterCount2";
            characterCount2.Size = new Size(186, 15);
            characterCount2.TabIndex = 4;
            characterCount2.Text = "Non-whitespace character count: ";
            // 
            // sentenceCount
            // 
            sentenceCount.AutoSize = true;
            sentenceCount.Location = new Point(9, 407);
            sentenceCount.Name = "sentenceCount";
            sentenceCount.Size = new Size(95, 15);
            sentenceCount.TabIndex = 5;
            sentenceCount.Text = "Sentence count: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(447, 341);
            label1.Name = "label1";
            label1.Size = new Size(133, 15);
            label1.TabIndex = 6;
            label1.Text = "Minimum word length: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(448, 374);
            label2.Name = "label2";
            label2.Size = new Size(124, 15);
            label2.TabIndex = 7;
            label2.Text = "Minimum occurence: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(444, 411);
            label3.Name = "label3";
            label3.Size = new Size(86, 15);
            label3.TabIndex = 8;
            label3.Text = "Ignored words:";
            // 
            // textBoxIgnoredWords
            // 
            textBoxIgnoredWords.Location = new Point(540, 405);
            textBoxIgnoredWords.Name = "textBoxIgnoredWords";
            textBoxIgnoredWords.Size = new Size(249, 23);
            textBoxIgnoredWords.TabIndex = 9;
            // 
            // numericUpDownLength
            // 
            numericUpDownLength.Location = new Point(587, 340);
            numericUpDownLength.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numericUpDownLength.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownLength.Name = "numericUpDownLength";
            numericUpDownLength.Size = new Size(111, 23);
            numericUpDownLength.TabIndex = 10;
            numericUpDownLength.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numericUpDownOccurence
            // 
            numericUpDownOccurence.Location = new Point(587, 372);
            numericUpDownOccurence.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numericUpDownOccurence.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownOccurence.Name = "numericUpDownOccurence";
            numericUpDownOccurence.Size = new Size(111, 23);
            numericUpDownOccurence.TabIndex = 11;
            numericUpDownOccurence.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(numericUpDownOccurence);
            Controls.Add(numericUpDownLength);
            Controls.Add(textBoxIgnoredWords);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(sentenceCount);
            Controls.Add(characterCount2);
            Controls.Add(characterCount);
            Controls.Add(listBox);
            Controls.Add(textBox);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "Form1";
            Text = "Form1";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLength).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownOccurence).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem openFieldDialog;
        private ToolStripMenuItem countWordsMenuItem;
        private TextBox textBox;
        private ListBox listBox;
        private Label characterCount;
        private Label characterCount2;
        private Label sentenceCount;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBoxIgnoredWords;
        private NumericUpDown numericUpDownLength;
        private NumericUpDown numericUpDownOccurence;
    }
}
