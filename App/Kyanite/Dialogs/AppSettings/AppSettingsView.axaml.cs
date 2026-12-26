using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Kyanite.Dialogs.AppSettings;

public partial class AppSettingsView : UserControl
{
	public AppSettingsView()
	{
		InitializeComponent();
	}

	void SelectCategory(Control category)
	{
		var position = category.TranslatePoint(new Point(0, 0), SettingsScrollViewer)!;

		SettingsScrollViewer.Offset = new Vector(SettingsScrollViewer.Offset.X, SettingsScrollViewer.Offset.Y + position.Value.Y);
	}

	void GeneralClick(object? sender, RoutedEventArgs e)
	{
		SelectCategory(GeneralCategory);
	}

	void ThemeClick(object? sender, RoutedEventArgs e)
	{
		SelectCategory(ThemeCategory);
	}

	void TodoModulesClick(object? sender, RoutedEventArgs e)
	{
		SelectCategory(TodoModulesCategory);
	}

	void KanbanClick(object? sender, RoutedEventArgs e)
	{
		SelectCategory(KanbanCategory);
	}
}
