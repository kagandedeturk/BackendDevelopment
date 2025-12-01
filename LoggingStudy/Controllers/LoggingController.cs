using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace LoggingStudy.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoggingController(ILogger<LoggingController> logger) : ControllerBase
    {
        [HttpGet]
        [Route("message-with-args")]
        public ActionResult MessageArgsSample()
        {
            logger.LogInformation(EventIds.Info, "This is a logging message with args: Today is {Week}. It is {Time}.", DateTime.Now.DayOfWeek, DateTime.Now.ToLongTimeString());
            return Ok("This is to test the message with arguments");
        }

        [HttpGet]
        [Route("structured-logging")]
        public ActionResult StructuredLoggingSample()
        {
            logger.LogInformation("This is a logging message with args: Today is {Week}. It is {Time}.", DateTime.Now.DayOfWeek, DateTime.Now.ToLongTimeString());

            return Ok("This is to test structured logging");
        }
    }


}