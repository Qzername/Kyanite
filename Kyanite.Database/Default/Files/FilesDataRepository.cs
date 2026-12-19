using System.Text.Json;

namespace Kyanite.Database.Default.Files;

public class FilesDataRepository(string databaseDirPath, LookupTable lookupTable) : IComponentEntryRepository
{
	readonly string _databaseDirPath = databaseDirPath;
	readonly LookupTable _lookupTable = lookupTable;

	public async Task<DataComponentEntry> AddAsync(DataComponentEntry data, Guid moduleId)
	{
		var module = _lookupTable.GetById(moduleId);
		var path = Path.Combine(_databaseDirPath, module.Path);

		if (module.Type == LookupTable.NotesModuleType)
		{
			await File.WriteAllTextAsync(path, JsonSerializer.Deserialize<string>(data.Value) ?? "");
			return data;
		}

		var values = ReadJson(path);
		values["type"] = JsonSerializer.SerializeToElement(module.Type);
		values[GetKey(data.Id)] = JsonElement.Parse(data.Value);
		await File.WriteAllTextAsync(path, JsonSerializer.Serialize(values));

		return data;
	}

	public Task<IEnumerable<DataComponentEntry>> GetAllAsync(Guid moduleId)
	{
		var module = _lookupTable.GetById(moduleId);
		var path = Path.Combine(_databaseDirPath, module.Path);

		if (module.Type == LookupTable.NotesModuleType)
			return Task.FromResult<IEnumerable<DataComponentEntry>>(
			[
				new DataComponentEntry
				{
					Id = "_text",
					Value = JsonSerializer.Serialize(File.ReadAllText(path))
				}
			]);

		IEnumerable<DataComponentEntry> data = ReadJson(path)
			.Where(pair => pair.Key != "type")
			.Select(pair => new DataComponentEntry
			{
				Id = $"_{pair.Key}",
				Value = pair.Value.GetRawText()
			});

		return Task.FromResult(data);
	}

	public async Task<DataComponentEntry> GetSingleAsync(string dataId, Guid moduleId)
	{
		var module = _lookupTable.GetById(moduleId);
		var path = Path.Combine(_databaseDirPath, module.Path);

		if (module.Type == LookupTable.NotesModuleType)
		{
			if (dataId != "_text")
				throw new KeyNotFoundException($"Data '{dataId}' was not found for module '{moduleId}'.");

			return new DataComponentEntry
			{
				Id = "_text",
				Value = JsonSerializer.Serialize(File.ReadAllText(path))
			};
		}

		var values = ReadJson(path);
		var key = GetKey(dataId);

		if (!values.TryGetValue(key, out var value))
			throw new KeyNotFoundException($"Data '{dataId}' was not found for module '{moduleId}'.");

		return new DataComponentEntry
		{
			Id = $"_{key}",
			Value = value.GetRawText()
		};
	}

	public async Task<DataComponentEntry> UpdateAsync(DataComponentEntry data, Guid moduleId)
	{
		var module = _lookupTable.GetById(moduleId);
		var path = Path.Combine(_databaseDirPath, module.Path);

		if (module.Type == LookupTable.NotesModuleType)
		{
			await File.WriteAllTextAsync(path, JsonSerializer.Deserialize<string>(data.Value) ?? "");
			return data;
		}

		var values = ReadJson(path);
		values["type"] = JsonSerializer.SerializeToElement(module.Type);
		values[GetKey(data.Id)] = JsonElement.Parse(data.Value);

		await File.WriteAllTextAsync(path, JsonSerializer.Serialize(values));

		return data;
	}

	public async Task DeleteAsync(string dataId, Guid moduleId)
	{
		var module = _lookupTable.GetById(moduleId);
		var path = Path.Combine(_databaseDirPath, module.Path);

		if (module.Type == LookupTable.NotesModuleType)
		{
			await File.WriteAllTextAsync(path, "");
			return;
		}

		var values = ReadJson(path);

		if (values.Remove(GetKey(dataId)))
			await File.WriteAllTextAsync(path, JsonSerializer.Serialize(values));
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
