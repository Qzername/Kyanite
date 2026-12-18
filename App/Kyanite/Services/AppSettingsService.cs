using Kyanite.Core.Models;
using Kyanite.Core.Services;
using System;
using System.IO;
using System.Text.Json;
using static Kyanite.Core.KyanitePaths;

namespace Kyanite.Services;

internal class AppSettingsService : IAppSettingsService
{
	readonly string FullPathToSetingsFile = Path.Combine(KyaniteDataDirectory, "settings.json");

	public AppSettings CurrentAppSettings { get; private set; } = new();

	public AppSettingsService()
	{
		Load();
	}

	public void Save(AppSettings appSettings)
	{
		if (!Directory.Exists(KyaniteDataDirectory))
			Directory.CreateDirectory(KyaniteDataDirectory);

		string json = JsonSerializer.Serialize(appSettings);
		File.WriteAllText(FullPathToSetingsFile, json);

		CurrentAppSettings = appSettings;
	}

	void Load()
	{
		if (!Directory.Exists(KyaniteDataDirectory) || !File.Exists(FullPathToSetingsFile))
		{
			CurrentAppSettings = new AppSettings();
			return;
		}

		string json = File.ReadAllText(FullPathToSetingsFile);

		try
		{
			CurrentAppSettings = JsonSerializer.Deserialize<AppSettings>(json) ?? new();
		}
		catch (JsonException)
		{
			CurrentAppSettings = new();
		}
	}
}
