using Dapper;
using Kyanite.Database.Exceptions;
using Microsoft.Data.Sqlite;

namespace Kyanite.Database.Default.Local;

public class LocalModuleRepository : IComponentRepository
{
	SqliteConnection? _sqliteConnection;
	SqliteConnection SqliteConnection
	{
		get
		{
			if (_sqliteConnection is null)
				throw new KyaniteDatabaseException("SQLite connection is not initialized. Call Initialize() before using the repository.");

			return _sqliteConnection;
		}
		set => _sqliteConnection = value;
	}

	public void Initialize(SqliteConnection sqliteConnection)
	{
		SqliteConnection = sqliteConnection;
	}

	public async Task<DataComponent> AddAsync(DataComponent module)
	{
		const string insertQuery = @$"
            INSERT INTO {LocalDatabaseStack.MainComponentTableName} (Id, Name, Type)
            VALUES (@Id, @Name, @Type);";

		var moduleWithId = module with { Id = Guid.NewGuid() };

		string createModuleTableQuery = $@"
            CREATE TABLE IF NOT EXISTS ""{moduleWithId.Id}"" (
            Id TEXT PRIMARY KEY,
            Value TEXT NOT NULL
        );";

		await SqliteConnection.ExecuteAsync(insertQuery, moduleWithId);
		await SqliteConnection.ExecuteAsync(createModuleTableQuery, moduleWithId);

		return moduleWithId;
	}

	public async Task<IEnumerable<DataComponent>> GetAllAsync()
	{
		var modules = await SqliteConnection.QueryAsync<DataComponent>($"SELECT * FROM {LocalDatabaseStack.MainComponentTableName};");

		return modules;
	}

	public async Task<DataComponent> GetSingleAsync(Guid id)
	{
		var module = await SqliteConnection.QuerySingleAsync<DataComponent>($"SELECT * FROM {LocalDatabaseStack.MainComponentTableName} WHERE Id = @Id;", new { Id = id });

		return module;
	}

	public async Task<DataComponent> UpdateAsync(DataComponent module)
	{
		string updateQuery = @$"
            UPDATE {LocalDatabaseStack.MainComponentTableName}
            SET Name = @Name, Type = @Type
            WHERE Id = @Id;";

		await SqliteConnection.ExecuteAsync(updateQuery, module);

		return module;
	}

	public async Task DeleteAsync(Guid id)
	{
		const string deleteQuery = @$"
            DELETE FROM {LocalDatabaseStack.MainComponentTableName}
            WHERE Id = @id;";

		await SqliteConnection.ExecuteAsync(deleteQuery, new { id });
	}
}
