using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatentsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<object>> GetPatents()
    {
        return Ok(Array.Empty<object>());
    }
}