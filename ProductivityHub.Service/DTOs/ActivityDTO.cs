namespace ProductivityHub.Service.DTOs
{
    public class ActivityDTO
    {
        public string ActivityName { get; set; }
        public bool Status { get; set; } = false;
        public DateTime CompletedOn { get; set; } = DateTime.Now;
        public DateTime TimeStamp { get; set; } = DateTime.Now;
    }
}
