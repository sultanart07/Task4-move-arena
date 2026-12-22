using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
namespace Task4.Pages
{
    public class IndexModel : PageModel
    {
        public List<string> GetBeatenMoves(int index)
        {
            List<string> beaten = new();

            for (int step = 1; step <= Moves.Length / 2; step++)
            {
                int previousIndex =
                    (index - step + Moves.Length) % Moves.Length;

                beaten.Add(Moves[previousIndex]);
            }

            return beaten;
        }
        public string? RevealedKey { get; set; }
        public string? Hmac { get; set; }
        public string? PlayMove { get; set; }
        public string? ComputerMove { get; set; }
        public string[] Moves { get; set; } =
            new[] { "Камень", "Бумага", "Ножницы" };
        public string GenerateComputerMove()
        {
            Random random = new Random();
            int index = random.Next(Moves.Length);
            return Moves[index];
        }
        public string? Result { get; set; }
        public void OnPost(string? move, string? commitment)
        {
            LoadMoves();
            PlayMove = move;

            Hmac = HttpContext.Session.GetString("RoundHmac");
            string? savedMove = HttpContext.Session.GetString("RoundMove");
            string? savedKey = HttpContext.Session.GetString("RoundKey");

            if (Hmac == null || savedMove == null || savedKey == null
                || commitment != Hmac)
            {
                Result = "Раунд устарел. Начни новый.";
                return;
            }

            int playerIndex = Array.IndexOf(Moves, PlayMove);
            int computerIndex = Array.IndexOf(Moves, savedMove);

            if (playerIndex < 0 || computerIndex < 0)
            {
                Result = "Недопустимый ход. Начни новый раунд.";
                return;
            }

            ComputerMove = savedMove;
            RevealedKey = savedKey;

            HttpContext.Session.Remove("RoundMove");
            HttpContext.Session.Remove("RoundKey");
            HttpContext.Session.Remove("RoundHmac");
            int distance=(playerIndex - computerIndex + Moves.Length) % Moves.Length;
            if (distance == 0)
            {
                Result = "Ничья!";       
            }
            else if (distance <= Moves.Length / 2)
            {
                Result = "Ты победил!";
            }
            else
            {
                Result = "Компьютер победил!";
            }


        }
        private void LoadMoves()
        {
            string? json = HttpContext.Session.GetString("Moves");

            if (json != null)
            {
                Moves = JsonSerializer.Deserialize<string[]>(json) ?? Moves;
            }
        }
        public void OnGet()
        {
            LoadMoves();
            string computerMove = GenerateComputerMove();
            byte[]key= RandomNumberGenerator.GetBytes(32);
            Hmac = CalculateHmac(computerMove, key);
            HttpContext.Session.SetString("RoundMove", computerMove);

            HttpContext.Session.SetString("RoundKey", Convert.ToHexStringLower(key));
            HttpContext.Session.SetString("RoundHmac", Hmac);
        }
        private string CalculateHmac(string move, byte[] key)
        {
            using (var hmac = new HMACSHA256(key))
            {
                byte[] moveBytes = Encoding.UTF8.GetBytes(move);
                byte[] hashBytes = hmac.ComputeHash(moveBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
            
    }
}
