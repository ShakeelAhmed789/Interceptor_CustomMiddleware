using Interceptor_CustomMiddleware.Models;
using Microsoft.AspNetCore.Mvc;

namespace CustomMiddleware.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }


        // FORM BINDING
        [HttpPost]
        public IActionResult SaveForm(
            [FromForm] UserInput input)
        {
            return Json(input);
        }

        // QUERY BINDING
        [HttpGet]
        public IActionResult SaveQuery(
            [FromQuery] UserInput input)
        {
            return Json(input);
        }

        // ROUTE BINDING
        [HttpGet]
        [Route("Home/SaveRoute/{id}/{name}/{city}")]
        public IActionResult SaveRoute(
            int id,
            string name,
            string city)
        {
            var input =
                new UserInput
                {
                    Id = id,
                    Name = name,
                    City = city
                };

            return Json(input);
        }

        // BODY BINDING
        [HttpPost]
        public IActionResult SaveBody(
            [FromBody] UserInput input)
        {
            return Json(input);
        }
    }
}



