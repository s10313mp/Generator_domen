using Generator.Models;

namespace Generator.Services
{
    public class UserInputService
    {
        public ProjectConfig GatherUserInput()
        {
            var config = new ProjectConfig
            {
                ProjectName = Ask("Podaj nazwę projektu"),
                Title = Ask("Podaj tytuł strony"),
                Description = Ask("Podaj opis strony"),
                Author = Ask("Podaj autora"),
                Keywords = Ask("Podaj słowa kluczowe (oddzielone przecinkami)"),
                Language = Ask("Podaj język strony (pl/en)")
            };

            config.IncludeCss = AskYesNo("Czy dodać plik CSS?");
            config.IncludeJs = AskYesNo("Czy dodać plik JavaScript?");
            config.IncludeFavicon = AskYesNo("Czy dodać favicon?");
            config.IncludeRobotsTxt = AskYesNo("Czy dodać robots.txt?");

            if (AskYesNo("Czy chcesz stworzyć dodatkowe podstrony?"))
            {
                Console.Write("Podaj nazwy podstron (oddzielone przecinkami): ");
                config.AdditionalPages = Console.ReadLine()?
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(p => p.Trim())
                    .ToList() ?? new();
            }

            return config;
        }

        private string Ask(string question)
        {
            Console.Write($"{question}: ");
            return Console.ReadLine() ?? "";
        }

        private bool AskYesNo(string question)
        {
            Console.Write($"{question} (t/n): ");
            return Console.ReadLine()?.Trim().ToLower() == "t";
        }
    }
}
