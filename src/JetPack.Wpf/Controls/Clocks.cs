using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace JetPack.Wpf.Controls;

/// <summary>How the second hand of an <see cref="AnalogClock"/> moves.</summary>
public enum SecondHandMode
{
    /// <summary>As a station clock: the hand goes round in 58.5 s, waits at twelve, and then the minute hand jumps.</summary>
    StopToGo,

    /// <summary>The hand glides; the minute hand moves with it.</summary>
    Sweep,

    /// <summary>The hand jumps once a second.</summary>
    Tick,
}

/// <summary>How a <see cref="DigitalClock"/> counts the hours.</summary>
public enum HourFormat
{
    TwentyFourHour,
    TwelveHour,
}

/// <summary>
/// The time zone a clock shows: Local (the computer's), Utc, or a city. Each city stands for its IANA
/// time zone (NewYork is America/New_York), with summer time where the zone has it.
/// </summary>
public enum ClockTimeZone
{
    Local,
    Utc,
    Honolulu,
    Anchorage,
    LosAngeles,
    Vancouver,
    Denver,
    Phoenix,
    Chicago,
    MexicoCity,
    NewYork,
    Toronto,
    Halifax,
    SaoPaulo,
    BuenosAires,
    Reykjavik,
    London,
    Dublin,
    Lisbon,
    Paris,
    Amsterdam,
    Berlin,
    Copenhagen,
    Oslo,
    Stockholm,
    Madrid,
    Rome,
    Warsaw,
    Helsinki,
    Athens,
    Istanbul,
    Moscow,
    Cairo,
    Lagos,
    Johannesburg,
    Nairobi,
    Dubai,
    Karachi,
    Kolkata,
    Bangkok,
    Jakarta,
    Singapore,
    HongKong,
    Shanghai,
    Seoul,
    Tokyo,
    Perth,
    Adelaide,
    Brisbane,
    Sydney,
    Auckland,
}

/// <summary>
/// Base of the clocks: shows <see cref="Time"/>, which follows the computer's clock while
/// <see cref="IsRunning"/> is true, in <see cref="TimeZone"/>. Set IsRunning to false to show a time of your own.
/// </summary>
public abstract class ClockBase : Control
{
    private DispatcherTimer? timer;
    private bool rendering;
    private TimeZoneInfo? zone;

    protected ClockBase()
    {
        SetValue(TimeZoneNamePropertyKey, NameOf(ClockTimeZone.Local));
        SetCurrentValue(TimeProperty, DateTime.Now);
        Loaded += (_, _) => UpdateTicking();
        Unloaded += (_, _) => StopTicking();
        IsVisibleChanged += (_, _) => UpdateTicking();
    }

    public static readonly DependencyProperty TimeProperty = DependencyProperty.Register(
        nameof(Time), typeof(DateTime), typeof(ClockBase),
        new FrameworkPropertyMetadata(default(DateTime), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, (d, _) => ((ClockBase)d).OnTimeChanged()));

    /// <summary>The time shown. While the clock runs it is the current time, updated every second.</summary>
    public DateTime Time
    {
        get => (DateTime)GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }

    public static readonly DependencyProperty IsRunningProperty = DependencyProperty.Register(
        nameof(IsRunning), typeof(bool), typeof(ClockBase), new PropertyMetadata(true, (d, _) => ((ClockBase)d).OnSettingChanged()));

    /// <summary>True (the default): the clock follows the computer's clock. False: it shows <see cref="Time"/>.</summary>
    public bool IsRunning
    {
        get => (bool)GetValue(IsRunningProperty);
        set => SetValue(IsRunningProperty, value);
    }

    public static readonly DependencyProperty AccentBrushProperty = DependencyProperty.Register(
        nameof(AccentBrush), typeof(Brush), typeof(ClockBase), new PropertyMetadata(null));

    /// <summary>
    /// The accent of the clock: the second hand and the plate under the caption (AnalogClock), the seconds, the
    /// colon and AM/PM (DigitalClock). The styles set the theme's accent (Accent.Solid, Accent.Highlight); set
    /// a brush of your own to override it.
    /// </summary>
    public Brush? AccentBrush
    {
        get => (Brush?)GetValue(AccentBrushProperty);
        set => SetValue(AccentBrushProperty, value);
    }

    public static readonly DependencyProperty TimeZoneProperty = DependencyProperty.Register(
        nameof(TimeZone), typeof(ClockTimeZone), typeof(ClockBase), new PropertyMetadata(ClockTimeZone.Local, (d, _) => ((ClockBase)d).OnTimeZoneChanged()));

    /// <summary>The time zone of the running clock: Local (the default), Utc or a city.</summary>
    public ClockTimeZone TimeZone
    {
        get => (ClockTimeZone)GetValue(TimeZoneProperty);
        set => SetValue(TimeZoneProperty, value);
    }

    public static readonly DependencyProperty TimeOffsetProperty = DependencyProperty.Register(
        nameof(TimeOffset), typeof(double?), typeof(ClockBase), new PropertyMetadata(null, (d, _) => ((ClockBase)d).OnTimeZoneChanged()));

    /// <summary>
    /// Hours from UTC (2, -5, 5.5) for the running clock, without summer time. When set it wins over
    /// <see cref="TimeZone"/>, and the name reads "UTC+2".
    /// </summary>
    public double? TimeOffset
    {
        get => (double?)GetValue(TimeOffsetProperty);
        set => SetValue(TimeOffsetProperty, value);
    }

    private static readonly DependencyPropertyKey TimeZoneNamePropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(TimeZoneName), typeof(string), typeof(ClockBase), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty TimeZoneNameProperty = TimeZoneNamePropertyKey.DependencyProperty;

    /// <summary>The name of <see cref="TimeZone"/> as IANA writes it, with spaces ("Europe/Copenhagen", "America/New York", "UTC"), or of <see cref="TimeOffset"/> ("UTC+2", "UTC-5", "UTC+5:30").</summary>
    public string TimeZoneName => (string)GetValue(TimeZoneNameProperty);

    /// <summary>The IANA id of a city or Utc; null for Local.</summary>
    public static string? IanaId(ClockTimeZone zone) => zone switch
    {
        ClockTimeZone.Utc => "UTC",
        ClockTimeZone.Honolulu => "Pacific/Honolulu",
        ClockTimeZone.Anchorage => "America/Anchorage",
        ClockTimeZone.LosAngeles => "America/Los_Angeles",
        ClockTimeZone.Vancouver => "America/Vancouver",
        ClockTimeZone.Denver => "America/Denver",
        ClockTimeZone.Phoenix => "America/Phoenix",
        ClockTimeZone.Chicago => "America/Chicago",
        ClockTimeZone.MexicoCity => "America/Mexico_City",
        ClockTimeZone.NewYork => "America/New_York",
        ClockTimeZone.Toronto => "America/Toronto",
        ClockTimeZone.Halifax => "America/Halifax",
        ClockTimeZone.SaoPaulo => "America/Sao_Paulo",
        ClockTimeZone.BuenosAires => "America/Argentina/Buenos_Aires",
        ClockTimeZone.Reykjavik => "Atlantic/Reykjavik",
        ClockTimeZone.London => "Europe/London",
        ClockTimeZone.Dublin => "Europe/Dublin",
        ClockTimeZone.Lisbon => "Europe/Lisbon",
        ClockTimeZone.Paris => "Europe/Paris",
        ClockTimeZone.Amsterdam => "Europe/Amsterdam",
        ClockTimeZone.Berlin => "Europe/Berlin",
        ClockTimeZone.Copenhagen => "Europe/Copenhagen",
        ClockTimeZone.Oslo => "Europe/Oslo",
        ClockTimeZone.Stockholm => "Europe/Stockholm",
        ClockTimeZone.Madrid => "Europe/Madrid",
        ClockTimeZone.Rome => "Europe/Rome",
        ClockTimeZone.Warsaw => "Europe/Warsaw",
        ClockTimeZone.Helsinki => "Europe/Helsinki",
        ClockTimeZone.Athens => "Europe/Athens",
        ClockTimeZone.Istanbul => "Europe/Istanbul",
        ClockTimeZone.Moscow => "Europe/Moscow",
        ClockTimeZone.Cairo => "Africa/Cairo",
        ClockTimeZone.Lagos => "Africa/Lagos",
        ClockTimeZone.Johannesburg => "Africa/Johannesburg",
        ClockTimeZone.Nairobi => "Africa/Nairobi",
        ClockTimeZone.Dubai => "Asia/Dubai",
        ClockTimeZone.Karachi => "Asia/Karachi",
        ClockTimeZone.Kolkata => "Asia/Kolkata",
        ClockTimeZone.Bangkok => "Asia/Bangkok",
        ClockTimeZone.Jakarta => "Asia/Jakarta",
        ClockTimeZone.Singapore => "Asia/Singapore",
        ClockTimeZone.HongKong => "Asia/Hong_Kong",
        ClockTimeZone.Shanghai => "Asia/Shanghai",
        ClockTimeZone.Seoul => "Asia/Seoul",
        ClockTimeZone.Tokyo => "Asia/Tokyo",
        ClockTimeZone.Perth => "Australia/Perth",
        ClockTimeZone.Adelaide => "Australia/Adelaide",
        ClockTimeZone.Brisbane => "Australia/Brisbane",
        ClockTimeZone.Sydney => "Australia/Sydney",
        ClockTimeZone.Auckland => "Pacific/Auckland",
        _ => null,
    };

    private void OnTimeZoneChanged()
    {
        zone = null;
        if (IanaId(TimeZone) is { } id && TimeZone != ClockTimeZone.Utc)
        {
            if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out var found)
                || (TimeZoneInfo.TryConvertIanaIdToWindowsId(id, out var windowsId) && TimeZoneInfo.TryFindSystemTimeZoneById(windowsId, out found)))
            {
                zone = found;
            }
        }
        SetValue(TimeZoneNamePropertyKey, TimeOffset is { } hours ? OffsetName(hours) : NameOf(TimeZone));
        OnSettingChanged();
    }

    private static string NameOf(ClockTimeZone timeZone)
    {
        if (timeZone == ClockTimeZone.Utc)
        {
            return "UTC";
        }
        var id = IanaId(timeZone);
        if (id == null)
        {
            var local = TimeZoneInfo.Local;
            // the region picks the city a Windows zone stands for (Romance Standard Time is Europe/Copenhagen in Denmark, not Paris)
            id = local.HasIanaId ? local.Id
                : TimeZoneInfo.TryConvertWindowsIdToIanaId(local.Id, RegionInfo.CurrentRegion.TwoLetterISORegionName, out var iana) ? iana
                : TimeZoneInfo.TryConvertWindowsIdToIanaId(local.Id, out iana) ? iana
                : local.StandardName;
        }
        return id.Replace('_', ' ');
    }

    private static string OffsetName(double hours)
    {
        var minutes = (int)Math.Round(Math.Abs(hours) * 60);
        if (minutes == 0)
        {
            return "UTC";
        }
        var text = (hours < 0 ? "UTC-" : "UTC+") + (minutes / 60).ToString(CultureInfo.InvariantCulture);
        return minutes % 60 == 0 ? text : text + ":" + (minutes % 60).ToString("00", CultureInfo.InvariantCulture);
    }

    /// <summary>The current time in <see cref="TimeOffset"/> or <see cref="TimeZone"/>.</summary>
    protected DateTime Now => TimeOffset is { } hours
        ? DateTime.SpecifyKind(DateTime.UtcNow.AddHours(hours), DateTimeKind.Unspecified)
        : TimeZone switch
    {
        ClockTimeZone.Local => DateTime.Now,
        ClockTimeZone.Utc => DateTime.UtcNow,
        _ => zone != null ? TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone) : DateTime.Now,
    };

    /// <summary>True when the clock needs a new picture every frame rather than every half second.</summary>
    protected virtual bool NeedsFrames => false;

    /// <summary>Animations are off in Windows (Settings, Accessibility, Animation effects).</summary>
    protected static bool ReduceMotion => !SystemParameters.ClientAreaAnimation;

    /// <summary>Draws the clock at this moment.</summary>
    protected abstract void Draw(DateTime time);

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        Redraw();
    }

    /// <summary>Call when a property that changes the picture or the pace changes.</summary>
    protected void OnSettingChanged()
    {
        UpdateTicking();
        Redraw();
    }

    private void OnTimeChanged()
    {
        if (!IsRunning)
        {
            Redraw();
        }
    }

    private void Redraw() => Draw(IsRunning ? Now : Time);

    private void UpdateTicking()
    {
        StopTicking();
        if (!IsRunning || !IsLoaded || !IsVisible)
        {
            return;
        }
        if (NeedsFrames)
        {
            CompositionTarget.Rendering += OnRendering;
            rendering = true;
        }
        else
        {
            timer = new DispatcherTimer(DispatcherPriority.Render, Dispatcher);
            timer.Tick += (_, _) => Step();
            Step();
        }
    }

    private void StopTicking()
    {
        if (rendering)
        {
            CompositionTarget.Rendering -= OnRendering;
            rendering = false;
        }
        timer?.Stop();
        timer = null;
    }

    private void OnRendering(object? sender, EventArgs e) => Show(Now);

    private void Step()
    {
        var now = Now;
        Show(now);
        if (timer != null)
        {
            // the next half second, so a blinking colon and the seconds change on time
            timer.Interval = TimeSpan.FromMilliseconds(500 - now.Millisecond % 500 + 5);
            timer.Start();
        }
    }

    private void Show(DateTime now)
    {
        if (now.Second != Time.Second || now - Time > TimeSpan.FromSeconds(1) || now < Time)
        {
            SetCurrentValue(TimeProperty, now);
        }
        Draw(now);
    }
}

/// <summary>
/// A station clock: a steel bezel round the textured dial, bar indices, steel hands and a second hand in
/// the accent colour. The default dial is dark; <c>JetPack.Styles.AnalogClock.Light</c> is white with black
/// hands. It scales to its Width and Height (200 × 200 by default).
/// </summary>
[TemplatePart(Name = PartTicks, Type = typeof(Canvas))]
[TemplatePart(Name = PartHourHand, Type = typeof(UIElement))]
[TemplatePart(Name = PartMinuteHand, Type = typeof(UIElement))]
[TemplatePart(Name = PartSecondHand, Type = typeof(UIElement))]
public class AnalogClock : ClockBase
{
    private const string PartTicks = "PART_Ticks";
    private const string PartHourHand = "PART_HourHand";
    private const string PartMinuteHand = "PART_MinuteHand";
    private const string PartSecondHand = "PART_SecondHand";
    private const string ShadowSuffix = "Shadow";
    private readonly List<(UIElement Element, RotateTransform Rotation)> hour = [], minute = [], second = [];

    static AnalogClock()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(AnalogClock), new FrameworkPropertyMetadata(typeof(AnalogClock)));
    }

    public static readonly DependencyProperty SecondHandModeProperty = DependencyProperty.Register(
        nameof(SecondHandMode), typeof(SecondHandMode), typeof(AnalogClock), new PropertyMetadata(SecondHandMode.StopToGo, (d, _) => ((AnalogClock)d).OnSettingChanged()));

    /// <summary>How the second hand moves; StopToGo (the default) is the station clock's way.</summary>
    public SecondHandMode SecondHandMode
    {
        get => (SecondHandMode)GetValue(SecondHandModeProperty);
        set => SetValue(SecondHandModeProperty, value);
    }

    public static readonly DependencyProperty ShowSecondHandProperty = DependencyProperty.Register(
        nameof(ShowSecondHand), typeof(bool), typeof(AnalogClock), new PropertyMetadata(true, (d, _) => ((AnalogClock)d).OnSettingChanged()));

    public bool ShowSecondHand
    {
        get => (bool)GetValue(ShowSecondHandProperty);
        set => SetValue(ShowSecondHandProperty, value);
    }

    public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(
        nameof(Caption), typeof(string), typeof(AnalogClock), new PropertyMetadata(string.Empty));

    /// <summary>Text on the dial above the centre, with a small accent plate under it; nothing when empty.</summary>
    public string Caption
    {
        get => (string)GetValue(CaptionProperty);
        set => SetValue(CaptionProperty, value);
    }

    public static readonly DependencyProperty HandBrushProperty = DependencyProperty.Register(
        nameof(HandBrush), typeof(Brush), typeof(AnalogClock), new PropertyMetadata(null));

    /// <summary>The hour and minute hands (steel on the dark dial, black on the light one). BorderBrush outlines them.</summary>
    public Brush? HandBrush
    {
        get => (Brush?)GetValue(HandBrushProperty);
        set => SetValue(HandBrushProperty, value);
    }

    protected override bool NeedsFrames => ShowSecondHand && SecondHandMode != SecondHandMode.Tick && !ReduceMotion;

    public override void OnApplyTemplate()
    {
        Collect(hour, PartHourHand);
        Collect(minute, PartMinuteHand);
        Collect(second, PartSecondHand);
        if (GetTemplateChild(PartTicks) is Canvas ticks)
        {
            BuildTicks(ticks);
        }
        base.OnApplyTemplate();
    }

    private void Collect(List<(UIElement, RotateTransform)> hands, string name)
    {
        hands.Clear();
        foreach (var part in new[] { name, name + ShadowSuffix })
        {
            if (GetTemplateChild(part) is UIElement e)
            {
                var r = new RotateTransform(0, 100, 100);
                e.RenderTransform = r;
                hands.Add((e, r));
            }
        }
    }

    private void BuildTicks(Canvas canvas)
    {
        canvas.Children.Clear();
        for (var i = 0; i < 60; i++)
        {
            var bar = i % 5 == 0;
            var r = new Rectangle
            {
                Width = bar ? 5.6 : 1.6,
                Height = bar ? 24 : 7,
                RenderTransform = new RotateTransform(i * 6, bar ? 2.8 : 0.8, 83),
                Opacity = bar ? 1 : 0.9,
            };
            r.SetBinding(Shape.FillProperty, new Binding(nameof(Foreground)) { Source = this });
            Canvas.SetLeft(r, 100 - r.Width / 2);
            Canvas.SetTop(r, 17);
            canvas.Children.Add(r);
        }
    }

    protected override void Draw(DateTime time)
    {
        double s = time.Second, m = time.Minute, ms = time.Millisecond;
        double secondAngle, minuteAngle;
        var running = IsRunning && !ReduceMotion;
        if (running && SecondHandMode == SecondHandMode.StopToGo)
        {
            secondAngle = Math.Min(1, (s * 1000 + ms) / 58500) * 360;
            minuteAngle = m * 6;
        }
        else if (running && SecondHandMode == SecondHandMode.Sweep)
        {
            secondAngle = (s + ms / 1000) * 6;
            minuteAngle = (m + s / 60) * 6;
        }
        else
        {
            secondAngle = s * 6;
            minuteAngle = (m + s / 60) * 6;
        }
        var hourAngle = (time.Hour % 12 + m / 60 + s / 3600) * 30;
        foreach (var (_, r) in hour) r.Angle = hourAngle;
        foreach (var (_, r) in minute) r.Angle = minuteAngle;
        foreach (var (e, r) in second)
        {
            r.Angle = secondAngle;
            e.Visibility = ShowSecondHand ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}

/// <summary>
/// A digital clock: seven-segment digits on a dark screen in a raised case, the seconds and the
/// blinking colon in the accent highlight, and the date underneath. Under the screen the case shows
/// <see cref="Caption"/> on the left and, with <see cref="ShowTimeZone"/>, the time zone's name on the right.
/// </summary>
[TemplatePart(Name = PartDigits, Type = typeof(Canvas))]
[TemplatePart(Name = PartDate, Type = typeof(TextBlock))]
[TemplatePart(Name = PartAmPm, Type = typeof(TextBlock))]
public class DigitalClock : ClockBase
{
    private const string PartDigits = "PART_Digits";
    private const string PartDate = "PART_Date";
    private const string PartAmPm = "PART_AmPm";

    // Segments a-g of a digit 50 wide and 90 high, 8 thick (the same numbers as jetpack.js).
    private const double T = 8, G = 1.6, LH = 42 - 2 * G, LV = 41 - 2 * G;
    private static readonly string[] Map = ["abcdef", "bc", "abdeg", "abcdg", "bcfg", "acdfg", "acdefg", "abc", "abcdefg", "abcdfg"];
    private static readonly (char Name, Point[] Points)[] Segments =
    [
        ('a', Horizontal(25, 4)), ('b', Vertical(46, 24.5)), ('c', Vertical(46, 65.5)), ('d', Horizontal(25, 86)),
        ('e', Vertical(4, 65.5)), ('f', Vertical(4, 24.5)), ('g', Horizontal(25, 45)),
    ];
    private static readonly Brush Off = Frozen(Color.FromArgb(0x0E, 0xFF, 0xFF, 0xFF));

    private readonly List<Polygon[]> digits = [];
    private readonly List<Rectangle> colon = [];
    private Canvas? canvas;
    private TextBlock? date, amPm;
    private string shown = "";

    static DigitalClock()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(DigitalClock), new FrameworkPropertyMetadata(typeof(DigitalClock)));
    }

    public static readonly DependencyProperty HourFormatProperty = DependencyProperty.Register(
        nameof(HourFormat), typeof(HourFormat), typeof(DigitalClock), new PropertyMetadata(HourFormat.TwentyFourHour, (d, _) => ((DigitalClock)d).OnSettingChanged()));

    /// <summary>TwentyFourHour (the default) or TwelveHour, which shows AM or PM beside the date.</summary>
    public HourFormat HourFormat
    {
        get => (HourFormat)GetValue(HourFormatProperty);
        set => SetValue(HourFormatProperty, value);
    }

    public static readonly DependencyProperty ShowSecondsProperty = DependencyProperty.Register(
        nameof(ShowSeconds), typeof(bool), typeof(DigitalClock), new PropertyMetadata(true, (d, _) => ((DigitalClock)d).OnLayoutChanged()));

    public bool ShowSeconds
    {
        get => (bool)GetValue(ShowSecondsProperty);
        set => SetValue(ShowSecondsProperty, value);
    }

    public static readonly DependencyProperty ShowDateProperty = DependencyProperty.Register(
        nameof(ShowDate), typeof(bool), typeof(DigitalClock), new PropertyMetadata(true));

    public bool ShowDate
    {
        get => (bool)GetValue(ShowDateProperty);
        set => SetValue(ShowDateProperty, value);
    }

    public static readonly DependencyProperty DateFormatProperty = DependencyProperty.Register(
        nameof(DateFormat), typeof(string), typeof(DigitalClock), new PropertyMetadata("ddd, d MMM yyyy", (d, _) => ((DigitalClock)d).OnSettingChanged()));

    /// <summary>A .NET date format for the line under the digits, in the control's Language.</summary>
    public string DateFormat
    {
        get => (string)GetValue(DateFormatProperty);
        set => SetValue(DateFormatProperty, value);
    }

    public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(
        nameof(Caption), typeof(string), typeof(DigitalClock), new PropertyMetadata(string.Empty));

    /// <summary>Text on the case under the screen, on the left. The strip is there when it is empty too, so clocks line up.</summary>
    public string Caption
    {
        get => (string)GetValue(CaptionProperty);
        set => SetValue(CaptionProperty, value);
    }

    public static readonly DependencyProperty ShowTimeZoneProperty = DependencyProperty.Register(
        nameof(ShowTimeZone), typeof(bool), typeof(DigitalClock), new PropertyMetadata(false));

    /// <summary>Shows <see cref="ClockBase.TimeZoneName"/> on the case, on the right under the screen.</summary>
    public bool ShowTimeZone
    {
        get => (bool)GetValue(ShowTimeZoneProperty);
        set => SetValue(ShowTimeZoneProperty, value);
    }

    public override void OnApplyTemplate()
    {
        canvas = GetTemplateChild(PartDigits) as Canvas;
        date = GetTemplateChild(PartDate) as TextBlock;
        amPm = GetTemplateChild(PartAmPm) as TextBlock;
        Build();
        base.OnApplyTemplate();
    }

    private void OnLayoutChanged()
    {
        Build();
        OnSettingChanged();
    }

    private void Build()
    {
        digits.Clear();
        colon.Clear();
        shown = "";
        if (canvas == null)
        {
            return;
        }
        canvas.Children.Clear();
        // always 332 wide, so the digits are the same size with and without seconds; without, they sit in the middle
        canvas.Width = 332;
        var dx = ShowSeconds ? 0 : 38;
        canvas.Height = 94;
        AddDigit(6 + dx, 0, 1, seconds: false);
        AddDigit(64 + dx, 0, 1, seconds: false);
        foreach (var y in new[] { 25.0, 58.0 })
        {
            var dot = new Rectangle { Width = 8.5, Height = 8.5, RenderTransform = new SkewTransform(-6, 0, 0, -y) };
            dot.SetBinding(Shape.FillProperty, new Binding(nameof(AccentBrush)) { Source = this });
            Canvas.SetLeft(dot, 121 + dx);
            Canvas.SetTop(dot, y + 2);
            canvas.Children.Add(dot);
            colon.Add(dot);
        }
        AddDigit(142 + dx, 0, 1, seconds: false);
        AddDigit(200 + dx, 0, 1, seconds: false);
        if (ShowSeconds)
        {
            AddDigit(264, 41.5, 0.55, seconds: true);
            AddDigit(297, 41.5, 0.55, seconds: true);
        }
    }

    private void AddDigit(double x, double y, double scale, bool seconds)
    {
        var transform = new TransformGroup();
        transform.Children.Add(new SkewTransform(-6, 0));
        transform.Children.Add(new ScaleTransform(scale, scale));
        transform.Children.Add(new TranslateTransform(x, y + 2));
        var group = new Canvas { RenderTransform = transform, Tag = seconds };
        var polygons = new Polygon[Segments.Length];
        for (var i = 0; i < Segments.Length; i++)
        {
            polygons[i] = new Polygon { Points = new PointCollection(Segments[i].Points), Tag = seconds };
            group.Children.Add(polygons[i]);
        }
        canvas!.Children.Add(group);
        digits.Add(polygons);
    }

    protected override void Draw(DateTime time)
    {
        var h = time.Hour;
        var twelve = HourFormat == HourFormat.TwelveHour;
        if (amPm != null)
        {
            amPm.Text = twelve ? (h < 12 ? "AM" : "PM") : "";
        }
        if (twelve)
        {
            h = h % 12 is 0 ? 12 : h % 12;
        }
        if (date != null)
        {
            date.Text = time.ToString(DateFormat, Culture);
        }
        int?[] values = [twelve && h < 10 ? null : h / 10, h % 10, time.Minute / 10, time.Minute % 10, time.Second / 10, time.Second % 10];
        var key = string.Join(",", values) + "|" + digits.Count;
        if (key != shown)
        {
            shown = key;
            for (var i = 0; i < digits.Count && i < values.Length; i++)
            {
                var on = values[i] is { } v ? Map[v] : "";
                for (var k = 0; k < Segments.Length; k++)
                {
                    var p = digits[i][k];
                    if (!on.Contains(Segments[k].Name))
                    {
                        p.Fill = Off;
                    }
                    else if (p.Tag is true)
                    {
                        p.SetBinding(Shape.FillProperty, new Binding(nameof(AccentBrush)) { Source = this });
                    }
                    else
                    {
                        p.SetBinding(Shape.FillProperty, new Binding(nameof(Foreground)) { Source = this });
                    }
                }
            }
        }
        var lit = !IsRunning || ReduceMotion || time.Millisecond < 500;
        foreach (var dot in colon)
        {
            dot.Opacity = lit ? 1 : 0.15;
        }
    }

    private CultureInfo Culture
    {
        get
        {
            try
            {
                return Language.GetSpecificCulture();
            }
            catch (InvalidOperationException)
            {
                return CultureInfo.CurrentCulture;
            }
        }
    }

    private static Point[] Horizontal(double cx, double cy) =>
    [
        new(cx - LH / 2, cy), new(cx - LH / 2 + T / 2, cy - T / 2), new(cx + LH / 2 - T / 2, cy - T / 2),
        new(cx + LH / 2, cy), new(cx + LH / 2 - T / 2, cy + T / 2), new(cx - LH / 2 + T / 2, cy + T / 2),
    ];

    private static Point[] Vertical(double cx, double cy) =>
    [
        new(cx, cy - LV / 2), new(cx + T / 2, cy - LV / 2 + T / 2), new(cx + T / 2, cy + LV / 2 - T / 2),
        new(cx, cy + LV / 2), new(cx - T / 2, cy + LV / 2 - T / 2), new(cx - T / 2, cy - LV / 2 + T / 2),
    ];

    private static SolidColorBrush Frozen(Color c)
    {
        var b = new SolidColorBrush(c);
        b.Freeze();
        return b;
    }
}
