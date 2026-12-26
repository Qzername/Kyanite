using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.Input;
using Kyanite.Core.Logging;
using Kyanite.Core.Services;
using Kyanite.Database.Services;
using Kyanite.Exceptions;
using Kyanite.Modules;
using Kyanite.Services;
using Kyanite.ViewModels.Main;
using Kyanite.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace Kyanite.ViewModels;

/// <summary>
/// viewmodel for entire application
/// </summary>
internal partial class AppViewModel(IServiceProvider serviceProvider) : ViewModelBase
{
	/// <summary>
	/// this should be called only on desktop devices
	///
	/// it is used in context menu of tray icon to reopen the application if it was closed but still running in background
	/// </summary>
	[RelayCommand]
	public void OpenDesktopApplication()
	{
		var desktopLifetime = GetDesktopLifetime();

		if (desktopLifetime.MainWindow is not null)
			return;

		var shellProvider = serviceProvider.GetRequiredService<ShellViewModelProvider>();

		var mainWindow = new MainWindow()
		{
			DataContext = shellProvider.CreateOrGetShell()
		};
		var appSettingsService = serviceProvider.GetRequiredService<IAppSettingsService>();
		mainWindow.ApplyTitleBarMode(appSettingsService.CurrentAppSettings.UseNativeTitleBar);
		desktopLifetime.MainWindow = mainWindow;
		desktopLifetime.MainWindow.Closed += OnWindowClosed;
		desktopLifetime.MainWindow.Show();
	}

	[RelayCommand]
	async Task CloseDesktopApplication()
	{
		//save current module if any
		var mainViewModel = serviceProvider.GetRequiredService<MainViewModel>();

		if (mainViewModel.SelectedModule is not null)
		{
			var moduleManager = serviceProvider.GetRequiredService<ModuleManager>();
			await moduleManager.SaveModule(mainViewModel.SelectedModule);
		}

		DatabaseStackProvider databaseStackProvider = serviceProvider.GetRequiredService<DatabaseStackProvider>();

		if (databaseStackProvider.ActiveStack is not null)
			await databaseStackProvider.ActiveStack.OnWindowClosing();

		GetDesktopLifetime().Shutdown();
	}

	async void OnWindowClosed(object? sender, EventArgs e)
	{
		var desktopLifetime = GetDesktopLifetime();

		var moduleManager = serviceProvider.GetRequiredService<ModuleManager>();
		var shellViewModelProvider = serviceProvider.GetRequiredService<ShellViewModelProvider>();
		var databaseStackProvider = serviceProvider.GetRequiredService<DatabaseStackProvider>();
		var appSettingsService = serviceProvider.GetRequiredService<IAppSettingsService>();
		var shellProvider = serviceProvider.GetRequiredService<ShellViewModelProvider>();

		//async void: any exception thrown here (failed save, offline upload) would abort the process and lose the session
		try
		{
			//app is not configured; close the app
			if (databaseStackProvider.ActiveStack is null)
			{
				desktopLifetime.Shutdown();
				return;
			}

			if (shellViewModelProvider.TryRetriveShellCurrentViewModel(out MainViewModel mainViewModel) &&
				mainViewModel.SelectedModule is not null)
				await moduleManager.SaveModule(mainViewModel.SelectedModule);

			await databaseStackProvider.ActiveStack.OnWindowClosing();

			moduleManager.ClearData();
			shellProvider.DisposeShell();

			if (appSettingsService.CurrentAppSettings.KeepRunningInBackground)
				desktopLifetime.MainWindow = null;
			else
				desktopLifetime.Shutdown();
		}
		catch (Exception ex)
		{
			//window is already gone; reopen it so the user sees the error instead of a vanished app
			desktopLifetime.MainWindow = null;
			OpenDesktopApplication();

			serviceProvider
				.GetRequiredService<IReportService>()
				.Log(ex.Message, showDialogToUser: true);
		}
	}

	IClassicDesktopStyleApplicationLifetime GetDesktopLifetime()
	{
		var currentApplication = Application.Current ?? throw new KyaniteAppException("Application.Current is not available");
		var applicationLifetime = currentApplication.ApplicationLifetime ?? throw new KyaniteAppException("Application lifetime is not available");

		if (applicationLifetime is not IClassicDesktopStyleApplicationLifetime desktopLifetime)
			throw new KyaniteAppException("Application lifetime is not of type IClassicDesktopStyleApplicationLifetime");

		return desktopLifetime;
	}
}
