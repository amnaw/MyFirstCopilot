using ConsoleTables;
using Dapper;
using Microsoft.SemanticKernel;
using MyFirstCopilot.Infra;
using System.ComponentModel;
using System.Data;
using System.Text.Json;
namespace MyFirstCopilot.Plugins.Native;
public record SqlTableColumn
{
  public string TableSchema { get; set; }
  public string TableName { get; set; }
  public string ColumnName { get; set; }
  public int OrdinalPosition { get; set; }
  public string ColumnDefault { get; set; }
  public string IsNullable { get; set; }
  public string DataType { get; set; }
  public int? CharacterMaximumLength { get; set; }
  public byte? NumericPrecision { get; set; }
  public int? NumericScale { get; set; }
  public short? DatetimePrecision { get; set; }
}
public class SqlPlugin
{
  private static string _tableDefinitions = null!;
  private readonly DapperConnectionProvider _connectionProvider;
  public SqlPlugin(DapperConnectionProvider connectionProvider) => _connectionProvider = connectionProvider;

  [KernelFunction, Description("Loads the table definitions of a specific Microsoft Sql Server database")]
  public string LoadTableDefinitions([Description("The name of the database for which the table definitions should be loaded")] string databaseName)
  {
    if (_tableDefinitions is null)
    {
      using IDbConnection db = _connectionProvider.Connect();
      try
      {
        string query = $"""
          SELECT
              TABLE_SCHEMA as 'TableSchema',
              TABLE_NAME as 'TableName',
              COLUMN_NAME as 'ColumnName',
              ORDINAL_POSITION as 'OrdinalPosition',
              COLUMN_DEFAULT as ColumnDefault,
              IS_NULLABLE as IsNullable,
              DATA_TYPE as DataType,
              CHARACTER_MAXIMUM_LENGTH as CharacterMaximumLength,
              NUMERIC_PRECISION as NumericPrecision,
              NUMERIC_SCALE as NumericScale,
              DATETIME_PRECISION as DatetimePrecision
          FROM
              INFORMATION_SCHEMA.COLUMNS
          WHERE
              TABLE_CATALOG = 'Northwind'
          ORDER BY
              TABLE_SCHEMA,
              TABLE_NAME,
              ORDINAL_POSITION
          """;
        IEnumerable<SqlTableColumn> tableColumns = db.Query<SqlTableColumn>(query);
        _tableDefinitions = JsonSerializer.Serialize(tableColumns);
        return _tableDefinitions;
      }
      catch (Exception)
      {
        return "An Exception Occured while executing query";
      }
    }
    else
    {
      return _tableDefinitions;
    }
  }
  [KernelFunction, Description("Executes a T-SQL query")]
  public string ExecuteQuery([Description("The T-SQL query to execute")] string query)
  {
    using IDbConnection db = _connectionProvider.Connect();
    try
    {
      IEnumerable<dynamic> queryResult = db.Query(query);
      PrintTable(queryResult);
      return "Query result was printed to the console";
    }
    catch (Exception)
    {
      return "An Exception Occured while executing query";
    }
  }
  internal static void PrintTable(IEnumerable<dynamic> queryResult)
  {
    IDictionary<string, object> propertyValues = (IDictionary<string, object>)queryResult.First();
    string[] propertyNames = propertyValues.Keys.ToArray();
    ConsoleTable table = new(propertyNames);
    foreach (dynamic item in queryResult)
    {
      IDictionary<string, object> dict = (IDictionary<string, object>)item;
      string?[] row = dict.Values.Select(value => value?.ToString()).ToArray();
      _ = table.AddRow(row);
    }
    table.Write();
  }
}