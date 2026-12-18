using Dapper;
using Kyanite.Database.Exceptions;
using Microsoft.Data.Sqlite;

namespace Kyanite.Database.Default.Local;

public class LocalDataRepository : IDataRepository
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

	public async Task<DataInformation> AddAsync(DataInformation data, Guid moduleId)
	{
		string addQuery = @$"
            INSERT INTO ""{moduleId}"" (Id, Value)
            VALUES (@Id, @Value);";

		await SqliteConnection.ExecuteAsync(addQuery, data);

		return data;
	}

	public async Task<IEnumerable<DataInformation>> GetAllAsync(Guid moduleId)
	{
		string getAllQuery = @$"
            SELECT Id, Value
            FROM ""{moduleId}"";";

		return await SqliteConnection.QueryAsync<DataInformation>(getAllQuery);
	}

	public async Task<DataInformation> GetSingleAsync(string dataId, Guid moduleId)
	{
		string getSingleQuery = @$"
            SELECT Id, Value
            FROM ""{moduleId}""
            WHERE Id = @DataId;";

		return await SqliteConnection.QuerySingleOrDefaultAsync<DataInformation>(getSingleQuery, dataId) ?? throw new KyaniteDatabaseException("Data not found.");
	}

	public async Task<DataInformation> UpdateAsync(DataInformation data, Guid moduleId)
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
