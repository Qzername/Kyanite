using CommunityToolkit.Mvvm.ComponentModel;
using Kyanite.ViewModels;

namespace Kyanite.Modules.Default.Kanban.Dialogs;

internal partial class AddKanbanColumnViewModel : ViewModelBase
{
	[ObservableProperty] string? _name;
}
