using DbReflector.Common;
using System.Text;

namespace SchemaScribe;

public class ViewTemplates
{
    ISchemaInfo SchemaInfo;
    string outputPath;
    public ViewTemplates(ISchemaInfo SchemaInfo, string outputPath)
    {
        this.SchemaInfo = SchemaInfo;
        this.outputPath = outputPath;
    }
    public string GenerateMarkdown(string viewName, FileAction? fileAction = null)
    {
        StringBuilder sb = new();
        sb.AppendLine($"||Key|Column|Data Type|Nullable|Max|Documentation|");
        sb.AppendLine($"|-|-|-|-|-|-:|-|");
        ITableInfo view = SchemaInfo.TablesAndViews[viewName];

        int index = 1;
        //Output the primary key first.
        foreach (var item in view.Columns.Where(p => p.Value.IsPrimaryKey).Select((col, idx) => new { idx, col }))
        {
            IColumnInfo c = item.col.Value;
            sb.AppendLine($"|{index++}|PK|**{item.col.Key}**|{c.SqlDataType}|{Helpers.b2s(c.IsNullable)}|{c.MaxLength}|{Helpers.docs(view.Schema, view.TableName, item.col.Key, outputPath)}|");
        }

        //Output the foreign keys second.
        foreach (var item in view.Columns.Where(p => p.Value.IsForeignKey).Select((col, idx) => new { idx, col }))
        {
            IColumnInfo c = item.col.Value;
            sb.AppendLine($"|{index++}|FK|*{item.col.Key}*|{c.SqlDataType}|{Helpers.b2s(c.IsNullable)}|{c.MaxLength}|{Helpers.docs(view.Schema, view.TableName, item.col.Key, outputPath)}|");
        }
        //Output the rest of the columns last.
        foreach (var item in view.Columns.Where(p => p.Value.IsKey == false).OrderBy(p => p.Key).Select((col, idx) => new { idx, col }))
        {
            IColumnInfo c = item.col.Value;
            sb.AppendLine($"|{index++}||{item.col.Key}|{c.SqlDataType}|{Helpers.b2s(c.IsNullable)}|{c.MaxLength}|{Helpers.docs(view.Schema, view.TableName, item.col.Key, outputPath)}|");
        }
        string file = Helpers.WriteFile(fileAction, outputPath, $"{viewName}.md", sb.ToString());
        return file;
    }
    public string GenerateHtml(string viewName, FileAction? fileAction = null)
    {
        StringBuilder sb = new();

        sb.AppendLine("<tr><th></th><th>Key</th><th>Column</th><th>Data Type</th><th>Nullable</th><th>Max</th><th style=\"white-space:normal; width:100%;\">Documentation</th></tr>");

        ITableInfo view = SchemaInfo.TablesAndViews[viewName];

        int index = 1;
        //Output the primary key first.
        foreach (var item in view.Columns.Where(p => p.Value.IsPrimaryKey).Select((col, idx) => new { idx, col }))
        {
            IColumnInfo c = item.col.Value;
            sb.AppendLine($"<tr><td>{index++}</td><td>PK</td><td><span style='color:red;'>{item.col.Key}</span></td><td>{c.SqlDataType}</td><td>{Helpers.b2s(c.IsNullable)}</td><td style='text-align: right;'>{c.MaxLength}</td><td>{Helpers.docs(view.Schema, view.TableName, item.col.Key, outputPath)}</td></tr>");
        }

        //Output the foreign keys second.
        foreach (var item in view.Columns.Where(p => p.Value.IsForeignKey).Select((col, idx) => new { idx, col }))
        {
            IColumnInfo c = item.col.Value;
            sb.AppendLine($"<tr><td>{index++}</td><td>FK</td><td><i><span style='color:blue;'>{item.col.Key}</span></i></td><td>{c.SqlDataType}</td><td>{Helpers.b2s(c.IsNullable)}</td><td style='text-align: right;'>{c.MaxLength}</td><td>{Helpers.docs(view.Schema, view.TableName, item.col.Key, outputPath)}</td></tr>");
        }
        foreach (var item in view.Columns.Where(p => p.Value.IsKey == false).OrderBy(p => p.Key).Select((col, idx) => new { idx, col }))
        {
            IColumnInfo c = item.col.Value;
            sb.AppendLine($"<tr><td>{index++}</td><td></td><td>{item.col.Key}</td><td>{c.SqlDataType}</td><td>{Helpers.b2s(c.IsNullable)}</td><td style='text-align: right;'>{c.MaxLength}</td><td>{Helpers.docs(view.Schema, view.TableName, item.col.Key, outputPath)}</td></tr>");
        }
        string file = Helpers.WriteFile(fileAction, outputPath, $"{viewName}.htm", HtmlTemplates.HtmlTableTemplate.Replace("{{rows}}", sb.ToString()));
        return file;
    }
}