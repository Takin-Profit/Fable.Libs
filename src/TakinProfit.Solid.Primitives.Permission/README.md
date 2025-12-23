# TakinProfit.Solid.Primitives.Permission

Fable bindings for [@solid-primitives/permission](https://github.com/solidjs-community/solid-primitives/tree/main/packages/permission) - reactive Permissions API.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Permission
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Permission

// Check camera permission
let cameraPermission = createPermission "camera"

Solid.createEffect (fun () ->
    match cameraPermission() with
    | "granted" -> printfn "Camera access granted"
    | "denied" -> printfn "Camera access denied"
    | "prompt" -> printfn "Will prompt for camera access"
    | _ -> ()
)
```

## License

MIT
