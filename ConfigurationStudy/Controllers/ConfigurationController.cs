using ConfigurationStudy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ConfigurationStudy.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfigurationController(IConfiguration configuration) : ControllerBase
    {
        [HttpGet]
        [Route("my-key")]
        public ActionResult GetMyKey()
        {
            var myKey = configuration["MyKey"];
            return Ok(myKey);
        }

        [HttpGet]
        [Route("database-configuration")]
        public ActionResult getDatabaseConfiguration()
        {
            var type = configuration["database:Type"];
            var connectionString = configuration["Database:ConnectionString"];
            return Ok(new { Type = type, ConnectionString = connectionString });
        }

        [HttpGet]
        [Route("database-configuration-with-bind")]
        public ActionResult GetDatabaseConfigurationWithBind()
        {
            var databaseOption = new DatabaseOption();
            configuration.GetSection(DatabaseOption.SectionName).Bind(databaseOption);
            return Ok(new { databaseOption.Type, databaseOption.ConnectionString });
        }

        [HttpGet]
        [Route("database-configuration-with-generic")]
        public ActionResult GetDatabaseConfigurationWithGeneric()
        {
            var databaseOption = configuration.GetSection(DatabaseOption.SectionName).Get<DatabaseOption>();
            return Ok(new { databaseOption?.Type, databaseOption?.ConnectionString });
        }

        [HttpGet]
        [Route("database-configuration-with-ioptions")]
        public ActionResult GetDatabaseConfigurationWithIOptions([FromServices] IOptions<DatabaseOption> options)
        {
            var databaseOption = options.Value;
            return Ok(new { databaseOption.Type, databaseOption.ConnectionString });
        }

        [HttpGet]
        [Route("database-configuration-with-named-options")]
        public ActionResult GetDatabaseConfigurationWithNamedOptions([FromServices] IOptionsSnapshot<DatabaseOptions> options)
        {
            var systemDatabaseOption = options.Get(DatabaseOptions.SystemDatabaseSectionName);
            var aiDatabaseOption = options.Get(DatabaseOptions.AIDatabaseSectionName);
            return Ok(new { SystemDatabaseOption = systemDatabaseOption, AIDatabaseOption = aiDatabaseOption });
        }
    }
}