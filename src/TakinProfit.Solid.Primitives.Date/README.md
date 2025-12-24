<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Date" alt="Solid Primitives Date">
</p>

# @solid-primitives/date

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/date?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/date)
[![size](https://img.shields.io/npm/v/@solid-primitives/date?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/date)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Collection of reactive primitives and utility functions, providing easier ways to deal with dates in SolidJS.

- [`createDate`](#createdate) - Creates a reactive `DateTime` signal
- [`createDateNow`](#createdatenow) - Creates an autoupdating and reactive `DateTime.Now`
- [`createTimeDifference`](#createtimedifference) - Provides a reactive time difference (ms) signal
- [`createTimeDifferenceFromNow`](#createtimedifferencefromnow) - Provides a reactive time difference from now
- [`createTimeAgo`](#createtimeago) - Provides a reactive, formatted date difference
- [`createCountdown`](#createcountdown) - Provides a reactive broken down time remaining Store
- [`createCountdownFromNow`](#createcountdownfromnow) - Provides a reactive countdown from now
- [`TimeConstants`](#timeconstants) - Time constants (SECOND, MINUTE, HOUR, etc.)
- [Utility Functions](#utility-functions) - Non-reactive date helpers

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Date
femto --resolve
```

## Types

### DateInit

Input type for date functions: timestamp number, date string, or DateTime instance

```fsharp
type DateInit = U3<float, string, DateTime>
```

Helper module:

```fsharp
module DateInit =
    let fromTimestamp (ts: float) : DateInit
    let fromString (s: string) : DateInit
    let fromDate (d: DateTime) : DateInit
```

### Countdown

Broken down time remaining

```fsharp
type Countdown =
    abstract days: int option
    abstract hours: int option
    abstract minutes: int option
    abstract seconds: int option
    abstract milliseconds: int option
```

### TimeAgoOptions

Options for createTimeAgo

```fsharp
type TimeAgoOptions = {
    interval: U2<float, GetUpdateInterval> option
    min: float option
    max: float option
    messages: obj option
    dateFormatter: (DateTime -> string) option
    relativeFormatter: RelativeFormatter option
}
```

Helper module:

```fsharp
module TimeAgoOptions =
    let empty : TimeAgoOptions
    let withInterval (interval: float) : TimeAgoOptions
    let withRange (min: float) (max: float) : TimeAgoOptions
```

## TimeConstants

Time constants in milliseconds:

```fsharp
open TakinProfit.Solid.Primitives.Date

SECOND      // 1000 ms
MINUTE      // 60000 ms
HOUR        // 3600000 ms
DAY          // 86400000 ms
WEEK         // 604800000 ms
MONTH        // 2592000000 ms (30 days)
YEAR         // 31536000000 ms (365 days)
```

```fsharp
// Example usage
let oneHourAgo = float (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) - HOUR
let tomorrow = float (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) + DAY
```

## Reactive Primitives

### createDate

Creates a reactive `DateTime` signal.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

let date, setDate = createDate (DateInit.fromTimestamp 1641408329089.0)

date() |> printfn "%A"  // T: DateTime
setDate (DateInit.fromString "2020-01-11")

// Passed initial value can be reactive
let timestamp, setTimestamp = Solid.createSignal 1641408329089.0
let date, setDate = createDate (fun () -> DateInit.fromTimestamp (timestamp()))

setTimestamp 1341708325070.0  // will update the date
```

**Type signatures:**
```fsharp
let createDate (init: DateInit) : Accessor<DateTime> * (DateInit -> DateTime)
let createDateAccessor (init: Accessor<DateInit>) : Accessor<DateTime> * (DateInit -> DateTime)
```

### createDateNow

Creates an autoupdating and reactive current DateTime.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

// Updates every second
let now, update = createDateNow 1000.0
now() |> printfn "%A"  // Current DateTime

// Reactive timeout value
let timeout, setTimeout = Solid.createSignal 500
let now, update = createDateNow (fun () -> U2.Case1 (float (timeout())))

// Won't autoupdate
let now, update = createDateNowDefault ()
update()  // Manual update
```

**Type signatures:**
```fsharp
let createDateNow (interval: float) : Accessor<DateTime> * (unit -> unit)
let createDateNowDefault () : Accessor<DateTime> * (unit -> unit)
let createDateNowAccessor (interval: Accessor<U2<float, bool>>) : Accessor<DateTime> * (unit -> unit)
```

### createTimeDifference

Provides a reactive time difference (ms) signal.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

// Arguments can be reactive
let target, setTarget = Solid.createSignal (DateInit.fromTimestamp 1641408329089.0)
let diff, extra = createTimeDifference (DateInit.fromString "2020-01-11") target

diff() |> printfn "%f ms"  // T: float
extra.from() |> printfn "%A"  // T: DateTime
extra.to'() |> printfn "%A"   // T: DateTime
```

**Type signatures:**
```fsharp
let createTimeDifference (from: DateInit) (to': DateInit) : Accessor<float> * TimeDifferenceExtra
let createTimeDifferenceAccessor (from: Accessor<DateInit>) (to': Accessor<DateInit>) : Accessor<float> * TimeDifferenceExtra
```

### createTimeDifferenceFromNow

Provides a reactive, autoupdating time difference from now.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

let target, setTarget = Solid.createSignal (DateInit.fromTimestamp 1641408329089.0)
let diff, extra = createTimeDifferenceFromNow target

diff() |> printfn "%f ms"      // T: float
extra.target() |> printfn "%A"  // T: DateTime
extra.now() |> printfn "%A"     // T: DateTime
extra.update()  // Manual update

// Custom interval
let diff, extra = createTimeDifferenceFromNowWithInterval target 30000.0
```

**Type signatures:**
```fsharp
let createTimeDifferenceFromNow (to': DateInit) : Accessor<float> * TimeDifferenceFromNowExtra
let createTimeDifferenceFromNowWithInterval (to': DateInit) (updateInterval: float) : Accessor<float> * TimeDifferenceFromNowExtra
let createTimeDifferenceFromNowAccessor (to': Accessor<DateInit>) : Accessor<float> * TimeDifferenceFromNowExtra
```

### createTimeAgo

Provides a reactive, formatted date difference in relation to now.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

let myDate, setMyDate = createDate (DateInit.fromString "Jun 28, 2021")
let timeago, extra = createTimeAgo myDate TimeAgoOptions.empty

timeago() |> printfn "%s"  // => "5 months ago"
extra.difference() |> printfn "%f ms"
extra.target() |> printfn "%A"
extra.now() |> printfn "%A"

// With custom options
let options = TimeAgoOptions.withInterval 30000.0
let timeago, extra = createTimeAgo myDate options
```

**Type signatures:**
```fsharp
let createTimeAgo (to': DateInit) (options: TimeAgoOptions) : Accessor<string> * TimeAgoExtra
let createTimeAgoDefault (to': DateInit) : Accessor<string> * TimeAgoExtra
let createTimeAgoAccessor (to': Accessor<DateInit>) (options: TimeAgoOptions) : Accessor<string> * TimeAgoExtra
```

### createCountdown

Provides a reactive broken down time remaining Store.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

let to', setTo = Solid.createSignal (DateInit.fromTimestamp 1641408329089.0)
let countdown = createCountdown (DateInit.fromString "2020-01-11") to'

countdown.days |> printfn "%d"        // e.g. 5
countdown.hours |> printfn "%d"       // e.g. 1
countdown.minutes |> printfn "%d"     // e.g. 48
countdown.seconds |> printfn "%d"     // e.g. 12
```

**Type signatures:**
```fsharp
let createCountdown (from: DateInit) (to': DateInit) : Countdown
let createCountdownFromDiff (difference: Accessor<float>) : Countdown
```

### createCountdownFromNow

Provides a reactive, autoupdating countdown from now.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

let to', setTo = Solid.createSignal (DateInit.fromTimestamp 1641408329089.0)
let countdown, extra = createCountdownFromNow to' 1000.0

countdown.days |> printfn "%d"
countdown.hours |> printfn "%d"
countdown.minutes |> printfn "%d"
countdown.seconds |> printfn "%d"
extra.target() |> printfn "%A"
extra.now() |> printfn "%A"
extra.update()  // Manual update
```

**Type signatures:**
```fsharp
let createCountdownFromNow (to': DateInit) (updateInterval: float) : Countdown * CountdownFromNowExtra
let createCountdownFromNowDefault (to': DateInit) : Countdown * CountdownFromNowExtra
let createCountdownFromNowAccessor (to': Accessor<DateInit>) (updateInterval: float) : Countdown * CountdownFromNowExtra
```

## Utility Functions

### getDate

Get DateTime instance from DateInit.

```fsharp
open TakinProfit.Solid.Primitives.Date

let date = getDate (DateInit.fromTimestamp 1641408329089.0)
printfn "%A" date
```

### getTime

Get timestamp from DateInit.

```fsharp
open TakinProfit.Solid.Primitives.Date

let timestamp = getTime (DateInit.fromString "2020-01-11")
printfn "%f" timestamp
```

### getDateDifference

Get time difference between two dates (ms).

```fsharp
open TakinProfit.Solid.Primitives.Date

let start = getDate (DateInit.fromString "2020-01-01")
let end' = getDate (DateInit.fromString "2020-01-10")
let diff = getDateDifference start end'
printfn "%f ms" diff
```

### getCountdown

Get broken down countdown from time difference.

```fsharp
open TakinProfit.Solid.Primitives.Date

let diff = 86400000.0  // 1 day in ms
let countdown = getCountdown diff

countdown.days |> printfn "%d"   // 1
countdown.hours |> printfn "%d"  // 0
```

### formatDate

Format a DateTime to ISO string.

```fsharp
open TakinProfit.Solid.Primitives.Date

let date = getDate (DateInit.fromString "2020-01-11")
let formatted = formatDate date
printfn "%s" formatted  // => "2020-01-11"
```

### formatDateRelative

Format relative time from difference.

```fsharp
open TakinProfit.Solid.Primitives.Date

let diff = 3600000.0  // 1 hour in ms
let formatted = formatDateRelative diff
printfn "%s" formatted  // => "1 hour ago"
```

## Helper Functions

### DateHelpers

Convenience functions for creating future dates:

```fsharp
open TakinProfit.Solid.Primitives.Date

// Current timestamp
let now = DateHelpers.now ()

// Future offsets
let inOneHour = DateHelpers.futureHours 1.0
let inOneDay = DateHelpers.futureDays 1.0
let inOneWeek = DateHelpers.futureDays 7.0
```

**Type signatures:**
```fsharp
let now () : DateInit
let futureMs (ms: float) : DateInit
let futureSeconds (seconds: float) : DateInit
let futureMinutes (minutes: float) : DateInit
let futureHours (hours: float) : DateInit
let futureDays (days: float) : DateInit
```

## Real-World Examples

### Relative Time Display

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

let RelativeTime (props: {| timestamp: float |}) =
    let myDate, _ = createDate (DateInit.fromTimestamp props.timestamp)
    let timeago, _ = createTimeAgo myDate TimeAgoOptions.empty

    Html.span () {
        timeago()
    }
```

### Countdown Timer

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

let CountdownTimer (props: {| targetDate: DateTime |}) =
    let countdown, extra = createCountdownFromNow (DateInit.fromDate props.targetDate) 1000.0

    Html.div (class' = "countdown") {
        match countdown.days with
        | Some d when d > 0 ->
            Html.span (class' = "days") {
                sprintf "%d days " d
            }
        | _ -> ()

        Html.span (class' = "time") {
            sprintf "%02d:%02d:%02d"
                (defaultArg countdown.hours 0)
                (defaultArg countdown.minutes 0)
                (defaultArg countdown.seconds 0)
        }
    }
```

### Time Ago Component

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

let TimeAgoComponent (props: {| date: DateTime |}) =
    let options = TimeAgoOptions.withInterval 60000.0  // Update every minute
    let timeago, _ = createTimeAgo (DateInit.fromDate props.date) options

    Html.time (datetime = props.date.ToString("o")) {
        timeago()
    }
```

### Live Clock

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

let LiveClock () =
    let now, _ = createDateNow 1000.0  // Update every second

    Html.div (class' = "clock") {
        now().ToString("HH:mm:ss")
    }
```

### Event Countdown

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

let EventCountdown (props: {| eventDate: DateTime; eventName: string |}) =
    let countdown, extra = createCountdownFromNow (DateInit.fromDate props.eventDate) 1000.0
    let diff, _ = createTimeDifferenceFromNow (DateInit.fromDate props.eventDate)

    Html.div (class' = "event-countdown") {
        Html.h3 () { props.eventName }

        Solid.Show (``when`` = (fun () -> diff() > 0.0)) {
            Html.div (class' = "countdown") {
                match countdown.days with
                | Some d when d > 0 ->
                    Html.div (class' = "days") {
                        sprintf "%d days" d
                    }
                | _ -> ()

                Html.div (class' = "time") {
                    sprintf "%02d:%02d:%02d"
                        (defaultArg countdown.hours 0)
                        (defaultArg countdown.minutes 0)
                        (defaultArg countdown.seconds 0)
                    }
                }
            }
        else {
            Html.div (class' = "event-started") {
                "Event has started!"
            }
        }
    }
```

### Date Range Display

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

let DateRange (props: {| startDate: DateTime; endDate: DateTime |}) =
    let diff, _ = createTimeDifference (DateInit.fromDate props.startDate) (DateInit.fromDate props.endDate)

    let formattedDuration =
        if diff() < HOUR then
            sprintf "%d minutes" (int (diff() / MINUTE))
        elif diff() < DAY then
            sprintf "%d hours" (int (diff() / HOUR))
        elif diff() < WEEK then
            sprintf "%d days" (int (diff() / DAY))
        else
            sprintf "%d weeks" (int (diff() / WEEK))

    Html.div (class' = "date-range") {
        Html.span (class' = "start") {
            props.startDate.ToString("MMM d, yyyy")
        }
        Html.span (class' = "separator") { " - " }
        Html.span (class' = "end") {
            props.endDate.ToString("MMM d, yyyy")
        }
        Html.span (class' = "duration") {
            sprintf "(%s)" formattedDuration
        }
    }
```

### Auto-Refreshing Relative Times

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

let RefreshingRelativeTimes () =
    let posts = Solid.createSignal [|
        { id = 1; content = "Post 1"; timestamp = DateHelpers.futureHours -2.0 }
        { id = 2; content = "Post 2"; timestamp = DateHelpers.futureHours -24.0 }
        { id = 3; content = "Post 3"; timestamp = DateHelpers.futureMinutes -30.0 }
    |]

    Html.div (class' = "posts") {
        Solid.For (each = posts(), children = fun post _ ->
            let timeago, _ = createTimeAgo post.timestamp TimeAgoOptions.withInterval 60000.0

            Html.div (class' = "post") {
                Html.p () { post.content }
                Html.span (class' = "timestamp") {
                    timeago()
                }
            }
        )
    }
```

## API Reference

### Time Constants

| Constant | Value |
|-----------|--------|
| `SECOND` | 1000 ms |
| `MINUTE` | 60000 ms |
| `HOUR` | 3600000 ms |
| `DAY` | 86400000 ms |
| `WEEK` | 604800000 ms |
| `MONTH` | 2592000000 ms |
| `YEAR` | 31536000000 ms |

### Reactive Primitives

| Function | Type Signature |
|----------|---------------|
| `createDate` | `DateInit -> Accessor<DateTime> * (DateInit -> DateTime)` |
| `createDateNow` | `float -> Accessor<DateTime> * (unit -> unit)` |
| `createTimeDifference` | `DateInit -> DateInit -> Accessor<float> * TimeDifferenceExtra` |
| `createTimeDifferenceFromNow` | `DateInit -> Accessor<float> * TimeDifferenceFromNowExtra` |
| `createTimeAgo` | `DateInit -> TimeAgoOptions -> Accessor<string> * TimeAgoExtra` |
| `createCountdown` | `DateInit -> DateInit -> Countdown` |
| `createCountdownFromNow` | `DateInit -> float -> Countdown * CountdownFromNowExtra` |

### Utility Functions

| Function | Type Signature |
|----------|---------------|
| `getDate` | `DateInit -> DateTime` |
| `getTime` | `DateInit -> float` |
| `getDateDifference` | `DateTime -> DateTime -> float` |
| `getCountdown` | `float -> Countdown` |
| `formatDate` | `DateTime -> string` |
| `formatDateRelative` | `float -> string` |

## Demo

https://codesandbox.io/s/solid-date-hjxui?file=/index.tsx

## Acknowledgement

- [VueUse — useTimeAgo](https://vueuse.org/core/usetimeago/)

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
