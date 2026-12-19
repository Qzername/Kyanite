using CommunityToolkit.Mvvm.ComponentModel;
using Kyanite.ViewModels;

namespace Kyanite.Modules.Default.Kanban.Dialogs;

internal partial class AddKanbanTaskViewModel : ViewModelBase
{
	[ObservableProperty] string? _name;
	[ObservableProperty] string? _description;
}
