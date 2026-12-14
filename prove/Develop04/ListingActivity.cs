public class ListingActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "Who are some of your personal heroes?"
    };

    public ListingActivity() : base("Listing Activity", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.") { }

    protected override void DoActivity()
    {
        Random random = new Random();
        Console.WriteLine(_prompts[random.Next(_prompts.Count)]);
        Console.WriteLine("You will have a few seconds to think about the prompt.");
        ShowCountdown(5);
        Console.WriteLine("Start listing items. Press Enter after each item.");

        DateTime startTime = DateTime.Now;
        int count = 0;

        while ((DateTime.Now - startTime).TotalSeconds < GetDuration())
        {
            Console.Write("> ");
            string answer = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(answer)) count++;
        }

        Console.WriteLine("You listed " + count + " items.");
    }
}
