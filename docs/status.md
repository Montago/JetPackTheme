---
title: Progress and status
parent: Controls
grand_parent: JetPack for WPF
nav_order: 7
---

# Progress and status

## ProgressBar

![Progress bars](screenshots/controls/progressbar.png)

A dark recessed track with the accent gradient as the fill and a glassy top half. When indeterminate,
light diagonal stripes move across the fill.

```xml
<ProgressBar Value="75" />
<ProgressBar IsIndeterminate="True" />
<ProgressBar Orientation="Vertical" Height="120" Value="40" />
```

Default height is 10 (width 10 when vertical); set `Height` for a thicker bar. `Maximum` defaults to
100.

## ProgressRing

![ProgressRing](screenshots/controls/progressring.png)

`jp:ProgressRing` is an accent arc spinning over a dark recessed ring, 34×34 by default (it scales with
`Width`/`Height`).

```xml
<jp:ProgressRing IsActive="{Binding IsLoading}" />
```

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `IsActive` | `bool` | `true` | When false the ring is hidden but keeps its space. |

## BusyIndicator

![BusyIndicator](screenshots/controls/busyindicator.png)

`jp:BusyIndicator` wraps content. While `IsBusy` is true it blurs and dims the content, disables it so
it takes no input, and shows a small light card with `BusyContent` and an indeterminate progress bar.

```xml
<jp:BusyIndicator IsBusy="{Binding IsLoading}" BusyContent="Loading orders…">
    <Grid>...</Grid>
</jp:BusyIndicator>
```

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `IsBusy` | `bool` | `false` | |
| `BusyContent` | `object` | `Please wait…` | Text or any element shown on the card. |
| `BlurRadius` | `double` | 3 | Blur applied to the content while busy; 0 turns it off. |

The blur is only applied while busy, so the content keeps ClearType text the rest of the time.

![BusyIndicator, dark](screenshots/controls/busyindicator-dark.png)

`JetPack.Styles.BusyIndicator.Dark` has a dark card and a dark veil over the content. (The whole
app: [Light and dark](theming.md#light-and-dark).)

## InfoBar

![InfoBars](screenshots/controls/infobar.png)

`jp:InfoBar` is an inline message strip: a light bar with a coloured severity icon, an optional bold
title, the message, optional action content and a close button.

```xml
<jp:InfoBar Severity="Success" Title="Sent." Message="The timesheet has been sent for approval." />
<jp:InfoBar Severity="Error" Title="Error:" Message="The connection to the payroll system failed." IsClosable="False">
    <Button Content="Try again" Click="OnRetry" />
</jp:InfoBar>
```

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Severity` | `InfoBarSeverity` | `Info` | `Info` (blue *i*), `Success` (green ✓), `Warning` (orange !), `Error` (red ×). |
| `Title` | `string?` | `null` | Bold text before the message; hidden when null. |
| `Message` | `string?` | `null` | |
| `IsOpen` | `bool` | `true` | Two-way bindable; the bar collapses when false. |
| `IsClosable` | `bool` | `true` | Shows the × button. |
| `Content` | `object` | | Action area at the right, e.g. a button. |

Event: `Closed`, raised when the user clicks ×.

## AnalogClock

![AnalogClock](screenshots/controls/analogclock.png)

`jp:AnalogClock` is a station clock: a steel ring round a dial with the window texture, bar indices,
steel hands and a thin second hand in the accent colour. It is 200 × 200 by default and scales to any
`Width` and `Height`. `Caption` puts a word on the dial with a small accent plate under it.
`JetPack.Styles.AnalogClock.Light` is the white dial with black hands.

```xml
<jp:AnalogClock Caption="JETPACK" />
<jp:AnalogClock Style="{StaticResource JetPack.Styles.AnalogClock.Light}" AccentBrush="#E30613"
                SecondHandMode="Sweep" Width="100" Height="100" />
<jp:AnalogClock TimeZone="Tokyo" Caption="TOKYO" />
```

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `SecondHandMode` | `SecondHandMode` | `StopToGo` | `StopToGo`: as a station clock, the hand goes round in 58.5 s, waits at twelve and the minute hand then jumps. `Sweep`: the hand glides. `Tick`: it jumps once a second. |
| `ShowSecondHand` | `bool` | `true` | |
| `Caption` | `string` | `""` | Text above the centre; the plate is hidden with it. |
| `HandBrush` | `Brush` | steel | The hour and minute hands; `BorderBrush` outlines them. |

With animations turned off in Windows (Settings, Accessibility, Animation effects) the second hand
jumps once a second whatever the mode. The clock properties shared with `DigitalClock` are under
[Time, time zone and accent](#time-time-zone-and-accent).

## DigitalClock

![DigitalClock](screenshots/controls/digitalclock.png)

`jp:DigitalClock` shows seven-segment digits on a dark recessed screen in a raised case. The seconds
and the blinking colon are in the accent highlight, and the date is under the digits. The strip under
the screen has `Caption` on the left and, with `ShowTimeZone`, the time zone's name on the right. It
is 230 wide by default; its height follows the width (the digits scale), it always has room for the
strip, and a row does not stretch it, so clocks of the same width line up.

```xml
<jp:DigitalClock Caption="JetPack" ShowTimeZone="True" />
<jp:DigitalClock HourFormat="TwelveHour" ShowSeconds="False" TimeZone="NewYork" ShowTimeZone="True" />
```

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `HourFormat` | `HourFormat` | `TwentyFourHour` | `TwelveHour` shows AM or PM beside the date. |
| `ShowSeconds` | `bool` | `true` | Without seconds the digits keep their size and sit in the middle. |
| `ShowDate` | `bool` | `true` | |
| `DateFormat` | `string` | `ddd, d MMM yyyy` | A .NET date format, in the control's `Language`. |
| `Caption` | `string` | `""` | Text on the case, left under the screen. |
| `ShowTimeZone` | `bool` | `false` | Shows `TimeZoneName` on the case, right under the screen. |

### Time, time zone and accent

Both clocks derive from `ClockBase`:

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `IsRunning` | `bool` | `true` | True: the clock follows the computer's clock. False: it shows `Time`. |
| `Time` | `DateTime` | now | The time shown. While the clock runs it is the current time (two-way bindable, updated every second); set `IsRunning="False"` to show a time of your own. |
| `TimeZone` | `ClockTimeZone` | `Local` | `Local`, `Utc` or a city (`London`, `NewYork`, `Tokyo`, `Copenhagen` and 45 more). Each city is an IANA time zone with its summer time. |
| `TimeOffset` | `double?` | `null` | Hours from UTC (`2`, `-5`, `5.5`) without summer time. When set it wins over `TimeZone`. |
| `TimeZoneName` | `string` | | Read-only: the zone as IANA writes it, with spaces (`Europe/Copenhagen`, `America/New York`, `UTC`), or `UTC+5:30` for an offset. |
| `AccentBrush` | `Brush` | the accent | The second hand and caption plate (AnalogClock), the seconds, colon and AM/PM (DigitalClock). The styles set the theme's accent; set a brush of your own to override it. |

```xml
<jp:DigitalClock IsRunning="False" Time="2026-10-27T10:09:36" />
<jp:DigitalClock TimeOffset="5.5" ShowTimeZone="True" AccentBrush="Red" />
```

`ClockBase.IanaId(ClockTimeZone)` gives the IANA id of a city (`Asia/Tokyo`), for code that needs the
same zone elsewhere. A clock ticks only while it is loaded and visible.
