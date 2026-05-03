using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dz252525
{
    public class Matrix
    {
        private double[,] values;

        private int grade { get; set; }
        private int rows { get; }
        private int cols { get; }
        public Matrix(double[,] values)
        {
            this.values = values;

            rows = values.GetLength(0);
            cols = values.GetLength(0);

            if (rows == cols)
            {
                grade = cols;
            }
            else if (rows > cols)
            {
                grade = cols;
            }
            else
            {
                grade = rows;
            }
        }
        public double this[int r, int c]
        {
            get
            {
                if (r >= 0 && r < rows && c >= 0 && c < cols)
                    return this.values[r, c];
                else
                    Console.WriteLine("ошибка");
                return -1;
            }
            set
            {
                if (r >= 0 && r < rows && c >= 0 && c < cols)
                    this.values[r, c] = value;
                else
                    Console.WriteLine("ошибка");
            }
        }
        public void Print()
        {
            for (int i = 0; i < this.rows; i++)
            {
                for (int j = 0; j < this.cols; j++)
                {
                    Console.Write($"{this[i, j]} ");
                }
                Console.WriteLine();
            }
        }
        public static Matrix operator *(Matrix left, Matrix right)
        {
            if (left.cols != right.rows)
            {
                return new Matrix(new double[1, 1] { { -1 } });
            }

            int rows = left.rows;
            int cols = right.cols;
            double[,] result = new double[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < left.cols; k++)
                    {
                        sum += left[i, k] * right[k, j];
                    }
                    result[i, j] = sum;
                }
            }

            return new Matrix(result);
        }
        public static Matrix operator +(Matrix left, Matrix right)
        {
            double[,] result;
            if (left.rows != right.rows || left.cols != right.cols)
            {
                result = new double[1, 1] { { -1 } };
                return new Matrix(result);
            }

            result = new double[left.rows, right.cols];

            for (int i = 0; i < left.rows; i++)
            {
                for (int j = 0; j < left.cols; j++)
                {
                    result[i, j] = left[i, j] + right[i, j];
                }
            }

            return new Matrix(result);
        }
        public static Matrix operator +(Matrix left, double right)
        {
            double[,] result;
            result = new double[left.rows, left.cols];

            for (int i = 0; i < left.rows; i++)
            {
                for (int j = 0; j < left.cols; j++)
                {
                    result[i, j] = left[i, j] + right;
                }
            }

            return new Matrix(result);
        }
        public static Matrix operator -(Matrix left, Matrix right)
        {
            double[,] result;
            if (left.rows != right.rows || left.cols != right.cols)
            {
                result = new double[1, 1] { { -1 } };
                return new Matrix(result);
            }

            result = new double[left.rows, right.cols];

            for (int i = 0; i < left.rows; i++)
            {
                for (int j = 0; j < left.cols; j++)
                {
                    result[i, j] = left[i, j] - right[i, j];
                }
            }

            return new Matrix(result);
        }
        public static Matrix operator -(Matrix left, double right)
        {
            double[,] temp;
            temp = new double[left.rows, left.cols];

            for (int i = 0; i < left.rows; i++)
            {
                for (int j = 0; j < left.cols; j++)
                {
                    temp[i, j] = left[i, j] - right;
                }
            }

            return new Matrix(temp);
        }
        public static bool operator <(Matrix left, Matrix right)
        {
            double sum1 = 0, sum2 = 0;
            for (int i = 0; i < left.rows; i++)
            {
                for (int j = 0; j < left.cols; j++)
                {
                    sum1 += left[i, j];
                }
            }
            for (int i = 0; i < right.rows; i++)
            {
                for (int j = 0; j < right.cols; j++)
                {
                    sum2 += right[i, j];
                }
            }

            return sum1 < sum2;
        }

        public static bool operator >(Matrix left, Matrix right)
        {
            double sum1 = 0, sum2 = 0;
            for (int i = 0; i < left.rows; i++)
            {
                for (int j = 0; j < left.cols; j++)
                {
                    sum1 += left[i, j];
                }
            }
            for (int i = 0; i < right.rows; i++)
            {
                for (int j = 0; j < right.cols; j++)
                {
                    sum2 += right[i, j];
                }
            }

            return sum1 > sum2;
        }

        public static bool operator ==(Matrix left, Matrix right)
        {
            double sum1 = 0, sum2 = 0;
            for (int i = 0; i < left.rows; i++)
            {
                for (int j = 0; j < left.cols; j++)
                {
                    sum1 += left[i, j];
                }
            }
            for (int i = 0; i < right.rows; i++)
            {
                for (int j = 0; j < right.cols; j++)
                {
                    sum2 += right[i, j];
                }
            }

            return sum1 == sum2;
        }

        public static bool operator !=(Matrix left, Matrix right)
        {
            return !(left == right);
        }
    }

}
