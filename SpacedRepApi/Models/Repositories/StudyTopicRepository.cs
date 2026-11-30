using Microsoft.EntityFrameworkCore;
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

        public async Task<StudyTopic> CreateTopicAsync(StudyTopic topic)
        {
                _context.StudyTopics.Add(topic);
               await _context.SaveChangesAsync();
            return topic;
        }

        public async Task<IEnumerable<StudyTopic>> GetAllStudyTopics()
        {
            var topics = await _context.StudyTopics.ToListAsync();
            return topics;
        }

        public async Task<StudyTopic?> GetStudyTopicByIdAsync(int id)
        {
            var existingTopic = await _context.StudyTopics.FirstOrDefaultAsync(st => st.StudyTopicId == id);
            if (existingTopic == null)
            {
                throw new Exception($"No Study topic was found with ID {id}");
            }
            return existingTopic;
        }
    }
}
