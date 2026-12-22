using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
namespace Task4.Pages
{
    public class SettingsModel : PageModel
    {
        [BindProperty]
        public List<string> Moves { get; set; } =
                new() { "Камень", "Бумага", "Ножницы" };
        public void OnGet()
        {
            string? json = HttpContext.Session.GetString("Moves");

            if (json != null)
            {
                Moves = JsonSerializer.Deserialize<List<string>>(json) ?? Moves;
            }
        }
        public IActionResult OnPostSave()
        {
            Moves = Moves.Select(name => name?.Trim() ?? "").ToList();
            if (Moves.Count < 3 || Moves.Count % 2 == 0)
            {
                ModelState.AddModelError("", "Нужно нечётное количество ходов, не меньше трёх.");
                return Page();
            }

            if (Moves.Any(string.IsNullOrWhiteSpace))
            {
                ModelState.AddModelError("", "Названия ходов не должны быть пустыми.");
                return Page();
            }
            if (Moves.Select(name => name?.ToLowerInvariant()).Distinct().Count() != Moves.Count)
            {
                ModelState.AddModelError("", "Названия ходов должны быть уникальными.");
                return Page();
            }

            HttpContext.Session.SetString(
                "Moves",
                JsonSerializer.Serialize(Moves));
            HttpContext.Session.Remove("RoundMove");
            HttpContext.Session.Remove("RoundKey");
            HttpContext.Session.Remove("RoundHmac");
            return RedirectToPage();

        }
        public IActionResult OnPostAdd()
        {
            string[] names = { "Осирис", "Буря", "Борг", "Луна", "Один" };
            Random random = new Random();
            string baseName = names[random.Next(names.Length)];

            string name = baseName;
            int number = 2;
            while(Moves.Contains(name, StringComparer.OrdinalIgnoreCase))
            {
                name = $"{baseName}{number}";
                number++;
            }
            Moves.Add(name);
            ModelState.Clear();
            return Page();
        }
        public IActionResult OnPostRemove(int index)
        {
            if (Moves.Count<=3)
                        {
                ModelState.AddModelError("", "Должно быть не меньше 3 ходов");
                return Page();

            }
            if(index <0 || index >= Moves.Count)
            {
                ModelState.AddModelError("", "Некорректный индекс");
                return Page();
            }
            Moves.RemoveAt(index);
            ModelState.Clear();
            return Page();
        }
    }
}
