using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Kyanite.Modules.Default.Kanban;

public partial class KanbanView : UserControl
{
	Point _dragOffset;

	public KanbanView()
	{
		InitializeComponent();
		AddHandler(DragDrop.DragOverEvent, OnDragOver);
		AddHandler(DragDrop.DropEvent, OnDrop);
	}

	internal async Task StartDragAsync(Control source, Item item, PointerPressedEventArgs pressEvent, Point offset)
	{
		var origin = source.TranslatePoint(default, this) ?? default;

		GhostItem.DataContext = item;
		GhostItem.Width = source.Bounds.Width;
		GhostItem.Height = source.Bounds.Height;
		GhostItem.RenderTransform = new TranslateTransform(origin.X, origin.Y);
		GhostItem.IsVisible = true;

		_dragOffset = offset;
		source.Opacity = 0;
		source.IsHitTestVisible = false;

		try
		{
			var data = new DataTransfer();
			data.Add(DataTransferItem.Create(KanbanTaskView.ItemFormat, item));
			await DragDrop.DoDragDropAsync(pressEvent, data, DragDropEffects.Move);
		}
		finally
		{
			GhostItem.IsVisible = false;
			source.Opacity = 1;
			source.IsHitTestVisible = true;
		}
	}

	void OnDragOver(object? sender, DragEventArgs e)
	{
		if (!e.DataTransfer.Contains(KanbanTaskView.ItemFormat))
		{
			e.DragEffects = DragDropEffects.None;
			return;
		}

		var pointer = e.GetPosition(this);
		GhostItem.RenderTransform = new TranslateTransform(pointer.X - _dragOffset.X, pointer.Y - _dragOffset.Y);
	}

	void OnDrop(object? sender, DragEventArgs e)
	{
		if (DataContext is not KanbanViewModel vm ||
			e.DataTransfer.TryGetValue(KanbanTaskView.ItemFormat) is not { } item)
			return;

		KanbanColumnView? columnView = null;
		Point point = default;
		foreach (var view in this.GetVisualDescendants().OfType<KanbanColumnView>())
		{
			var local = e.GetPosition(view);
			if (!new Rect(view.Bounds.Size).Contains(local))
				continue;

			columnView = view;
			point = local;
			break;
		}

		if (columnView?.DataContext is not KanbanColumnViewModel targetColumn)
			return;

		var insertIndex = FindInsertIndex(columnView, point);
		vm.MoveTask(item, targetColumn, insertIndex);
	}

	static int FindInsertIndex(KanbanColumnView columnView, Point point)
	{
		if (columnView.DataContext is not KanbanColumnViewModel column)
			return 0;

		var taskViews = columnView.GetVisualDescendants().OfType<KanbanTaskView>().ToList();
		for (var i = 0; i < taskViews.Count && i < column.Items.Count; i++)
		{
			var taskView = taskViews[i];
			var local = columnView.TranslatePoint(point, taskView);
			if (local is { } p && p.Y < taskView.Bounds.Height / 2)
				return i;
		}

		return column.Items.Count;
	}
}
