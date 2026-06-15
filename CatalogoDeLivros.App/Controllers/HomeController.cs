using Microsoft.AspNetCore.Mvc;
using CatalogoDeLivros.App.Models;
using System.Diagnostics;

namespace CatalogoDeLivros.App.Controllers
{
    public class HomeController : Controller
    {
        [Route("/Home/Error")]
        public IActionResult Error()
        {
            var feature = HttpContext.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
            var ex = feature?.Error;
            var model = new ErrorViewModel {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            };

            // Store exception details in TempData so the view can display it (only in development typically)
            if (ex != null)
            {
                TempData["ExceptionMessage"] = ex.ToString();
            }

            return View("~/Views/Shared/Error.cshtml", model);
        }
    }
}
