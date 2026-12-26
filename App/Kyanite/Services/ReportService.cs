using Kyanite.Controls.ErrorInformation;
using Kyanite.Core;
using Kyanite.Core.Dialogs;
using Kyanite.Core.Logging;
using System;
using System.IO;
using System.Text;

namespace Kyanite.Services;

public class ReportService(IDialogService dialogService, string? logFilePath = null) : IReportService
{
	static readonly object LogLock = new();
    readonly string LogFilePath = logFilePath ?? Path.Combine(KyanitePaths.KyaniteDataDirectory, "logs", "kyanite.log");

	public void Log(string message, bool showDialogToUser)
	{
		try
		{
			lock (LogLock)
			{
				Directory.CreateDirectory(Path.GetDirectoryName(LogFilePath)!);
				File.AppendAllText(LogFilePath, $"[{DateTimeOffset.Now:O}] {message}{Environment.NewLine}", Encoding.UTF8);
			}
		}
		catch (Exception exception)
		{
			Console.Error.WriteLine($"Failed to write to the application log: {exception}");
			Console.Error.WriteLine(message);
		}

		if (showDialogToUser)
		{
			dialogService.CreateBuilder()
				.WithTitle("Error")
				.WithViewModel(new ErrorInformationViewModel(message))
				.AddCloseButton()
				.BuildAndShow();
		}
	}
}
