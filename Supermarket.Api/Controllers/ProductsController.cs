using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : Controller
{
    [HttpGet]
    public ActionResult Index()
    {
        return Ok("Index");
    }

    [HttpGet("{id}")]
    public ActionResult Show(int id)
    {
        return Ok("Show");
    }

    [HttpPost]
    public ActionResult Store()
    {
        return Ok("Store");
    }

    [HttpPut("{id}")]
    public ActionResult Update(int id)
    {
        return Ok("Update");
    }

    [HttpDelete("{id}")]
    public ActionResult Index(int id)
    {
        return Ok("Destroy");
    }
}
