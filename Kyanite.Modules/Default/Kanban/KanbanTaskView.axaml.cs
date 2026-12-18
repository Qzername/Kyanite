using Avalonia.Controls;
using Avalonia.Input;

namespace Kyanite.Modules.Default.Kanban;

public partial class KanbanTaskView : UserControl
{
	internal static readonly DataFormat<Item> ItemFormat = DataFormat.CreateInProcessFormat<Item>("kyanite-kanban-item");

	public KanbanTaskView()
	{
		InitializeComponent();
	}

	private async void Task_PointerPressed(object? sender, PointerPressedEventArgs e)
	{
		if (sender is not Control control || control.DataContext is not Item item)
			return;

		// drag only on LMB
		if (!e.GetCurrentPoint(control).Properties.IsLeftButtonPressed)
			return;

		var data = new DataTransfer();
		data.Add(DataTransferItem.Create(ItemFormat, item));

		await DragDrop.DoDragDropAsync(e, data, DragDropEffects.Move);
	}
}
