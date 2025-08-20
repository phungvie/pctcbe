using Microsoft.AspNetCore.Mvc;
using IERP.Application.Interfaces.Common;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;

namespace IERP.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class TenantController : ControllerBase
    {

        private IFileHandlerServiceFactory _fileHandlerServiceFactory;


        public TenantController(
            IFileHandlerServiceFactory fileHandlerServiceFactory)
        {
            _fileHandlerServiceFactory = fileHandlerServiceFactory;
        }

        [HttpGet("testTenant")]
        public string Get()
        {

         

            return "";
        }
    }
}
