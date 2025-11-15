namespace ProductivityHub.Infrastructure.Entities
{
    public class Activity
    {
        public int Id { get; set; }
        public string ActivityName { get; set; }
        public bool Status { get; set; }
        public DateTime CompletedOn { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.Now;
    }
}
