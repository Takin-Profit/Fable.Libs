<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Geolocation" alt="Solid Primitives Geolocation">
</p>

# @solid-primitives/geolocation

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/geolocation?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/geolocation)
[![size](https://img.shields.io/npm/v/@solid-primitives/geolocation?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/geolocation)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Primitives to query and watch geolocation information from within browser.

- [`createGeolocation`](#creategeolocation) - One-time geolocation fetch as a resource
- [`createGeolocationWatcher`](#creategeolocationwatcher) - Reactive geolocation watcher for real-time updates
- [`isGeolocationSupported`](#isgeolocationsupported) - Check if geolocation API is available
- [`getDistance`](#getdistance) - Calculate distance between coordinates
- [`getDistanceBetween`](#getdistancebetween) - Calculate distance between two coordinate objects

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Geolocation
femto --resolve
```

## Types

### GeolocationCoordinates

Geographic coordinates returned by the Geolocation API.

```fsharp
type GeolocationCoordinates =
    abstract accuracy: float with get
    abstract altitude: float option with get
    abstract altitudeAccuracy: float option with get
    abstract heading: float option with get
    abstract latitude: float with get
    abstract longitude: float with get
    abstract speed: float option with get
```

### GeolocationErrorCode

Error codes for geolocation failures.

```fsharp
[<RequireQualifiedAccess>]
type GeolocationErrorCode =
    | PermissionDenied = 1
    | PositionUnavailable = 2
    | Timeout = 3
```

### GeolocationPositionError

Error returned when geolocation fails.

```fsharp
type GeolocationPositionError =
    abstract code: int with get
    abstract message: string with get
```

### PositionOptions

Options for geolocation requests.

```fsharp
type PositionOptions = {
    enableHighAccuracy: bool option
    maximumAge: int option
    timeout: float option
}
```

Helper module:

```fsharp
module PositionOptions =
    let defaults: PositionOptions
    let highAccuracy: PositionOptions
    let lowPower: PositionOptions
    let toJsObj (opts: PositionOptions) : obj
```

### GeolocationWatcherResult

Result from createGeolocationWatcher.

```fsharp
type GeolocationWatcherResult =
    abstract location: GeolocationCoordinates with get
    abstract error: GeolocationPositionError with get
```

## API

### createGeolocation

Create a geolocation resource for one-time location fetch.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Geolocation

let location, refetch = createGeolocation()

Solid.createEffect (fun () ->
    match location.state with
    | ResourceState.Ready ->
        match location.latest with
        | Some coords ->
            printfn "Lat: %f, Lon: %f" coords.latitude coords.longitude
        | None -> ()
    | ResourceState.Loading -> printfn "Getting location..."
    | ResourceState.Error -> printfn "Error: %A" location.error
)

// Refetch location
refetch()
```

With options:

```fsharp
let location, refetch = createGeolocationWithOptions PositionOptions.defaults
let location, refetch = createGeolocationWithOptions PositionOptions.highAccuracy
let location, refetch = createGeolocationWithOptions PositionOptions.lowPower
```

**Type signatures:**
```fsharp
let createGeolocation () : Resource<GeolocationCoordinates option> * (unit -> unit)
let createGeolocationWithOptions (options: PositionOptions) : Resource<GeolocationCoordinates option> * (unit -> unit)
```

### createGeolocationWatcher

Create a geolocation watcher for real-time location updates.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Geolocation

let watching, setWatching = Solid.createSignal true
let watcher = createGeolocationWatcher (fun () -> watching())

Solid.createEffect (fun () ->
    match watcher.location with
    | Some coords ->
        printfn "Lat: %f, Lon: %f" coords.latitude coords.longitude
    | None -> ()

    match watcher.error with
    | Some error ->
        printfn "Error: %s" error.message
    | None -> ()
)
```

With options:

```fsharp
let watching, setWatching = Solid.createSignal true
let watcher = createGeolocationWatcherWithOptions (fun () -> watching()) PositionOptions.highAccuracy
```

**Type signatures:**
```fsharp
let createGeolocationWatcher (enabled: unit -> bool) : GeolocationWatcherResult
let createGeolocationWatcherWithOptions (enabled: unit -> bool) (options: PositionOptions) : GeolocationWatcherResult
```

## Helper Functions

### Support Check

Check if geolocation is supported in the current environment.

```fsharp
if isGeolocationSupported() then
    printfn "Geolocation is available!"
else
    printfn "Geolocation is not available."
```

### Distance Calculation

Calculate distance between two coordinates using the Haversine formula.

```fsharp
let distance = getDistance 40.7128 -74.0060 34.0522 -118.2437
printfn "Distance: %.2f meters" distance
```

Between two coordinate objects:

```fsharp
let coords1 = watcher.location
let coords2 = anotherLocation

let distance = getDistanceBetween coords1 coords2
printfn "Distance: %.2f meters" distance
```

### Error Type Checks

Check what type of error occurred.

```fsharp
if isPermissionDenied error then
    printfn "Permission denied!"
elif isPositionUnavailable error then
    printfn "Position unavailable!"
elif isTimeoutError error then
    printfn "Request timed out!"
```

### Formatting

Format coordinates as a string.

```fsharp
let coords = watcher.location
let formatted = formatCoordinates coords.Value
printfn "%s" formatted  // "40.712800, -74.006000"
```

Create map URLs:

```fsharp
let coords = watcher.location.Value
let googleUrl = googleMapsUrl coords
let osmUrl = openStreetMapUrl coords

printfn "Google Maps: %s" googleUrl
printfn "OpenStreetMap: %s" osmUrl
```

**Type signatures:**
```fsharp
let isGeolocationSupported () : bool
let getDistance (lat1: float) (lon1: float) (lat2: float) (lon2: float) : float
let getDistanceBetween (coords1: GeolocationCoordinates) (coords2: GeolocationCoordinates) : float
let isPermissionDenied (error: GeolocationPositionError) : bool
let isPositionUnavailable (error: GeolocationPositionError) : bool
let isTimeoutError (error: GeolocationPositionError) : bool
let formatCoordinates (coords: GeolocationCoordinates) : string
let googleMapsUrl (coords: GeolocationCoordinates) : string
let openStreetMapUrl (coords: GeolocationCoordinates) : string
```

## Real-World Examples

### Basic Location Display

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Geolocation

let LocationDisplay () =
    let location, refetch = createGeolocation()

    Html.div () {
        Html.h2 () { "Your Location" }

        match location.state with
        | ResourceState.Loading ->
            Html.div () { "Getting your location..." }
        | ResourceState.Ready ->
            match location.latest with
            | Some coords ->
                Html.div () {
                    Html.p () { sprintf "Latitude: %.6f" coords.latitude }
                    Html.p () { sprintf "Longitude: %.6f" coords.longitude }
                    Html.p () { sprintf "Accuracy: %.0f meters" coords.accuracy }
                    match coords.altitude with
                    | Some alt ->
                        Html.p () { sprintf "Altitude: %.0f meters" alt }
                    | None -> ()
                }
            | None ->
                Html.div () { "Location not available" }
        | ResourceState.Error ->
            Html.div () { sprintf "Error: %A" location.error }

        Html.button (
            onClick = fun _ -> refetch()
        ) {
            "Refresh Location"
        }
    }
```

### Real-Time Location Tracker

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Geolocation

let LocationTracker () =
    let tracking, setTracking = Solid.createSignal false
    let watcher = createGeolocationWatcher (fun () -> tracking())

    Html.div () {
        Html.h2 () { "Location Tracker" }

        Html.button (
            onClick = fun _ -> setTracking (not tracking())
        ) {
            if tracking() then "Stop Tracking" else "Start Tracking"
        }

        Solid.Show (``when`` = (fun () -> tracking() && watcher.location.IsSome)) {
            Html.div (class' = "location-info") {
                let coords = watcher.location.Value
                Html.p () { sprintf "Lat: %.6f" coords.latitude }
                Html.p () { sprintf "Lon: %.6f" coords.longitude }
                Html.p () { sprintf "Accuracy: %.0f m" coords.accuracy }

                match coords.speed with
                | Some speed ->
                    Html.p () { sprintf "Speed: %.1f m/s" speed }
                | None -> ()

                match coords.heading with
                | Some heading ->
                    Html.p () { sprintf "Heading: %.0f°" heading }
                | None -> ()
            }
        }

        Solid.Show (``when`` = (fun () -> watcher.error.IsSome)) {
            Html.div (class' = "error") {
                sprintf "Error: %s" watcher.error.Value.message
            }
        }
    }
```

### Distance Calculator

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Geolocation

let DistanceCalculator () =
    let locations, setLocations = Solid.createSignal (None, None)

    let distance = Solid.createMemo (fun () ->
        match locations() with
        | (Some coords1, Some coords2) ->
            Some (getDistanceBetween coords1 coords2)
        | _ -> None
    )

    Html.div () {
        Html.h2 () { "Distance Calculator" }

        Html.button (
            onClick = fun _ ->
                let loc1, refetch1 = createGeolocationWithOptions PositionOptions.highAccuracy
                let loc2, refetch2 = createGeolocationWithOptions PositionOptions.highAccuracy
                setLocations (loc1.latest, loc2.latest)
        ) {
            "Calculate Distance from Current Location"
        }

        Solid.Show (``when`` = (fun () -> distance().IsSome)) {
            Html.div (class' = "result") {
                sprintf "Distance: %.2f meters" distance().Value
            }
        }
    }
```

### Location Map Link

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Geolocation

let MapLink () =
    let location, refetch = createGeolocation()

    Html.div () {
        Html.h2 () { "Open in Maps" }

        Solid.Show (``when`` = (fun () -> location.latest.IsSome)) {
            let coords = location.latest.Value
            Html.div (class' = "map-links") {
                Html.a (
                    href = googleMapsUrl coords,
                    target = "_blank",
                    class' = "map-link"
                ) {
                    "Open in Google Maps"
                }

                Html.a (
                    href = openStreetMapUrl coords,
                    target = "_blank",
                    class' = "map-link"
                ) {
                    "Open in OpenStreetMap"
                }
            }
        }

        Html.button (
            onClick = fun _ -> refetch()
        ) {
            "Get Location"
        }
    }
```

### High Accuracy Location

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Geolocation

let HighAccuracyLocation () =
    let location, refetch = createGeolocationWithOptions PositionOptions.highAccuracy

    Html.div () {
        Html.h2 () { "High Accuracy Location" }

        match location.state with
        | ResourceState.Ready ->
            match location.latest with
            | Some coords ->
                Html.div (class' = "coords") {
                    Html.p () { sprintf "Latitude: %.6f" coords.latitude }
                    Html.p () { sprintf "Longitude: %.6f" coords.longitude }
                    Html.p () { sprintf "Accuracy: %.0f meters" coords.accuracy }
                    match coords.altitude with
                    | Some alt ->
                        Html.p () { sprintf "Altitude: %.0f meters" alt }
                        match coords.altitudeAccuracy with
                        | Some altAcc ->
                            Html.p () { sprintf "Altitude accuracy: %.0f meters" altAcc }
                        | None -> ()
                    | None -> ()
                }
            | None ->
                Html.p () { "No location data" }
        | ResourceState.Loading ->
            Html.p () { "Acquiring high accuracy position..." }
        | ResourceState.Error ->
            Html.div (class' = "error") {
                match location.error with
                | Some error ->
                    Html.p () { sprintf "Error: %s" error.message }
                    if isPermissionDenied error then
                        Html.p () { "Please enable location permissions." }
                    elif isPositionUnavailable error then
                        Html.p () { "Unable to determine location." }
                    elif isTimeoutError error then
                        Html.p () { "Location request timed out." }
                | None -> ()
            }

        Html.button (
            onClick = fun _ -> refetch()
        ) {
            "Refresh"
        }
    }
```

### Geofence Checker

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Geolocation

let GeofenceChecker () =
    let targetLocation = {| Lat = 40.7128; Lon = -74.0060 |}
    let radius = 100.0 // 100 meters

    let tracking, setTracking = Solid.createSignal false
    let watcher = createGeolocationWatcher (fun () -> tracking())

    let withinGeofence = Solid.createMemo (fun () ->
        match watcher.location with
        | Some coords ->
            let distance = getDistanceBetween coords {
                latitude = targetLocation.Lat
                longitude = targetLocation.Lon
                altitude = None
                altitudeAccuracy = None
                accuracy = 0.0
                heading = None
                speed = None
            }
            distance <= radius
        | None -> false
    )

    Html.div () {
        Html.h2 () { "Geofence Checker" }

        Html.button (
            onClick = fun _ -> setTracking (not tracking())
        ) {
            if tracking() then "Stop" else "Start Tracking"
        }

        Solid.Show (``when`` = tracking) {
            Html.div (
                class' = fun () -> sprintf "status %s" (if withinGeofence() then "within" else "outside")
            ) {
                sprintf "%s geofence (%.0f meters)"
                    (if withinGeofence() then "Within" else "Outside")
                    radius
            }
        }

        Solid.Show (``when`` = (fun () -> watcher.location.IsSome)) {
            Html.div (class' = "distance") {
                sprintf "Distance: %.0f meters"
                    (getDistanceBetween watcher.location.Value {
                        latitude = targetLocation.Lat
                        longitude = targetLocation.Lon
                        altitude = None
                        altitudeAccuracy = None
                        accuracy = 0.0
                        heading = None
                        speed = None
                    })
            }
        }
    }
```

## API Reference

### Main Functions

| Function | Type Signature |
|----------|---------------|
| `createGeolocation` | `unit -> Resource<GeolocationCoordinates option> * (unit -> unit)` |
| `createGeolocationWithOptions` | `PositionOptions -> Resource<GeolocationCoordinates option> * (unit -> unit)` |
| `createGeolocationWatcher` | `(unit -> bool) -> GeolocationWatcherResult` |
| `createGeolocationWatcherWithOptions` | `(unit -> bool) -> PositionOptions -> GeolocationWatcherResult` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `isGeolocationSupported` | `unit -> bool` |
| `getDistance` | `float -> float -> float -> float -> float -> float` |
| `getDistanceBetween` | `GeolocationCoordinates -> GeolocationCoordinates -> float` |
| `isPermissionDenied` | `GeolocationPositionError -> bool` |
| `isPositionUnavailable` | `GeolocationPositionError -> bool` |
| `isTimeoutError` | `GeolocationPositionError -> bool` |
| `formatCoordinates` | `GeolocationCoordinates -> string` |
| `googleMapsUrl` | `GeolocationCoordinates -> string` |
| `openStreetMapUrl` | `GeolocationCoordinates -> string` |

### PositionOptions Presets

| Preset | Description |
|---------|-------------|
| `PositionOptions.defaults` | Default accuracy settings |
| `PositionOptions.highAccuracy` | Enable high accuracy mode |
| `PositionOptions.lowPower` | Lower accuracy, longer cache |

## Demo

https://stackblitz.com/edit/vitejs-vite-dvk4m4

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
