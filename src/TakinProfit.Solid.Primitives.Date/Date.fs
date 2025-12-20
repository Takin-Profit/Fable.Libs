/// Solid.js date primitives for reactive date handling
///
/// Bindings for @solid-primitives/date
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/date
namespace TakinProfit.Solid.Primitives.Date

open System
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Time Constants (milliseconds)
// =============================================================================

[<AutoOpen>]
module TimeConstants =
    /// One second in milliseconds
    [<Import("SECOND", "@solid-primitives/date")>]
    let SECOND: float = jsNative

    /// One minute in milliseconds
    [<Import("MINUTE", "@solid-primitives/date")>]
    let MINUTE: float = jsNative

    /// One hour in milliseconds
    [<Import("HOUR", "@solid-primitives/date")>]
    let HOUR: float = jsNative

    /// One day in milliseconds
    [<Import("DAY", "@solid-primitives/date")>]
    let DAY: float = jsNative

    /// One week in milliseconds
    [<Import("WEEK", "@solid-primitives/date")>]
    let WEEK: float = jsNative

    /// One month in milliseconds (30 days)
    [<Import("MONTH", "@solid-primitives/date")>]
    let MONTH: float = jsNative

    /// One year in milliseconds (365 days)
    [<Import("YEAR", "@solid-primitives/date")>]
    let YEAR: float = jsNative

// =============================================================================
// Type Definitions
// =============================================================================

/// Input type for date functions: timestamp number, date string, or Date instance
type DateInit = U3<float, string, DateTime>

module DateInit =
    /// Create from timestamp (milliseconds since epoch)
    let inline fromTimestamp (ts: float) : DateInit = U3.Case1 ts
    /// Create from date string
    let inline fromString (s: string) : DateInit = U3.Case2 s
    /// Create from DateTime
    let inline fromDate (d: DateTime) : DateInit = U3.Case3 d

/// Countdown object with broken-down time remaining
[<AllowNullLiteral>]
type Countdown =
    abstract days: int option with get
    abstract hours: int option with get
    abstract minutes: int option with get
    abstract seconds: int option with get
    abstract milliseconds: int option with get

/// Message formatter for relative time formatting
type MessageFormatter = float -> bool -> string

/// Relative time formatter function
type RelativeFormatter = DateTime -> DateTime -> float -> string

/// Function to get update interval based on difference
type GetUpdateInterval = float -> U2<float, bool>

/// Options for createTimeAgo
type TimeAgoOptions =
    { /// Interval to update (ms), or function, or false to disable
      interval: U2<float, GetUpdateInterval> option
      /// Minimum diff (ms) to display "just now" (default: 60000)
      min: float option
      /// Maximum diff (ms) to display full date instead of relative
      max: float option
      /// Custom messages for formatting
      messages: obj option
      /// Formatter for full date display
      dateFormatter: (DateTime -> string) option
      /// Relative time formatter
      relativeFormatter: RelativeFormatter option }

module TimeAgoOptions =
    /// Default options
    let empty : TimeAgoOptions =
        { interval = None
          min = None
          max = None
          messages = None
          dateFormatter = None
          relativeFormatter = None }

    /// Create options with custom interval
    let withInterval (interval: float) : TimeAgoOptions =
        { empty with interval = Some (U2.Case1 interval) }

    /// Create options with custom min/max
    let withRange (min: float) (max: float) : TimeAgoOptions =
        { empty with min = Some min; max = Some max }

// =============================================================================
// Utility Functions (Non-Reactive)
// =============================================================================

[<AutoOpen>]
module DateUtils =

    /// Get Date instance from DateInit
    [<Import("getDate", "@solid-primitives/date")>]
    let getDate (init: DateInit) : DateTime = jsNative

    /// Get timestamp from DateInit
    [<Import("getTime", "@solid-primitives/date")>]
    let getTime (init: DateInit) : float = jsNative

    /// Get the time difference between two dates (ms)
    [<Import("getDateDifference", "@solid-primitives/date")>]
    let getDateDifference (from: DateTime) (to': DateTime) : float = jsNative

    /// Get broken down countdown from time difference (ms)
    [<Import("getCountdown", "@solid-primitives/date")>]
    let getCountdown (difference: float) : Countdown = jsNative

    /// Format a Date to ISO string (YYYY-MM-DD)
    [<Import("formatDate", "@solid-primitives/date")>]
    let formatDate (date: DateTime) : string = jsNative

    /// Format relative time from difference
    [<Import("formatDateRelative", "@solid-primitives/date")>]
    let formatDateRelative (difference: float) : string = jsNative

    /// Format relative time with custom messages
    [<Import("formatDateRelative", "@solid-primitives/date")>]
    let formatDateRelativeWithMessages (difference: float) (messages: obj) : string = jsNative

// =============================================================================
// createDate
// =============================================================================

[<AutoOpen>]
module CreateDate =

    /// Creates a reactive Date signal
    ///
    /// @param init - Initial date value (timestamp, string, or Date)
    /// @returns Tuple of (date accessor, setter function)
    ///
    /// Usage:
    ///   let date, setDate = createDate (DateInit.fromTimestamp 1641408329089.0)
    ///   date() // => Date
    ///   setDate (DateInit.fromString "2020 1 11")
    [<Import("createDate", "@solid-primitives/date")>]
    let createDate (init: DateInit) : Accessor<DateTime> * (DateInit -> DateTime) = jsNative

    /// createDate with reactive initial value
    [<Import("createDate", "@solid-primitives/date")>]
    let createDateAccessor (init: Accessor<DateInit>) : Accessor<DateTime> * (DateInit -> DateTime) = jsNative

// =============================================================================
// createDateNow
// =============================================================================

[<AutoOpen>]
module CreateDateNow =

    /// Creates an autoupdating reactive Date representing "now"
    ///
    /// @param interval - Update interval in ms (default: 30000). Pass false to disable.
    /// @returns Tuple of (now accessor, manual update function)
    ///
    /// Usage:
    ///   let now, update = createDateNow 1000.0  // updates every second
    ///   now() // => current Date
    ///   update() // manual update
    [<Import("createDateNow", "@solid-primitives/date")>]
    let createDateNow (interval: float) : Accessor<DateTime> * (unit -> unit) = jsNative

    /// createDateNow with default interval (30 seconds)
    [<Import("createDateNow", "@solid-primitives/date")>]
    let createDateNowDefault () : Accessor<DateTime> * (unit -> unit) = jsNative

    /// createDateNow with reactive interval
    [<Import("createDateNow", "@solid-primitives/date")>]
    let createDateNowAccessor (interval: Accessor<U2<float, bool>>) : Accessor<DateTime> * (unit -> unit) = jsNative

// =============================================================================
// createTimeDifference
// =============================================================================

/// Extra data returned by createTimeDifference
[<AllowNullLiteral>]
type TimeDifferenceExtra =
    abstract from: Accessor<DateTime> with get
    abstract to': Accessor<DateTime> with get

[<AutoOpen>]
module CreateTimeDifference =

    /// Provides a reactive time difference (in ms) signal
    ///
    /// @param from - Start date (can be reactive)
    /// @param to' - End date (can be reactive)
    /// @returns Tuple of (difference accessor, extra { from, to })
    ///
    /// Usage:
    ///   let diff, extra = createTimeDifference (DateInit.fromString "2020 1 11") target
    ///   diff() // => number (milliseconds)
    ///   extra.from() // => Date
    ///   extra.to'() // => Date
    [<Import("createTimeDifference", "@solid-primitives/date")>]
    let createTimeDifference (from: DateInit) (to': DateInit) : Accessor<float> * TimeDifferenceExtra = jsNative

    /// createTimeDifference with accessor arguments
    [<Import("createTimeDifference", "@solid-primitives/date")>]
    let createTimeDifferenceAccessor (from: Accessor<DateInit>) (to': Accessor<DateInit>) : Accessor<float> * TimeDifferenceExtra = jsNative

// =============================================================================
// createTimeDifferenceFromNow
// =============================================================================

/// Extra data returned by createTimeDifferenceFromNow
[<AllowNullLiteral>]
type TimeDifferenceFromNowExtra =
    abstract now: Accessor<DateTime> with get
    abstract target: Accessor<DateTime> with get
    abstract update: unit -> unit with get

[<AutoOpen>]
module CreateTimeDifferenceFromNow =

    /// Provides an autoupdating, reactive time difference from now
    ///
    /// @param to' - Target date (can be reactive)
    /// @param updateInterval - Update interval (number, function, or false)
    /// @returns Tuple of (difference accessor, extra { now, target, update })
    [<Import("createTimeDifferenceFromNow", "@solid-primitives/date")>]
    let createTimeDifferenceFromNow (to': DateInit) : Accessor<float> * TimeDifferenceFromNowExtra = jsNative

    /// createTimeDifferenceFromNow with custom interval
    [<Import("createTimeDifferenceFromNow", "@solid-primitives/date")>]
    let createTimeDifferenceFromNowWithInterval (to': DateInit) (updateInterval: float) : Accessor<float> * TimeDifferenceFromNowExtra = jsNative

    /// createTimeDifferenceFromNow with accessor
    [<Import("createTimeDifferenceFromNow", "@solid-primitives/date")>]
    let createTimeDifferenceFromNowAccessor (to': Accessor<DateInit>) : Accessor<float> * TimeDifferenceFromNowExtra = jsNative

// =============================================================================
// createTimeAgo
// =============================================================================

/// Extra data returned by createTimeAgo
[<AllowNullLiteral>]
type TimeAgoExtra =
    abstract now: Accessor<DateTime> with get
    abstract target: Accessor<DateTime> with get
    abstract update: unit -> unit with get
    abstract difference: Accessor<float> with get

[<AutoOpen>]
module CreateTimeAgo =

    /// Provides a reactive, formatted date difference in relation to now
    ///
    /// @param to' - Target date (can be reactive)
    /// @param options - Formatting and update options
    /// @returns Tuple of (timeago string accessor, extra data)
    ///
    /// Usage:
    ///   let myDate, _ = createDate (DateInit.fromString "Jun 28, 2021")
    ///   let timeago, extra = createTimeAgo myDate TimeAgoOptions.empty
    ///   timeago() // => "5 months ago"
    [<Import("createTimeAgo", "@solid-primitives/date")>]
    let createTimeAgo (to': DateInit) (options: TimeAgoOptions) : Accessor<string> * TimeAgoExtra = jsNative

    /// createTimeAgo with default options
    [<Import("createTimeAgo", "@solid-primitives/date")>]
    let createTimeAgoDefault (to': DateInit) : Accessor<string> * TimeAgoExtra = jsNative

    /// createTimeAgo with accessor
    [<Import("createTimeAgo", "@solid-primitives/date")>]
    let createTimeAgoAccessor (to': Accessor<DateInit>) (options: TimeAgoOptions) : Accessor<string> * TimeAgoExtra = jsNative

// =============================================================================
// createCountdown
// =============================================================================

[<AutoOpen>]
module CreateCountdown =

    /// Provides a reactive broken down time remaining Store
    ///
    /// @param from - Start date
    /// @param to' - End date
    /// @returns Countdown store with days, hours, minutes, seconds, milliseconds
    ///
    /// Usage:
    ///   let countdown = createCountdown (DateInit.fromString "2020 1 11") target
    ///   countdown.minutes // => 5
    ///   countdown.hours   // => 1
    ///   countdown.seconds // => 48
    [<Import("createCountdown", "@solid-primitives/date")>]
    let createCountdown (from: DateInit) (to': DateInit) : Countdown = jsNative

    /// createCountdown from a difference accessor
    [<Import("createCountdown", "@solid-primitives/date")>]
    let createCountdownFromDiff (difference: Accessor<float>) : Countdown = jsNative

// =============================================================================
// createCountdownFromNow
// =============================================================================

/// Extra data returned by createCountdownFromNow
[<AllowNullLiteral>]
type CountdownFromNowExtra =
    abstract now: Accessor<DateTime> with get
    abstract target: Accessor<DateTime> with get
    abstract update: unit -> unit with get

[<AutoOpen>]
module CreateCountdownFromNow =

    /// Provides an autoupdating countdown from now
    ///
    /// @param to' - Target date
    /// @param updateInterval - Update interval (default: 1000ms)
    /// @returns Tuple of (countdown store, extra data)
    ///
    /// Usage:
    ///   let countdown, extra = createCountdownFromNow target 1000.0
    ///   countdown.minutes // => 5
    ///   countdown.hours   // => 1
    [<Import("createCountdownFromNow", "@solid-primitives/date")>]
    let createCountdownFromNow (to': DateInit) (updateInterval: float) : Countdown * CountdownFromNowExtra = jsNative

    /// createCountdownFromNow with default interval (1 second)
    [<Import("createCountdownFromNow", "@solid-primitives/date")>]
    let createCountdownFromNowDefault (to': DateInit) : Countdown * CountdownFromNowExtra = jsNative

    /// createCountdownFromNow with accessor
    [<Import("createCountdownFromNow", "@solid-primitives/date")>]
    let createCountdownFromNowAccessor (to': Accessor<DateInit>) (updateInterval: float) : Countdown * CountdownFromNowExtra = jsNative

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module DateHelpers =

    /// Create a DateInit from current timestamp
    let inline now () : DateInit =
        DateInit.fromTimestamp (float (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()))

    /// Create a DateInit from a future offset (in milliseconds)
    let inline futureMs (ms: float) : DateInit =
        DateInit.fromTimestamp (float (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) + ms)

    /// Create a DateInit for a time in the future (seconds)
    let inline futureSeconds (seconds: float) : DateInit =
        futureMs (seconds * 1000.0)

    /// Create a DateInit for a time in the future (minutes)
    let inline futureMinutes (minutes: float) : DateInit =
        futureMs (minutes * 60000.0)

    /// Create a DateInit for a time in the future (hours)
    let inline futureHours (hours: float) : DateInit =
        futureMs (hours * 3600000.0)

    /// Create a DateInit for a time in the future (days)
    let inline futureDays (days: float) : DateInit =
        futureMs (days * 86400000.0)
