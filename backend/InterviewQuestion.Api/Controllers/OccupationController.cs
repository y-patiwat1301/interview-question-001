using InterviewQuestion.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InterviewQuestion.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OccupationController : ControllerBase
{
    private readonly IOccupationService _service;

    public OccupationController(IOccupationService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();

        return Ok(result);
    }
}