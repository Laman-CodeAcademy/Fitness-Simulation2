using Fitness_Simulation.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Fitness_Simulation.Areas.Admin.Controllers;
[Area("Admin")]
    public class TrainerController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

    //public IActionResult Create(TrainerCreateVM vm)
    //{

    //}
    }
