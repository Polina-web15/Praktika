using System;
using System.Collections.Generic;

namespace алгоритмы
{
    public class Search
    {
        // Глобальные переменные карты
        public static int n;
        public static int m;
        public static int[,] map;
        public static Dictionary<int, Driver> Drivers = new Dictionary<int, Driver>();

        
        public class Driver
        {
            public float X; 
            public float Y;
            public int CellX; 
            public int CellY;

            public Driver(float x, float y, int cellX, int cellY)
            {
                X = x;
                Y = y;
                CellX = cellX;
                CellY = cellY;
            }

            public override string ToString() => $"({X:F2}, {Y:F2}) → ячейка ({CellX}, {CellY})";
        }
        public static void Full()
        {
            Console.Write("Введите N (строки): ");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
                Console.Write("Некорректно. Введите положительное N: ");

            Console.Write("Введите M (столбцы): ");
            while (!int.TryParse(Console.ReadLine(), out m) || m <= 0)
                Console.Write("Некорректно. Введите положительное M: ");

            map = new int[n, m];
            Drivers.Clear();
        }

        public static void Input()
        {
            Console.Write("Введите количество водителей: ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count < 0)
            {
                Console.WriteLine("Некорректное количество.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nВодитель {i + 1}:");

                Console.Write("  Точная координата X: ");
                if (!float.TryParse(Console.ReadLine(), out float fx))
                {
                    Console.WriteLine("  Некорректный X.");
                    continue;
                }

                Console.Write("  Точная координата Y: ");
                if (!float.TryParse(Console.ReadLine(), out float fy))
                {
                    Console.WriteLine("  Некорректный Y.");
                    continue;
                }

                int cellX = (int)Math.Floor(fx);
                int cellY = (int)Math.Floor(fy);

               
                if (cellX < 0 || cellX >= n || cellY < 0 || cellY >= m)
                {
                    Console.WriteLine($"  Ячейка ({cellX}, {cellY}) вне карты {n}x{m}");
                    continue;
                }

                // Проверка: ячейка уже занята
                if (map[cellX, cellY] != 0)
                {
                    Console.WriteLine($"  Ячейка ({cellX}, {cellY}) уже занята водителем {map[cellX, cellY]}");
                    continue;
                }

                Console.Write("  ID водителя: ");
                if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
                {
                    Console.WriteLine("  Некорректный ID.");
                    continue;
                }

                if (Drivers.ContainsKey(id))
                {
                    Console.WriteLine("  Водитель с таким ID уже существует.");
                    continue;
                }

                
                Drivers[id] = new Driver(fx, fy, cellX, cellY);
                map[cellX, cellY] = id;

                Console.WriteLine($"  Водитель {id} добавлен: {Drivers[id]}");
            }
        }
        public static List<int> Order1(float targetX, float targetY)
        {
            
            List<int> IDs = new List<int>();
            if (targetX < 0 || targetX >= n || targetY < 0 || targetY >= m)
            {
                Console.WriteLine($"Ошибка: координаты ({targetX}, {targetY}) вне границ карты {n}x{m}");
                return new List<int>();
            }
          
            var people = new List<(int id, float distance)>();
            foreach (var el in Drivers)
            {
                float dx = el.Value.X - targetX;
                float dy = el.Value.Y - targetY;
                float S = dx * dx + dy * dy;
                people.Add((el.Key, S));
            }
            people.Sort((a, b) => a.distance.CompareTo(b.distance));
            int count = Math.Min(5, people.Count);
            for (int i = 0; i < count; i++)
            {
                IDs.Add(people[i].id);
            }
            return IDs;
        }

        public static List<int> Order2(float targetX, float targetY)
        {
            if (targetX < 0 || targetX >= n || targetY < 0 || targetY >= m)
            {
                Console.WriteLine($"Ошибка: координаты ({targetX}, {targetY}) вне границ карты {n}x{m}");
                return new List<int>();
            }
            var people = new List<(int id, float distance)>();
            
            foreach (var kvp in Drivers)
            {
                int id = kvp.Key;
                var driver = kvp.Value;
             
                float dx = driver.X - targetX;
                float dy = driver.Y - targetY;
                float distSq = dx * dx + dy * dy;
                people.Add((id, distSq));

            }
            var d = people.Count / 2;
            while (d >= 1)
            {
                for (var i = d; i < people.Count; i++)
                {
                    var j = i;
                    while ((j >= d) && (people[j - d].distance > people[j].distance))
                    {
                        var t = people[j];
                        people[j] = people[j - d];
                        people[j - d] = t;
                        j = j - d;
                    }
                }
                d = d / 2;
            }
            List<int> IDs = new List<int>();
            int count = Math.Min(5, people.Count);
            for (int i = 0; i < count; i++)
            {
                IDs.Add(people[i].id);
            }
            return IDs;
        }
        public static List<int> Order3(float targetX, float targetY)
        {
            List<int> IDs = new List<int>();
            if (targetX < 0 || targetX >= n || targetY < 0 || targetY >= m)
            {
                Console.WriteLine($"Ошибка: координаты ({targetX}, {targetY}) вне границ карты {n}x{m}");
                return new List<int>();
            }
            var people = new List<(int id, float dist)>();
           
            foreach (var kvp in Drivers)
            {
                int id = kvp.Key;
                var driver = kvp.Value;

                float dx = driver.X - targetX;
                float dy = driver.Y - targetY;
                float distSq = dx * dx + dy * dy;
                people.Add((id, distSq));

            }
            int length = people.Count;
           
            Stack<(int low, int high)> stack = new Stack<(int, int)>();
            stack.Push((0, length - 1));
            while (stack.Count > 0)
            {
                var (low, high) = stack.Pop();
                if (low < high)
                {
                    float pivot = people[high].dist;
                    int i = low;

                    for (int j = low; j < high; j++)
                    {
                      
                        if (people[j].dist < pivot)
                        {
                            (people[i], people[j]) = (people[j], people[i]); // обмен
                            i++;
                        }
                    }

                    (people[i], people[high]) = (people[high], people[i]);

                    int pivotIndex = i;
                    stack.Push((low, pivotIndex - 1));      // левый подмассив
                    stack.Push((pivotIndex + 1, high));     // правый подмассив
                }
            }
            int count = Math.Min(5, people.Count);
            for (int i = 0; i < count; i++)
            {
                IDs.Add(people[i].id);
            }

            return IDs;
        }

    }
}