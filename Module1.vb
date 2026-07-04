using System;
using System.Collections.Generic;
using System.Threading;

class SnakeGame
{
    static int width = 20, height = 20;
    static List<(int x, int y)> snake = new();
    static (int x, int y) food;
    static (int dx, int dy) dir = (1, 0);
    static int score = 0;
    static bool running = true;
    static Random rng = new Random();

    static void Main()
    {
        Console.CursorVisible = false;
        Console.WindowWidth = width + 2;
        Console.WindowHeight = height + 4;

        snake.Add((width / 2, height / 2));
        snake.Add((width / 2 - 1, height / 2));
        snake.Add((width / 2 - 2, height / 2));
        PlaceFood();

        while (running)
        {
            if (Console.KeyAvailable)
                HandleInput(Console.ReadKey(true).Key);

            Update();
            Draw();
            Thread.Sleep(150);
        }

        Console.Clear();
        Console.WriteLine($"Game Over! Your Score: {score}");
        Console.ReadKey();
    }

    static void PlaceFood()
    {
        do { food = (rng.Next(1, width - 1), rng.Next(1, height - 1)); }
        while (snake.Contains(food));
    }

    static void HandleInput(ConsoleKey key)
    {
        if (key == ConsoleKey.UpArrow    && dir != (0, 1))  dir = (0, -1);
        if (key == ConsoleKey.DownArrow  && dir != (0, -1)) dir = (0, 1);
        if (key == ConsoleKey.LeftArrow  && dir != (1, 0))  dir = (-1, 0);
        if (key == ConsoleKey.RightArrow && dir != (-1, 0)) dir = (1, 0);
    }

    static void Update()
    {
        var head = (snake[0].x + dir.dx, snake[0].y + dir.dy);

        // Wall or self collision
        if (head.Item1 <= 0 || head.Item1 >= width - 1 ||
            head.Item2 <= 0 || head.Item2 >= height - 1 ||
            snake.Contains(head))
        { running = false; return; }

        snake.Insert(0, head);

        if (head == food) { score += 10; PlaceFood(); }
        else snake.RemoveAt(snake.Count - 1);
    }

    static void Draw()
    {
        Console.SetCursorPosition(0, 0);
        Console.WriteLine($" Score: {score}  ");

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                    Console.Write('#');
                else if ((x, y) == snake[0])
                    Console.Write('O');
                else if (snake.Contains((x, y)))
                    Console.Write('o');
                else if ((x, y) == food)
                    Console.Write('*');
                else
                    Console.Write(' ');
            }
            Console.WriteLine();
        }
    }
}