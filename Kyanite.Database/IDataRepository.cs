namespace Kyanite.Database;

public interface IDataRepository
{
	public Task<ComponentEntry> AddAsync(ComponentEntry data, Guid moduleId);
	public Task<IEnumerable<ComponentEntry>> GetAllAsync(Guid moduleId);
	public Task<ComponentEntry> GetSingleAsync(string dataId, Guid moduleId);
	public Task<ComponentEntry> UpdateAsync(ComponentEntry data, Guid moduleId);
	public Task DeleteAsync(string dataId, Guid moduleId);
}
