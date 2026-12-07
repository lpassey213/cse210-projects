using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Scripture> scriptures = new List<Scripture>();

        // Bible scriptures
        scriptures.Add(new Scripture(
            "John",
            3,
            16,
            "For God so loved the world that he gave his only begotten Son"
        ));

        scriptures.Add(new Scripture(
            "Proverbs",
            3,
            5,
            6,
            "Trust in the Lord with all thine heart and lean not unto thine own understanding In all thy ways acknowledge him and he shall direct thy paths"
        ));

        scriptures.Add(new Scripture(
            "Philippians",
            4,
            13,
            "I can do all things through Christ which strengtheneth me"
        ));

        // Book of Mormon scriptures
        scriptures.Add(new Scripture(
            "1 Nephi",
            3,
            7,
            "And it came to pass that I Nephi said unto my father I will go and do the things which the Lord hath commanded for I know that the Lord giveth no commandments unto the children of men save he shall prepare a way for them that they may accomplish the thing which he commandeth them"
        ));

        scriptures.Add(new Scripture(
            "Mosiah",
            2,
            17,
            "And behold I tell you these things that ye may learn wisdom that ye may learn that when ye are in the service of your fellow beings ye are only in the service of your God"
        ));

        scriptures.Add(new Scripture(
            "Ether",
            12,
            27,
            "And if men come unto me I will show unto them their weakness I give unto men weakness that they may be humble and my grace is sufficient for all men that humble themselves before me and have faith in me then will I make weak things become strong"
        ));

        Random random = new Random();
        Scripture myScripture = scriptures[random.Next(scriptures.Count)];

        while (!myScripture.AllWordsHidden())
        {
            Console.Clear();

            myScripture.ShowScripture();

            Console.WriteLine();
            Console.WriteLine($"Words left: {myScripture.GetVisibleWordCount()}");
            Console.Write("Press Enter to hide words or type quit: ");

            string answer = Console.ReadLine();

            if (answer.ToLower() == "quit")
            {
                break;
            }

            myScripture.HideRandomWords(3);
        }

        Console.Clear();
        myScripture.ShowScripture();
        Console.WriteLine();
        Console.WriteLine("You finished hiding all the words!");
    }
}