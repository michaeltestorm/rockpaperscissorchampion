
using Microsoft.AspNetCore.Mvc;
using rockpaperscissorchampion.Models;

namespace rockpaperscissorchampion.Controllers
{
    public class MultiplayerController : Controller
    {
        public IActionResult Index()
        {
            return View(PlayersController.Players);
        }

        [HttpPost]
        public IActionResult Play(int player1Id, int player2Id)
        {
            if (player1Id == player2Id)
            {
                TempData["Error"] = "Please select two different players.";
                return RedirectToAction("Index");
            }

            Player? player1 = PlayersController.Players
                .FirstOrDefault(p => p.Id == player1Id);

            Player? player2 = PlayersController.Players
                .FirstOrDefault(p => p.Id == player2Id);

            if (player1 == null || player2 == null)
            {
                return RedirectToAction("Index");
            }

            HttpContext.Session.SetInt32("MultiplayerPlayer1", player1Id);
            HttpContext.Session.SetInt32("MultiplayerPlayer2", player2Id);

            HttpContext.Session.Remove("Player1Move");
            HttpContext.Session.Remove("Player2Move");

            ViewBag.Player1 = player1.Name;
            ViewBag.Player2 = player2.Name;

            return View("Match");
        }

        public IActionResult Match()
        {
            int? player1Id = HttpContext.Session.GetInt32("MultiplayerPlayer1");
            int? player2Id = HttpContext.Session.GetInt32("MultiplayerPlayer2");

            if (player1Id == null || player2Id == null)
            {
                return RedirectToAction("Index");
            }

            Player? player1 = PlayersController.Players
                .FirstOrDefault(p => p.Id == player1Id);

            Player? player2 = PlayersController.Players
                .FirstOrDefault(p => p.Id == player2Id);

            if (player1 == null || player2 == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Player1 = player1.Name;
            ViewBag.Player2 = player2.Name;

            ViewBag.CurrentPlayer = HttpContext.Session.GetInt32("Player1Move") == null
                ? player1.Name
                : player2.Name;

            ViewBag.PlayerNumber = HttpContext.Session.GetInt32("Player1Move") == null
                ? 1
                : 2;

            return View();
        }

        [HttpPost]
        public IActionResult SubmitMove(string move)
        {
            string[] choices = { "Rock", "Paper", "Scissors" };

            if (!choices.Contains(move))
            {
                return RedirectToAction("Match");
            }

            if (HttpContext.Session.GetInt32("MultiplayerPlayer1") == null ||
                HttpContext.Session.GetInt32("MultiplayerPlayer2") == null)
            {
                return RedirectToAction("Index");
            }

            if (HttpContext.Session.GetString("Player1Move") == null)
            {
                HttpContext.Session.SetString("Player1Move", move);
                return RedirectToAction("Match");
            }

            if (HttpContext.Session.GetString("Player2Move") == null)
            {
                HttpContext.Session.SetString("Player2Move", move);
                return RedirectToAction("Reveal");
            }

            return RedirectToAction("Match");
        }

        public IActionResult Reveal()
        {
            string? player1Move = HttpContext.Session.GetString("Player1Move");
            string? player2Move = HttpContext.Session.GetString("Player2Move");

            if (player1Move == null || player2Move == null)
            {
                return RedirectToAction("Match");
            }

            int? player1Id = HttpContext.Session.GetInt32("MultiplayerPlayer1");
            int? player2Id = HttpContext.Session.GetInt32("MultiplayerPlayer2");

            Player? player1 = PlayersController.Players
                .FirstOrDefault(p => p.Id == player1Id);

            Player? player2 = PlayersController.Players
                .FirstOrDefault(p => p.Id == player2Id);

            if (player1 == null || player2 == null)
            {
                return RedirectToAction("Index");
            }

            string result;

            if (player1Move == player2Move)
            {
                result = "Draw";
                player1.Draws++;
                player2.Draws++;
            }
            else if (
                (player1Move == "Rock" && player2Move == "Scissors") ||
                (player1Move == "Paper" && player2Move == "Rock") ||
                (player1Move == "Scissors" && player2Move == "Paper"))
            {
                result = player1.Name + " Wins!";
                player1.Wins++;
                player2.Losses++;
            }
            else
            {
                result = player2.Name + " Wins!";
                player2.Wins++;
                player1.Losses++;
            }

            player1.GamesPlayed++;
            player2.GamesPlayed++;

            ViewBag.Player1 = player1.Name;
            ViewBag.Player2 = player2.Name;
            ViewBag.Player1Move = player1Move;
            ViewBag.Player2Move = player2Move;
            ViewBag.Result = result;

            HttpContext.Session.Remove("Player1Move");
            HttpContext.Session.Remove("Player2Move");

            return View("Result");
        }
    }
}
