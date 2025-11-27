using DbReflector.Common;
using System.Text;

namespace SchemaScribe;

public class DatabaseTemplates
{
    ISchemaInfo SchemaInfo;
    string outputPath;
    public DatabaseTemplates(ISchemaInfo SchemaInfo, string outputPath)
    {
        this.SchemaInfo = SchemaInfo;
        this.outputPath = outputPath;
    }
    public void GenerateMarkHtml()
    {
        StringBuilder sb = new();
        int i = 1;

        foreach (var table in SchemaInfo.TablesAndViews)
        {
            var t = new ViewTemplates(SchemaInfo, outputPath);
            string tableFile = t.GenerateHtml(table.Key);
            sb.AppendLine($"<tr><td>{i++}</td><td>{table.Value.Schema}</td><td><a href=\"{tableFile}\">{table.Value.TableName}</a></td></tr>");
        }
        
        File.WriteAllText(Path.Combine(outputPath, "Database.html"), HtmlTemplates.HtmlTableTemplate.Replace("{{rows}}", sb.ToString()));
    }
    public void GenerateMarkdown()
    {
        StringBuilder sb = new StringBuilder("<ol>");

        foreach (var table in SchemaInfo.TablesAndViews)
        {
            var t = new ViewTemplates(SchemaInfo, outputPath);
            string tableFile = t.GenerateMarkdown(table.Key);
            sb.AppendLine($"1. [{table.Key}]({tableFile})");
        }
        File.WriteAllText(Path.Combine(outputPath, "Database.md"), sb.ToString());
    }
}
