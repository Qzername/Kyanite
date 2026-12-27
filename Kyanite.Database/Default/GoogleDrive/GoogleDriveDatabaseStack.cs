using Kyanite.Core.Services;
using Kyanite.Database.Default.Local;
using Kyanite.Database.Exceptions;
using System.Text.Json;

namespace Kyanite.Database.Default.GoogleDrive;

public class GoogleDriveDatabaseStack : LocalDatabaseStack
{
	public override string FriendlyName => "Google Drive";

	string _apiLink = string.Empty;

	readonly INotificationService? _notificationService;

	public GoogleDriveDatabaseStack(NotificationServiceProvider notificationServiceProvider) : base()
	{
		_notificationService = notificationServiceProvider.ActiveService;
	}

	public override async Task<bool> Prepare(Dictionary<string, string> data)
	{
		if (!data.TryGetValue("Link", out string? value))
			throw new KyaniteDatabaseException("Stack does not contain necessary data to initialize");

		_apiLink = value;

		bool downloadSuccess = await DownloadDatabaseFile("database.db", GetFilePath());

		if (!downloadSuccess)
			return false;

		return await base.Prepare(data);
	}

	public override async Task OnWindowClosing()
	{
		await CloseSqlLiteConnection();

		using var client = new HttpClient();

		string tempFilePath = Path.GetTempPath() + "kyanite_database.db";

		//copy file since database is locked by LocalDatabaseStack
		File.Copy(GetFilePath(), tempFilePath);
		byte[] fileBytes = File.ReadAllBytes(tempFilePath);
		string base64Content = Convert.ToBase64String(fileBytes);
		File.Delete(tempFilePath);

		var payload = new
		{
			filename = Path.GetFileName(GetFilePath()),
			content = base64Content
		};

		string jsonPayload = JsonSerializer.Serialize(payload);

		var response = await client.PostAsync(_apiLink, new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json"));

		if (response.IsSuccessStatusCode)
			_notificationService?.Show("Kyanite - Google Drive", "Database has been saved safely on Google Drive");
		else
			_notificationService?.Show("Kyanite - Google Drive", "Failed to save database on Google Drive");
	}

	public override DatabaseInitializationViewModelBase CreateInitializationViewModel()
		=> new GoogleDriveInitializationViewModel();

	/// <returns> was download sucessful </returns>
	async Task<bool> DownloadDatabaseFile(string fileName, string savePath)
	{
		using var client = new HttpClient();

		string requestUrl = $"{_apiLink}?filename={fileName}";
		var response = await client.GetAsync(requestUrl);

		if (!response.IsSuccessStatusCode)
			return false;

		string jsonResponse = await response.Content.ReadAsStringAsync();
		var result = JsonDocument.Parse(jsonResponse);
		var root = result.RootElement;

		if (root.GetProperty("status").GetString() != "success")
			return false;

		string base64Content = root.GetProperty("content").GetString();
		byte[] fileBytes = Convert.FromBase64String(base64Content);

		File.WriteAllBytes(savePath, fileBytes);
		return true;
	}
}
