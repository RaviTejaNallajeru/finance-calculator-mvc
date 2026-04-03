using Microsoft.AspNetCore.Mvc;
using simple_calculator.Models;

namespace simple_calculator.Controllers
{
    public class CalculatorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Calculate(SimpleInterestModel model)
        {
            model.Result = (model.Principal * model.Rate * model.Time) / 100;
            ViewBag.Type = "SI";
            return View("Index", model);
        }

        [HttpPost]
        public IActionResult CalculateCompound(CompoundInterestModel model)
        {
            double r = model.Rate / 100;

            model.Result = model.Principal * Math.Pow((1 + r / model.Frequency), model.Frequency * model.Time);

            ViewBag.Type = "CI";
            return View("Index", model);
        }

        [HttpPost]
        public IActionResult CalculateEmi(EmiModel model)
        {
            double monthlyRate = model.Rate / (12 * 100);

            model.EMI = (model.Principal * monthlyRate * Math.Pow(1 + monthlyRate, model.Time))
                        / (Math.Pow(1 + monthlyRate, model.Time) - 1);

            model.TotalPayment = model.EMI * model.Time;
            model.TotalInterest = model.TotalPayment - model.Principal;

            ViewBag.Type = "EMI";
            return View("Index", model);
        }

    }
}
