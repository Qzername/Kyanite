using static Kyanite.Core.KyanitePaths;

namespace Kyanite.Database.Default.Files;

public class FilesDatabaseStack : DatabaseStack
{
	public override string FriendlyName => "Files";

	readonly string _databaseDirPath;
	readonly LookupTable _lookupTable;

	public FilesDatabaseStack() : this(Path.Combine(KyaniteDataDirectory, "modules")) { }

	private FilesDatabaseStack(string databaseDirPath)
		: this(
				databaseDirPath,
				new LookupTable(Path.Combine(KyaniteDataDirectory, "lookup-table.json"), databaseDirPath))
	{ }

	private FilesDatabaseStack(string databaseDirPath, LookupTable lookupTable)
		: base(
				new FilesModuleRepository(databaseDirPath, lookupTable),
				new FilesDataRepository(databaseDirPath, lookupTable))
	{
		_databaseDirPath = databaseDirPath;
		_lookupTable = lookupTable;
	}

	public override async Task<bool> Prepare(Dictionary<string, string> data)
	{
		_lookupTable.PrepareLookupTable();
		return true;
	}

	public override async void OnRemoved()
	{
		Directory.Delete(_databaseDirPath, recursive: true);
		_lookupTable.RemoveLookupFile();
	}

	public override DatabaseInitializationViewModelBase CreateInitializationViewModel()
		=> new FilesInitializationViewModel();
}
