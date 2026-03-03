using System;

namespace lab2_OOP_Kravchenko
{
    public class Tmatr
    {
        private double[,] data;
        public int Rows { get; private set; }
        public int Cols { get; private set; }

        public Tmatr(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            data = new double[rows, cols];
        }

        public void Resize(int newRows, int newCols)
        {
            double[,] newData = new double[newRows, newCols];
            for (int i = 0; i < Math.Min(Rows, newRows); i++)
                for (int j = 0; j < Math.Min(Cols, newCols); j++)
                    newData[i, j] = data[i, j];

            data = newData;
            Rows = newRows;
            Cols = newCols;
        }

        public double this[int r, int c]
        {
            get => data[r, c];
            set => data[r, c] = value;
        }
    }
}
