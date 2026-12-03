
using Microsoft.AspNetCore.Mvc;
using rockpaperscissorchampion.Models;

namespace rockpaperscissorchampion.Controllers
{
    public class PlayersController : Controller
    {
        public static List<Player> Players = new List<Player>();

        public IActionResult Index()
        {
            return View(Players);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ViewBag.Error = "Please enter a player name.";
                return View();
            }

            Player player = new Player
            {
                Id = Players.Count == 0 ? 1 : Players.Max(p => p.Id) + 1,
                Name = name.Trim()
            };

            Players.Add(player);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult SetActive(int id)
        {
            Player? player = Players.FirstOrDefault(p => p.Id == id);

            if (player == null)
            {
                return RedirectToAction("Index");
            }

            HttpContext.Session.SetInt32("ActivePlayerId", player.Id);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            Player? player = Players.FirstOrDefault(p => p.Id == id);

            if (player != null)
            {
                Players.Remove(player);
            }

            return RedirectToAction("Index");
        }
    }
}
