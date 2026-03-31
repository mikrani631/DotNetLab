using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_1_Aarju_Mikrani
{
    internal class Program15
    {
       /* static void Main(string[] args)
        {
            int rows1, cols1, rows2, cols2;

            // Input size of first matrix
            Console.Write("Enter number of rows for Matrix 1: ");
            rows1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter number of columns for Matrix 1: ");
            cols1 = Convert.ToInt32(Console.ReadLine());

            // Input size of second matrix
            Console.Write("Enter number of rows for Matrix 2: ");
            rows2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter number of columns for Matrix 2: ");
            cols2 = Convert.ToInt32(Console.ReadLine());

            // Check if multiplication is possible
            if (cols1 != rows2)
            {
                Console.WriteLine("Matrix multiplication not possible! Columns of Matrix 1 must equal rows of Matrix 2.");
                return;
            }

            int[,] matrix1 = new int[rows1, cols1];
            int[,] matrix2 = new int[rows2, cols2];
            int[,] result = new int[rows1, cols2];

            // Input first matrix
            Console.WriteLine("\nEnter elements of Matrix 1:");
            for (int i = 0; i < rows1; i++)
            {
                for (int j = 0; j < cols1; j++)
                {
                    Console.Write($"Element [{i},{j}]: ");
                    matrix1[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            // Input second matrix
            Console.WriteLine("\nEnter elements of Matrix 2:");
            for (int i = 0; i < rows2; i++)
            {
                for (int j = 0; j < cols2; j++)
                {
                    Console.Write($"Element [{i},{j}]: ");
                    matrix2[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            // Matrix multiplication
            for (int i = 0; i < rows1; i++)
            {
                for (int j = 0; j < cols2; j++)
                {
                    result[i, j] = 0;
                    for (int k = 0; k < cols1; k++)
                    {
                        result[i, j] += matrix1[i, k] * matrix2[k, j];
                    }
                }
            }

            // Display result
            Console.WriteLine("\nResultant Matrix after multiplication:");
            for (int i = 0; i < rows1; i++)
            {
                for (int j = 0; j < cols2; j++)
                {
                    Console.Write(result[i, j] + "\t");
                }
                Console.WriteLine();
            }

            Console.ReadLine();
        }*/
    }
}
