namespace WorkLogixNew.Core.Entities
{
    public class Lead
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string? Phone { get; set; }
        public string? Company { get; set; }
        public string? Message { get; set; }
        public string? Plan { get; set; }
        public string Source { get; set; } = "website";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
