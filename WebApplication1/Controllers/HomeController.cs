using Microsoft.AspNetCore.Mvc;
using Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HomeController(ArticleService service) : ControllerBase
    {
        private readonly ArticleService _articleService =service;
        [HttpGet()]
        public  IActionResult AllArticles()
        {
            var result =  _articleService.GetArticles();
            return Ok(result);
        }
        [HttpPost()]
        public  IActionResult Update(Article request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result =  _articleService.AddArticle(request);
            if (result == null) return BadRequest();
            return Ok(result);
        }

    }
}
