using Microsoft.AspNetCore.Mvc;
using CodeTeacher.Models;
using CodeTeacher.Services;

namespace CodeTeacher.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> Explain([FromBody] CodeModel model)
        {
            var answer = await DeepSeekClient.AskAsync(model.FileName, model.Code);
            return Json(new { answer });
        }
    }
}
