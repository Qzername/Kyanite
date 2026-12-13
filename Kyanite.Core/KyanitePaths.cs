namespace Kyanite.Core;

public static class KyanitePaths
{
	public static string KyaniteDataDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Kyanite");
}
