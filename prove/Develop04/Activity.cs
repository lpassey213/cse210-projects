public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public void Run()
    {
        StartActivity();
        DoActivity();
        EndActivity();
    }

    protected virtual void DoActivity() { }

    private void StartActivity()
    {
        Console.Clear();
        Console.WriteLine("Starting " + _name);
        Console.WriteLine(_description);
        Console.Write("How long, in seconds, would you like for your session? ");
        _duration = int.Parse(Console.ReadLine());
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    private void EndActivity()
    {
        Console.WriteLine("Well done!!");
        ShowSpinner(2);
        Console.WriteLine("You completed the " + _name + " for " + _duration + " seconds.");
        ShowSpinner(3);
    }

    protected int GetDuration() { return _duration; }

    protected void ShowSpinner(int seconds)
    {
        string[] symbols = { "|", "/", "-", "\\" };
        for (int i = 0; i < seconds * 4; i++)
        {
            Console.Write(symbols[i % 4]);
            Pause(250);
            Console.Write("\b \b");
        }
    }

    protected void ShowCountdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Pause(1000);
            Console.Write("\b \b");
        }
    }

    public static void Pause(int milliseconds)
    {
        DateTime endTime = DateTime.Now.AddMilliseconds(milliseconds);
        while (DateTime.Now < endTime) { }
    }
}