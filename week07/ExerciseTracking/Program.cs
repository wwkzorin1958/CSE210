using System;
using System.Collections.Generic;

List<Activity> activities = new List<Activity>();

activities.Add(new Running("08 Dec 2026", 50, 5.6));
activities.Add(new Cycling("08 Dec 2026", 100, 15.0));
activities.Add(new Swimming("08 Dec 2026", 20, 26));

foreach (Activity activity in activities)
{
    Console.WriteLine(activity.GetSummary());
}
