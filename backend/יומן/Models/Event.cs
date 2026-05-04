namespace יומן.Models
{
    public class Event
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime EventDate { get; set; }
        // 0 = פגישה, 1 = משימה, 2 = תזכורת
        public int EventType { get; set; }
        public bool IsDone { get; set; }

    }
}
