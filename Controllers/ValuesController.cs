using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ValuesController : ControllerBase
{
    [Authorize(AuthenticationSchemes = "BasicAuthentication")]
    [HttpGet]
    public IActionResult Get() => Ok("Authenticated!");
}