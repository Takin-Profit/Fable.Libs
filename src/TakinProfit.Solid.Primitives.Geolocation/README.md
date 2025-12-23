# TakinProfit.Solid.Primitives.Geolocation

Fable bindings for [@solid-primitives/geolocation](https://github.com/solidjs-community/solid-primitives/tree/main/packages/geolocation) - reactive geolocation API.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Geolocation
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Geolocation

// Get current position
let location = createGeolocation()

Solid.createEffect (fun () ->
    match location() with
    | Some pos -> printfn "Lat: %f, Lng: %f" pos.coords.latitude pos.coords.longitude
    | None -> printfn "Location not available"
)
```

## License

MIT
