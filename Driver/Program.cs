using SchemaScribe;
using System.Diagnostics;

namespace Driver;

class Program
{
    static void Main(string[] args)
    {
        var sw = new Stopwatch();
        sw.Start();
        const string OutputPath = @"c:\trash\GeneratedCode";
        //string fileName = CodeGenerator.CreateInstance("connectionString", OutputPath, true).ProcTemplates.GenerateProc("ccc.spUnassignVideoFromTopic", FileAction.Launch);
        //string view = CodeGenerator.CreateInstance("cmhcs", OutputPath).ViewTemplates.GenerateMarkdown("core.vwUtcRequests2", FileAction.Launch);
        //string view = CodeGenerator.CreateInstance("cmhcs", OutputPath, false).ViewTemplates.GenerateMarkdown("dbo.Request", FileAction.Launch);

        CodeGenerator.CreateInstance("connectionString", OutputPath, true).DatabaseTemplates.GenerateMarkHtml();
        sw.Stop();
        Console.WriteLine($"Generate the documentation in: {sw.Elapsed}");
    }
}