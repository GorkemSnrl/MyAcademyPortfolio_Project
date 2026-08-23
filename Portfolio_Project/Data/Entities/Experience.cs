namespace Portfolio_Project.Data.Entities
{
    public class Experience
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Descrition { get; set; }
        public string Company { get; set; }
        public int StartYear { get; set; }
        public string? EndYear { get; set; }
    }
}
