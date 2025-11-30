using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAT102_Assessment3_Banki_Balazs_MatrixRotationRadiant
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[,] matrixA = new double[3, 3]
            {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9}
            };
            double angle = 45.0 * (Math.PI / 180); // Rotation angle in radiant 
                                                   // Convert degrees to radians
            double cosAngle = Math.Cos(angle);      // Calculate cosine of the angle 
            double sinAngle = Math.Sin(angle);      // Calculate sine of the angle

            double[,] rotationMatrix =
            {
                {cosAngle, -sinAngle, 0},
                {sinAngle, cosAngle, 0},
                {0, 0, 1}
            };
            double[,] rotatedMatrix = MultiplyMatrices(matrixA, rotationMatrix); // Multiply the original matrix by the rotation matrix
            Console.WriteLine("Original Matrix:");
            PrintMatrix(matrixA);                   // Print the original matrix
            Console.WriteLine("\nRotation Matrix:");
            PrintMatrix(rotationMatrix);            // Print the rotation matrix
            Console.WriteLine("\nRotated Matrix:");
            PrintMatrix(rotatedMatrix);             // Print the rotated matrix

        }
        public static double[,] MultiplyMatrices(double[,] matrixA, double[,] rotationMatrix)  // Method to multiply two matrices
        {
            int rowsA = matrixA.GetLength(0);                           // Getting number of rows in matrix A
            int colsA = matrixA.GetLength(1);                           // Getting number of columns in matrix A
            int rowsB = rotationMatrix.GetLength(0);                    // Getting number of rows in matrix B
            int colsB = rotationMatrix.GetLength(1);                    // Getting number of columns in matrix B
            double[,] result = new double[rowsA, colsB];                // Creating result matrix
            for (int i = 0; i < rowsA; i++)                             // Looping through rows of matrix A
            {
                for (int j = 0; j < colsB; j++)                         // Looping through columns of matrix B
                {
                    for (int k = 0; k < colsA; k++)                     // Looping through columns of matrix A
                    {
                        result[i, j] += matrixA[i, k] * rotationMatrix[k, j];      // Multiplying and adding corresponding elements
                    }
                }
            }
            return result;                                              // Returning result matrix
        }
        static void PrintMatrix(double[,] matrix)                          // Method to print a matrix
        {
            int rows = matrix.GetLength(0);                             // Getting number of rows
            int cols = matrix.GetLength(1);                             // Getting number of columns
            for (int i = 0; i < rows; i++)                              // Looping through rows
            {
                for (int j = 0; j < cols; j++)                          // Looping through columns
                {
                    Console.Write(matrix[i, j] + " ");                  // Printing each element followed by a space
                }
                Console.WriteLine();                                    // Moving to the next line after each row
            }




        }
    }
}
