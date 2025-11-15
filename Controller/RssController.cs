using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class RssController : ControllerBase
{
    private readonly RssService _rssService;

    public RssController(RssService rssService)
    {
        _rssService = rssService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var items = await _rssService.GetFeedAsync();
            return Ok(new
            {
                source = "RSS",
                count = items.Count,
                items
            });
        }
        catch
        {
            return StatusCode(503, new { error = "No se pudo obtener el RSS" });
        }
    }
}
