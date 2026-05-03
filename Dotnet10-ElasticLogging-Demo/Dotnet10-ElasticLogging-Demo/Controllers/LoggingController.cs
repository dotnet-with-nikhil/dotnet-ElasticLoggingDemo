using Dotnet10_ElasticLogging_Demo.Exceptions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Dotnet10_ElasticLogging_Demo.Controllers
{
    [ApiController]
    [Route("api/Logging")]
    public class LoggingController : ControllerBase
    {
        [HttpGet("success")]
        public IActionResult Success()
        {
            return Ok("Success Call");
        }

        [HttpGet("notfound")]
        public IActionResult NotFoundEx()
        {
            throw new NotFoundException("Invalid Input");
        }

        [HttpGet("business")]
        public IActionResult BusinessEx()
        {
            throw new BusinessException("Business rule violated");
        }
    }
}
