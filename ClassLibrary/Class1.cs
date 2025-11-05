namespace ClassLibrary
{
    using System;

    public class SquareMatrix
    {
        private double[,] matrix;

        public int Size
        {
            get { return matrix.GetLength(0); }
        }

        public double this[int row, int col]
        {
            get { return matrix[row, col]; }
            set { matrix[row, col] = value; }
        }

        public SquareMatrix(int size)
        {
            if (size <= 0)
                throw new ArgumentException("Размерность матрицы должна быть положительным числом.");

            matrix = new double[size, size];
        }

        public SquareMatrix(double[,] initialMatrix)
        {
            if (initialMatrix.GetLength(0) != initialMatrix.GetLength(1))
                throw new ArgumentException("Матрица должна быть квадратной.");

            matrix = initialMatrix;
        }

        public double CalculateDiagonalProductOrSum(params int[] diagonals)
        {
            if (diagonals.Length == 0)
            {
                double sum = 0;
                for (int d = -Size + 1; d < Size; d++)
                {
                    for (int i = 0; i < Size; i++)
                    {
                        int j = i + d;
                        if (j >= 0 && j < Size)
                        {
                            sum += matrix[i, j];
                        }
                    }
                }
                return sum;
            }

            double product = 1;
            bool hasElements = false;

            foreach (int d in diagonals)
            {
                for (int i = 0; i < Size; i++)
                {
                    int j = i + d;
                    if (j >= 0 && j < Size)
                    {

                        product *= matrix[i, j];
                        hasElements = true;
                    }
                }
            }
            return hasElements ? product : 0;
        }
    }
}
