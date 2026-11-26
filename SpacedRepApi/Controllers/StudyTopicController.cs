using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SpacedRepApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudyTopicController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateTopic()
        {
            
        }
    }
}
