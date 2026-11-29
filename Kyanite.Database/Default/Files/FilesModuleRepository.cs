namespace Kyanite.Database.Default.Files;

public class FilesModuleRepository : IModuleRepository
{
	readonly string _databaseDirPath;

	LookupTable _lookupTable;

	public FilesModuleRepository(string databaseDirPath, LookupTable lookupTable)
	{
		_databaseDirPath = databaseDirPath;
		Directory.CreateDirectory(databaseDirPath);

		_lookupTable = lookupTable;
	}

	public async Task<ModuleInformation> AddAsync(ModuleInformation module)
	{
		var moduleWithId = module with { Id = Guid.NewGuid() };

		var filename = LookupTable.AddUniqueSuffix(LookupTable.SanitizeFileName(moduleWithId.Name));
		filename += (module.Type == "Note") ? ".md" : ".json";

		var path = Path.Combine(_databaseDirPath, filename); // TODO: PATHS SHOULD BE RELATIVE TO THE DB DIR, NOT ABSOLUTE

		File.Create(path).Dispose();

		_lookupTable.AddModule(new LookupTableModule
		{
			Id = moduleWithId.Id,
			Name = moduleWithId.Name,
			Type = moduleWithId.Type,
			Path = path
		});

		return moduleWithId;
	}

	public Task<IEnumerable<ModuleInformation>> GetAllAsync()
	{
		var modules = _lookupTable.Modules
			.Select(module => new ModuleInformation
			{
				Id = module.Id,
				Name = module.Name,
				Type = module.Type
			});

		return Task.FromResult(modules);
	}

	public async Task<ModuleInformation> GetSingleAsync(Guid id)
	{
		var lookupTableModule = _lookupTable.GetById(id);

		return new ModuleInformation
		{
			Id = lookupTableModule.Id,
			Name = lookupTableModule.Name,
			Type = lookupTableModule.Type
		};
	}

	public async Task<ModuleInformation> UpdateAsync(ModuleInformation module)
	{
		_lookupTable.UpdateModule(module);

		return module;
	}

	public async Task DeleteAsync(Guid id)
	{
		var path = _lookupTable.GetById(id).Path;
		_lookupTable.RemoveModule(id);

		File.Delete(path);
	}
}
