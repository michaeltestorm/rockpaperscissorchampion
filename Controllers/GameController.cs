
using Microsoft.AspNetCore.Mvc;
using rockpaperscissorchampion.Models;

namespace rockpaperscissorchampion.Controllers
{
    public class GameController : Controller
    {
        public IActionResult SinglePlayer()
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

            ViewBag.PlayerName = player.Name;

            return View();
        }

        [HttpPost]
        public IActionResult PlaySinglePlayer(string playerMove)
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

            string[] choices = { "Rock", "Paper", "Scissors" };

            if (!choices.Contains(playerMove))
            {
                return RedirectToAction("SinglePlayer");
            }

            Random random = new Random();

            string computerMove = choices[random.Next(choices.Length)];

            string result;

            if (playerMove == computerMove)
            {
                result = "Draw";
                player.Draws++;
            }
            else if (
                (playerMove == "Rock" && computerMove == "Scissors") ||
                (playerMove == "Paper" && computerMove == "Rock") ||
                (playerMove == "Scissors" && computerMove == "Paper"))
            {
                result = "Win";
                player.Wins++;
            }
            else
            {
                result = "Loss";
                player.Losses++;
            }

            player.GamesPlayed++;

            ViewBag.PlayerName = player.Name;
            ViewBag.PlayerMove = playerMove;
            ViewBag.ComputerMove = computerMove;
            ViewBag.Result = result;

            return View("SinglePlayerResult");
        }
    }
}
