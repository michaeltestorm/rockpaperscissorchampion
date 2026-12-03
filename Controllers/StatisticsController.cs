
using Microsoft.AspNetCore.Mvc;
using rockpaperscissorchampion.Models;

namespace rockpaperscissorchampion.Controllers
{
    public class StatisticsController : Controller
    {
        public IActionResult Index()
        {
            int? playerId = HttpContext.Session.GetInt32("ActivePlayerId");

            if (playerId == null)
            {
                return RedirectToAction("Index", "Players");
            }

            Player? player = PlayersController.Players
                .FirstOrDefault(p => p.Id == playerId);

            if (player == null)
            {
                return RedirectToAction("Index", "Players");
            }

            return View(player);
        }
    }
}
