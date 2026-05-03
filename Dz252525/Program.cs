using System;

namespace Dz252525
{
    internal class Programm
    {
        static void Main(string[] args)
        {
            double[,] val = new double[2, 2] 
            { 
                { 2, 2 }, 
                { 5, 4 } 
            }; 
            Matrix obj = new Matrix(val);
            obj.Print();

        }
    }
}