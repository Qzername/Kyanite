namespace Kyanite.Database;

public interface IModuleRepository
{
	public Task<DataComponent> AddAsync(DataComponent module);
	public Task<IEnumerable<DataComponent>> GetAllAsync();
	public Task<DataComponent> GetSingleAsync(Guid id);
	public Task<DataComponent> UpdateAsync(DataComponent module);
	public Task DeleteAsync(Guid id);
}
