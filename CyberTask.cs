using System;

namespace POE_PART_2
{
    public class CyberTask
    {
        public int TaskId { get; set; }
        public string Title {  get; set; }
        public string Description { get; set; }
        public DateTime? ReminderDate { get; set; }
        public string Username { get; set; }
        public bool IsCompleted { get; set; }


    }
}