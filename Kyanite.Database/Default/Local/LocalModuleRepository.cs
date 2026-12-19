using Dapper;
using Kyanite.Database.Exceptions;
using Microsoft.Data.Sqlite;

namespace Kyanite.Database.Default.Local;

public class LocalModuleRepository : IModuleRepository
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

	public async Task<ComponentInformation> AddAsync(ComponentInformation module)
	{
		const string insertQuery = @"
            INSERT INTO Modules (Id, Name, Type)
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

	public async Task<IEnumerable<ComponentInformation>> GetAllAsync()
	{
		var modules = await SqliteConnection.QueryAsync<ComponentInformation>("SELECT * FROM Modules;");

		return modules;
	}

	public async Task<ComponentInformation> GetSingleAsync(Guid id)
	{
		var module = await SqliteConnection.QuerySingleAsync<ComponentInformation>("SELECT * FROM Modules WHERE Id = @Id;", new { Id = id });

		return module;
	}

	public async Task<ComponentInformation> UpdateAsync(ComponentInformation module)
	{
		string updateQuery = @$"
            UPDATE Modules
            SET Name = @Name, Type = @Type
            WHERE Id = @Id;";

		await SqliteConnection.ExecuteAsync(updateQuery, module);

		return module;
	}

	public async Task DeleteAsync(Guid id)
	{
		const string deleteQuery = @"
            DELETE FROM Modules
            WHERE Id = @id;";

		await SqliteConnection.ExecuteAsync(deleteQuery, new { id });
	}
}
