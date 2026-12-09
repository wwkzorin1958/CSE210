using System;
using System.Collections.Generic;

List<Activity> activities = new List<Activity>();

activities.Add(new Running("03 Nov 2022", 30, 4.8));
activities.Add(new Cycling("03 Nov 2022", 30, 12.0));
activities.Add(new Swimming("03 Nov 2022", 30, 20));

foreach (Activity activity in activities)
{
    Console.WriteLine(activity.GetSummary());
}
