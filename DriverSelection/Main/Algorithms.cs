using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main
{

    public static class Algorithms
    {
        
        public static List<Driver> LinearSearch(List<Driver> drivers, int orderX, int orderY, int count = 5)
        {
            List<Driver> sorted = new List<Driver>(drivers);

            sorted.Sort((a, b) =>
            {
                double distA = GetDistance(a.X, a.Y, orderX, orderY);
                double distB = GetDistance(b.X, b.Y, orderX, orderY);
                return distA.CompareTo(distB);
            });

            return sorted.Take(count).ToList();
        }

        public static List<Driver> BubbleSortSearch(List<Driver> drivers, int orderX, int orderY, int count = 5)
        {
            List<Driver> list = new List<Driver>(drivers);
            int n = list.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    double distJ = GetDistance(list[j].X, list[j].Y, orderX, orderY);
                    double distJ1 = GetDistance(list[j + 1].X, list[j + 1].Y, orderX, orderY);

                    if (distJ > distJ1)
                    {
                        Driver temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }

            return list.Take(count).ToList();
        }

        public static List<Driver> TopNSearch(List<Driver> drivers, int orderX, int orderY, int count = 5)
        {
            List<Driver> topDrivers = new List<Driver>();
            List<double> topDistances = new List<double>();

            foreach (Driver driver in drivers)
            {
                double dist = GetDistance(driver.X, driver.Y, orderX, orderY);

                if (topDrivers.Count < count)
                {
                    topDrivers.Add(driver);
                    topDistances.Add(dist);
                }
                else
                {
                    // Ищем самого далёкого в текущем топе
                    int maxIndex = 0;
                    for (int i = 1; i < topDistances.Count; i++)
                    {
                        if (topDistances[i] > topDistances[maxIndex])
                            maxIndex = i;
                    }

                    // Если текущий водитель ближе - заменяем
                    if (dist < topDistances[maxIndex])
                    {
                        topDrivers[maxIndex] = driver;
                        topDistances[maxIndex] = dist;
                    }
                }
            }

            // Сортируем итоговые 5 по дистанции
            topDrivers.Sort((a, b) =>
            {
                double distA = GetDistance(a.X, a.Y, orderX, orderY);
                double distB = GetDistance(b.X, b.Y, orderX, orderY);
                return distA.CompareTo(distB);
            });

            return topDrivers;
        }
        public static double GetDistance(int x1, int y1, int x2, int y2)
        {
            int dx = x1 - x2;
            int dy = y1 - y2;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
