using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kyanite.Database;
using Kyanite.Core.Dialogs;
using Kyanite.Modules.Default.Kanban.Dialogs;
using System.Collections.ObjectModel;

namespace Kyanite.Modules.Default.Kanban;

internal partial class KanbanViewModel(ModuleInformation moduleInformation, IDialogService dialogService) : Module(moduleInformation)
{
	readonly IDialogService _dialogService = dialogService;

	[Synchronize] ObservableCollection<KanbanColumnViewModel> _columns = [];
	public ObservableCollection<KanbanColumnViewModel> Columns => _columns;

	[RelayCommand]
	void AddColumn()
	{
		_dialogService.CreateBuilder()
			.WithTitle("Add column")
			.WithSize(DialogSize.Responsive())
			.WithViewModel(new AddKanbanColumnViewModel())
			.AddCloseButton("Cancel")
			.AddButton("Add", OnAddColumnDialogClosed)
			.BuildAndShow();
	}

	void OnAddColumnDialogClosed(Dialog dialog)
	{
		if (dialog.ViewModel is not AddKanbanColumnViewModel vm ||
			string.IsNullOrWhiteSpace(vm.Name))
			return;

		_columns.Add(new KanbanColumnViewModel()
		{
			Name = vm.Name.Trim()
		});
	}
}
