using Microsoft.AspNetCore.Mvc;
[Route("Test")]
public class TestController : Controller
{
    [HttpGet("Index")]
    public IActionResult Index()
    {
        return Content("Test page is working!");
    }
}
