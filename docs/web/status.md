---
title: Progress and status
parent: Controls
grand_parent: JetPack for the web
nav_order: 7
---

# Progress and status

## ProgressBar

![Progress bars](../screenshots/web/controls/progressbar.png)

`jp-progress-bar` is a `<progress class="jp-progress-bar">`: the dark track with the accent fill, or
the running accent stripes when it is indeterminate. It is as wide as its container and 10 px
high; set the size with your own classes, as the gallery's second bar does with `!h-[14px]`.

```cshtml
<jp-progress-bar value="75" />
<jp-progress-bar value="3" maximum="8" />
<jp-progress-bar is-indeterminate="true" />
```

```html
<progress class="jp-progress-bar" max="100" value="75"></progress>
<progress class="jp-progress-bar" max="8" value="3"></progress>
<progress class="jp-progress-bar" max="100"></progress>
```

| Attribute | Default | Description |
| --- | --- | --- |
| `value` | 0 | the progress |
| `maximum` | 100 | the value of a full bar |
| `is-indeterminate` | `false` | the running stripes (a `<progress>` without `value`) |

From script, set `value` on the element; remove the attribute (`removeAttribute('value')`) to make it
indeterminate.

## ProgressRing

![Progress rings](../screenshots/web/controls/progressring.png)

`jp-progress-ring` is the spinning accent arc on a dark ring, 34 px by default. The ring keeps its
proportions at any size.

```cshtml
<jp-progress-ring />
<jp-progress-ring class="!size-6" />
<jp-progress-ring is-active="false" />
```

```html
<span class="jp-progress-ring" role="progressbar" aria-label="Working" data-active="true"></span>
```

| Attribute | Default | Description |
| --- | --- | --- |
| `is-active` | `true` | `false` hides the ring but keeps its space (`data-active="false"`) |

## BusyIndicator

![BusyIndicator](../screenshots/web/controls/busyindicator.png)

`jp-busy-indicator` blurs and dims its content and shows a light card with a message and a running
progress bar over it. While it is busy, the content cannot be clicked.

```cshtml
<jp-busy-indicator id="Orders" is-busy="true" busy-content="Loading orders…">
    …the content…
</jp-busy-indicator>
```

```html
<div class="jp-busy-indicator" id="Orders" data-busy="true" aria-busy="true">
    <div class="jp-busy-indicator__content">…the content…</div>
    <div class="jp-busy-indicator__card" role="status">Loading orders…<progress class="jp-progress-bar"></progress></div>
</div>
```

| Attribute | Default | Description |
| --- | --- | --- |
| `is-busy` | `false` | busy when the page loads |
| `busy-content` | `Please wait…` | the message on the card |
| `dark` | `false` | `JetPack.Styles.BusyIndicator.Dark` |

There is no script behind it; switch it with the two attributes:

```js
const busy = document.getElementById('Orders');
busy.dataset.busy = 'true';  busy.ariaBusy = 'true';
const orders = await fetch('/api/orders').then(r => r.json());
busy.dataset.busy = 'false'; busy.ariaBusy = 'false';
```

![BusyIndicator, dark](../screenshots/web/controls/busyindicator-dark.png)

`dark="true"` (`jp-busy-indicator--dark`) is `BusyIndicator.Dark`: a dark card and a dark veil over
the content. (The whole page: [Light and dark](theming.md#light-and-dark).)

## InfoBar

![InfoBars](../screenshots/web/controls/infobar.png)

`jp-info-bar` is a light strip with a coloured severity icon, a bold title and a message. Content
inside the tag helper goes to the right as actions, and the × hides the bar.

```cshtml
<jp-info-bar severity="Success" title="Sent." message="The timesheet has been sent for approval." />
<jp-info-bar severity="Error" title="Error:" message="The connection to the payroll system failed." is-closable="false">
    <jp-button>Try again</jp-button>
</jp-info-bar>
```

```html
<div class="jp-info-bar jp-info-bar--success" role="status">
    <span class="jp-info-bar__icon" aria-hidden="true">✓</span>
    <span><span class="jp-info-bar__title">Sent.</span> The timesheet has been sent for approval.</span>
    <button type="button" class="jp-info-bar__close" data-jp-dismiss aria-label="Close">×</button>
</div>
<div class="jp-info-bar jp-info-bar--error" role="alert">
    <span class="jp-info-bar__icon" aria-hidden="true">!</span>
    <span><span class="jp-info-bar__title">Error:</span> The connection to the payroll system failed.</span>
    <span class="jp-info-bar__actions"><button type="button" class="jp-button">Try again</button></span>
</div>
```

| Attribute | Default | Description |
| --- | --- | --- |
| `severity` | `Info` | `Info`, `Success`, `Warning` or `Error` (`InfoBarSeverity`) |
| `title` | | bold text before the message |
| `message` | | the message |
| `is-closable` | `true` | shows the × |
| `is-open` | `true` | `false` writes the bar `hidden`, to show it from script later |

Closing hides the bar (`hidden`) and raises `jp-close` on it. `data-jp-dismiss` on any button in the
bar does the same. To show it again, remove `hidden`.

## AnalogClock

![AnalogClock](../screenshots/web/controls/analogclock.png)

`jp-analog-clock` is the station clock of `jp:AnalogClock`: a steel ring, the textured dial, bar
indices, steel hands and a second hand in the accent colour. It is 200 × 200 unless the page sets
another size. `light="true"` (`jp-analog-clock--light`) is `AnalogClock.Light`.

```cshtml
<jp-analog-clock caption="JETPACK" />
<jp-analog-clock light="true" accent-brush="#E30613" second-hand-mode="Sweep" class="!w-[100px] !h-[100px]" />
```

```html
<span class="jp-analog-clock" role="img" aria-label="Clock" data-caption="JETPACK"></span>
<span class="jp-analog-clock jp-analog-clock--light" role="img" aria-label="Clock"
      data-second-hand-mode="Sweep" style="--jp-clock-accent: #E30613"></span>
```

| Attribute | Default | Description |
| --- | --- | --- |
| `second-hand-mode` | `StopToGo` | `StopToGo` (round in 58.5 s, a wait at twelve, then the minute hand jumps), `Sweep` or `Tick` |
| `show-second-hand` | `true` | |
| `caption` | | text on the dial, with the accent plate under it |
| `light` | `false` | the white dial with black hands |

`jetpack.js` draws the dial and the hands into the element. With `prefers-reduced-motion` the second
hand jumps once a second. The attributes both clocks share are under
[Time, time zone and accent](#time-time-zone-and-accent).

## DigitalClock

![DigitalClock](../screenshots/web/controls/digitalclock.png)

`jp-digital-clock` shows seven-segment digits on a dark screen in a raised case, the seconds and the
blinking colon in the accent highlight, and the date underneath. The strip under the screen has the
caption on the left and, with `show-time-zone`, the time zone on the right. It is 230 px wide; its
height follows the width, and a flex or grid row does not stretch it.

```cshtml
<jp-digital-clock caption="JetPack" show-time-zone="true" />
<jp-digital-clock hour-format="TwelveHour" show-seconds="false" time-zone="NewYork" show-time-zone="true" />
```

```html
<div class="jp-digital-clock" role="img" aria-label="Clock" data-caption="JetPack" data-show-time-zone="true"></div>
```

| Attribute | Default | Description |
| --- | --- | --- |
| `hour-format` | `TwentyFourHour` | `TwelveHour` shows AM or PM beside the date |
| `show-seconds` | `true` | without seconds the digits keep their size and sit in the middle |
| `show-date` | `true` | |
| `date-format` | `ddd, d MMM yyyy` | a .NET date format (`data-jp-date-format`) |
| `culture` | the browser's | the culture of the day and month names (`da-DK`) |
| `caption` | | text on the case, left under the screen |
| `show-time-zone` | `false` | the time zone's name on the case, right under the screen |

### Time, time zone and accent

| Attribute | Data attribute | Description |
| --- | --- | --- |
| `is-running` | `data-is-running="false"` | `false` stops the clock at `time` |
| `time` | `data-time` | C#: `time="new DateTime(2026, 10, 27, 10, 9, 36)"`; in HTML `2026-10-27T10:09:36` or `10:09:36` |
| `time-zone` | `data-time-zone` | `ClockTimeZone`: `Local` (the browser's, the default), `Utc` or a city (`Tokyo`). The data attribute takes any IANA id (`Asia/Kathmandu`). |
| `time-offset` | `data-time-offset` | hours from UTC (`5.5`) without summer time; wins over the time zone and reads `UTC+5:30` |
| `accent-brush` | `--jp-clock-accent` | a CSS colour for the second hand and plate, the seconds, colon and AM/PM; the theme's accent when empty |

`jetpack.js` reads the data attributes on every frame, so a page can change them from script (stop a
clock, set its time, move it to another zone). `--jp-clock-accent` can also be set on any element
round the clocks to colour all of them.
