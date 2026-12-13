using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("How to Build a Robot", "Tech World", 600);
        video1.AddComment(new Comment("Liamm", "This was very helpful."));
        video1.AddComment(new Comment("James", "I learned a lot."));
        video1.AddComment(new Comment("Emma", "Great video."));
        videos.Add(video1);

        Video video2 = new Video("Easy Pasta Recipe", "Food Channel", 420);
        video2.AddComment(new Comment("Sarah", "The pasta tasted great."));
        video2.AddComment(new Comment("Mike", "I will try this recipe."));
        video2.AddComment(new Comment("John", "Very easy to follow."));
        videos.Add(video2);

        Video video3 = new Video("Beginner Guitar Lesson", "Music Room", 900);
        video3.AddComment(new Comment("Alex", "This helped me play guitar."));
        video3.AddComment(new Comment("Mia", "Please make another lesson."));
        video3.AddComment(new Comment("Noah", "Good explanation."));
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.DisplayVideo();
        }
    }
}