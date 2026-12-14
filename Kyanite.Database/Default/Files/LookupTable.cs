using System.Text.Json;

namespace Kyanite.Database.Default.Files;

public class LookupTable
{
	public const string NotesModuleType = "Note";

	string LookupTablePath;
	string DatabaseDirPath;

	static readonly JsonSerializerOptions JsonOptions = new()
	{
		PropertyNameCaseInsensitive = true
	};

	public List<LookupTableModule> Modules { get; private set; }

	public LookupTable(string lookupTablePath, string databaseDirPath)
	{
		LookupTablePath = lookupTablePath;
		DatabaseDirPath = databaseDirPath;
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
		//.ToString("N") = 32 digits, no '-'
		string suffix = Guid.NewGuid().ToString("N")[..8];

		return $"{input}_{suffix}";
	}

	public void PrepareLookupTable()
	{
		if (!File.Exists(LookupTablePath))
		{
			CreateLookupFile();

			return;
		}

		// TODO: should handle a case when a new file is added
		// check if every module is in the lookup-table, if not add, then write to Modules

		LoadFromLookupFile();
	}

	public void AddModule(LookupTableModule lookupTableModule)
	{
		Modules.Add(lookupTableModule);

		Save();
	}

	public LookupTableModule GetById(Guid id)
	{
		return Modules.First(module => module.Id == id); // TODO: handle better instead of throwing when it's not found
	}

	public void UpdateModule(LookupTableModule lookupTableModule)
	{
		var module = GetById(lookupTableModule.Id);

		module.Name = lookupTableModule.Name;
		module.Type = lookupTableModule.Type;
		module.Path = lookupTableModule.Path;

		Save();
	}

	public void RemoveModule(Guid id)
	{
		Modules.Remove(GetById(id));

		File.WriteAllText(LookupTablePath, JsonSerializer.Serialize(this));
	}

	public void RemoveLookupFile()
	{
		if (File.Exists(LookupTablePath))
			File.Delete(LookupTablePath);
	}

	void CreateLookupFile()
	{
		Modules = GetAllModulesNoLookup(DatabaseDirPath);

		Save();
	}

	void LoadFromLookupFile()
	{
		var json = File.ReadAllText(LookupTablePath);
		var data = JsonSerializer.Deserialize<LookupTableFile>(json, JsonOptions);

		Modules = data?.Modules ?? [];
	}

	List<LookupTableModule> GetAllModulesNoLookup(string databaseDirPath)
	{
		if (!Directory.Exists(databaseDirPath))
			return [];

		var files = Directory.GetFiles(databaseDirPath);

		var modules = new List<LookupTableModule>();

		foreach (var file in files)
		{
			string? type = null;

			if (Path.GetFileName(file).EndsWith(".md"))
			{
				type = NotesModuleType;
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
				Path = Path.GetFileName(file)
			});
		}

		return modules;
	}

	private sealed class LookupTableFile
	{
		public List<LookupTableModule> Modules { get; set; } = [];
	}

	void Save()
	{
		var data = new LookupTableFile { Modules = Modules };
		File.WriteAllText(LookupTablePath, JsonSerializer.Serialize(data));
	}


}
