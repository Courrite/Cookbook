using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System;
using System.Linq;

namespace Cookbook.SQLite.Generators;

public class Fts5Generator(
    MigrationsSqlGeneratorDependencies dependencies,
    IRelationalAnnotationProvider relationalAnnotationProvider) : SqliteMigrationsSqlGenerator(dependencies, relationalAnnotationProvider)
{
    protected override void Generate(
        CreateTableOperation operation,
        IModel? model,
        MigrationCommandListBuilder builder,
        bool terminate = true)
    {
        base.Generate(operation, model, builder, terminate);

        if (string.IsNullOrEmpty(operation.Name) || operation.Name.StartsWith("__", StringComparison.OrdinalIgnoreCase)) 
            return;

        var textColumns = operation.Columns
            .Where(c => (c.ClrType == typeof(string) || 
                        (c.ColumnType != null && c.ColumnType.Equals("TEXT", StringComparison.OrdinalIgnoreCase)))
                        && !c.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
            .Select(c => c.Name)
            .ToList();

        if (!textColumns.Any()) return;

        string tableName = operation.Name;
        string searchTableName = $"{tableName.ToLower()}_search";
        string columnList = string.Join(", ", textColumns);
        
        string newValuesList = string.Join(", ", textColumns.Select(c => $"new.{c}"));
        string oldValuesList = string.Join(", ", textColumns.Select(c => $"old.{c}"));

        builder.EndCommand();

        builder.AppendLine($@"
            CREATE VIRTUAL TABLE IF NOT EXISTS {searchTableName} USING fts5(
                {columnList}, 
                content='{tableName}', 
                content_rowid='Id',
                tokenize='trigram'
            );");
        builder.EndCommand();

        builder.AppendLine($@"
            CREATE TRIGGER IF NOT EXISTS {tableName.ToLower()}_ai AFTER INSERT ON {tableName} BEGIN
                INSERT INTO {searchTableName}(rowid, {columnList}) VALUES (new.Id, {newValuesList});
            END;");
        builder.EndCommand();

        builder.AppendLine($@"
            CREATE TRIGGER IF NOT EXISTS {tableName.ToLower()}_ad AFTER DELETE ON {tableName} BEGIN
                INSERT INTO {searchTableName}({searchTableName}, rowid, {columnList}) VALUES('delete', old.Id, {oldValuesList});
            END;");
        builder.EndCommand();

        builder.AppendLine($@"
            CREATE TRIGGER IF NOT EXISTS {tableName.ToLower()}_au AFTER UPDATE ON {tableName} BEGIN
                INSERT INTO {searchTableName}({searchTableName}, rowid, {columnList}) VALUES('delete', old.Id, {oldValuesList});
                INSERT INTO {searchTableName}(rowid, {columnList}) VALUES (new.Id, {newValuesList});
            END;");
        builder.EndCommand();
    }
}
