
using System;
using System.Threading;
using System.Collections.Generic;
using System.IO;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public void SetDuration()
{
    while (true)
    {
        Console.Write("How long, in seconds, would you like for your session? ");

        string input = Console.ReadLine();

        if (int.TryParse(input, out int duration) && duration > 0)
        {
            _duration = duration;
            break;
        }

        Console.WriteLine("Please enter a valid positive number of seconds.");
    }
}

    public int GetDuration()
    {
        return _duration;
    }

    public void ShowSpinner(int seconds)
    {
        List<string> animation = new List<string>()
        {
            "|", "/", "-", "\\"
        };

        DateTime startTime = DateTime.Now;

        while ((DateTime.Now - startTime).TotalSeconds < seconds)
        {
            foreach (string symbol in animation)
            {
                Console.Write(symbol);
                Thread.Sleep(250);
                Console.Write("\b \b");
            }
        }
    }

public void ShowSpinnerUntil(DateTime endTime)
{
    List<string> animation = new List<string>()
    {
        "|", "/", "-", "\\"
    };

    int index = 0;

    while (DateTime.Now < endTime)
    {
        Console.Write(animation[index]);
        Thread.Sleep(100);
        Console.Write("\b \b");

        index = (index + 1) % animation.Count;
    }
}

    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    public void StartMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();
        SetDuration();

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
        Console.WriteLine();
    }

    
public void EndMessage()
{
    Console.WriteLine();
    Console.WriteLine("Good job!");
    ShowSpinner(2);
    Console.WriteLine();

    Console.WriteLine($"You have completed the {_name} for {_duration} seconds.");

    // Extra feature: Save completed activities to a history file.
    string historyEntry = $"{DateTime.Now}: {_name} - {_duration} seconds";

    File.AppendAllText("mindfulness_history.txt", historyEntry + Environment.NewLine);

    Console.WriteLine("Your session has been saved to your history.");

    ShowSpinner(3);
    Console.WriteLine();
}

}
