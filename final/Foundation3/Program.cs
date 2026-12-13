using System;



class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "100 College Avenue",
            "Rexburg",
            "ID",
            "USA"
        );

        Address address2 = new Address(
            "200 Main Street",
            "Idaho Falls",
            "ID",
            "USA"
        );

        Address address3 = new Address(
            "300 Park Road",
            "Rigby",
            "ID",
            "USA"
        );

        Event lecture = new Lecture(
            "Learning C#",
            "A lecture about C# programming",
            "December 15 2026",
            "6:00 PM",
            address1,
            "Dr. Johnson",
            100
        );

        Event reception = new Reception(
            "Holiday Reception",
            "A gathering for students",
            "December 18 2026",
            "7:00 PM",
            address2,
            "events@example.com"
        );

        Event outdoorEvent = new OutdoorGathering(
            "Community Picnic",
            "An outdoor community event",
            "December 20 2026",
            "12:00 PM",
            address3,
            "Sunny and warm"
        );

        Event[] events = { lecture, reception, outdoorEvent };

        foreach (Event currentEvent in events)
        {
            Console.WriteLine(currentEvent.GetStandardDetails());
            Console.WriteLine();
            Console.WriteLine(currentEvent.GetFullDetails());
            Console.WriteLine();
            Console.WriteLine(currentEvent.GetShortDescription());
            Console.WriteLine("-------------------------");
        }
    }
}