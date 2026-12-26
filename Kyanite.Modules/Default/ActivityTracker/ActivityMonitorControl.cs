using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;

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

	private static readonly IBrush BrushLevel0 = Brush.Parse("#161B22");
	private static readonly IBrush BrushLevel1 = Brush.Parse("#0E4429");
	private static readonly IBrush BrushLevel2 = Brush.Parse("#006D32");
	private static readonly IBrush BrushLevel3 = Brush.Parse("#26A641");
	private static readonly IBrush BrushLevel4 = Brush.Parse("#39D353");

	private static readonly Pen HoverPen = new(Brushes.White, HoverStrokeThickness);
	private static readonly Pen SelectedPen = new(Brushes.DodgerBlue, SelectedStrokeThickness);

	private readonly record struct Cell(Rect Rect, DateOnly Date, int Count, string? LastName);

	private readonly List<Cell> _cells = [];
	private INotifyCollectionChanged? _subscribedCollection;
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

		if (change.Property == ActivitiesProperty)
		{
			UpdateCollectionSubscription(change.NewValue as INotifyCollectionChanged);
			SyncSelectedDayActivities();
			InvalidateVisual();
		}
		else if (change.Property == SelectedDateProperty)
			SyncSelectedDayActivities();
	}

	protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
	{
		base.OnAttachedToVisualTree(e);

		UpdateCollectionSubscription(Activities as INotifyCollectionChanged);
		SyncSelectedDayActivities();
		InvalidateVisual();
	}

	protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
	{
		base.OnDetachedFromVisualTree(e);

		UpdateCollectionSubscription(null);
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
					context.DrawRectangle(null, SelectedPen, rounded);
				else if (date == _hovered)
					context.DrawRectangle(null, HoverPen, rounded);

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

	private void UpdateCollectionSubscription(INotifyCollectionChanged? next)
	{
		if (ReferenceEquals(_subscribedCollection, next))
			return;

		if (_subscribedCollection is not null)
			_subscribedCollection.CollectionChanged -= OnActivitiesCollectionChanged;

		_subscribedCollection = next;

		if (_subscribedCollection is not null)
			_subscribedCollection.CollectionChanged += OnActivitiesCollectionChanged;
	}

	private void OnActivitiesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (!Dispatcher.UIThread.CheckAccess())
		{
			Dispatcher.UIThread.Post(() =>
			{
				SyncSelectedDayActivities();
				InvalidateVisual();
			});
			return;
		}

		SyncSelectedDayActivities();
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
		0 => BrushLevel0,
		1 => BrushLevel1,
		2 => BrushLevel2,
		3 => BrushLevel3,
		_ => BrushLevel4
	};
}
