using Kyanite.Modules;
using Kyanite.Modules.Exceptions;
using Xunit;

namespace Kyanite.Tests.Modules;

public class ModuleManagerTests
{
	[Fact]
	public async void LoadModules_WhenNotInitialized_ThrowsKyaniteModuleException()
	{
		ModuleManager moduleManager = new();
		await Assert.ThrowsAsync<KyaniteModuleException>(() => moduleManager.CreateModule("test", "Note"));
	}
}
