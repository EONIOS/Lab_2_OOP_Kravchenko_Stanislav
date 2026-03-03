namespace lab2_OOP_Kravchenko
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        /// <param name="disposing"
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code


        private void InitializeComponent()
        {
            gridMatrix = new DataGridView();
            numRows = new NumericUpDown();
            numCols = new NumericUpDown();
            btnResize = new Button();
            btnShowSub = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)gridMatrix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRows).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCols).BeginInit();
            SuspendLayout();
            
            gridMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridMatrix.Location = new Point(12, 12);
            gridMatrix.Name = "gridMatrix";
            gridMatrix.RowHeadersWidth = 51;
            gridMatrix.Size = new Size(561, 303);
            gridMatrix.TabIndex = 0;

            numRows.Location = new Point(599, 269);
            numRows.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numRows.Name = "numRows";
            numRows.Size = new Size(150, 27);
            numRows.TabIndex = 1;
            numRows.Value = new decimal(new int[] { 1, 0, 0, 0 });

            numCols.Location = new Point(599, 354);
            numCols.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCols.Name = "numCols";
            numCols.Size = new Size(150, 27);
            numCols.TabIndex = 2;
            numCols.Value = new decimal(new int[] { 1, 0, 0, 0 });
 
            btnResize.Location = new Point(78, 368);
            btnResize.Name = "btnResize";
            btnResize.Size = new Size(185, 57);
            btnResize.TabIndex = 3;
            btnResize.Text = "Оновити розмір";
            btnResize.UseVisualStyleBackColor = true;
            btnResize.Click += btnResize_Click;

            btnShowSub.Location = new Point(308, 368);
            btnShowSub.Name = "btnShowSub";
            btnShowSub.Size = new Size(185, 57);
            btnShowSub.TabIndex = 4;
            btnShowSub.Text = "Вивести підматрицю";
            btnShowSub.UseVisualStyleBackColor = true;
            btnShowSub.Click += btnShowSub_Click;
 
            label1.AutoSize = true;
            label1.Location = new Point(599, 246);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 5;
            label1.Text = "Рядки";

            label2.AutoSize = true;
            label2.Location = new Point(599, 322);
            label2.Name = "label2";
            label2.Size = new Size(63, 20);
            label2.TabIndex = 6;
            label2.Text = "Стовпці";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnShowSub);
            Controls.Add(btnResize);
            Controls.Add(numCols);
            Controls.Add(numRows);
            Controls.Add(gridMatrix);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)gridMatrix).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRows).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCols).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView gridMatrix;
        private NumericUpDown numRows;
        private NumericUpDown numCols;
        private Button btnResize;
        private Button btnShowSub;
        private Label label1;
        private Label label2;
    }
}
