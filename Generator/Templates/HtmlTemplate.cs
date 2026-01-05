using System.Text;
using Generator.Models;

namespace Generator.Templates
{
    public class HtmlTemplate
    {
        public static string Generate(ProjectConfig config, string pageName, string title)
        {
            var sb = new StringBuilder();

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine($"<html lang=\"{config.Language}\">");
            sb.AppendLine("<head>");
            sb.AppendLine("  <meta charset=\"UTF-8\">");
            sb.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
            sb.AppendLine($"  <meta name=\"description\" content=\"{config.Description}\">");
            sb.AppendLine($"  <meta name=\"author\" content=\"{config.Author}\">");
            sb.AppendLine($"  <meta name=\"keywords\" content=\"{config.Keywords}\">");
            sb.AppendLine($"  <title>{title}</title>");

            if (config.IncludeCss)
                sb.AppendLine("  <link rel=\"stylesheet\" href=\"style.css\">");

            if (config.IncludeFavicon)
                sb.AppendLine("  <link rel=\"icon\" href=\"favicon.ico\">");

            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<header><h1>" + config.Title + "</h1></header>");

            if (config.AdditionalPages.Any())
            {
                sb.AppendLine("<nav><ul>");
                sb.AppendLine("<li><a href=\"index.html\">Home</a></li>");
                foreach (var p in config.AdditionalPages)
                    sb.AppendLine($"<li><a href=\"pages/{p}.html\">{p}</a></li>");
                sb.AppendLine("</ul></nav>");
            }

            sb.AppendLine("<main>");
            sb.AppendLine($"<p>Strona: {pageName}</p>");
            sb.AppendLine("</main>");
            sb.AppendLine("<footer><p>&copy; " + DateTime.Now.Year + "</p></footer>");

            if (config.IncludeJs)
                sb.AppendLine("<script src=\"script.js\"></script>");

            sb.AppendLine("</body></html>");
            return sb.ToString();
        }
    }
}
