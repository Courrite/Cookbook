using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace Cookbook.SQLite.DesignTime.Generators;

public class Fts5Generator(MigrationsSqlGeneratorDependencies dependencies, IRelationalAnnotationProvider relationalAnnotationProvider) : SqliteMigrationsSqlGenerator(dependencies, relationalAnnotationProvider)
{
    protected override void Generate(CreateTableOperation operation, IModel? model, MigrationCommandListBuilder builder, bool terminate = true)
    {
        base.Generate(operation, model, builder, terminate);

        var entityType = model?.GetEntityTypes()
            .FirstOrDefault(e => e.GetTableName() == operation.Name);

        if (entityType == null) return;

        var ftsTableName = entityType.FindAnnotation("Sqlite:Fts5Table")?.Value as string;
        var ftsColumns = entityType.FindAnnotation("Sqlite:Fts5Columns")?.Value as string[];

        if (!string.IsNullOrEmpty(ftsTableName) && ftsColumns != null)
        {
            var columnsList = string.Join(", ", ftsColumns);

            builder.AppendLine($"CREATE VIRTUAL TABLE {ftsTableName} USING fts5({columnsList}, content='{operation.Name}', content_rowid='Id');");

            GenerateFtsTriggers(builder, operation.Name, ftsTableName, ftsColumns);
        }
    }

    private void GenerateFtsTriggers(MigrationCommandListBuilder builder, string tableName, string ftsTableName, string[] columns)
    {
        var selectColumns = string.Join(", ", columns);
        var newColumns = string.Join(", ", columns.Select(c => $"new.{c}"));
        var oldColumns = string.Join(", ", columns.Select(c => $"old.{c}"));

        builder.AppendLine($"CREATE TRIGGER {tableName}_AI AFTER INSERT ON {tableName} BEGIN INSERT INTO {ftsTableName}(rowid, {selectColumns}) VALUES (new.Id, {newColumns}); END;");
        builder.EndCommand();
        
        builder.AppendLine($"CREATE TRIGGER {tableName}_AD AFTER DELETE ON {tableName} BEGIN INSERT INTO {ftsTableName}({ftsTableName}, rowid, {selectColumns}) VALUES('delete', old.Id, {oldColumns}); END;");
        builder.EndCommand();
        
        builder.AppendLine($"CREATE TRIGGER {tableName}_AU AFTER UPDATE ON {tableName} BEGIN " +
                           $"INSERT INTO {ftsTableName}({ftsTableName}, rowid, {selectColumns}) VALUES('delete', old.Id, {oldColumns}); " +
                           $"INSERT INTO {ftsTableName}(rowid, {selectColumns}) VALUES (new.Id, {newColumns}); END;");
        builder.EndCommand();
    }
}