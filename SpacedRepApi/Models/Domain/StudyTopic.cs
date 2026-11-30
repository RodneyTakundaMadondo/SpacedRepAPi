namespace SpacedRepApi.Models.Domain
{
    public class StudyTopic
    {
        public int StudyTopicId { get; set; }
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime? DateStarted { get; set; }
        public DateTime? DueDate { get; set; }

        public ICollection<Revision> Revisions { get; set; } = new List<Revision>();
        public StudyFile? StudyFile { get; set; }
        public string? OwnerId { get; set; }

    }
}
