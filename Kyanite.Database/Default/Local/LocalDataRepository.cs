using Dapper;
using Kyanite.Database.Exceptions;
using Microsoft.Data.Sqlite;

namespace Kyanite.Database.Default.Local;

public class LocalDataRepository : IComponentEntryRepository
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

	public async Task<DataComponentEntry> AddAsync(DataComponentEntry data, Guid moduleId)
	{
		string addQuery = @$"
            INSERT INTO ""{moduleId}"" (Id, Value)
            VALUES (@Id, @Value);";

		await SqliteConnection.ExecuteAsync(addQuery, data);

		return data;
	}

	public async Task<IEnumerable<DataComponentEntry>> GetAllAsync(Guid moduleId)
	{
		string getAllQuery = @$"
            SELECT Id, Value
            FROM ""{moduleId}"";";

		return await SqliteConnection.QueryAsync<DataComponentEntry>(getAllQuery);
	}

	public async Task<DataComponentEntry> GetSingleAsync(string dataId, Guid moduleId)
	{
		string getSingleQuery = @$"
            SELECT Id, Value
            FROM ""{moduleId}""
            WHERE Id = @DataId;";

		var result = await SqliteConnection.QuerySingleOrDefaultAsync<DataComponentEntry>(getSingleQuery, dataId);

		if (result is null)
			throw new KyaniteDatabaseException("Component entry not found");

		return result;
	}

	public async Task<DataComponentEntry> UpdateAsync(DataComponentEntry data, Guid moduleId)
	{
		string updateQuery = @$"
            UPDATE ""{moduleId}""
            SET Value = @Value
            WHERE Id = @Id;";

		await SqliteConnection.ExecuteAsync(updateQuery, data);
		return data;
	}

	public Task DeleteAsync(string dataId, Guid moduleId)
	{
		string deleteQuery = @$"
            DELETE FROM ""{moduleId}""
            WHERE Id = @DataId;";

		return SqliteConnection.ExecuteAsync(deleteQuery, dataId);
	}
}
