namespace SpacedRepApi.Models.Dtos
{
    public class StudyTopicDto
    {
        public int StudyTopicId { get; set; }
        public string Title { get; set; } 

        public string Description { get; set; }

        public DateTime? DateStarted { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
