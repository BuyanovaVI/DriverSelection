using Main;

List<Driver> drivers = new List<Driver>
{
    new Driver { Id = 1,  X = 0,  Y = 0  },
    new Driver { Id = 2,  X = 3,  Y = 4  },
    new Driver { Id = 3,  X = 1,  Y = 1  },
    new Driver { Id = 4,  X = 7,  Y = 2  },
    new Driver { Id = 5,  X = 5,  Y = 5  },
    new Driver { Id = 6,  X = 2,  Y = 8  },
    new Driver { Id = 7,  X = 9,  Y = 9  },
    new Driver { Id = 8,  X = 4,  Y = 1  },
    new Driver { Id = 9,  X = 6,  Y = 3  },
    new Driver { Id = 10, X = 0,  Y = 5  },
};

int orderX = 4;
int orderY = 4;

Console.WriteLine($"Заказ на позиции: ({orderX}, {orderY})");
Console.WriteLine("-------------------------------------------");

Console.WriteLine("Алгоритм 1 - LinearSearch:");
PrintResult(Algorithms.LinearSearch(drivers, orderX, orderY), orderX, orderY);

Console.WriteLine("Алгоритм 2 - BubbleSortSearch:");
PrintResult(Algorithms.BubbleSortSearch(drivers, orderX, orderY), orderX, orderY);

Console.WriteLine("Алгоритм 3 - TopNSearch:");
PrintResult(Algorithms.TopNSearch(drivers, orderX, orderY), orderX, orderY);

static void PrintResult(List<Driver> result, int orderX, int orderY)
{
    foreach (Driver d in result)
    {
        double dist = Algorithms.GetDistance(d.X, d.Y, orderX, orderY);
        Console.WriteLine($"  Id={d.Id}  позиция=({d.X},{d.Y})  расстояние={dist:F2}");
    }
    Console.WriteLine();
}