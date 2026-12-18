namespace Kyanite.Database.Default.Files;

public class FilesModuleRepository : IModuleRepository
{
	readonly string _databaseDirPath;
	readonly LookupTable _lookupTable;

	public FilesModuleRepository(string databaseDirPath, LookupTable lookupTable)
	{
		_databaseDirPath = databaseDirPath;
		Directory.CreateDirectory(databaseDirPath);

		_lookupTable = lookupTable;
	}

	public async Task<ComponentInformation> AddAsync(ComponentInformation module)
	{
		var moduleWithId = module with { Id = Guid.NewGuid() };

		var relativePath = LookupTable.AddUniqueSuffix(LookupTable.SanitizeFileName(moduleWithId.Name));
		relativePath += (module.Type == LookupTable.NotesModuleType) ? ".md" : ".json";

		var path = Path.Combine(_databaseDirPath, relativePath);

		File.Create(path).Dispose();

		_lookupTable.AddModule(new LookupTableModule
		{
			Id = moduleWithId.Id,
			Name = moduleWithId.Name,
			Type = moduleWithId.Type,
			Path = relativePath
		});

		return moduleWithId;
	}

	public Task<IEnumerable<ComponentInformation>> GetAllAsync()
	{
		var modules = _lookupTable.Modules
			.Select(module => new ComponentInformation
			{
				Id = module.Id,
				Name = module.Name,
				Type = module.Type
			});

		return Task.FromResult(modules);
	}

	public async Task<ComponentInformation> GetSingleAsync(Guid id)
	{
		var lookupTableModule = _lookupTable.GetById(id);

		return new ComponentInformation
		{
			Id = lookupTableModule.Id,
			Name = lookupTableModule.Name,
			Type = lookupTableModule.Type
		};
	}

	public async Task<ComponentInformation> UpdateAsync(ComponentInformation module)
	{
		var lookupTableModule = _lookupTable.GetById(module.Id);

		var relativePath = Path.Combine(_databaseDirPath, lookupTableModule.Path);

		var newRelativePath = LookupTable.AddUniqueSuffix(LookupTable.SanitizeFileName(module.Name));
		newRelativePath += (module.Type == LookupTable.NotesModuleType) ? ".md" : ".json";

		_lookupTable.UpdateModule(new LookupTableModule
		{
			Id = module.Id,
			Name = module.Name,
			Type = module.Type,
			Path = newRelativePath
		});

		File.Move(relativePath, newRelativePath);

		return module;
	}

	public async Task DeleteAsync(Guid id)
	{
		var relativePath = _lookupTable.GetById(id).Path;
		_lookupTable.RemoveModule(id);

		var path = Path.Combine(_databaseDirPath, relativePath);

		File.Delete(path);
	}
}
