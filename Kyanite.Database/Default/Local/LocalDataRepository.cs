using Dapper;
using Microsoft.Data.Sqlite;

namespace Kyanite.Database.Default.Local;

public class LocalDataRepository : IDataRepository
{
	SqliteConnection? sqliteConnection;

	public void Initialize(SqliteConnection sqliteConnection)
	{
		this.sqliteConnection = sqliteConnection;
	}

	public async Task<ComponentEntry> AddAsync(ComponentEntry data, Guid moduleId)
	{
		string addQuery = @$"
            INSERT INTO ""{moduleId}"" (Id, Value)
            VALUES (@Id, @Value);";

		CheckForInitialization();

		await sqliteConnection.ExecuteAsync(addQuery, data);

		return data;
	}

	public async Task<IEnumerable<ComponentEntry>> GetAllAsync(Guid moduleId)
	{
		string getAllQuery = @$"
            SELECT Id, Value
            FROM ""{moduleId}"";";

		CheckForInitialization();

		return await sqliteConnection.QueryAsync<ComponentEntry>(getAllQuery);
	}

	public async Task<ComponentEntry> GetSingleAsync(string dataId, Guid moduleId)
	{
		string getSingleQuery = @$"
            SELECT Id, Value
            FROM ""{moduleId}""
            WHERE Id = @DataId;";

		CheckForInitialization();

		return await sqliteConnection.QuerySingleOrDefaultAsync<ComponentEntry>(getSingleQuery, dataId);
	}

	public async Task<ComponentEntry> UpdateAsync(ComponentEntry data, Guid moduleId)
	{
		string updateQuery = @$"
            UPDATE ""{moduleId}""
            SET Value = @Value
            WHERE Id = @Id;";

		CheckForInitialization();

		await sqliteConnection.ExecuteAsync(updateQuery, data);
		return data;
	}

	public Task DeleteAsync(string dataId, Guid moduleId)
	{
		string deleteQuery = @$"
            DELETE FROM ""{moduleId}""
            WHERE Id = @DataId;";

		CheckForInitialization();

		return sqliteConnection.ExecuteAsync(deleteQuery, dataId);
	}

	void CheckForInitialization()
	{
		if (sqliteConnection is null)
			throw new Exception("SQLite connection is not initialized. Call Initialize() before using the repository.");
	}
}
