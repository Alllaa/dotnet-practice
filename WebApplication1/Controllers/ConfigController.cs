using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration configuration;
        private readonly IOptions<AttachmentOptions> attachmentOptions;

        public ConfigController(IConfiguration configuration,IOptions<AttachmentOptions> attachmentOptions)
        {
            this.configuration = configuration;
            this.attachmentOptions = attachmentOptions;
        }


        [HttpGet]
        [Route("")]
        public ActionResult GetConfig()
        {
            var config = new
            {
                AllowedHosts = configuration["AllowedHosts"],
                DefaultConnection = configuration["ConnectionStrings:DefaultConnection"],
                AttachmentsOptions = attachmentOptions.Value
            };

            return Ok(config);
        }
    }
}
