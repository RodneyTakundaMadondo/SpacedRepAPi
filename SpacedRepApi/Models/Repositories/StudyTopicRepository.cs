using SpacedRepApi.Data;
using SpacedRepApi.Models.Domain;

namespace SpacedRepApi.Models.Repositories
{
    public class StudyTopicRepository : IStudyTopicRepository
    {
        private readonly ApplicationDbContext _context;

        public StudyTopicRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<StudyTopic> CreateTopic(StudyTopic topic)
        {
                _context.StudyTopics.Add(topic);
               await _context.SaveChangesAsync();
            return topic;
        }
    }
}
