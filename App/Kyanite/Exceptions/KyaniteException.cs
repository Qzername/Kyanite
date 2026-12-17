using System;

namespace Kyanite.Exceptions;

internal class KyaniteAppException : Exception
{
	public KyaniteAppException()
		: base() { }

	public KyaniteAppException(string? message)
		: base(message) { }
}
