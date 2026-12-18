namespace Kyanite.Database;

public interface IModuleRepository
{
	public Task<ComponentInformation> AddAsync(ComponentInformation module);
	public Task<IEnumerable<ComponentInformation>> GetAllAsync();
	public Task<ComponentInformation> GetSingleAsync(Guid id);
	public Task<ComponentInformation> UpdateAsync(ComponentInformation module);
	public Task DeleteAsync(Guid id);
}
