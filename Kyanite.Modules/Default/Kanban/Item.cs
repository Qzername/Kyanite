using CommunityToolkit.Mvvm.ComponentModel;

namespace Kyanite.Modules.Default.Kanban;

internal partial class Item : ObservableObject
{
	[ObservableProperty] string _name = string.Empty;
	[ObservableProperty] string _description = string.Empty;
}
