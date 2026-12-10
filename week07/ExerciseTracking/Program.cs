using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        // Create some activities
        activities.Add(new Running(DateTime.Now, 30, 20)); // 30 minutes, 20 miles
        activities.Add(new Cycling(DateTime.Now, 60, 15.0)); // 60 minutes, 15 miles
        activities.Add(new Swimming(DateTime.Now, 30, 20)); // 30 minutes, 20 laps

        // Display summaries for each activity
        foreach (var activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}