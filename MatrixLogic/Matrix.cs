using System;

namespace MatrixLogic
{
    //(Логика)
    public class MyMatrix
    {
        private double[,] _data;
        public int Rows { get; }
        public int Cols { get; }

        public MyMatrix(int n, int m)
        {
            Rows = n;
            Cols = m;
            _data = new double[n, m];
        }

        public void SetElement(int i, int j, double val) => _data[i, j] = val;
        public double GetElement(int i, int j) => _data[i, j];
    }
}