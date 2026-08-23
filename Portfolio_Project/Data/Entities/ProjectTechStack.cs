namespace Portfolio_Project.Data.Entities
{
    public class ProjectTechStack
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        //Navigation Property
        public Project Project { get; set; }

        public int TechStackId { get; set; }

        //Navigation Property
        public TechStack TechStack { get; set; }
    }
}
