
using System;
using System.Collections.Generic;

public class ReflectionActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    private Random _random;

    public ReflectionActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience."
        )
    {
        _random = new Random();

        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you overcame a challenge.",
            "Think of a time when you accomplished something meaningful."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "What did you learn about yourself?",
            "How did you feel during this experience?",
            "What made this experience challenging?",
            "Who helped you during this experience?",
            "How can you use what you learned in the future?",
            "What personal strength did you demonstrate?",
            "How did this experience change you?"
        };
    }

    public void Run()
    {
        StartMessage();

        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();

        string prompt = _prompts[_random.Next(_prompts.Count)];
        Console.WriteLine($"--- {prompt} ---");

        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press Enter to continue.");
        Console.ReadLine();

        Console.WriteLine("Now reflect on the following questions:");

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        List<string> usedQuestions = new List<string>();

        while (DateTime.Now < endTime)
        {
            if (usedQuestions.Count == _questions.Count)
            {
                usedQuestions.Clear();
            }

            int index;

            do
            {
                index = _random.Next(_questions.Count);
            }
            while (usedQuestions.Contains(_questions[index]));

            string question = _questions[index];
            usedQuestions.Add(question);

            Console.WriteLine();
            Console.WriteLine(question);
            ShowSpinnerUntil(endTime);
        }

        EndMessage();
    }
}
