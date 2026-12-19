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
	public ObservableCollection<KanbanColumnViewModel> Columns
	{
		get
		{
			foreach (var column in _columns)
				column.DialogService = _dialogService;

			return _columns;
		}
	}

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
			Name = vm.Name.Trim(),
			DialogService = _dialogService
		});
	}

	[RelayCommand]
	void ShowTaskInput(KanbanColumnViewModel column)
	{
		_dialogService.CreateBuilder()
			.WithTitle("Add task")
			.WithSize(DialogSize.Responsive())
			.WithViewModel(new AddKanbanTaskViewModel())
			.AddCloseButton("Cancel")
			.AddButton("Add", dialog => OnAddTaskDialogClosed(dialog, column))
			.BuildAndShow();
	}

	static void OnAddTaskDialogClosed(Dialog dialog, KanbanColumnViewModel column)
	{
		if (dialog.ViewModel is not AddKanbanTaskViewModel vm ||
			string.IsNullOrWhiteSpace(vm.Name))
			return;

		column.Items.Add(new Item()
		{
			Name = vm.Name.Trim(),
			Description = vm.Description?.Trim() ?? string.Empty
		});
	}
}
