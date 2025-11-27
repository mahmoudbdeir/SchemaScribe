using DbReflector;
using DbReflector.Common;

namespace SchemaScribe;

public class CodeGenerator
{
    string outputPath;
    ISchemaInfo SchemaInfo;
    public ProcTemplates ProcTemplates { get; private set; }
    public ViewTemplates ViewTemplates { get; private set; }
    public DatabaseTemplates DatabaseTemplates { get; private set; }
    CodeGenerator(string csEnVar, string outputPath, bool refreshMetadata)
    {
        this.outputPath = outputPath;
        Directory.CreateDirectory(outputPath);
        var cs = Environment.GetEnvironmentVariable(csEnVar);
        SchemaInfo = SchemaInfoFactory.CreateInstance(cs, CSharpTableInfoFormatter.CreateInstance(), "myapp", refreshMetadata: refreshMetadata).Reflect();
        ProcTemplates = new ProcTemplates(SchemaInfo, outputPath);
        ViewTemplates = new ViewTemplates(SchemaInfo, outputPath);
        DatabaseTemplates = new DatabaseTemplates(SchemaInfo, outputPath);
    }
    public static CodeGenerator CreateInstance(string csEnVar, string outputPath, bool refreshMetadata) => new CodeGenerator(csEnVar, outputPath, refreshMetadata);
}
