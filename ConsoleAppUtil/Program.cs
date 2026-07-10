using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ConsoleAppUtil;

public static class Program
{
    private const string UiPath = @"";
    private const string BasePath = @"";

    private static readonly JsonSerializerOptions s_serializerOptions = new()
    {
        WriteIndented = true
    };

    public static void Main(string[] args)
    {
        FilterUnusedKeys();
        RelateUnusedKeysWithFilePaths();
        RemoveUnusedKeysFromLiterals();
    }

    private static void FilterUnusedKeys()
    {
        var literals = JsonSerializer.Deserialize<JsonNode>(File.ReadAllText(Path.Combine(BasePath, "literals.json")))!;
        HashSet<string> allKeys = [];

        foreach (var literal in literals.AsObject())
        {
            var en = literal.Value!.AsObject()["en"]!.AsObject()!;
            var es = literal.Value!.AsObject()["es"]!.AsObject()!;
            var pt = literal.Value!.AsObject()["pt"]!.AsObject()!;

            var keys = en.Union(es).Union(pt).Select(kvp => kvp.Key).Distinct().ToList();

            allKeys.UnionWith(keys);
        }

        var allFiles = Directory.EnumerateFiles(UiPath, "*.ts", SearchOption.AllDirectories)
            .Where(file => !file.Contains("localization") && !file.Contains("translation"))
            .Concat(Directory.EnumerateFiles(UiPath, "*.html", SearchOption.AllDirectories))
            .ToList();

        var unusedKeys = new HashSet<string>();

        foreach (var key in allKeys)
        {
            var isKeyUsed = allFiles.Any(file => File.ReadAllText(file).Contains(key));

            if (!isKeyUsed)
            {
                unusedKeys.Add(key);
                Console.WriteLine($"Key '{key}' not found in any file.");
            }
        }

        var stream = new FileStream(Path.Combine(BasePath, "unused-keys.json"), FileMode.Create);
        JsonSerializer.Serialize(stream, unusedKeys, s_serializerOptions);
        stream.Close();
    }

    private static void RelateUnusedKeysWithFilePaths()
    {
        var unusedKeys = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(Path.Combine(BasePath, "unused-keys.json")))!;

        var allFiles = Directory.EnumerateFiles(UiPath, "*.ts", SearchOption.AllDirectories)
            .Where(file => file.Contains("localization") && file.Contains("translation"))
            .ToList();

        var keyFilePaths = new Dictionary<string, List<string>>();
        var cacheContent = new Dictionary<string, string>();

        foreach (var file in allFiles)
        {
            var fileContent = File.ReadAllText(file);
            var keysInFile = unusedKeys.Where(key => fileContent.Contains(key)).Order();

            if (keysInFile.Any())
            {
                Console.WriteLine($"File: {file},  Key: {string.Join(", ", keysInFile)}");
                keyFilePaths[Path.GetRelativePath(UiPath, file)] = [.. keysInFile];
            }
        }

        var stream = new FileStream(Path.Combine(BasePath, "unused-keys-with-file-paths.json"), FileMode.Create);
        JsonSerializer.Serialize(stream, keyFilePaths, s_serializerOptions);
        stream.Close();
    }

    private static void RemoveUnusedKeysFromLiterals()
    {
        var fileContent = File.ReadAllText(Path.Combine(BasePath, "unused-keys-with-file-paths.json"));
        var unusedKeysWithFilePaths = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(fileContent)!;

        foreach (var (filePath, unusedKeys) in unusedKeysWithFilePaths)
        {
            var fullFilePath = Path.Combine(UiPath, filePath);
            var currentFileContent = File.ReadAllText(fullFilePath);

            foreach (var key in unusedKeys)
            {
                var keyPattern = $"""^\s*(['"])?{key}\s*(['"])?\s*:\s*['"][^'"]*['"]\s*,?\s*\r?\n""";
                currentFileContent = Regex.Replace(currentFileContent, keyPattern, string.Empty, RegexOptions.Multiline);
            }

            File.WriteAllText(fullFilePath, currentFileContent);
        }
    }
}