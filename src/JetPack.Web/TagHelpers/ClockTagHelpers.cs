using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace JetPack.Web.TagHelpers;

/// <summary>How the second hand of an AnalogClock moves.</summary>
public enum SecondHandMode
{
    /// <summary>As a station clock: round in 58.5 s, a wait at twelve, then the minute hand jumps.</summary>
    StopToGo,

    /// <summary>The hand glides.</summary>
    Sweep,

    /// <summary>The hand jumps once a second.</summary>
    Tick,
}

/// <summary>How a DigitalClock counts the hours.</summary>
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

/// <summary>The properties of both clocks: the time shown, and whether it follows the browser's clock.</summary>
public abstract partial class ClockTagHelper : JetPackTagHelper
{
    /* a colour and nothing more: no ; { } or quotes that could end the declaration */
    [GeneratedRegex(@"^[#\w\s(),.%/+-]+$")]
    private static partial Regex SafeColor();

    /// <summary>IsRunning="false": the clock stands still at <see cref="Time"/> (C#: time="new DateTime(…)").</summary>
    public bool IsRunning { get; set; } = true;

    public DateTime? Time { get; set; }

    /// <summary>Text on the dial (AnalogClock) or the case (DigitalClock); none when empty.</summary>
    public string? Caption { get; set; }

    /// <summary>The time zone of the running clock: Local (the browser's, the default), Utc or a city.</summary>
    public ClockTimeZone TimeZone { get; set; }

    /// <summary>
    /// A CSS colour ("#E30613", "rgb(227 6 19)", "var(--brand)") for the second hand and the caption plate
    /// (AnalogClock) or the seconds, the colon and AM/PM (DigitalClock); the theme's accent when empty. It sets
    /// --jp-clock-accent, which a page can also set on any element round the clocks.
    /// </summary>
    public string? AccentBrush { get; set; }

    /// <summary>Hours from UTC (2, -5, 5.5) without summer time; wins over <see cref="TimeZone"/>. The name reads "UTC+2".</summary>
    public double? TimeOffset { get; set; }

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

    protected void ApplyClock(TagHelperOutput output)
    {
        if (!IsRunning)
        {
            output.Attributes.SetAttribute("data-is-running", "false");
        }
        if (Time is { } t)
        {
            output.Attributes.SetAttribute("data-time", t.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture));
        }
        if (!string.IsNullOrEmpty(Caption))
        {
            output.Attributes.SetAttribute("data-caption", Caption);
        }
        if (!string.IsNullOrWhiteSpace(AccentBrush) && SafeColor().IsMatch(AccentBrush))
        {
            var style = output.Attributes["style"]?.Value?.ToString()?.Trim().TrimEnd(';');
            output.Attributes.SetAttribute("style", (string.IsNullOrEmpty(style) ? "" : style + "; ") + "--jp-clock-accent: " + AccentBrush.Trim());
        }
        if (TimeOffset is { } hours)
        {
            output.Attributes.SetAttribute("data-time-offset", hours.ToString(CultureInfo.InvariantCulture));
        }
        else if (IanaId(TimeZone) is { } zone)
        {
            output.Attributes.SetAttribute("data-time-zone", zone);
        }
        ApplyCommon(output);
    }
}

/// <summary>
/// <c>&lt;jp-analog-clock caption="JETPACK" /&gt;</c>: a station clock with a steel bezel, the textured
/// dial and the second hand in the accent colour. light="true" is JetPack.Styles.AnalogClock.Light (white
/// dial). 200 × 200 unless the page sets width and height.
/// </summary>
[HtmlTargetElement("jp-analog-clock", TagStructure = TagStructure.WithoutEndTag)]
public class AnalogClockTagHelper : ClockTagHelper
{
    public SecondHandMode SecondHandMode { get; set; }

    public bool ShowSecondHand { get; set; } = true;

    public bool Light { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";
        output.TagMode = TagMode.StartTagAndEndTag;
        AddClasses(output, "jp-analog-clock", Light ? "jp-analog-clock--light" : null);
        output.Attributes.SetAttribute("role", "img");
        output.Attributes.SetAttribute("aria-label", "Clock");
        if (SecondHandMode != SecondHandMode.StopToGo)
        {
            output.Attributes.SetAttribute("data-second-hand-mode", SecondHandMode.ToString());
        }
        if (!ShowSecondHand)
        {
            output.Attributes.SetAttribute("data-show-second-hand", "false");
        }
        ApplyClock(output);
    }
}

/// <summary>
/// <c>&lt;jp-digital-clock caption="JetPack" /&gt;</c>: seven-segment digits on a dark screen in a raised
/// case, the seconds and the blinking colon in the accent highlight, and the date underneath.
/// time-zone="Tokyo" show-time-zone="true" shows Tokyo's time with "Asia/Tokyo" on the case.
/// </summary>
[HtmlTargetElement("jp-digital-clock", TagStructure = TagStructure.WithoutEndTag)]
public class DigitalClockTagHelper : ClockTagHelper
{
    public HourFormat HourFormat { get; set; }

    public bool ShowSeconds { get; set; } = true;

    public bool ShowDate { get; set; } = true;

    /// <summary>A .NET date format for the line under the digits (default "ddd, d MMM yyyy").</summary>
    public string? DateFormat { get; set; }

    /// <summary>The culture of the day and month names ("da-DK"); the browser's when empty.</summary>
    public string? Culture { get; set; }

    /// <summary>Shows the time zone's name ("Europe/Copenhagen") on the case, on the right under the screen.</summary>
    public bool ShowTimeZone { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;
        AddClasses(output, "jp-digital-clock");
        output.Attributes.SetAttribute("role", "img");
        output.Attributes.SetAttribute("aria-label", "Clock");
        if (HourFormat != HourFormat.TwentyFourHour)
        {
            output.Attributes.SetAttribute("data-hour-format", HourFormat.ToString());
        }
        if (!ShowSeconds)
        {
            output.Attributes.SetAttribute("data-show-seconds", "false");
        }
        if (!ShowDate)
        {
            output.Attributes.SetAttribute("data-show-date", "false");
        }
        if (ShowTimeZone)
        {
            output.Attributes.SetAttribute("data-show-time-zone", "true");
        }
        if (!string.IsNullOrEmpty(DateFormat))
        {
            output.Attributes.SetAttribute("data-jp-date-format", DateFormat);
        }
        DateCulture.Apply(output, Culture, null);
        ApplyClock(output);
    }
}
