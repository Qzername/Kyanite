namespace Kyanite.Database;

public interface IComponentEntryRepository
{
	public Task<DataComponentEntry> AddAsync(DataComponentEntry data, Guid moduleId);
	public Task<IEnumerable<DataComponentEntry>> GetAllAsync(Guid moduleId);
	public Task<DataComponentEntry> GetSingleAsync(string dataId, Guid moduleId);
	public Task<DataComponentEntry> UpdateAsync(DataComponentEntry data, Guid moduleId);
	public Task DeleteAsync(string dataId, Guid moduleId);
}
