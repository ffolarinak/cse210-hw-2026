
using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing."
        )
    {
    }

    public void Run()
    {
        StartMessage();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            int remainingSeconds = (int)Math.Ceiling(
                (endTime - DateTime.Now).TotalSeconds
            );

            int breathDuration = Math.Min(4, remainingSeconds);

            Console.Write("Breathe in... ");
            ShowCountDown(breathDuration);
            Console.WriteLine();

            if (DateTime.Now >= endTime)
            {
                break;
            }

            remainingSeconds = (int)Math.Ceiling(
                (endTime - DateTime.Now).TotalSeconds
            );

            breathDuration = Math.Min(4, remainingSeconds);

            Console.Write("Breathe out... ");
            ShowCountDown(breathDuration);
            Console.WriteLine();
        }

        EndMessage();
    }
}
