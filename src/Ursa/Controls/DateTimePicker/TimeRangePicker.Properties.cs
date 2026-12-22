using Avalonia;

namespace Ursa.Controls;

public partial class TimeRangePicker
{
    [Obsolete("Use SelectedStartTimeProperty instead.")]
    public static readonly StyledProperty<TimeSpan?> StartTimeProperty =
        SelectedStartTimeProperty;

    [Obsolete("Use SelectedStartTime instead.")]
    public TimeSpan? StartTime
    {
        get => SelectedStartTime;
        set => SelectedStartTime = value;
    }

    [Obsolete("Use SelectedEndTimeProperty instead.")]
    public static readonly StyledProperty<TimeSpan?> EndTimeProperty =
        SelectedEndTimeProperty;

    [Obsolete("Use SelectedEndTime instead.")]
    public TimeSpan? EndTime
    {
        get => SelectedEndTime;
        set => SelectedEndTime = value;
    }
}
