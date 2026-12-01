
using System;
using System.Collections.Generic;
using System.Diagnostics;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _responses;
    private Random _random;

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by listing as many things as you can in a certain area."
        )
    {
        _random = new Random();

        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths you are grateful for?",
            "Who have you helped this week?",
            "What are things that make you happy?",
            "What are things you enjoy doing with your family?",
            "What are challenges you have overcome?"
        };

        _responses = new List<string>();
    }

    public void Run()
    {
        StartMessage();

        string prompt = _prompts[_random.Next(_prompts.Count)];

        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"--- {prompt} ---");

        Console.WriteLine();
        Console.Write("You may begin in: ");
        ShowCountDown(5);

        Console.WriteLine();
        Console.WriteLine("Start listing your answers. Press Enter after each answer.");
        Console.WriteLine();

        _responses.Clear();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

       while (DateTime.Now < endTime)
{
    Console.Write("> ");

    string answer = "";

    while (DateTime.Now < endTime)
    {
        if (Console.KeyAvailable)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }
            else if (key.Key == ConsoleKey.Backspace)
            {
                if (answer.Length > 0)
                {
                    answer = answer.Substring(0, answer.Length - 1);
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                answer += key.KeyChar;
                Console.Write(key.KeyChar);
            }
        }
    }

    if (!string.IsNullOrWhiteSpace(answer))
    {
        _responses.Add(answer);
    }
}

        Console.WriteLine();
        Console.WriteLine($"You listed {_responses.Count} items!");

        EndMessage();
    }
}
