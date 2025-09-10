using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWTWithAngular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("OpenForAll")]
    public class ProductsController : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public IActionResult GetProducts()
        {
            return Ok(new[] {"Laptop","Headdphones","Mobile","Tablet" });
        }
    }
}
