/// Tests for Solid.js date primitives
module TakinProfit.Solid.Primitives.Date.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date
open TakinProfit.Vitest

// =============================================================================
// Time Constants Tests
// =============================================================================

describe "TimeConstants" (fun () ->

    it "SECOND equals 1000" (fun () ->
        expect(SECOND).toBe 1000.0
    )

    it "MINUTE equals 60000" (fun () ->
        expect(MINUTE).toBe 60000.0
    )

    it "HOUR equals 3600000" (fun () ->
        expect(HOUR).toBe 3600000.0
    )

    it "DAY equals 86400000" (fun () ->
        expect(DAY).toBe 86400000.0
    )

    it "WEEK equals 604800000" (fun () ->
        expect(WEEK).toBe 604800000.0
    )

    it "MONTH is defined" (fun () ->
        expect(MONTH).toBeGreaterThan 0.0
    )

    it "YEAR is defined" (fun () ->
        expect(YEAR).toBeGreaterThan 0.0
    )
)

// =============================================================================
// DateInit Tests
// =============================================================================

describe "DateInit" (fun () ->

    it "fromTimestamp creates DateInit" (fun () ->
        let init = DateInit.fromTimestamp 1641408329089.0
        expect(init).toBeDefined()
    )

    it "fromString creates DateInit" (fun () ->
        let init = DateInit.fromString "2020-01-11"
        expect(init).toBeDefined()
    )
)

// =============================================================================
// TimeAgoOptions Tests
// =============================================================================

describe "TimeAgoOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = TimeAgoOptions.empty
        expect(opts.interval.IsNone).toBe true
        expect(opts.min.IsNone).toBe true
        expect(opts.max.IsNone).toBe true
    )

    it "withInterval creates options" (fun () ->
        let opts = TimeAgoOptions.withInterval 1000.0
        expect(opts.interval.IsSome).toBe true
    )

    it "withRange creates options" (fun () ->
        let opts = TimeAgoOptions.withRange 1000.0 60000.0
        expect(opts.min.IsSome).toBe true
        expect(opts.max.IsSome).toBe true
    )
)

// =============================================================================
// Utility Functions Tests
// =============================================================================

describe "getDate" (fun () ->

    it "returns Date from timestamp" (fun () ->
        let date = getDate (DateInit.fromTimestamp 1641408329089.0)
        expect(date).toBeDefined()
    )

    it "returns Date from string" (fun () ->
        let date = getDate (DateInit.fromString "2020-01-11")
        expect(date).toBeDefined()
    )
)

describe "getTime" (fun () ->

    it "returns timestamp from DateInit" (fun () ->
        let time = getTime (DateInit.fromTimestamp 1641408329089.0)
        expect(time).toBe 1641408329089.0
    )
)

describe "getCountdown" (fun () ->

    it "returns countdown from difference" (fun () ->
        // 1 day + 2 hours + 3 minutes + 4 seconds
        let diff = DAY + (2.0 * HOUR) + (3.0 * MINUTE) + (4.0 * SECOND)
        let countdown = getCountdown diff
        expect(countdown).toBeDefined()
        expect(countdown.days).toBeDefined()
        expect(countdown.hours).toBeDefined()
        expect(countdown.minutes).toBeDefined()
        expect(countdown.seconds).toBeDefined()
    )

    it "calculates correct days" (fun () ->
        let countdown = getCountdown (3.0 * DAY)
        expect(countdown.days.Value).toBe 3
    )

    it "calculates correct hours" (fun () ->
        let countdown = getCountdown (5.0 * HOUR)
        expect(countdown.hours.Value).toBe 5
    )
)

describe "formatDate" (fun () ->

    it "formats date to ISO string" (fun () ->
        let date = getDate (DateInit.fromString "2020-01-11")
        let formatted = formatDate date
        expect(formatted).toContain "2020"
    )
)

describe "formatDateRelative" (fun () ->

    it "formats past time" (fun () ->
        let formatted = formatDateRelative (-60000.0) // 1 minute ago
        expect(formatted).toBeDefined()
    )

    it "formats future time" (fun () ->
        let formatted = formatDateRelative 60000.0 // in 1 minute
        expect(formatted).toBeDefined()
    )
)

// =============================================================================
// createDate Tests
// =============================================================================

describe "createDate" (fun () ->

    it "returns date accessor and setter" (fun () ->
        Solid.createRoot (fun _ ->
            let date, setDate = createDate (DateInit.fromTimestamp 1641408329089.0)
            expect(date).toBeDefined()
            expect(setDate).toBeDefined()
        )
    )

    it "accessor returns Date" (fun () ->
        Solid.createRoot (fun _ ->
            let date, _ = createDate (DateInit.fromTimestamp 1641408329089.0)
            let d = date()
            expect(d).toBeDefined()
        )
    )
)

// =============================================================================
// createDateNow Tests
// =============================================================================

describe "createDateNow" (fun () ->

    it "returns now accessor and update function" (fun () ->
        Solid.createRoot (fun _ ->
            let now, update = createDateNow 1000.0
            expect(now).toBeDefined()
            expect(update).toBeDefined()
        )
    )

    it "accessor returns current Date" (fun () ->
        Solid.createRoot (fun _ ->
            let now, _ = createDateNow 1000.0
            let d = now()
            expect(d).toBeDefined()
        )
    )
)

describe "createDateNowDefault" (fun () ->

    it "works with default interval" (fun () ->
        Solid.createRoot (fun _ ->
            let now, update = createDateNowDefault()
            expect(now).toBeDefined()
            expect(update).toBeDefined()
        )
    )
)

// =============================================================================
// createTimeDifference Tests
// =============================================================================

describe "createTimeDifference" (fun () ->

    it "returns difference and extra" (fun () ->
        Solid.createRoot (fun _ ->
            let diff, extra = createTimeDifference (DateInit.fromString "2020-01-01") (DateInit.fromString "2020-01-02")
            expect(diff).toBeDefined()
            expect(extra).toBeDefined()
        )
    )

    it "calculates positive difference" (fun () ->
        Solid.createRoot (fun _ ->
            let diff, _ = createTimeDifference (DateInit.fromString "2020-01-01") (DateInit.fromString "2020-01-02")
            // 1 day difference
            expect(diff()).toBeGreaterThan 0.0
        )
    )
)

// =============================================================================
// createTimeDifferenceFromNow Tests
// =============================================================================

describe "createTimeDifferenceFromNow" (fun () ->

    it "returns difference and extra" (fun () ->
        Solid.createRoot (fun _ ->
            let futureDate = DateInit.fromTimestamp (float (System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) + 60000.0)
            let diff, extra = createTimeDifferenceFromNow futureDate
            expect(diff).toBeDefined()
            expect(extra).toBeDefined()
            expect(extra.now).toBeDefined()
            expect(extra.target).toBeDefined()
            expect(extra.update).toBeDefined()
        )
    )
)

// =============================================================================
// createTimeAgo Tests
// =============================================================================

describe "createTimeAgo" (fun () ->

    it "returns timeago string and extra" (fun () ->
        Solid.createRoot (fun _ ->
            let pastDate = DateInit.fromTimestamp (float (System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) - 3600000.0) // 1 hour ago
            let timeago, extra = createTimeAgo pastDate TimeAgoOptions.empty
            expect(timeago).toBeDefined()
            expect(extra).toBeDefined()
        )
    )

    it "formats relative time" (fun () ->
        Solid.createRoot (fun _ ->
            let pastDate = DateInit.fromTimestamp (float (System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) - 3600000.0)
            let timeago, _ = createTimeAgo pastDate TimeAgoOptions.empty
            let result = timeago()
            expect(result).toBeDefined()
        )
    )
)

describe "createTimeAgoDefault" (fun () ->

    it "works with default options" (fun () ->
        Solid.createRoot (fun _ ->
            let pastDate = DateInit.fromTimestamp (float (System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) - 60000.0)
            let timeago, extra = createTimeAgoDefault pastDate
            expect(timeago).toBeDefined()
            expect(extra).toBeDefined()
        )
    )
)

// =============================================================================
// createCountdown Tests
// =============================================================================

describe "createCountdown" (fun () ->

    it "returns countdown store" (fun () ->
        Solid.createRoot (fun _ ->
            let countdown = createCountdown (DateInit.fromString "2020-01-01") (DateInit.fromString "2020-01-02")
            expect(countdown).toBeDefined()
        )
    )

    it "countdown has time properties" (fun () ->
        Solid.createRoot (fun _ ->
            let countdown = createCountdown (DateInit.fromString "2020-01-01") (DateInit.fromString "2020-01-02")
            expect(countdown.days).toBeDefined()
            expect(countdown.hours).toBeDefined()
            expect(countdown.minutes).toBeDefined()
            expect(countdown.seconds).toBeDefined()
        )
    )
)

// =============================================================================
// createCountdownFromNow Tests
// =============================================================================

describe "createCountdownFromNow" (fun () ->

    it "returns countdown and extra" (fun () ->
        Solid.createRoot (fun _ ->
            let futureDate = DateInit.fromTimestamp (float (System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) + 86400000.0)
            let countdown, extra = createCountdownFromNow futureDate 1000.0
            expect(countdown).toBeDefined()
            expect(extra).toBeDefined()
        )
    )
)

describe "createCountdownFromNowDefault" (fun () ->

    it "works with default interval" (fun () ->
        Solid.createRoot (fun _ ->
            let futureDate = DateInit.fromTimestamp (float (System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) + 86400000.0)
            let countdown, extra = createCountdownFromNowDefault futureDate
            expect(countdown).toBeDefined()
            expect(extra).toBeDefined()
        )
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "DateHelpers" (fun () ->

    it "now creates current DateInit" (fun () ->
        let n = now()
        expect(n).toBeDefined()
    )

    it "futureSeconds creates future DateInit" (fun () ->
        let future = futureSeconds 60.0
        expect(future).toBeDefined()
    )

    it "futureMinutes creates future DateInit" (fun () ->
        let future = futureMinutes 5.0
        expect(future).toBeDefined()
    )

    it "futureHours creates future DateInit" (fun () ->
        let future = futureHours 2.0
        expect(future).toBeDefined()
    )

    it "futureDays creates future DateInit" (fun () ->
        let future = futureDays 7.0
        expect(future).toBeDefined()
    )
)
