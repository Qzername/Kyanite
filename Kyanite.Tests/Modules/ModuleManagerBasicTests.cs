using Kyanite.Modules;
using Kyanite.Modules.Exceptions;

namespace Kyanite.Tests.Modules;

public class ModuleManagerTests
{
	[Fact]
	public async Task LoadModules_WhenNotInitialized_ThrowsKyaniteModuleException()
	{
		ModuleManager moduleManager = new();
		await Assert.ThrowsAsync<KyaniteModuleException>(() => moduleManager.CreateModule("test", "Note"));
	}
}
