<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Permission" alt="Solid Primitives Permission">
</p>

# @solid-primitives/permission

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/permission?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/permission)
[![size](https://img.shields.io/npm/v/@solid-primitives/permission?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/permission)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Creates a primitive to query user permissions using the browser's [Permissions API](https://developer.mozilla.org/en-US/docs/Web/API/Permissions_API).

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Permission
femto --resolve
```

## Permission States

The permission state can be one of:

- `"granted"` - Permission has been granted
- `"denied"` - Permission has been denied
- `"prompt"` - User will be prompted for permission
- `"unknown"` - Permission state is unknown

## API

### createPermission

Query permission API with a permission name string.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Permission

let state = createPermission "microphone"

Solid.createEffect (fun () ->
    match state() with
    | "granted" -> printfn "Microphone access granted"
    | "denied" -> printfn "Microphone access denied"
    | "prompt" -> printfn "Will prompt for microphone access"
    | _ -> printfn "Unknown permission state"
)
```

**Type signature:**
```fsharp
let createPermission (name: string) : Accessor<string>
```

### createPermissionWithDescriptor

Query permission API with a PermissionDescriptor object.

```fsharp
open TakinProfit.Solid
open Browser.Types
open TakinProfit.Solid.Primitives.Permission

let descriptor = createEmpty<PermissionDescriptor>
descriptor.name <- PermissionName.Geolocation

let state = createPermissionWithDescriptor descriptor

Solid.createEffect (fun () ->
    printfn "Geolocation permission: %s" state()
)
```

**Type signature:**
```fsharp
let createPermissionWithDescriptor (descriptor: PermissionDescriptor) : Accessor<string>
```

### createPermissionTyped

Query permission API with a typed PermissionName from Browser.Types.

```fsharp
open TakinProfit.Solid
open Browser.Types
open TakinProfit.Solid.Primitives.Permission

let cameraState = createPermissionTyped PermissionName.Camera
let microphoneState = createPermissionTyped PermissionName.Microphone

Solid.createEffect (fun () ->
    printfn "Camera: %s, Microphone: %s" cameraState() microphoneState()
)
```

**Type signature:**
```fsharp
let createPermissionTyped (name: PermissionName) : Accessor<string>
```

## Real-World Examples

### Microphone Permission Status

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Permission

let MicrophoneStatus () =
    let state = createPermission "microphone"
    let requesting, setRequesting = Solid.createSignal false

    let requestPermission () =
        promise {
            setRequesting true
            let! stream = Browser.Navigator.mediaDevices.getUserMedia({| audio = true |})
            setRequesting false
            // Stream tracks are returned, permission should be granted
        }
        |> Promise.start

    Html.div (class' = "mic-permission") {
        Html.h2 () { "Microphone Permission" }

        match state() with
        | "granted" ->
            Html.div (class' = "status granted") {
                "✓ Microphone access granted"
            }
            Html.button (onClick = requestPermission) {
                "Start Recording"
            }
        | "denied" ->
            Html.div (class' = "status denied") {
                "✗ Microphone access denied"
            }
            Html.p (class' = "help") {
                "Please enable microphone access in your browser settings"
            }
        | "prompt" ->
            Html.div (class' = "status prompt") {
                "? Will prompt for microphone access"
            }
            Html.button (
                onClick = requestPermission,
                disabled = requesting()
            ) {
                if requesting() then "Requesting..." else "Request Access"
            }
        | _ ->
            Html.div (class' = "status unknown") {
                "? Unknown permission state"
            }
    }
```

### Camera Permission Check

```fsharp
open TakinProfit.Solid
open Browser.Types
open TakinProfit.Solid.Primitives.Permission

let CameraPermission () =
    let state = createPermissionTyped PermissionName.Camera
    let showCamera, setShowCamera = Solid.createSignal false

    Html.div (class' = "camera-permission") {
        Html.h2 () { "Camera Permission" }

        match state() with
        | "granted" ->
            Html.div (class' = "status granted") {
                "✓ Camera access granted"
            }

            if showCamera() then
                Html.video (
                    autoplay = true,
                    muted = true,
                    playsInline = true
                ) {}
            else
                Html.button (onClick = fun _ -> setShowCamera true) {
                    "Open Camera"
                }
        | "denied" ->
            Html.div (class' = "status denied") {
                "✗ Camera access denied"
            }
        | "prompt" ->
            Html.div (class' = "status prompt") {
                "? Will prompt for camera access"
            }
            Html.button (onClick = fun _ -> setShowCamera true) {
                "Request Access"
            }
        | _ ->
            Html.div (class' = "status unknown") {
                "? Unknown permission state"
            }
    }
```

### Geolocation Permission

```fsharp
open TakinProfit.Solid
open Browser.Types
open TakinProfit.Solid.Primitives.Permission

let GeolocationPermission () =
    let state = createPermissionTyped PermissionName.Geolocation
    let location, setLocation = Solid.createSignal (None: GeolocationCoordinates option)

    let requestLocation () =
        promise {
            match state() with
            | "granted" | "prompt" ->
                let! pos = Browser.Navigator.geolocation.getCurrentPosition()
                setLocation (Some pos.coords)
            | _ ->
                printfn "Cannot request location: %s" state()
        }
        |> Promise.start

    Html.div (class' = "geo-permission") {
        Html.h2 () { "Geolocation Permission" }

        Html.div (class' = "permission-status") {
            sprintf "Status: %s" state()
        }

        match state() with
        | "granted" ->
            Html.button (onClick = requestLocation) {
                "Get Current Location"
            }

            match location() with
            | Some coords ->
                Html.div (class' = "location") {
                    Html.p () { sprintf "Lat: %.6f" coords.latitude }
                    Html.p () { sprintf "Lon: %.6f" coords.longitude }
                    Html.p () { sprintf "Accuracy: %.0f m" coords.accuracy }
                }
            | None -> ()
        | "denied" ->
            Html.p (class' = "error") {
                "Location access denied. Please enable it in your browser settings."
            }
        | "prompt" ->
            Html.button (onClick = requestLocation) {
                "Request Location Access"
            }
        | _ ->
            Html.p () { "Unknown permission status" }
    }
```

### Notification Permission

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Permission

let NotificationPermission () =
    let state = createPermission "notifications"
    let lastMessage, setLastMessage = Solid.createSignal ""

    let showNotification () =
        promise {
            match state() with
            | "granted" ->
                let notification = Browser.Notification("Hello!", {| body = "This is a test notification" |})
                Browser.setTimeout (fun () -> notification.close()) 3000
            | "prompt" ->
                let! result = Browser.Notification.requestPermission()
                if result = "granted" then
                    let notification = Browser.Notification("Granted!", {| body = "Thank you for granting notifications" |})
                    Browser.setTimeout (fun () -> notification.close()) 3000
            | _ ->
                printfn "Cannot show notification"
        }
        |> Promise.start

    Html.div (class' = "notification-permission") {
        Html.h2 () { "Notification Permission" }

        Html.div (class' = sprintf "status %s" state()) {
            match state() with
            | "granted" -> "✓ Notifications enabled"
            | "denied" -> "✗ Notifications blocked"
            | "prompt" -> "? Will ask for permission"
            | _ -> "? Unknown status"
        }

        Html.div (class' = "actions") {
            Html.button (
                onClick = showNotification,
                disabled = state() = "denied"
            ) {
                "Test Notification"
            }
        }

        Html.p (class' = "help") {
            "Click to test notification permission. If prompt, browser will ask for permission."
        }
    }
```

### Multiple Permissions Monitor

```fsharp
open TakinProfit.Solid
open Browser.Types
open TakinProfit.Solid.Primitives.Permission

let PermissionsMonitor () =
    let camera = createPermissionTyped PermissionName.Camera
    let microphone = createPermissionTyped PermissionName.Microphone
    let geolocation = createPermissionTyped PermissionName.Geolocation
    let notifications = createPermission "notifications"

    let allGranted = Solid.createMemo (fun () ->
        camera() = "granted"
        && microphone() = "granted"
        && geolocation() = "granted"
        && notifications() = "granted"
    )

    let anyDenied = Solid.createMemo (fun () ->
        camera() = "denied"
        || microphone() = "denied"
        || geolocation() = "denied"
        || notifications() = "denied"
    )

    Html.div (class' = "permissions-monitor") {
        Html.h2 () { "Permissions Monitor" }

        Html.div (class' = "summary") {
            if allGranted() then
                Html.div (class' = "all-granted") {
                    "✓ All permissions granted"
                }
            elif anyDenied() then
                Html.div (class' = "some-denied") {
                    "✗ Some permissions denied"
                }
            else
                Html.div (class' = "mixed") {
                    "? Mixed permission states"
                }
        }

        Html.div (class' = "permissions-list") {
            Html.div (class' = sprintf "permission-item %s" camera()) {
                Html.span (class' = "name") { "Camera" }
                Html.span (class' = sprintf "status %s" camera()) { camera() }
            }

            Html.div (class' = sprintf "permission-item %s" microphone()) {
                Html.span (class' = "name") { "Microphone" }
                Html.span (class' = sprintf "status %s" microphone()) { microphone() }
            }

            Html.div (class' = sprintf "permission-item %s" geolocation()) {
                Html.span (class' = "name") { "Geolocation" }
                Html.span (class' = sprintf "status %s" geolocation()) { geolocation() }
            }

            Html.div (class' = sprintf "permission-item %s" notifications()) {
                Html.span (class' = "name") { "Notifications" }
                Html.span (class' = sprintf "status %s" notifications()) { notifications() }
            }
        }
    }
```

### Video Call Permissions

```fsharp
open TakinProfit.Solid
open Browser.Types
open TakinProfit.Solid.Primitives.Permission

let VideoCallPermissions () =
    let camera = createPermissionTyped PermissionName.Camera
    let microphone = createPermissionTyped PermissionName.Microphone
    let connecting, setConnecting = Solid.createSignal false
    let connected, setConnected = Solid.createSignal false

    let canJoin = Solid.createMemo (fun () ->
        camera() = "granted" && microphone() = "granted"
    )

    let joinCall () =
        if canJoin() then
            setConnecting true
            promise {
                // Simulate connecting
                do! Fable.Core.JS.Async.Sleep 2000
                setConnecting false
                setConnected true
            }
            |> Promise.start

    Html.div (class' = "video-call") {
        Html.h2 () { "Video Call" }

        Html.div (class' = "permissions") {
            Html.div (class' = sprintf "permission %s" camera()) {
                Html.span () { "Camera: " }
                Html.span (class' = sprintf "state %s" camera()) { camera() }
            }

            Html.div (class' = sprintf "permission %s" microphone()) {
                Html.span () { "Microphone: " }
                Html.span (class' = sprintf "state %s" microphone()) { microphone() }
            }
        }

        Html.div (class' = "actions") {
            if connected() then
                Html.div (class' = "connected") {
                    "✓ Connected to call"
                    Html.br () {}
                    "Video would be displayed here"
                }
            elif connecting() then
                Html.button (disabled = true) {
                    "Connecting..."
                }
            elif canJoin() then
                Html.button (onClick = joinCall) {
                    "Join Call"
                }
            elif camera() = "denied" || microphone() = "denied" then
                Html.p (class' = "error") {
                    "Cannot join: Camera or microphone permission denied"
                }
            else
                Html.button (disabled = true) {
                    "Waiting for permissions..."
                }
        }
    }
```

### Clipboard Permission

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Permission

let ClipboardPermission () =
    let state = createPermission "clipboard-write"

    Html.div (class' = "clipboard-permission") {
        Html.h2 () { "Clipboard Permission" }

        Html.div (class' = sprintf "status %s" state()) {
            match state() with
            | "granted" -> "✓ Can write to clipboard"
            | "denied" -> "✗ Cannot write to clipboard"
            | "prompt" -> "? Will prompt for clipboard access"
            | _ -> "? Unknown status"
        }

        match state() with
        | "granted" | "prompt" ->
            Html.button (onClick = fun _ ->
                promise {
                    do! Browser.Navigator.clipboard.writeText("Hello, Clipboard!")
                    printfn "Text copied to clipboard"
                }
                |> Promise.start
            ) {
                "Copy Text to Clipboard"
            }
        | _ ->
            Html.button (disabled = true) {
                "Clipboard not available"
            }
    }
```

### Permission Request Handler

```fsharp
open TakinProfit.Solid
open Browser.Types
open TakinProfit.Solid.Primitives.Permission

let PermissionRequestHandler () =
    let camera = createPermissionTyped PermissionName.Camera
    let microphone = createPermissionTyped PermissionName.Microphone

    let requestPermissions () =
        promise {
            // Request camera permission
            let! _ = Browser.Navigator.mediaDevices.getUserMedia({| video = true |})
            // Request microphone permission
            let! _ = Browser.Navigator.mediaDevices.getUserMedia({| audio = true |})
        }
        |> Promise.start

    let clearPermissions () =
        // Note: Permissions API doesn't support revoking programmatically
        // This would need to be done in browser settings
        printfn "Please clear permissions in browser settings"

    Html.div (class' = "permission-handler") {
        Html.h2 () { "Permission Manager" }

        Html.div (class' = "current-state") {
            Html.h3 () { "Current State" }

            Html.div (class' = sprintf "permission %s" camera()) {
                sprintf "Camera: %s" camera()
            }

            Html.div (class' = sprintf "permission %s" microphone()) {
                sprintf "Microphone: %s" microphone()
            }
        }

        Html.div (class' = "actions") {
            Html.button (onClick = requestPermissions) {
                "Request All Permissions"
            }

            Html.button (onClick = clearPermissions) {
                "Clear Permissions (Browser Settings)"
            }
        }

        Html.p (class' = "info") {
            "To revoke permissions, you'll need to go to your browser's site settings and remove permission for this site."
        }
    }
```

## API Reference

### Functions

| Function | Type Signature |
|----------|---------------|
| `createPermission` | `string -> Accessor<string>` |
| `createPermissionWithDescriptor` | `PermissionDescriptor -> Accessor<string>` |
| `createPermissionTyped` | `PermissionName -> Accessor<string>` |

### Permission States

| State | Description |
|--------|-------------|
| `"granted"` | Permission has been granted |
| `"denied"` | Permission has been denied |
| `"prompt"` | User will be prompted for permission |
| `"unknown"` | Permission state is unknown |

### Common Permission Names

| Name | Description |
|------|-------------|
| `"geolocation"` | Geolocation access |
| `"notifications"` | Notification display |
| `"microphone"` | Audio input |
| `"camera"` | Video input |
| `"clipboard-read"` | Read clipboard |
| `"clipboard-write"` | Write clipboard |
| `"midi"` | MIDI access |
| `"midi-sysex"` | MIDI System Exclusive |

## Important Notes

### Browser Support

The Permissions API is not supported in all browsers. Check browser compatibility before using in production:

- Chrome: Yes
- Firefox: Yes (limited)
- Safari: No
- Edge: Yes

### Permission Persistence

Once granted, permissions are typically persisted for:
- HTTP: Session-based
- HTTPS: Permanently (until revoked by user)

### State Changes

Permission states can change over time:
- User can revoke permissions in browser settings
- Incognito/private mode may affect persistence
- Different origins have separate permission states

### Error Handling

Always handle the `"denied"` state gracefully - show user-friendly messages and provide instructions for enabling permissions in browser settings.

## License

MIT
