using System.Globalization;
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

/// <summary>The properties of both clocks: the time shown, and whether it follows the browser's clock.</summary>
public abstract class ClockTagHelper : JetPackTagHelper
{
    /// <summary>IsRunning="false": the clock stands still at <see cref="Time"/> (C#: time="new DateTime(…)").</summary>
    public bool IsRunning { get; set; } = true;

    public DateTime? Time { get; set; }

    /// <summary>Text on the dial (AnalogClock) or the case (DigitalClock); none when empty.</summary>
    public string? Caption { get; set; }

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
        if (!string.IsNullOrEmpty(DateFormat))
        {
            output.Attributes.SetAttribute("data-jp-date-format", DateFormat);
        }
        DateCulture.Apply(output, Culture, null);
        ApplyClock(output);
    }
}
