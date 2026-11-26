
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create the first video
        Video video1 = new Video("Learning C# Programming", "John Smith", 600);
        video1.AddComment(new Comment("Mary", "This tutorial is very helpful."));
        video1.AddComment(new Comment("David", "I learned something new today."));
        video1.AddComment(new Comment("Grace", "Thank you for sharing."));
        
        // Create the second video
        Video video2 = new Video("How to Cook Jollof Rice", "Food with Ada", 480);
        video2.AddComment(new Comment("Peter", "This looks delicious!"));
        video2.AddComment(new Comment("Joy", "I will try this recipe."));
        video2.AddComment(new Comment("Sarah", "My family loves jollof rice."));

        // Create the third video
        Video video3 = new Video("Daily Exercise for Beginners", "Fitness World", 720);
        video3.AddComment(new Comment("Paul", "Great workout!"));
        video3.AddComment(new Comment("Linda", "Easy to follow."));
        video3.AddComment(new Comment("Michael", "I feel healthier already."));

        // Create the fourth video
        Video video4 = new Video("Beautiful Places in Nigeria", "Travel Africa", 900);
        video4.AddComment(new Comment("Esther", "Nigeria is beautiful."));
        video4.AddComment(new Comment("Daniel", "I love these locations."));
        video4.AddComment(new Comment("Faith", "I want to visit these places."));

        // Put all videos in a list
        List<Video> videos = new List<Video>
        {
            video1,
            video2,
            video3,
            video4
        };

        // Display each video and its comments
        foreach (Video video in videos)
        {
            video.DisplayVideo();
            Console.WriteLine("------------------------------");
        }
    }
}
