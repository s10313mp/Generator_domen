using Generator.Models;
using Generator.Templates;

namespace Generator.Services
{
    public class FileGeneratorService
    {
        public void GenerateAllFiles(ProjectConfig config, string path)
        {
            File.WriteAllText(
                Path.Combine(path, "index.html"),
                HtmlTemplate.Generate(config, "index", config.Title)
            );

            if (config.IncludeCss)
                File.WriteAllText(Path.Combine(path, "style.css"), CssTemplate.Generate());

            if (config.IncludeJs)
                File.WriteAllText(Path.Combine(path, "script.js"), JsTemplate.Generate());

            if (config.IncludeRobotsTxt)
                File.WriteAllText(Path.Combine(path, "robots.txt"), "User-agent: *\nDisallow:");

            if (config.IncludeFavicon)
                File.WriteAllBytes(Path.Combine(path, "favicon.ico"), Array.Empty<byte>());

            foreach (var page in config.AdditionalPages)
            {
                string pagePath = Path.Combine(path, "pages", $"{page}.html");
                File.WriteAllText(
                    pagePath,
                    HtmlTemplate.Generate(config, page, $"{page} - {config.ProjectName}")
                );
            }
        }
    }
}