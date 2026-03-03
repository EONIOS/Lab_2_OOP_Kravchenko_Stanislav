using System;
using System.Windows.Forms;

namespace lab2_OOP_Kravchenko
{
    public partial class Form1 : Form
    {
        Tmatr myMatrix = new Tmatr(1, 1);

        public Form1()
        {
            InitializeComponent();
            gridMatrix.AllowUserToAddRows = false;
        }
        private void Display(int startR, int startC, int endR, int endC)
        {
            gridMatrix.RowCount = endR - startR;
            gridMatrix.ColumnCount = endC - startC;

            for (int i = 0; i < (endR - startR); i++)
            {
                gridMatrix.Rows[i].HeaderCell.Value = (startR + i + 1).ToString();
                for (int j = 0; j < (endC - startC); j++)
                {
                    gridMatrix.Columns[j].HeaderCell.Value = (startC + j + 1).ToString();
                    gridMatrix.Rows[i].Cells[j].Value = myMatrix[startR + i, startC + j];
                }
            }
        }

        private void btnResize_Click(object sender, EventArgs e)
        {
            int r = (int)numRows.Value;
            int c = (int)numCols.Value;
            myMatrix.Resize(r, c);
            Display(0, 0, r, c);
        }

        private void btnShowSub_Click(object sender, EventArgs e)
        {
            int r = Math.Min(2, myMatrix.Rows);
            int c = Math.Min(2, myMatrix.Cols);
            Display(0, 0, r, c);
            MessageBox.Show($"Показано підматрицю {r}x{c}");
        }

        private void gridMatrix_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var cellValue = gridMatrix.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                if (cellValue != null && double.TryParse(cellValue.ToString(), out double result))
                {
                    myMatrix[e.RowIndex, e.ColumnIndex] = result;
                }
            }
        }
    }
}
