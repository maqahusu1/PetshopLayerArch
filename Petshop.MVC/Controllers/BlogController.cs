using Microsoft.AspNetCore.Mvc;
using Petshop.BLL.Services.Contracts;

namespace Petshop.MVC.Controllers
{
    public class BlogController : Controller
    {
        private readonly IBlogService _blogService;
        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }
        public async Task<IActionResult> Index(int page=1,int pageSize=3)
        {
            var model = await _blogService.GetPagedAsync(page,pageSize);

            return View(model);
        }
    }
}
