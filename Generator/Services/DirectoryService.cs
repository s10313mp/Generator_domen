using Generator.Models;

namespace Generator.Services
{
    public class DirectoryService
    {
        public string CreateProjectStructure(ProjectConfig config)
        {
            string root = config.ProjectName;
            Directory.CreateDirectory(root);
            Directory.CreateDirectory(Path.Combine(root, "images"));

            if (config.IncludeCss)
                Directory.CreateDirectory(Path.Combine(root, "fonts"));

            if (config.AdditionalPages.Any())
                Directory.CreateDirectory(Path.Combine(root, "pages"));

            return root;
        }
    }
}