using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Kyanite.Modules.Default.ActivityTracker;

public sealed class ActivityMonitorControl : Control
{
	private const int Weeks = 53;
	private const int DaysPerWeek = 7;
	private const double CellSize = 12;
	private const double CellGap = 3;
	private const double CellPitch = CellSize + CellGap; // Distance between cell top-left corners
	private const double CellCornerRadius = 2.5;
	private const double HoverStrokeThickness = 1.5;
	private const double SelectedStrokeThickness = 2;

	private readonly record struct Cell(Rect Rect, DateOnly Date, int Count, string? LastName);

	private readonly List<Cell> _cells = [];
	private DateOnly? _hovered;

	public static readonly StyledProperty<IEnumerable<Activity>?> ActivitiesProperty =
		AvaloniaProperty.Register<ActivityMonitorControl, IEnumerable<Activity>?>(nameof(Activities));

	public static readonly StyledProperty<DateOnly> SelectedDateProperty =
		AvaloniaProperty.Register<ActivityMonitorControl, DateOnly>(
			nameof(SelectedDate),
			defaultValue: DateOnly.FromDateTime(DateTime.Today),
			defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

	public static readonly StyledProperty<IEnumerable<Activity>?> SelectedDayActivitiesProperty =
		AvaloniaProperty.Register<ActivityMonitorControl, IEnumerable<Activity>?>(
			nameof(SelectedDayActivities),
			defaultBindingMode: Avalonia.Data.BindingMode.OneWayToSource);

	static ActivityMonitorControl()
	{
		AffectsRender<ActivityMonitorControl>(ActivitiesProperty, SelectedDateProperty);
	}

	public IEnumerable<Activity>? Activities
	{
		get => GetValue(ActivitiesProperty);
		set => SetValue(ActivitiesProperty, value);
	}

	public DateOnly SelectedDate
	{
		get => GetValue(SelectedDateProperty);
		set => SetValue(SelectedDateProperty, value);
	}

	public IEnumerable<Activity>? SelectedDayActivities
	{
		get => GetValue(SelectedDayActivitiesProperty);
		set => SetValue(SelectedDayActivitiesProperty, value);
	}

	protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
	{
		base.OnPropertyChanged(change);

		if (change.Property == ActivitiesProperty || change.Property == SelectedDateProperty)
			SyncSelectedDayActivities();
	}

	protected override Size MeasureOverride(Size availableSize) => new(Weeks * CellPitch - CellGap, DaysPerWeek * CellPitch - CellGap);

	public override void Render(DrawingContext context)
	{
		_cells.Clear();

		var byDate = Activities?
			.GroupBy(a => a.Date)
			.ToDictionary(g => g.Key, g => (Count: g.Count(), Name: g.Last().Name))
			?? [];

		var today = DateOnly.FromDateTime(DateTime.Today);

		// Anchor to the start of the current week, then step back (Weeks - 1) full weeks.
		var start = today.AddDays(-(int)today.DayOfWeek - (Weeks - 1) * DaysPerWeek);
		var hoverPen = new Pen(Brushes.White, HoverStrokeThickness);
		var selectedPen = new Pen(Brushes.DodgerBlue, SelectedStrokeThickness);

		for (int w = 0; w < Weeks; w++)
			for (int d = 0; d < DaysPerWeek; d++)
			{
				var date = start.AddDays(w * DaysPerWeek + d);

				if (date > today)
					continue;

				byDate.TryGetValue(date, out var info);

				var rect = new Rect(w * CellPitch, d * CellPitch, CellSize, CellSize);
				var rounded = new RoundedRect(rect, CellCornerRadius);

				context.DrawRectangle(BrushFor(info.Count), null, rounded);

				if (date == SelectedDate)
					context.DrawRectangle(null, selectedPen, rounded);
				else if (date == _hovered)
					context.DrawRectangle(null, hoverPen, rounded);

				_cells.Add(new Cell(rect, date, info.Count, info.Name));
			}
	}

	protected override void OnPointerMoved(PointerEventArgs e)
	{
		base.OnPointerMoved(e);

		var hit = _cells.FirstOrDefault(c => c.Rect.Contains(e.GetPosition(this)));
		bool found = hit.Date != default;
		var next = found ? hit.Date : (DateOnly?)null;

		if (next != _hovered)
		{
			_hovered = next;
			InvalidateVisual();
		}

		ToolTip.SetTip(this, found
			? $"{hit.Date:MMM d}: {hit.Count} ({hit.LastName})"
			: null);
	}

	protected override void OnPointerPressed(PointerPressedEventArgs e)
	{
		base.OnPointerPressed(e);

		if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			return;

		var hit = _cells.FirstOrDefault(c => c.Rect.Contains(e.GetPosition(this)));

		if (hit.Date != default)
			SelectedDate = hit.Date;
	}

	protected override void OnPointerExited(PointerEventArgs e)
	{
		base.OnPointerExited(e);

		_hovered = null;

		ToolTip.SetTip(this, null);
		InvalidateVisual();
	}

	private void SyncSelectedDayActivities()
	{
		SelectedDayActivities = Activities?
			.Where(a => a.Date == SelectedDate)
			.ToArray();
	}

	//TODO: make it customizable
	private static IBrush BrushFor(int count) => count switch
	{
		0 => Brush.Parse("#161B22"),
		1 => Brush.Parse("#0E4429"),
		2 => Brush.Parse("#006D32"),
		3 => Brush.Parse("#26A641"),
		_ => Brush.Parse("#39D353")
	};
}
