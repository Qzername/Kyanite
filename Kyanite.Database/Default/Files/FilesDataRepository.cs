using System.Text.Json;

namespace Kyanite.Database.Default.Files;

public class FilesDataRepository(string databaseDirPath, LookupTable lookupTable) : IDataRepository
{
	readonly string _databaseDirPath = databaseDirPath;

	LookupTable _lookupTable = lookupTable;

	public async Task<DataInformation> AddAsync(DataInformation data, Guid moduleId) // NOTE: Implementing a writer might be better in the future
	{
		var module = _lookupTable.GetById(moduleId);

		if (module.Type == "Note")
		{
			await File.WriteAllTextAsync(module.Path, JsonSerializer.Deserialize<string>(data.Value) ?? "");
		}

		// TODO: settings in todo files should be null if not overriden

		var values = ReadJson(module.Path);
		values["type"] = JsonSerializer.SerializeToElement(module.Type);
		values[GetKey(data.Id)] = JsonElement.Parse(data.Value);
		await File.WriteAllTextAsync(module.Path, JsonSerializer.Serialize(values));

		return data;
	}

	public Task<IEnumerable<DataInformation>> GetAllAsync(Guid moduleId)
	{
		var module = _lookupTable.GetById(moduleId);

		if (module.Type == "Note")
			return Task.FromResult<IEnumerable<DataInformation>>(
			[
				new DataInformation { Id = "_text", Type = "", Value = File.ReadAllText(module.Path) }
			]);

		IEnumerable<DataInformation> data = ReadJson(module.Path)
			.Where(pair => pair.Key != "type")
			.Select(pair => new DataInformation
			{
				Id = $"_{pair.Key}",
				Type = "",
				Value = pair.Value.GetRawText()
			});

		return Task.FromResult(data);
	}

	public async Task<DataInformation> GetSingleAsync(string dataId, Guid moduleId)
	{
		var module = _lookupTable.GetById(moduleId);

		if (module.Type == "Note")
		{
			if (dataId != "_text")
				throw new KeyNotFoundException($"Data '{dataId}' was not found for module '{moduleId}'.");

			return new DataInformation { Id = "_text", Type = "", Value = File.ReadAllText(module.Path) };
		}

		var values = ReadJson(module.Path);
		var key = GetKey(dataId);

		if (!values.TryGetValue(key, out var value))
			throw new KeyNotFoundException($"Data '{dataId}' was not found for module '{moduleId}'.");

		return new DataInformation { Id = $"_{key}", Type = "", Value = value.GetRawText() };
	}

	public async Task<DataInformation> UpdateAsync(DataInformation data, Guid moduleId)
	{
		var module = _lookupTable.GetById(moduleId);

		if (module.Type == "Note")
		{
			await File.WriteAllTextAsync(module.Path, JsonSerializer.Deserialize<string>(data.Value) ?? "");
			return data;
		}

		var values = ReadJson(module.Path);
		values["type"] = JsonSerializer.SerializeToElement(module.Type);
		values[GetKey(data.Id)] = JsonElement.Parse(data.Value);
		await File.WriteAllTextAsync(module.Path, JsonSerializer.Serialize(values));

		return data;
	}

	public async Task DeleteAsync(string dataId, Guid moduleId)
	{
		var module = _lookupTable.GetById(moduleId);

		if (module.Type == "Note")
		{
			await File.WriteAllTextAsync(module.Path, "");
			return;
		}

		var values = ReadJson(module.Path);

		if (values.Remove(GetKey(dataId)))
			await File.WriteAllTextAsync(module.Path, JsonSerializer.Serialize(values));
	}

	static Dictionary<string, JsonElement> ReadJson(string modulePath)
	{
		if (!File.Exists(modulePath))
			return [];

		var contents = File.ReadAllText(modulePath);

		if (string.IsNullOrWhiteSpace(contents))
			return [];

		return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(contents) ?? [];
	}

	static string GetKey(string dataId) => dataId.TrimStart('_');
}
