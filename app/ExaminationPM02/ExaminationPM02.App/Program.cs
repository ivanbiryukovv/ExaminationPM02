using System;
using System.Collections.Generic;

public class Program
{
    public static int n;

    public static void Main(string[] args)
    {
        double rashod;

        Console.Write("Введите кол-во точек для ввода: ");
        while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.Write("Ошибка! Кол-во точек должно быть целым положительным числом: ");
        }

        int[] points = new int[n];
        Console.WriteLine("Введите уникальные положительные номера точек (через Enter по одной): ");
        for (int i = 0; i < n; i++)
        {
            int x;
            while (!int.TryParse(Console.ReadLine(), out x) || x < 1 || Array.IndexOf(points, x, 0, i) != -1)
            {
                Console.Write("Введите целое положительное число, которое еще не вводилось: ");
            }
            points[i] = x;
        }

        double[,] a = new double[n, n];

        const double INF = 1e15;

        Console.WriteLine("\nВведите расстояния между точками в км (если прямой дороги нет, введите 0):");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (i == j)
                {
                    a[i, j] = 0;
                    continue;
                }

                double dist;
                Console.Write($"Расстояние от точки {points[i]} до точки {points[j]}: ");
                while (!double.TryParse(Console.ReadLine(), out dist) || dist < 0)
                {
                    Console.Write("Расстояние должно быть неотрицательным числом: ");
                }

                a[i, j] = (dist == 0) ? INF : dist;
            }
        }

        Console.Write("\nВведите расход топлива на 100 км пути (в литрах): ");
        while (!double.TryParse(Console.ReadLine(), out rashod) || rashod <= 0)
        {
            Console.Write("Расход должен быть больше 0: ");
        }

        while (true)
        {
            Console.Write("Введите номер первой точки (или 0 для выхода): ");
            int p1Num;
            while (!int.TryParse(Console.ReadLine(), out p1Num) || p1Num < 0)
            {
                Console.Write("Введите положительный номер точки или 0: ");
            }

            if (p1Num == 0)
            {
                Console.WriteLine("Выход из программы...");
                break;
            }

            int idx1 = Array.IndexOf(points, p1Num);
            if (idx1 == -1)
            {
                Console.WriteLine($"Точка с номером {p1Num} не найдена на карте");
                continue;
            }

            Console.Write("Введите номер второй точки: ");
            int p2Num;
            while (!int.TryParse(Console.ReadLine(), out p2Num) || p2Num <= 0)
            {
                Console.Write("Введите положительный номер точки: ");
            }

            int idx2 = Array.IndexOf(points, p2Num);
            if (idx2 == -1)
            {
                Console.WriteLine($"Точка с номером {p2Num} не найдена на карте");
                continue;
            }

            double[] sortedA = Dijkstra(a, idx1);

            if (sortedA[idx2] >= INF)
            {
                Console.WriteLine($"Путь между точками {p1Num} и {p2Num} не существует.");
            }
            else
            {
                double minDistance = sortedA[idx2];
                double fuelNeeded = (minDistance / 100.0) * rashod;

                Console.WriteLine($"\nКратчайшее расстояние: {minDistance:F2} км");
                Console.WriteLine($"Необходимый расход топлива: {fuelNeeded:F2} л");

                List<int> path = new List<int>();
                int curr = idx2;
                path.Add(points[curr]);

                while (curr != idx1)
                {
                    for (int prev = 0; prev < n; prev++)
                    {
                        if (prev != curr && a[prev, curr] < INF)
                        {
                            if (Math.Abs((sortedA[prev] + a[prev, curr]) - sortedA[curr]) < 1e-7)
                            {
                                curr = prev;
                                path.Add(points[curr]);
                                break;
                            }
                        }
                    }
                }

                path.Reverse();
                Console.WriteLine("Маршрут: " + string.Join(" - ", path));
            }
        }
    }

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
