using Kyanite.Core.Services;
using Kyanite.Database.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace Kyanite.Database.Services;

public class DatabaseStackProvider
{
	public DatabaseStack? ActiveStack { get; private set; }

	public DatabaseStackProvider(IServiceProvider serviceProvider, IAppSettingsService appSettingsService, DatabaseStackLoader databaseStackLoader)
	{
		if (!databaseStackLoader.IsInitialized)
			throw new KyaniteDatabaseException("DatabaseStackLoader is not initialized");

		if (!appSettingsService.CurrentAppSettings.DatabaseInformationInitialized)
			return;

		LoadStack(serviceProvider, appSettingsService, databaseStackLoader);
	}

	public void SetStack(DatabaseStack databaseStack)
	{
		ActiveStack = databaseStack ?? throw new ArgumentNullException(nameof(databaseStack));
	}

	void LoadStack(IServiceProvider serviceProvider, IAppSettingsService appSettingsService, DatabaseStackLoader databaseStackLoader)
	{
		if (string.IsNullOrEmpty(appSettingsService.CurrentAppSettings.DatabaseStackType))
			throw new KyaniteDatabaseException("DatabaseStackType expected to be set in appSettings");

		if (!databaseStackLoader.DatabaseStackTypes.TryGetValue(appSettingsService.CurrentAppSettings.DatabaseStackType, out var stackType))
		{
			ActiveStack = null;
			return;
		}

		var instance = ActivatorUtilities.CreateInstance(serviceProvider, stackType);
		SetStack((DatabaseStack)instance);
	}
}
