using Application.Query;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmpController : ControllerBase
    {        

        private readonly ILogger<EmpController> _logger;

        public EmpController(ILogger<EmpController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IResult> GetEmpById(IMediator mediator, int id)
        {
            var getEmp = new GetEmpById { Id = id };
            var emp = await mediator.Send(getEmp);

            return TypedResults.Ok(emp);
        }
    }
}
