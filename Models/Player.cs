
namespace rockpaperscissorchampion.Models
{
    public class Player
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int GamesPlayed { get; set; }

        public int Wins { get; set; }

        public int Losses { get; set; }

        public int Draws { get; set; }

        public double WinPercentage
        {
            get
            {
                if (GamesPlayed == 0)
                    return 0;

                return (double)Wins / GamesPlayed * 100;
            }
        }
    }
}
