using Microsoft.AspNetCore.Mvc;
using Atv4.ViewModels;

namespace Atv4.Controllers
{
    public class VeiculosController : Controller
    {
        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View(new VeiculoViewModel());
        }

        [HttpPost]
        public IActionResult Cadastrar(VeiculoViewModel model)
        {
            if (ModelState.IsValid)
            {
                TempData["Sucesso"] = "Veículo cadastrado com sucesso!";
                return RedirectToAction("Cadastrar");
            }

            return View(model);
        }
    }
}