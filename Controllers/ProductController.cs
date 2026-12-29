using Microsoft.AspNetCore.Mvc;

namespace LayoutViewsExample.Controllers
{
    public class ProductController : Controller
    {
        [Route("products")]
        public IActionResult Index()
        {
            return View();
        }
        [Route("search-product/{ProductID?}")]
        public IActionResult Search(int? productID)
        {
            ViewBag.ProductID = productID;
            return View();
        }
        [Route("order-product")]
        public IActionResult Order()
        {
            return View();
        }
    }
}
