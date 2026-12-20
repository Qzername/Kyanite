namespace Kyanite.Core.Services;

public interface IServiceDataStorage
{
	public Task<T> GetData<T>(Type serviceType) where T : new();
	public Task SetData(Type serviceType, object data);
}
