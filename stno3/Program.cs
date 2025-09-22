using System;
using System.Threading;

class Program
{
    static void Main()
    {
        CancellationTokenSource cts = new CancellationTokenSource();
        CancellationToken token = cts.Token;

        ThreadPool.QueueUserWorkItem(_ => RunProgressBar(token));

        Console.WriteLine("Legv etmek ucun ESC duymesini basin.");

        while (true)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(intercept: true).Key;
                if (key == ConsoleKey.Escape)
                {
                    cts.Cancel(); 
                    break;
                }
            }

            Thread.Sleep(50); 
        }

        Console.ReadLine();
    }

    static void RunProgressBar(CancellationToken token)
    {
        const int total = 100;
        const int delay = 100;

        for (int progress = 0; progress <= total; progress++)
        {
            if (token.IsCancellationRequested)
            {
                Console.WriteLine("\nYuklenme legv edildi!");
                return;
            }

            DrawProgressBar(progress, total);

            if (progress == total)
            {
                Console.WriteLine("\nYuklenme tamamlandi!");
                return;
            }

            Thread.Sleep(delay);
        }
    }

    static void DrawProgressBar(int progress, int total)
    {
        int barLength = 20;
        int filledLength = progress * barLength / total;
        string bar = "[" + new string('#', filledLength) + new string('.', barLength - filledLength) + $"] {progress}%";

        Console.SetCursorPosition(0, 1); 
        Console.Write(bar);
    }
}

