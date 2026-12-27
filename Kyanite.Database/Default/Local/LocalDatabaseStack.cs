using Dapper;
using Microsoft.Data.Sqlite;
using static Kyanite.Core.KyanitePaths;

namespace Kyanite.Database.Default.Local;

public class LocalDatabaseStack()
	: DatabaseStack(new LocalModuleRepository(), new LocalDataRepository())
{
	public const string MainComponentTableName = "Components";

	protected const string DatabaseFilename = "database.db";

	public override string FriendlyName => "Local";

	SqliteConnection? connection;

	public override async Task<bool> Prepare(Dictionary<string, string> data)
	{
		const string createModuleListTableQuery = @$"
              CREATE TABLE IF NOT EXISTS {MainComponentTableName} (
                  Id TEXT PRIMARY KEY,
                  Name TEXT NOT NULL,
                  Type TEXT NOT NULL
              );";

		connection = new SqliteConnection($"Data Source={GetFilePath()}");
		SqlMapper.AddTypeHandler(new GuidHandler());

		await connection.OpenAsync();

		((LocalModuleRepository)ComponentRepository).Initialize(connection);
		((LocalDataRepository)ComponentEntryRepository).Initialize(connection);

		await connection.ExecuteAsync(createModuleListTableQuery);

		return true;
	}

	public override async void OnRemoved()
	{
		await CloseSqlLiteConnection();
		File.Delete(GetFilePath());
	}

	public override DatabaseInitializationViewModelBase CreateInitializationViewModel()
		=> new LocalInitializationViewModel();

	protected static string GetFilePath()
		=> Path.Combine(KyaniteDataDirectory, DatabaseFilename);

	protected async Task CloseSqlLiteConnection()
	{
		if (connection is not null)
		{
			await connection.CloseAsync();
			await connection.DisposeAsync();
			connection = null;
		}

		SqliteConnection.ClearAllPools();
	}
}
