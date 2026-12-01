using System;
using System.Collections.Generic;

namespace RouteCounter
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] adjacencyMatrix = new int[,]
            {
                // A  B  C  D  E  F  G
                { 0, 1, 1, 1, 0, 0, 0 }, // A
                { 0, 0, 0, 1, 1, 1, 0 }, // B
                { 0, 0, 0, 0, 1, 1, 0 }, // C
                { 0, 0, 0, 0, 0, 0, 1 }, // D
                { 0, 0, 0, 0, 0, 0, 1 }, // E
                { 0, 0, 0, 0, 0, 0, 1 }, // F
                { 0, 0, 0, 0, 0, 0, 0 }  // G
            };

            string[] vertexNames = { "A", "B", "C", "D", "E", "F", "G" };

            int startVertex = 0; // A
            int endVertex = 6;   // G

            int routesCount = CountRoutes(adjacencyMatrix, startVertex, endVertex);

            Console.WriteLine($"Количество маршрутов из {vertexNames[startVertex]} в {vertexNames[endVertex]}: {routesCount}");
        }

        static int CountRoutes(int[,] matrix, int start, int end)
        {
            int n = matrix.GetLength(0); // Количество вершин
            int[] dp = new int[n];       // Массив для хранения путей

            dp[start] = 1;

            for (int i = 0; i < n; i++)
            {
                if (dp[i] > 0)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (matrix[i, j] == 1)
                        {
                            dp[j] += dp[i];
                        }
                    }
                }
            }

            return dp[end];
        }
    }
}