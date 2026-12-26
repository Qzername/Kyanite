using Avalonia.Controls;

namespace Kyanite.Views;

public partial class MainWindow : Window
{
	public MainWindow()
	{
		InitializeComponent();
	}

	public void ApplyTitleBarMode(bool useNativeTitleBar)
	{
		var useCustomTitleBar = !useNativeTitleBar;

		ExtendClientAreaToDecorationsHint = useCustomTitleBar;
		Classes.Set("custom-titlebar", useCustomTitleBar);
		CustomTitleBar.IsVisible = useCustomTitleBar;
	}
}
