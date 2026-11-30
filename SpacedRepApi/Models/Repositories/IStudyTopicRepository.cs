using SpacedRepApi.Models.Domain;

namespace SpacedRepApi.Models.Repositories
{
    public interface IStudyTopicRepository
    {
        Task<StudyTopic> CreateTopicAsync(StudyTopic topic);
        Task<StudyTopic?> GetStudyTopicByIdAsync(int id);
        Task<IEnumerable<StudyTopic>> GetAllStudyTopics();
    }
}
