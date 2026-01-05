using Generator.Models;
using Generator.Services;

Console.WriteLine("=== GENERATOR STRONY INTERNETOWEJ ===\n");

var inputService = new UserInputService();
ProjectConfig config = inputService.GatherUserInput();

var directoryService = new DirectoryService();
string projectPath = directoryService.CreateProjectStructure(config);

var fileGenerator = new FileGeneratorService();
fileGenerator.GenerateAllFiles(config, projectPath);

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("\n✓ Projekt został wygenerowany pomyślnie!");
Console.WriteLine($"Lokalizacja: {Path.GetFullPath(projectPath)}");
Console.ResetColor();