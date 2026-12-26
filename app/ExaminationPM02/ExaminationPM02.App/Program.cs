using System;

internal class Program
{


    public static int n; // Кол-во узлов графа

    static void Main(string[] args)
    {
        double rashod;
        int point1, point2;

        Console.WriteLine("Введите кол-во точек для ввода: ");
        while(!int.TryParse(Console.ReadLine(), out n) && Convert.ToInt32(Console.ReadLine()) > 0) 
        {
            Console.WriteLine("Кол-во точек должно быть целым положительным числом");
        }

        int[] points = new int[n];

        Console.WriteLine("Введите номера точек (через Enter по одной): ");
        for (int i = 0; i < n; i++)
        {
            var x = points[i];
            while(!int.TryParse(Console.ReadLine(), out x) && x < 1)
            {
                Console.WriteLine("Точка должна быть целым положительным числом");
            }
            points[i] = x;
        }

        double[,] a = new double [n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0;  j < n; j++)
            {
                Console.WriteLine("Введите расстояние между точкой " + (i + 1) + " и точкой " + (j + 1) + " : ");
                a[i, j] = Convert.ToDouble(Console.ReadLine());
            }
        }

        Console.WriteLine("Введите расход топлива на 100км пути: ");
        while (!double.TryParse(Console.ReadLine(), out rashod) && Convert.ToInt32(Console.ReadLine()) > 0)
        {
            Console.WriteLine("Расход должен быть больше 0");
        }

        Console.WriteLine("Введите номер первой точки: ");
        point1 = Convert.ToInt32(Console.ReadLine()) - 1;

        double[] sortedA = Dijkstra(a, points[point1]);

        Console.WriteLine("Кратчайшие расстояния от точки " + (points[point1]) + " до всех остальных точек: ");
        for (int i = 0; i < sortedA.Length; i++)
        {
            Console.WriteLine(sortedA[i]);
        }

        Console.WriteLine("Введите номер второй точки для определения кратчайшего пути между двумя точками: ");

        point2 = Convert.ToInt32(Console.ReadLine()) - 1;
        Console.WriteLine();
    }


    /* Реализация алгоритма Дейкстры для поиска кратчайших путей во взвешенном графе.
     * Входные данные:      а - матрица инцидентности взвешенного графа
     *                      v0 - номер вершины, для которой вычисляются кратчайшие расстояния
     *                           до остальных вершин
     * Выходные данные:     одномерный массив кратчайших расстояний от вершины а 
     *                      до каждой из вершин графа (включая саму вершину а)
     * "Внешние" данные:    n - количество узлов графа
     */
    private static double[] Dijkstra(double[,] a, int v0)
    {
        double[] dist = new double[n];
        bool[] vis = new bool[n];
        int unvis = n;
        int v;

        for (int i = 0; i < n; i++)
            dist[i] = Double.MaxValue;
        dist[v0] = 0.0;

        while (unvis > 0)
        {
            v = -1;
            for (int i = 0; i < n; i++)
            {
                if (vis[i])
                    continue;
                if ((v == -1) || (dist[v] > dist[i]))
                    v = i;
            }
            vis[v] = true;
            unvis--;
            for (int i = 0; i < n; i++)
            {
                if (dist[i] > dist[v] + a[v, i])
                    dist[i] = dist[v] + a[v, i];
            }
        }
        return dist;
    }
}
