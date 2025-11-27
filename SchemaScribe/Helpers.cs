using System.Diagnostics;


namespace SchemaScribe;

internal static class Helpers
{
    internal static string WriteFile(FileAction? fileAction, string outputPath, string fileName, string content)
    {
        string file = $@"{outputPath}\{fileName}";
        File.WriteAllText(file, content);

        switch (fileAction)
        {
            case FileAction.Launch:
                var psi = new ProcessStartInfo
                {
                    FileName = file,
                    UseShellExecute = true
                };
                Process.Start(psi);
                break;
            default:
                break;
        }
        return file;
    }
    internal static string b2s(bool b) => b ? "✔️" : "";//bool to string
    internal static string docs(string schema, string table, string col, string outputPath)
    {
        string path = $"{outputPath}/docs";
        Directory.CreateDirectory(path);
        string file = $"{path}/{schema}.{table}.txt";
        string key = $"{col}:";
        if (File.Exists(file))
        {
            var line = File.ReadLines(file).FirstOrDefault(p => p.StartsWith(key));
            if (line != null)
                return line.Split(':')[1];
        }
        File.AppendAllText(file, $"{key}{Environment.NewLine}");
        return string.Empty;
    }
}