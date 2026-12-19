using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace Kyanite.Modules.Default.Kanban;

public partial class KanbanTaskView : UserControl
{
	internal static readonly DataFormat<Item> ItemFormat = DataFormat.CreateInProcessFormat<Item>("kyanite-kanban-item");

	PointerPressedEventArgs? _pressEvent;
	Point pressPosition;
	const int dragTriggerRange = 4;

	public KanbanTaskView()
	{
		InitializeComponent();
	}

	private void Task_PointerPressed(object? sender, PointerPressedEventArgs e)
	{
		if (sender is not Control control || control.DataContext is not Item)
			return;

		// drag only on LMB
		if (!e.GetCurrentPoint(control).Properties.IsLeftButtonPressed)
			return;

		_pressEvent = e;
		pressPosition = e.GetPosition(control);
		e.Pointer.Capture(control);
	}

	private async void Task_PointerMoved(object? sender, PointerEventArgs e)
	{
		if (_pressEvent is not { } pressEvent || sender is not Control control)
			return;

		if (!e.GetCurrentPoint(control).Properties.IsLeftButtonPressed)
		{
			_pressEvent = null;
			return;
		}

		var delta = e.GetPosition(control) - pressPosition;
		if (Math.Abs(delta.X) <= dragTriggerRange && Math.Abs(delta.Y) <= dragTriggerRange)
			return;

		if (control.DataContext is not Item item)
		{
			_pressEvent = null;
			e.Pointer.Capture(null);
			return;
		}

		var kanbanView = this.FindAncestorOfType<KanbanView>();
		_pressEvent = null;
		e.Pointer.Capture(null);

		if (kanbanView is not null)
			await kanbanView.StartDragAsync(control, item, pressEvent, pressPosition);
	}

	private void Task_PointerReleased(object? sender, PointerReleasedEventArgs e)
	{
		_pressEvent = null;
	}

	private void Task_PointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
	{
		_pressEvent = null;
	}
}
