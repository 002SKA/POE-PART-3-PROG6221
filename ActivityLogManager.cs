using System;
using System.Collections.Generic;

namespace POE_PART_2
{
    // This is a single log entry
    public class ActivityEntry
    {
        public DateTime Timestamp { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }

        public override string ToString()
        {
            return $"{Timestamp:HH:mm:ss} - {Action}: {Details}";
        }
    }
    // This manages the collection of ActivityEntry objects
    public class ActivityLogManager
    {
        private List<ActivityEntry> activityLog = new List<ActivityEntry>();
        private const int MaxActivityLogEntries = 10;

        public void LogActivity(string action, string details)
        {
            activityLog.Add(new ActivityEntry
            {
                Timestamp = DateTime.Now,
                Action = action,
                Details = details
            });

            while (activityLog.Count > MaxActivityLogEntries)
            {
                activityLog.RemoveAt(0);
            }
        }

        public string GetActivityLogDisplay()
        {
            if (activityLog.Count == 0)
                return "No activities have been logged yet.";

            string display = "Here is a summary of recent actions:\n";
            for (int i = 0; i < activityLog.Count; i++)
            {
                display += $"{i + 1}. {activityLog[i].ToString()}\n";
            }
            return display;
        }

        public List<ActivityEntry> GetActivityLog()
        {
            return activityLog;
        }
    }

}