using System.ComponentModel.DataAnnotations;

namespace SpacedRepApi.Models.Dtos
{
    public class AddStudyTopicRequestDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime? DateStarted { get; set; }
        public DateTime? DueDate { get; set; }

    }
}
