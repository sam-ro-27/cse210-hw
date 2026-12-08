public class ListingActivity : Activity
{
    private List<string> _prompts;

    public ListingActivity(string name, string description, int duration) : base(name, description, duration)
    {
        _prompts = new List<string>
        {
            "List as many things as you can that you are grateful for.",
            "List as many personal strengths as you can.",
            "List as many things that make you happy as you can."
        };
    }

    public void Run()
    {
        DisplayStartingMessage();
        Random random = new Random();
        string prompt = _prompts[random.Next(_prompts.Count)];
        Console.WriteLine(prompt);
        ShowSpinner(3);

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);
        int count = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string input = Console.ReadLine();
            count++;
        }

        Console.WriteLine($"You listed {count} items!");
        ShowSpinner(3);
        DisplayEndingMessage();
    }
}