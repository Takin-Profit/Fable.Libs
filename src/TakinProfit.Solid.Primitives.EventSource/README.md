<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Event%20Source" alt="Solid Primitives Event Source">
</p>

# TakinProfit.Solid.Primitives.EventSource

Reactive wrapper for native **EventSource** (Server-Sent Events) API in Solid.js applications.

- [`Sse.useEventSource`](#useeventsource) - Reactive wrapper for EventSource with auto-reconnect
- Automatic connection status tracking
- Error handling and reconnection attempts
- Support for custom event types

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.EventSource
femto --resolve
```

## Types

### EventSourceStatus

Connection status of EventSource.

```fsharp
[<RequireQualifiedAccess>]
type EventSourceStatus =
    | Connecting
    | Open
    | Closed
```

### UseEventSourceReturn

Return type from `Sse.useEventSource`.

```fsharp
type UseEventSourceReturn = {
    /// Reference to current EventSource instance
    EventSource: Accessor<EventSource option>
    /// Name of last custom event received (None for default 'message' events)
    Event: Accessor<string option>
    /// Latest data received from server
    Data: Accessor<string option>
    /// Current connection status
    Status: Accessor<EventSourceStatus>
    /// Last error event (None if no errors)
    Error: Accessor<Event option>
    /// Number of reconnection attempts made
    ReconnectAttempts: Accessor<int>
    /// Close EventSource connection
    Close: unit -> unit
    /// Manually trigger reconnection
    Reconnect: unit -> unit
}
```

## API

### Sse.useEventSource

Reactive wrapper for EventSource (Server-Sent Events).

**Usage (qualified):**
```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventSource

let sse = Sse.useEventSource(
    url = "/api/events",
    events = [| "message"; "update" |],
    autoReconnect = true,
    maxReconnectAttempts = 5
)
```

**Usage (unqualified with open type):**
```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventSource
open type Sse

let sse = useEventSource(
    url = "/api/events",
    events = [| "message"; "update" |],
    autoReconnect = true
)
```

**Parameters:**
- `url` (required) - The SSE endpoint URL
- `events` (optional) - Custom event names to listen for
- `withCredentials` (optional) - Include credentials in request (default: false)
- `autoReconnect` (optional) - Auto-reconnect on error (default: false)
- `maxReconnectAttempts` (optional) - Max reconnection attempts (default: infinite)
- `reconnectDelay` (optional) - Delay between reconnects in ms (default: 3000)

**Returns:**
- `EventSource` - Accessor to current EventSource instance
- `Event` - Accessor to last custom event name
- `Data` - Accessor to latest data received
- `Status` - Accessor to current connection status
- `Error` - Accessor to last error event
- `ReconnectAttempts` - Accessor to number of reconnection attempts
- `Close` - Function to close connection
- `Reconnect` - Function to manually trigger reconnection

**Type signature:**
```fsharp
static member useEventSource
    (?url: string,
     ?events: string[],
     ?withCredentials: bool,
     ?autoReconnect: bool,
     ?maxReconnectAttempts: int,
     ?reconnectDelay: int)
    : UseEventSourceReturn
```

## Real-World Examples

### Basic SSE Connection

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventSource
open type Sse

let BasicSSE () =
    let sse = Sse.useEventSource(url = "/api/events")

    Html.div () {
        Html.h2 () { "Server-Sent Events" }

        Html.div () {
            sprintf "Status: %s"
                (match sse.Status() with
                 | EventSourceStatus.Connecting -> "Connecting..."
                 | EventSourceStatus.Open -> "Connected"
                 | EventSourceStatus.Closed -> "Closed")
        }

        Solid.Show (``when`` = (fun () -> sse.Status() = EventSourceStatus.Open)) {
            Html.div (class' = "data") {
                match sse.Data() with
                | Some data ->
                    Html.pre () { data }
                | None ->
                    Html.p () { "Waiting for data..." }
            }
        }

        Solid.Show (``when`` = (fun () -> sse.Error().IsSome)) {
            Html.div (class' = "error") {
                sprintf "Error: %A" sse.Error()
            }
        }

        Html.button (
            onClick = fun _ -> sse.Reconnect()
        ) {
            "Reconnect"
        }

        Html.button (
            onClick = fun _ -> sse.Close()
        ) {
            "Close"
        }
    }
```

### Auto-Reconnecting SSE with Custom Events

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventSource
open type Sse

let AutoReconnectSSE () =
    let sse = Sse.useEventSource(
        url = "/api/updates",
        events = [| "notification"; "alert"; "message" |],
        autoReconnect = true,
        maxReconnectAttempts = 10,
        reconnectDelay = 5000
    )

    Html.div () {
        Html.h2 () { "Live Updates" }

        Html.div (class' = "status-bar") {
            Html.span (class' = "status") {
                sprintf "%s"
                    (match sse.Status() with
                     | EventSourceStatus.Connecting -> "🔄 Connecting..."
                     | EventSourceStatus.Open -> "✅ Connected"
                     | EventSourceStatus.Closed -> "❌ Disconnected")
            }

            Html.span (class' = "attempts") {
                match sse.ReconnectAttempts() with
                | 0 -> ""
                | n -> sprintf "(Reconnected %d times)" n
            }
        }

        Solid.Show (``when`` = (fun () -> sse.Data().IsSome)) {
            Html.div (class' = sprintf "event %s" (defaultArg sse.Event() "message")) {
                match sse.Event() with
                | Some eventType ->
                    Html.span (class' = "event-type") {
                        sprintf "[%s] " eventType
                    }
                | None -> ()

                Html.span (class' = "data") {
                    sse.Data().Value
                }
            }
        }
    }
```

### Chat Application with SSE

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventSource
open type Sse

let ChatSSE () =
    let messages, setMessages = Solid.createSignal [||]

    let sse = Sse.useEventSource(
        url = "/api/chat",
        events = [| "message" |],
        autoReconnect = true
    )

    Solid.createEffect (fun () ->
        match sse.Data() with
        | Some data ->
            let msg = System.Text.Json.JsonSerializer.Deserialize<ChatMessage>(data)
            setMessages (fun msgs -> Array.append msgs [| msg |])
        | None -> ()
    )

    Html.div (class' = "chat") {
        Html.div (class' = "messages") {
            Solid.For (each = messages(), children = fun msg _ ->
                Html.div (class' = "message") {
                    Html.span (class' = "author") { msg.User }
                    Html.span (class' = "text") { msg.Text }
                    Html.span (class' = "time") {
                        msg.Timestamp.ToString("HH:mm:ss")
                    }
                }
            )
        }

        Html.div (class' = "status") {
            sprintf "Status: %s | %d messages"
                (match sse.Status() with
                 | EventSourceStatus.Connecting -> "Connecting"
                 | EventSourceStatus.Open -> "Connected"
                 | EventSourceStatus.Closed -> "Disconnected")
                messages().Length
        }
    }
```

### Real-Time Stock Ticker

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventSource
open type Sse

type StockData = {
    Symbol: string
    Price: float
    Change: float
}

let StockTicker () =
    let stocks, setStocks = Solid.createSignal [||]

    let sse = Sse.useEventSource(
        url = "/api/stocks",
        events = [| "update" |],
        autoReconnect = true,
        reconnectDelay = 1000
    )

    Solid.createEffect (fun () ->
        match sse.Data() with
        | Some data ->
            let stock = System.Text.Json.JsonSerializer.Deserialize<StockData>(data)
            setStocks (fun stocks ->
                stocks
                |> Array.filter (fun s -> s.Symbol <> stock.Symbol)
                |> Array.append [| stock |]
            )
        | None -> ()
    )

    Html.div (class' = "stock-ticker") {
        Html.h2 () { "Live Stock Prices" }

        Html.div (class' = "stocks") {
            Solid.For (each = stocks(), children = fun stock _ ->
                Html.div (
                    class' = sprintf "stock %s"
                        (if stock.Change > 0.0 then "up" else "down")
                ) {
                    Html.span (class' = "symbol") { stock.Symbol }
                    Html.span (class' = "price") {
                        sprintf "$%.2f" stock.Price
                    }
                    Html.span (class' = "change") {
                        sprintf "%+f" stock.Change
                    }
                }
            )
        }

        Html.div (class' = "connection") {
            sprintf "Status: %s"
                (match sse.Status() with
                 | EventSourceStatus.Connecting -> "🔄 Connecting..."
                 | EventSourceStatus.Open -> "✅ Live"
                 | EventSourceStatus.Closed -> "❌ Disconnected")

            Solid.Show (``when`` = (fun () -> sse.ReconnectAttempts() > 0)) {
                Html.span () {
                    sprintf "(Reconnected %d times)" sse.ReconnectAttempts()
                }
            }
        }
    }
```

### Progress Updates

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventSource
open type Sse

let ProgressTracker () =
    let progress, setProgress = Solid.createSignal {| Percent = 0; Message = "" |}
    let completed, setCompleted = Solid.createSignal false

    let sse = Sse.useEventSource(
        url = "/api/progress",
        events = [| "update"; "complete" |],
        autoReconnect = false
    )

    Solid.createEffect (fun () ->
        match sse.Event() with
        | Some "update" ->
            match sse.Data() with
            | Some data ->
                let updates = System.Text.Json.JsonSerializer.Deserialize<ProgressUpdate>(data)
                setProgress {| Percent = updates.Percent; Message = updates.Message |}
            | None -> ()
        | Some "complete" ->
            setCompleted true
        | _ -> ()
    )

    Html.div (class' = "progress-tracker") {
        Html.h2 () { "Task Progress" }

        Html.div (class' = "progress-bar") {
            Html.div (
                class' = "fill",
                style = sprintf "width: %d%%" progress().Percent
            ) {}
        }

        Html.p (class' = "message") {
            progress().Message
        }

        Solid.Show (``when`` = (fun () -> completed())) {
            Html.div (class' = "complete") {
                Html.h3 () { "Task Completed!" }
                Html.button (
                    onClick = fun _ -> sse.Reconnect()
                ) {
                    "Start New Task"
                }
            }
        }

        Html.div (class' = "status") {
            sprintf "Status: %s"
                (match sse.Status() with
                 | EventSourceStatus.Connecting -> "Connecting..."
                 | EventSourceStatus.Open -> "In Progress"
                 | EventSourceStatus.Closed -> "Disconnected")
        }
    }
```

### Log Stream

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventSource
open type Sse

let LogStream () =
    let logs, setLogs = Solid.createSignal [||]
    let maxLogs = 100

    let sse = Sse.useEventSource(
        url = "/api/logs",
        events = [| "log"; "error" |],
        autoReconnect = true,
        maxReconnectAttempts = 3
    )

    Solid.createEffect (fun () ->
        match sse.Event() with
        | Some eventType ->
            match sse.Data() with
            | Some data ->
                let entry = {
                    Timestamp = System.DateTime.Now
                    EventType = eventType
                    Message = data
                }
                setLogs (fun entries ->
                    Array.append [| entry |] entries
                    |> Array.truncate maxLogs
                )
            | None -> ()
        | None -> ()
    )

    let clearLogs () =
        setLogs [||]

    Html.div (class' = "log-stream") {
        Html.div (class' = "header") {
            Html.h2 () { "Live Logs" }
            Html.button (
                onClick = clearLogs,
                class' = "clear-btn"
            ) {
                "Clear"
            }
        }

        Html.div (class' = "status") {
            sprintf "Status: %s | Logs: %d"
                (match sse.Status() with
                 | EventSourceStatus.Connecting -> "Connecting"
                 | EventSourceStatus.Open -> "Connected"
                 | EventSourceStatus.Closed -> "Disconnected")
                logs().Length
        }

        Html.div (class' = "logs") {
            Solid.For (each = logs(), children = fun log _ ->
                Html.div (
                    class' = sprintf "log-entry %s" (if log.EventType = "error" then "error" else "info")
                ) {
                    Html.span (class' = "timestamp") {
                        log.Timestamp.ToString("HH:mm:ss")
                    }
                    Html.span (class' = "event") {
                        sprintf "[%s]" log.EventType
                    }
                    Html.span (class' = "message") {
                        log.Message
                    }
                }
            )
        }

        Solid.Show (``when`` = (fun () -> sse.Error().IsSome)) {
            Html.div (class' = "error-message") {
                sprintf "Connection Error: %A" sse.Error()
            }
        }

        Html.div (class' = "controls") {
            Html.button (
                onClick = fun _ -> sse.Reconnect(),
                disabled = (fun () -> sse.Status() = EventSourceStatus.Connecting)
            ) {
                if sse.Status() = EventSourceStatus.Connecting then "Connecting..." else "Reconnect"
            }

            Html.button (
                onClick = fun _ -> sse.Close(),
                disabled = (fun () -> sse.Status() = EventSourceStatus.Closed)
            ) {
                "Close"
            }
        }
    }
```

## API Reference

### Main Function

| Function | Parameters | Returns |
|----------|-------------|----------|
| `Sse.useEventSource` | `url`, `events`, `withCredentials`, `autoReconnect`, `maxReconnectAttempts`, `reconnectDelay` | `UseEventSourceReturn` |

### UseEventSourceReturn Fields

| Field | Type | Description |
|--------|--------|-------------|
| `EventSource` | `Accessor<EventSource option>` | Current EventSource instance |
| `Event` | `Accessor<string option>` | Last custom event name |
| `Data` | `Accessor<string option>` | Latest data received |
| `Status` | `Accessor<EventSourceStatus>` | Connection status |
| `Error` | `Accessor<Event option>` | Last error event |
| `ReconnectAttempts` | `Accessor<int>` | Number of reconnection attempts |
| `Close` | `unit -> unit` | Close connection |
| `Reconnect` | `unit -> unit` | Trigger reconnection |

## License

MIT
