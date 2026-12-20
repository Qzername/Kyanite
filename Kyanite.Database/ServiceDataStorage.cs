using Kyanite.Core.Services;
using Kyanite.Database.Services;
using System.Reflection;
using System.Text.Json;

namespace Kyanite.Database;

public class ServiceDataStorage(DatabaseStackProvider databaseStackProvider) : IServiceDataStorage
{
	public async Task<T> GetData<T>(Type serviceType) where T : new()
	{
		var databaseStack = databaseStackProvider.ActiveStack ?? throw new InvalidOperationException("No active database stack found.");

		ArgumentNullException.ThrowIfNull(serviceType);
		var serviceTypeName = serviceType.FullName ?? throw new ArgumentException("Service type must have a full name.", nameof(serviceType));

		var allModules = await databaseStack.ComponentRepository.GetAllAsync();
		var module = allModules.SingleOrDefault(x => x.Type == serviceTypeName);

		if (module is null)
			return new();

		var data = await databaseStack.ComponentEntryRepository.GetAllAsync(module.Id);
		object result = new T();
		var targetType = typeof(T);

		foreach (var entry in data)
		{
			var property = targetType.GetProperty(entry.Id, BindingFlags.Instance | BindingFlags.Public);
			if (property is not null && property.SetMethod?.IsPublic == true && property.GetIndexParameters().Length == 0)
			{
				property.SetValue(result, JsonSerializer.Deserialize(entry.Value, property.PropertyType));
				continue;
			}

			var field = targetType.GetField(entry.Id, BindingFlags.Instance | BindingFlags.Public);
			if (field is not null && !field.IsInitOnly)
				field.SetValue(result, JsonSerializer.Deserialize(entry.Value, field.FieldType));
		}

		return (T)result;
	}

	public async Task SetData(Type serviceType, object data)
	{
		var databaseStack = databaseStackProvider.ActiveStack ?? throw new InvalidOperationException("No active database stack found.");

		ArgumentNullException.ThrowIfNull(serviceType);
		ArgumentNullException.ThrowIfNull(data);

		var serviceTypeName = serviceType.FullName ?? throw new ArgumentException("Service type must have a full name.", nameof(serviceType));

		var allModules = await databaseStack.ComponentRepository.GetAllAsync();
		var module = allModules.SingleOrDefault(x => x.Type == serviceTypeName);

		module ??= await databaseStack.ComponentRepository.AddAsync(
			new DataComponent
			{
				Name = serviceType.Name,
				Type = serviceTypeName
			}
		);

		var storedData = await databaseStack.ComponentEntryRepository.GetAllAsync(module.Id);

		foreach (var property in data.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
		{
			if (property.GetMethod?.IsPublic != true || property.GetIndexParameters().Length > 0)
				continue;

			var entry = new DataComponentEntry
			{
				Id = property.Name,
				Value = JsonSerializer.Serialize(property.GetValue(data), property.PropertyType)
			};
			await SaveEntry(entry, storedData, module.Id);
		}

		foreach (var field in data.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
		{
			if (field.IsInitOnly || data.GetType().GetProperty(field.Name, BindingFlags.Instance | BindingFlags.Public) is not null)
				continue;

			var entry = new DataComponentEntry
			{
				Id = field.Name,
				Value = JsonSerializer.Serialize(field.GetValue(data), field.FieldType)
			};
			await SaveEntry(entry, storedData, module.Id);
		}
	}

	async Task SaveEntry(DataComponentEntry entry, IEnumerable<DataComponentEntry> storedData, Guid moduleId)
	{
		var databaseStack = databaseStackProvider.ActiveStack ?? throw new InvalidOperationException("No active database stack found.");

		if (storedData.Any(x => x.Id == entry.Id))
			await databaseStack.ComponentEntryRepository.UpdateAsync(entry, moduleId);
		else
			await databaseStack.ComponentEntryRepository.AddAsync(entry, moduleId);
	}
}
