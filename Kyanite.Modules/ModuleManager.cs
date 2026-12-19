using Kyanite.Core.Services;
using Kyanite.Database;
using Kyanite.Modules.Exceptions;
using System.Reflection;
using System.Text.Json;

namespace Kyanite.Modules;

public class ModuleManager()
{
	const string DefaultModuleNamespace = "Kyanite.Modules.Default";

	readonly List<Module> modules = [];
	public Module[] Modules => [.. modules];

	public Dictionary<string, Type> ModuleTypes { get; private set; } = [];

	public bool IsStackPrepared { get; private set; } = false;

	IServiceProvider? _serviceProvider;
	DatabaseStack? databaseStack;
	Dictionary<string, string> databaseStackData = [];

	public async Task Initialize(IServiceProvider serviceProvider, DatabaseStack databaseStack, Dictionary<string, string> databaseStackData)
	{
		_serviceProvider = serviceProvider;
		this.databaseStack = databaseStack;
		this.databaseStackData = databaseStackData;

		LoadModuleTypesFromAssembly();
		await LoadSavedModulesFromDatabase();

		IsStackPrepared = true;
	}

	public async Task<Module> CreateModule(string name, string type)
	{
		if (databaseStack is null)
			throw new KyaniteModuleException("Module manager needs to be prepared before usage");

		type = type.Replace("ViewModel", string.Empty);

		if (!ModuleTypes.TryGetValue(type, out Type? value))
			throw new KyaniteModuleException($"Wrong module name: {type}, module is not registered in ModuleManager");

		var addedModule = await databaseStack.ComponentRepository.AddAsync(new DataComponent()
		{
			Name = name,
			Type = type
		});

		var module = ConvertInformationToModule(addedModule);

		var fields = value.GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
		var synchronizableFields = fields.Where(p => p.GetCustomAttributes(typeof(SynchronizeAttribute), true).Length > 0);

		foreach (var synchronizableField in synchronizableFields)
		{
			var defaultFieldValue = synchronizableField.GetValue(module);
			var dataInformation = CreateDataInformation(synchronizableField.Name, defaultFieldValue);
			await databaseStack.ComponentEntryRepository.AddAsync(dataInformation, addedModule.Id);
		}
		modules.Add(module);
		return module;
	}

	public async Task LoadModule(Module module)
	{
		if (databaseStack is null)
			throw new KyaniteModuleException("Module manager needs to be prepared before usage");

		var data = await databaseStack.ComponentEntryRepository.GetAllAsync(module.ModuleId);

		var fields = module.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
		var synchronizableFields = fields.Where(p => p.GetCustomAttributes(typeof(SynchronizeAttribute), true).Length > 0);
		var nullabilityContext = new NullabilityInfoContext();

		foreach (var synchronizableField in synchronizableFields)
		{
			var fieldData = data.FirstOrDefault(d => d.Id == synchronizableField.Name);

			if (fieldData is null)
				continue;

			try
			{
				var outputObject = JsonSerializer.Deserialize(fieldData.Value, synchronizableField.FieldType);

				if (outputObject is null &&
					nullabilityContext.Create(synchronizableField).WriteState != NullabilityState.Nullable)
					throw new WrongFieldDataProvidedException();

				synchronizableField.SetValue(module, outputObject);
			}
			catch (JsonException)
			{
				//this is to give more information about why the exception happend
				throw new WrongFieldDataProvidedException();
			}
		}

		module.Refresh();
	}

	public async Task SaveModule(Module module)
	{
		if (databaseStack is null)
			throw new KyaniteModuleException("Module manager needs to be prepared before usage");

		var fields = module.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
		var synchronizableFields = fields.Where(p => p.GetCustomAttributes(typeof(SynchronizeAttribute), true).Length > 0);

		foreach (var synchronizableField in synchronizableFields)
		{
			var value = synchronizableField.GetValue(module);
			DataComponentEntry fieldData = CreateDataInformation(synchronizableField.Name, value);
			await databaseStack.ComponentEntryRepository.UpdateAsync(fieldData, module.ModuleId);
		}
	}

	public async Task SaveAllModules()
	{
		foreach (var module in modules)
			await SaveModule(module);
	}


	public async Task DeleteModule(Module module)
	{
		if (databaseStack is null)
			throw new KyaniteModuleException("Module manager needs to be prepared before usage");

		if (!modules.Contains(module))
			throw new KyaniteModuleException("Module not found");

		await databaseStack.ComponentRepository.DeleteAsync(module.ModuleId);
		modules.Remove(module);
	}

	public void ClearData()
	{
		IsStackPrepared = false;
		modules.Clear();
		ModuleTypes.Clear();
	}

	void LoadModuleTypesFromAssembly()
	{
		var assembly = Assembly.GetExecutingAssembly();

		var foundModules = from t in Assembly.GetExecutingAssembly().GetTypes()
						   where typeof(Module).IsAssignableFrom(t) &&
								 t != typeof(Module) &&
								 t.Namespace is not null &&
								 t.Namespace.StartsWith(DefaultModuleNamespace)
						   select t;

		foreach (var moduleType in foundModules)
			ModuleTypes[moduleType.Name.Replace("ViewModel", string.Empty)] = moduleType;
	}

	async Task LoadSavedModulesFromDatabase()
	{
		if (databaseStack is null)
			throw new KyaniteModuleException("Module manager needs to be initialized before usage");

		if (!await databaseStack.Prepare(databaseStackData))
			throw new KyaniteModuleException("Failed to prepare database stack");

		var components = await databaseStack.ComponentRepository.GetAllAsync();

		foreach (var component in components)
			if(ModuleTypes.ContainsKey(component.Type)) 
				modules.Add(ConvertInformationToModule(component));
	}

	Module ConvertInformationToModule(DataComponent component)
	{
		if (_serviceProvider is null)
			throw new KyaniteModuleException("Service provider is not available");

		var moduleType = ModuleTypes[component.Type];

		if (moduleType is null)
			throw new KyaniteModuleException("Module type does not exist in ModuleManager registry");

		var instance = NativeActivator.CreateInstance(moduleType, _serviceProvider, component);

		if (instance is null)
			throw new KyaniteModuleException("Failed to create module instance");

		return (Module)instance;
	}

	static DataComponentEntry CreateDataInformation(string id, object? value)
		=> new()
		{
			Id = id,
			Value = JsonSerializer.Serialize(value, value?.GetType() ?? typeof(object))
		};
}

