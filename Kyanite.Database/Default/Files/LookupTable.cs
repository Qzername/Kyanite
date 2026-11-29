using System.Text.Json;

namespace Kyanite.Database.Default.Files;

public class LookupTable
{
	string LookupTablePath;
	string DatabaseDirPath;

	public List<LookupTableModule> Modules { get; }

	public LookupTable(string lookupTablePath, string databaseDirPath)
	{
		LookupTablePath = lookupTablePath;
		DatabaseDirPath = databaseDirPath;

		if (!File.Exists(LookupTablePath))
		{
			Modules = CreateLookupFile();

			return;
		}

		// TODO: should handle a case when a new file is added
		// check if every module is in the lookup-table, if not add, then write to Modules

		Modules = LoadFromLookupFile();
	}

	public static string SanitizeFileName(string input)
	{
		var invalid = Path.GetInvalidFileNameChars();
		var result = new string(input
			.Select(c => Array.IndexOf(invalid, c) >= 0 ? '_' : c)
			.ToArray());

		return string.IsNullOrWhiteSpace(result) ? "untitled" : result;
	}

	public static string AddUniqueSuffix(string input)
	{
		string suffix = Guid.NewGuid().ToString("N")[..8];

		return $"{input}_{suffix}";
	}

	public void AddModule(LookupTableModule lookupTableModule)
	{
		Modules.Add(lookupTableModule);

		File.WriteAllText(LookupTablePath, JsonSerializer.Serialize(this));
	}

	public LookupTableModule GetById(Guid id)
	{
		return Modules.First(module => module.Id == id); // TODO: handle better instead of throwing when it's not found
	}

	public void UpdateModule(ModuleInformation moduleInformation) {
		var module = GetById(moduleInformation.Id);

		module.Name = moduleInformation.Name;
		module.Type = moduleInformation.Type;

		File.WriteAllText(LookupTablePath, JsonSerializer.Serialize(this));
	}

	public void RemoveModule(Guid id){
		Modules.Remove(GetById(id));

		File.WriteAllText(LookupTablePath, JsonSerializer.Serialize(this));
	}

	List<LookupTableModule> CreateLookupFile()
	{
		var modules = GetAllModulesNoLookup(DatabaseDirPath);

		var lookupTable = new { modules };

		File.WriteAllText(LookupTablePath, JsonSerializer.Serialize(lookupTable));

		return modules;
	}

	List<LookupTableModule> LoadFromLookupFile()
	{
		var json = File.ReadAllText(LookupTablePath);

		var lookupTable = JsonSerializer.Deserialize<LookupTable>(json);

		return lookupTable?.Modules ?? [];
	}

	List<LookupTableModule> GetAllModulesNoLookup(string databaseDirPath)
	{
		var files = Directory.GetFiles(databaseDirPath);

		var modules = new List<LookupTableModule>();

		foreach (var file in files)
		{
			string? type = null;

			if (Path.GetFileName(file).EndsWith(".md"))
			{
				type = "Note";
			}
			else if (Path.GetFileName(file).EndsWith(".json"))
			{
				string json = File.ReadAllText(file);

				using JsonDocument doc = JsonDocument.Parse(json);
				type = doc.RootElement.GetProperty("type").GetString();
			}

			if (type == null)
				continue;

			modules.Add(new LookupTableModule
			{
				Id = Guid.NewGuid(),
				Name = Path.GetFileNameWithoutExtension(file),
				Type = type,
				Path = file
			});
		}

		return modules;
	}
}
