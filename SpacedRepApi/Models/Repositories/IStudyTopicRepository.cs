using SpacedRepApi.Models.Domain;

namespace SpacedRepApi.Models.Repositories
{
    public interface IStudyTopicRepository
    {
        Task<StudyTopic> CreateTopic(StudyTopic topic);
    }
}
