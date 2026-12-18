using System.Text.Json;

namespace Kyanite.Database.Default.Files;

public class LookupTable(string lookupTablePath, string databaseDirPath)
{
	public const string NotesModuleType = "Note";

	string LookupTablePath { get; } = lookupTablePath;
	string DatabaseDirPath { get; } = databaseDirPath;

	static readonly JsonSerializerOptions JsonOptions = new()
	{
		PropertyNameCaseInsensitive = true
	};

	public List<LookupTableModule> Modules { get; private set; } = [];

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

		LoadFromLookupFile();

		// Check if every module is in the lookup-table, if not add, then write to Modules (prevents issues with adding new files)
		var modulePaths = Modules.Select(item => item.Path).ToArray();
		var filePaths = Directory.GetFiles(DatabaseDirPath);

		foreach (var filePath in filePaths)
		{
			if (!modulePaths.Contains(Path.GetFileName(filePath)))
				AddFileToLookupTable(filePath);
		}
	}

	public void AddModule(LookupTableModule lookupTableModule)
	{
		Modules.Add(lookupTableModule);

		Save();
	}

	public LookupTableModule GetById(Guid id)
	{
		return Modules.First(module => module.Id == id);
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
		if (!Directory.Exists(DatabaseDirPath))
			return;

		var filePaths = Directory.GetFiles(DatabaseDirPath);

		foreach (var path in filePaths)
		{
			AddFileToLookupTable(path);
		}
	}

	void LoadFromLookupFile()
	{
		var json = File.ReadAllText(LookupTablePath);
		var data = JsonSerializer.Deserialize<LookupTableFile>(json, JsonOptions);

		Modules = data?.Modules ?? [];
	}

	void AddFileToLookupTable(string path)
	{
		string? type = null;

		if (Path.GetFileName(path).EndsWith(".md"))
		{
			type = NotesModuleType;
		}
		else if (Path.GetFileName(path).EndsWith(".json"))
		{
			string json = File.ReadAllText(path);

			using JsonDocument doc = JsonDocument.Parse(json);
			type = doc.RootElement.GetProperty("type").GetString();
		}

		if (type == null)
			return;

		Modules.Add(new LookupTableModule
		{
			Id = Guid.NewGuid(),
			Name = Path.GetFileNameWithoutExtension(path),
			Type = type,
			Path = Path.GetFileName(path)
		});

		Save(); // that might not be great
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
