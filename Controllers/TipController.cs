using Microsoft.AspNetCore.Mvc;
using TipCalculator.Models;
using TipCalculator.Services;

namespace TipCalculator.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TipController : ControllerBase
{
    private readonly TipCalculatorService _service;

    public TipController(TipCalculatorService service)
    {
        _service = service;
    }

    [HttpPost("calculate")]
    public ActionResult<TipResponse> Calculate([FromBody] TipRequest request)
    {
        var result = _service.Calculate(request);
        return Ok(result);
    }
}
