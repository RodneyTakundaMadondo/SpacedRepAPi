using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SpacedRepApi.Models.Domain;
using SpacedRepApi.Models.Dtos;
using SpacedRepApi.Models.Repositories;

namespace SpacedRepApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudyTopicController : ControllerBase
    {
        private readonly IStudyTopicRepository _studyTopicRepository;

        public StudyTopicController(IStudyTopicRepository studyTopicRepository)
        {
            _studyTopicRepository = studyTopicRepository;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTopic(AddStudyTopicRequestDto addStudyTopicRequestDto)
        {
            //map dto to domain models
            var studyTopic = new StudyTopic
            {
                Title = addStudyTopicRequestDto.Title,
                Description = addStudyTopicRequestDto.Description,
                DateStarted = addStudyTopicRequestDto.DateStarted,
                DueDate = addStudyTopicRequestDto.DueDate,
            };

            try
            {
               studyTopic =  await _studyTopicRepository.CreateTopicAsync(studyTopic);

            }catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
            //map domain model to dto
            var studyTopicDto = new StudyTopicDto
            {
                StudyTopicId = studyTopic.StudyTopicId,
                Title = studyTopic.Title,
                Description = studyTopic.Description,
                DateStarted = studyTopic.DateStarted,
                DueDate = studyTopic.DueDate,
            };

            //return Ok("Successfully created your studyTopic");

            return CreatedAtAction(nameof(GetTopicById), new { Id = studyTopicDto.StudyTopicId }, studyTopicDto);
        }

        [HttpGet]
        [Route("id:int")]
        public async Task<IActionResult> GetTopicById([FromQuery] int id)
        {
            StudyTopic studyTopic;
            try
            {
                studyTopic = await _studyTopicRepository.GetStudyTopicByIdAsync(id);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }

            var studyTopicDto = new StudyTopicDto
            {
                Title = studyTopic.Title,
                Description = studyTopic.Description,
                DateStarted = studyTopic.DateStarted,
                DueDate = studyTopic.DueDate,
            };

            return Ok(studyTopicDto);
            
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudyTopics()
        {
            var studyTopics = await _studyTopicRepository.GetAllStudyTopics();
            var studyTopicDtos = new List<StudyTopicDto>();

            foreach(var topic in studyTopics)
            {
                studyTopicDtos.Add(new StudyTopicDto
                {
                    StudyTopicId= topic.StudyTopicId,
                    Title = topic.Title,
                    Description= topic.Description,
                    DateStarted= topic.DateStarted,
                    DueDate = topic.DueDate
                });
            }

            return Ok(studyTopicDtos);
        }
    }
}
