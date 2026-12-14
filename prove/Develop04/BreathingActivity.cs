public class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathing Activity", "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.") { }

    protected override void DoActivity()
    {
        DateTime startTime = DateTime.Now;
        bool breathingIn = true;

        while ((DateTime.Now - startTime).TotalSeconds < GetDuration())
        {
            Console.Write(breathingIn ? "Breathe in... " : "Breathe out... ");
            ShowCountdown(4);
            Console.WriteLine();
            breathingIn = !breathingIn;
        }
    }
}