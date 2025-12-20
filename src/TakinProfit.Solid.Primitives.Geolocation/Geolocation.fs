/// Solid.js Geolocation API primitives - query and watch location data
///
/// Bindings for @solid-primitives/geolocation
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/geolocation
namespace TakinProfit.Solid.Primitives.Geolocation

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// GeolocationCoordinates - same as browser's GeolocationCoordinates
// =============================================================================

/// Geographic coordinates returned by the Geolocation API
[<AllowNullLiteral>]
type GeolocationCoordinates =
    /// Accuracy of the latitude and longitude in meters
    abstract accuracy: float with get
    /// Altitude in meters above sea level (null if not available)
    abstract altitude: float option with get
    /// Accuracy of the altitude in meters (null if not available)
    abstract altitudeAccuracy: float option with get
    /// Direction of travel in degrees (0 = north, 90 = east, etc.)
    abstract heading: float option with get
    /// Latitude in decimal degrees
    abstract latitude: float with get
    /// Longitude in decimal degrees
    abstract longitude: float with get
    /// Speed in meters per second (null if not available)
    abstract speed: float option with get

// =============================================================================
// GeolocationPositionError - same as browser's GeolocationPositionError
// =============================================================================

/// Error codes for geolocation failures
[<RequireQualifiedAccess>]
type GeolocationErrorCode =
    | PermissionDenied = 1
    | PositionUnavailable = 2
    | Timeout = 3

/// Error returned when geolocation fails
[<AllowNullLiteral>]
type GeolocationPositionError =
    /// Error code
    abstract code: int with get
    /// Error message
    abstract message: string with get

// =============================================================================
// PositionOptions - configuration for geolocation requests
// =============================================================================

/// Options for geolocation requests
type PositionOptions =
    { /// Enable high accuracy mode (may use more battery)
      enableHighAccuracy: bool option
      /// Maximum age of cached position in milliseconds
      maximumAge: int option
      /// Timeout in milliseconds (Number.POSITIVE_INFINITY for no timeout)
      timeout: float option }

module PositionOptions =
    /// Default options
    let defaults: PositionOptions =
        { enableHighAccuracy = Some false
          maximumAge = Some 0
          timeout = None }

    /// High accuracy options
    let highAccuracy: PositionOptions =
        { enableHighAccuracy = Some true
          maximumAge = Some 0
          timeout = None }

    /// Low power options (cache longer, lower accuracy)
    let lowPower: PositionOptions =
        { enableHighAccuracy = Some false
          maximumAge = Some 60000
          timeout = Some 10000.0 }

    /// Convert to JS object
    let toJsObj (opts: PositionOptions) : obj =
        createObj [
            if opts.enableHighAccuracy.IsSome then "enableHighAccuracy" ==> opts.enableHighAccuracy.Value
            if opts.maximumAge.IsSome then "maximumAge" ==> opts.maximumAge.Value
            if opts.timeout.IsSome then "timeout" ==> opts.timeout.Value
        ]

// =============================================================================
// GeolocationWatcherResult - return type from createGeolocationWatcher
// =============================================================================

/// Result from createGeolocationWatcher with reactive location and error
[<AllowNullLiteral>]
type GeolocationWatcherResult =
    /// Current location (null if not available)
    abstract location: GeolocationCoordinates with get
    /// Current error (null if no error)
    abstract error: GeolocationPositionError with get

// =============================================================================
// createGeolocation - one-time location fetch as resource
// =============================================================================

[<AutoOpen>]
module GeolocationPrimitives =

    [<Import("createGeolocation", "@solid-primitives/geolocation")>]
    let private createGeolocationJs
        (options: obj option)
        : Resource<GeolocationCoordinates option> * (unit -> unit) = jsNative

    [<Import("createGeolocationWatcher", "@solid-primitives/geolocation")>]
    let private createGeolocationWatcherJs
        (enabled: unit -> bool)
        (options: obj option)
        : GeolocationWatcherResult = jsNative

    /// Create a geolocation resource for one-time location fetch.
    /// Returns a Resource that loads the current position.
    ///
    /// @returns (location: Resource<GeolocationCoordinates option>, refetch: unit -> unit)
    ///
    /// Usage:
    ///   let location, refetch = createGeolocation()
    ///   // location() returns the coordinates
    ///   // refetch() to get updated position
    let createGeolocation () : Resource<GeolocationCoordinates option> * (unit -> unit) =
        createGeolocationJs None

    /// Create a geolocation resource with options.
    ///
    /// @param options - PositionOptions for accuracy, caching, timeout
    let createGeolocationWithOptions
        (options: PositionOptions)
        : Resource<GeolocationCoordinates option> * (unit -> unit) =
        createGeolocationJs (Some (PositionOptions.toJsObj options))

    /// Create a geolocation watcher for real-time location updates.
    /// Returns a reactive object with location and error properties.
    ///
    /// @param enabled - Accessor returning whether watching is enabled
    /// @returns { location: GeolocationCoordinates | null, error: GeolocationPositionError | null }
    ///
    /// Usage:
    ///   let watcher = createGeolocationWatcher (fun () -> true)
    ///   createEffect (fun () ->
    ///       match watcher.location with
    ///       | Some coords -> printfn "Lat: %f, Lon: %f" coords.latitude coords.longitude
    ///       | None -> ()
    ///   )
    let createGeolocationWatcher
        (enabled: unit -> bool)
        : GeolocationWatcherResult =
        createGeolocationWatcherJs enabled None

    /// Create a geolocation watcher with options.
    ///
    /// @param enabled - Accessor returning whether watching is enabled
    /// @param options - PositionOptions for accuracy, caching, timeout
    let createGeolocationWatcherWithOptions
        (enabled: unit -> bool)
        (options: PositionOptions)
        : GeolocationWatcherResult =
        createGeolocationWatcherJs enabled (Some (PositionOptions.toJsObj options))

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module GeolocationHelpers =

    /// Check if geolocation is supported in the current environment
    let isGeolocationSupported () : bool =
        emitJsExpr () "typeof navigator !== 'undefined' && 'geolocation' in navigator"

    /// Get distance between two coordinates in meters (Haversine formula)
    let getDistance
        (lat1: float) (lon1: float)
        (lat2: float) (lon2: float)
        : float =
        let r = 6371000.0 // Earth's radius in meters
        let dLat = (lat2 - lat1) * System.Math.PI / 180.0
        let dLon = (lon2 - lon1) * System.Math.PI / 180.0
        let a =
            System.Math.Sin(dLat / 2.0) * System.Math.Sin(dLat / 2.0) +
            System.Math.Cos(lat1 * System.Math.PI / 180.0) * System.Math.Cos(lat2 * System.Math.PI / 180.0) *
            System.Math.Sin(dLon / 2.0) * System.Math.Sin(dLon / 2.0)
        let c = 2.0 * System.Math.Atan2(System.Math.Sqrt(a), System.Math.Sqrt(1.0 - a))
        r * c

    /// Get distance between two GeolocationCoordinates in meters
    let getDistanceBetween
        (coords1: GeolocationCoordinates)
        (coords2: GeolocationCoordinates)
        : float =
        getDistance coords1.latitude coords1.longitude coords2.latitude coords2.longitude

    /// Check if an error is a permission denied error
    let isPermissionDenied (error: GeolocationPositionError) : bool =
        error.code = int GeolocationErrorCode.PermissionDenied

    /// Check if an error is a position unavailable error
    let isPositionUnavailable (error: GeolocationPositionError) : bool =
        error.code = int GeolocationErrorCode.PositionUnavailable

    /// Check if an error is a timeout error
    let isTimeoutError (error: GeolocationPositionError) : bool =
        error.code = int GeolocationErrorCode.Timeout

    /// Format coordinates as a string "lat, lon"
    let formatCoordinates (coords: GeolocationCoordinates) : string =
        sprintf "%.6f, %.6f" coords.latitude coords.longitude

    /// Create a Google Maps URL for coordinates
    let googleMapsUrl (coords: GeolocationCoordinates) : string =
        sprintf "https://www.google.com/maps?q=%f,%f" coords.latitude coords.longitude

    /// Create an OpenStreetMap URL for coordinates
    let openStreetMapUrl (coords: GeolocationCoordinates) : string =
        sprintf "https://www.openstreetmap.org/?mlat=%f&mlon=%f&zoom=15" coords.latitude coords.longitude
