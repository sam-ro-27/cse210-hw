public class BreathingActivity : Activity
{
    public BreathingActivity(string name, string description, int duration) : base(name, description, duration)
    {
    }

    public void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine("Breathe in...");
        ShowSpinner(_duration / 2);
        Console.WriteLine("Breathe out...");
        ShowSpinner(_duration / 2);
        Console.WriteLine("Well done!");
        ShowSpinner(3);
        DisplayEndingMessage();
    }
}