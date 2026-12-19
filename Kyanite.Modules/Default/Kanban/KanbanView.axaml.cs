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
			DropIndicator.IsVisible = false;
			source.Opacity = 1;
			source.IsHitTestVisible = true;
		}
	}

	void OnDragOver(object? sender, DragEventArgs e)
	{
		if (!e.DataTransfer.Contains(KanbanTaskView.ItemFormat))
		{
			e.DragEffects = DragDropEffects.None;
			DropIndicator.IsVisible = false;
			return;
		}

		var pointer = e.GetPosition(this);
		GhostItem.RenderTransform = new TranslateTransform(pointer.X - _dragOffset.X, pointer.Y - _dragOffset.Y);

		if (DataContext is KanbanViewModel { ShowDropIndicator: true } &&
			TryGetDropTarget(e, out var columnView, out _, out var insertIndex))
			ShowDropIndicator(columnView!, insertIndex);
		else
			DropIndicator.IsVisible = false;
	}

	void OnDrop(object? sender, DragEventArgs e)
	{
		if (DataContext is not KanbanViewModel vm ||
			e.DataTransfer.TryGetValue(KanbanTaskView.ItemFormat) is not { } item)
			return;

		if (!TryGetDropTarget(e, out var columnView, out _, out var insertIndex) ||
			columnView?.DataContext is not KanbanColumnViewModel targetColumn)
			return;

		vm.MoveTask(item, targetColumn, insertIndex);
	}

	bool TryGetDropTarget(DragEventArgs e, out KanbanColumnView? columnView, out Point point, out int insertIndex)
	{
		foreach (var view in this.GetVisualDescendants().OfType<KanbanColumnView>())
		{
			var local = e.GetPosition(view);
			if (!new Rect(view.Bounds.Size).Contains(local))
				continue;

			columnView = view;
			point = local;
			insertIndex = FindInsertIndex(view, point);
			return true;
		}

		columnView = null;
		point = default;
		insertIndex = 0;
		return false;
	}

	void ShowDropIndicator(KanbanColumnView columnView, int insertIndex)
	{
		var itemsControl = columnView.GetVisualDescendants().OfType<ItemsControl>().FirstOrDefault();
		var itemsOrigin = itemsControl?.TranslatePoint(default, this);
		if (itemsControl is null || itemsOrigin is not { } origin)
		{
			DropIndicator.IsVisible = false;
			return;
		}

		var taskViews = columnView.GetVisualDescendants().OfType<KanbanTaskView>().ToList();
		double y;
		if (insertIndex < taskViews.Count)
		{
			var taskOrigin = taskViews[insertIndex].TranslatePoint(default, this);
			if (taskOrigin is not { } t)
			{
				DropIndicator.IsVisible = false;
				return;
			}
			y = Math.Max(origin.Y, t.Y - 4);
		}
		else
		{
			y = origin.Y + itemsControl.Bounds.Height;
		}

		var columnOrigin = columnView.TranslatePoint(default, this) ?? default;
		y = Math.Clamp(y, columnOrigin.Y, columnOrigin.Y + columnView.Bounds.Height - DropIndicator.Height);

		DropIndicator.Width = itemsControl.Bounds.Width;
		DropIndicator.RenderTransform = new TranslateTransform(origin.X, y);
		DropIndicator.IsVisible = true;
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
