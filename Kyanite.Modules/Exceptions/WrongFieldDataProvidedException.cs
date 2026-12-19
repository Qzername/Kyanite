namespace Kyanite.Modules.Exceptions;

internal class WrongFieldDataProvidedException : KyaniteModuleException
{
	const string ExceptionMessage = """
		The ModuleManager tried to set values in module, but the provided data is incorrect.

		The data must be a JSON string, which can be deserialized into the type of the field that is being set.

		Remember that even strings must be in JSON-style, e.g. "Hello world" is correct, but Hello world is not.
		""";

	public WrongFieldDataProvidedException() : base(ExceptionMessage)
	{

	}
}
