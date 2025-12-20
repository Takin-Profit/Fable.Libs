/// Tests for Solid.js Geolocation primitives
module TakinProfit.Solid.Primitives.Geolocation.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Geolocation
open TakinProfit.Vitest

// =============================================================================
// PositionOptions Tests
// =============================================================================

describe "PositionOptions" (fun () ->

    it "defaults has correct values" (fun () ->
        let opts = PositionOptions.defaults
        expect(opts.enableHighAccuracy).toBe (Some false)
        expect(opts.maximumAge).toBe (Some 0)
    )

    it "highAccuracy enables high accuracy" (fun () ->
        let opts = PositionOptions.highAccuracy
        expect(opts.enableHighAccuracy).toBe (Some true)
    )

    it "lowPower uses caching" (fun () ->
        let opts = PositionOptions.lowPower
        expect(opts.enableHighAccuracy).toBe (Some false)
        expect(opts.maximumAge).toBe (Some 60000)
    )

    it "toJsObj converts to JavaScript object" (fun () ->
        let opts = PositionOptions.highAccuracy
        let jsObj = PositionOptions.toJsObj opts
        expect(jsObj?enableHighAccuracy).toBe true
    )
)

// =============================================================================
// GeolocationErrorCode Tests
// =============================================================================

describe "GeolocationErrorCode" (fun () ->

    it "PermissionDenied is 1" (fun () ->
        expect(int GeolocationErrorCode.PermissionDenied).toBe 1
    )

    it "PositionUnavailable is 2" (fun () ->
        expect(int GeolocationErrorCode.PositionUnavailable).toBe 2
    )

    it "Timeout is 3" (fun () ->
        expect(int GeolocationErrorCode.Timeout).toBe 3
    )
)

// =============================================================================
// createGeolocation Tests
// =============================================================================

describe "createGeolocation" (fun () ->

    it "is defined" (fun () ->
        expect(createGeolocation).toBeDefined()
    )

    it "createGeolocationWithOptions is defined" (fun () ->
        expect(createGeolocationWithOptions).toBeDefined()
    )
)

// =============================================================================
// createGeolocationWatcher Tests
// =============================================================================

describe "createGeolocationWatcher" (fun () ->

    it "is defined" (fun () ->
        expect(createGeolocationWatcher).toBeDefined()
    )

    it "createGeolocationWatcherWithOptions is defined" (fun () ->
        expect(createGeolocationWatcherWithOptions).toBeDefined()
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "GeolocationHelpers" (fun () ->

    it "isGeolocationSupported is defined" (fun () ->
        expect(isGeolocationSupported).toBeDefined()
    )

    it "getDistance is defined" (fun () ->
        expect(getDistance).toBeDefined()
    )

    it "getDistanceBetween is defined" (fun () ->
        expect(getDistanceBetween).toBeDefined()
    )

    it "isPermissionDenied is defined" (fun () ->
        expect(isPermissionDenied).toBeDefined()
    )

    it "isPositionUnavailable is defined" (fun () ->
        expect(isPositionUnavailable).toBeDefined()
    )

    it "isTimeoutError is defined" (fun () ->
        expect(isTimeoutError).toBeDefined()
    )

    it "formatCoordinates is defined" (fun () ->
        expect(formatCoordinates).toBeDefined()
    )

    it "googleMapsUrl is defined" (fun () ->
        expect(googleMapsUrl).toBeDefined()
    )

    it "openStreetMapUrl is defined" (fun () ->
        expect(openStreetMapUrl).toBeDefined()
    )

    it "isGeolocationSupported returns boolean" (fun () ->
        let result = isGeolocationSupported()
        expect(result = true || result = false).toBe true
    )

    it "getDistance calculates distance correctly" (fun () ->
        // New York to Los Angeles (approximately)
        let nyLat = 40.7128
        let nyLon = -74.0060
        let laLat = 34.0522
        let laLon = -118.2437
        let distance = getDistance nyLat nyLon laLat laLon
        // Should be approximately 3935 km
        expect(distance > 3900000.0).toBe true
        expect(distance < 4000000.0).toBe true
    )

    it "getDistance returns 0 for same point" (fun () ->
        let distance = getDistance 40.0 -74.0 40.0 -74.0
        expect(distance).toBe 0.0
    )
)
