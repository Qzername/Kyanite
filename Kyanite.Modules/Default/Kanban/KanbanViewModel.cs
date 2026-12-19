using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kyanite.Database;
using Kyanite.Core.Dialogs;
using Kyanite.Core.Services;
using Kyanite.Modules.Default.Kanban.Dialogs;
using System.Collections.ObjectModel;

namespace Kyanite.Modules.Default.Kanban;

internal partial class KanbanViewModel(ModuleInformation moduleInformation, IDialogService dialogService, IAppSettingsService appSettingsService) : Module(moduleInformation)
{
	readonly IDialogService _dialogService = dialogService;
	readonly IAppSettingsService _appSettingsService = appSettingsService;

	internal bool ShowDropIndicator => _appSettingsService.CurrentAppSettings.ShowKanbanDropIndicator;

	[Synchronize] ObservableCollection<KanbanColumnViewModel> _columns = [];
	public ObservableCollection<KanbanColumnViewModel> Columns
	{
		get
		{
			foreach (var column in _columns)
				column.DialogService = _dialogService;

			UpdateMoveAvailability();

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

		UpdateMoveAvailability();
	}

	[RelayCommand]
	void EditColumn(KanbanColumnViewModel column)
	{
		_dialogService.CreateBuilder()
			.WithTitle("Edit column")
			.WithSize(DialogSize.Responsive())
			.WithViewModel(new AddKanbanColumnViewModel()
			{
				Name = column.Name
			})
			.AddCloseButton("Cancel")
			.AddButton("Save", dialog => OnEditColumnDialogClosed(dialog, column))
			.BuildAndShow();
	}

	static void OnEditColumnDialogClosed(Dialog dialog, KanbanColumnViewModel column)
	{
		if (dialog.ViewModel is not AddKanbanColumnViewModel vm ||
			string.IsNullOrWhiteSpace(vm.Name))
			return;

		column.Name = vm.Name.Trim();
	}

	[RelayCommand]
	void RemoveColumn(KanbanColumnViewModel column)
	{
		_columns.Remove(column);
		UpdateMoveAvailability();
	}

	[RelayCommand]
	void MoveColumnLeft(KanbanColumnViewModel column)
	{
		var index = _columns.IndexOf(column);
		if (index <= 0)
			return;

		_columns.Move(index, index - 1);
		UpdateMoveAvailability();
	}

	[RelayCommand]
	void MoveColumnRight(KanbanColumnViewModel column)
	{
		var index = _columns.IndexOf(column);
		if (index < 0 || index >= _columns.Count - 1)
			return;

		_columns.Move(index, index + 1);
		UpdateMoveAvailability();
	}

	internal void MoveTask(Item item, KanbanColumnViewModel target, int insertionIndex)
	{
		var source = _columns.FirstOrDefault(column => column.Items.Contains(item));
		if (source is null)
			return;

		var sourceIndex = source.Items.IndexOf(item);
		if (source == target && (insertionIndex == sourceIndex || insertionIndex == sourceIndex + 1))
			return;

		source.Items.RemoveAt(sourceIndex);
		if (source == target && sourceIndex < insertionIndex)
			insertionIndex--;

		target.Items.Insert(Math.Clamp(insertionIndex, 0, target.Items.Count), item);
	}

	void UpdateMoveAvailability()
	{
		for (var i = 0; i < _columns.Count; i++)
		{
			_columns[i].CanMoveLeft = i > 0;
			_columns[i].CanMoveRight = i < _columns.Count - 1;
		}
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
