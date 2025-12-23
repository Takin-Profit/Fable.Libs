# TakinProfit.Solid.Primitives.EventSource

Server-Sent Events (SSE) primitives for reactive streaming in F# Fable SolidJS applications.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.EventSource
```

## Usage

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventSource
open type Sse  // Enable unqualified access

// Basic usage
let { Data = data; Status = status; Close = close } =
    useEventSource(url = "/api/events")

createEffect(fun () ->
    match data() with
    | Some msg -> console.log("Received:", msg)
    | None -> ()
)

// With options
let { Data = data
      Event = event
      Status = status
      Close = close } = useEventSource(
    url = "/api/events",
    events = [| "notification"; "alert" |],
    autoReconnect = true,
    maxReconnectAttempts = 5
)

// Check connection status
createEffect(fun () ->
    match status() with
    | EventSourceStatus.Open -> console.log("Connected!")
    | EventSourceStatus.Connecting -> console.log("Connecting...")
    | EventSourceStatus.Closed -> console.log("Disconnected")
)

// Handle custom events
createEffect(fun () ->
    match event(), data() with
    | Some "notification", Some msg -> handleNotification msg
    | Some "alert", Some msg -> handleAlert msg
    | None, Some msg -> handleMessage msg  // Default 'message' event
    | _ -> ()
)

// Close when done
close()
```

### Qualified Access

You can also use qualified access without `open type`:

```fsharp
open TakinProfit.Solid.Primitives.EventSource

let sse = Sse.useEventSource(url = "/api/events", autoReconnect = true)
```

## API

### `useEventSource`

```fsharp
Sse.useEventSource(
    ?url: string,              // Required - SSE endpoint URL
    ?events: string[],         // Custom event names
    ?withCredentials: bool,    // Include cookies
    ?autoReconnect: bool,      // Auto-reconnect on error
    ?maxReconnectAttempts: int,// Max attempts
    ?reconnectDelay: int       // Delay (ms)
) : UseEventSourceReturn
```

| Parameter | Default | Description |
|-----------|---------|-------------|
| `url` | **required** | SSE endpoint URL |
| `events` | `[||]` | Custom event names |
| `withCredentials` | `false` | Include cookies |
| `autoReconnect` | `false` | Auto-reconnect |
| `maxReconnectAttempts` | `MaxValue` | Max attempts |
| `reconnectDelay` | `3000` | Delay (ms) |

### `UseEventSourceReturn`

| Field | Type |
|-------|------|
| `Data` | `Accessor<string option>` |
| `Event` | `Accessor<string option>` |
| `Status` | `Accessor<EventSourceStatus>` |
| `EventSource` | `Accessor<EventSource option>` |
| `Error` | `Accessor<Event option>` |
| `ReconnectAttempts` | `Accessor<int>` |
| `Close` | `unit -> unit` |
| `Reconnect` | `unit -> unit` |

### `EventSourceStatus`

```fsharp
type EventSourceStatus =
    | Connecting  // "CONNECTING"
    | Open        // "OPEN"
    | Closed      // "CLOSED"
```

## License

MIT
