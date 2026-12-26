using Kyanite.Core.Dialogs;
using Kyanite.Services;
using NSubstitute;

namespace Kyanite.Tests.Kyanite;

public sealed class ReportServiceTests : IDisposable
{
	readonly string _tempDir = Path.Combine(Path.GetTempPath(), "KyaniteTests", Guid.NewGuid().ToString("N"));

	[Fact]
	public void Log_WhenDirectoryDoesNotExist_CreatesDirectoryAndAppendsLogFile()
	{
		var logPath = Path.Combine(_tempDir, "logs", "kyanite.log");

		var dialogService = Substitute.For<IDialogService>();
		var service = new ReportService(dialogService, logPath);

		service.Log("Disk check failed", showDialogToUser: false);
		Assert.True(File.Exists(logPath));

		var content = File.ReadAllText(logPath);
		Assert.Contains("Disk check failed", content);
	}

	public void Dispose()
	{
		if (Directory.Exists(_tempDir))
			Directory.Delete(_tempDir, recursive: true);
	}
}
