
// Copyright 2025 Takin Profit. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

// Server-Sent Events (SSE) primitives for reactive streaming
// Reactive EventSource wrapper for SolidJS applications
namespace TakinProfit.Solid.Primitives.EventSource

open Browser
open Browser.Types
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Types
// =============================================================================

/// EventSource connection status
[<RequireQualifiedAccess; StringEnum>]
type EventSourceStatus =
    | [<CompiledName("CONNECTING")>] Connecting
    | [<CompiledName("OPEN")>] Open
    | [<CompiledName("CLOSED")>] Closed

/// Return type for useEventSource
type UseEventSourceReturn =
    {
        /// Reference to the current EventSource instance
        EventSource: Accessor<EventSource option>
        /// Name of the last custom event received (None for default 'message' events)
        Event: Accessor<string option>
        /// Latest data received from the server
        Data: Accessor<string option>
        /// Current connection status
        Status: Accessor<EventSourceStatus>
        /// Last error event (None if no errors)
        Error: Accessor<Event option>
        /// Number of reconnection attempts made
        ReconnectAttempts: Accessor<int>
        /// Close the EventSource connection
        Close: unit -> unit
        /// Manually trigger reconnection
        Reconnect: unit -> unit
    }

// =============================================================================
// SSE Type
// =============================================================================

/// Server-Sent Events primitive
///
/// Usage (qualified):
///   Sse.useEventSource(url = "/api/events", autoReconnect = true)
///
/// Usage (unqualified with open type):
///   open type Sse
///   useEventSource(url = "/api/events", autoReconnect = true)
type Sse =

    /// Reactive wrapper for EventSource (Server-Sent Events)
    ///
    /// @param url - The SSE endpoint URL (REQUIRED)
    /// @param events - Custom event names to listen for
    /// @param withCredentials - Include credentials in request
    /// @param autoReconnect - Auto-reconnect on error
    /// @param maxReconnectAttempts - Max reconnection attempts
    /// @param reconnectDelay - Delay between reconnects (ms)
    static member useEventSource
        (?url: string,
         ?events: string[],
         ?withCredentials: bool,
         ?autoReconnect: bool,
         ?maxReconnectAttempts: int,
         ?reconnectDelay: int)
        : UseEventSourceReturn =

        let url =
            match url with
            | Some u -> u
            | None -> failwith "useEventSource: url parameter is required"

        let events = defaultArg events [||]
        let withCredentials = defaultArg withCredentials false
        let autoReconnect = defaultArg autoReconnect false
        let maxReconnectAttempts = defaultArg maxReconnectAttempts System.Int32.MaxValue
        let reconnectDelay = defaultArg reconnectDelay 3000

        // State signals
        let eventSource, setEventSource = Solid.createSignal<EventSource option> None
        let event, setEvent = Solid.createSignal<string option> None
        let data, setData = Solid.createSignal<string option> None
        let status, setStatus = Solid.createSignal EventSourceStatus.Connecting
        let error, setError = Solid.createSignal<Event option> None
        let reconnectAttempts, setReconnectAttempts = Solid.createSignal 0

        let mutable reconnectTimeout: int option = None

        let close () =
            match eventSource() with
            | Some es ->
                es.close()
                setEventSource None
                setStatus EventSourceStatus.Closed
            | None -> ()

            match reconnectTimeout with
            | Some handle ->
                JS.clearTimeout handle
                reconnectTimeout <- None
            | None -> ()

        let rec connect () =
            close()
            setStatus EventSourceStatus.Connecting
            setError None

            try
                let esOpts =
                    jsOptions<Browser.Types.EventSourceOptions>(fun o ->
                        o.withCredentials <- withCredentials
                    )

                let es = EventSource.Create(url, esOpts)
                setEventSource (Some es)

                es.addEventListener_open(fun _ ->
                    setStatus EventSourceStatus.Open
                    setError None
                    setReconnectAttempts 0
                )

                es.addEventListener_error(fun e ->
                    setStatus EventSourceStatus.Closed
                    setError (Some e)

                    if autoReconnect && reconnectAttempts() < maxReconnectAttempts then
                        setReconnectAttempts (reconnectAttempts() + 1)
                        reconnectTimeout <- Some (JS.setTimeout connect reconnectDelay)
                )

                es.addEventListener_message(fun (e: MessageEvent) ->
                    setEvent None
                    setData (Some (unbox<string> e.data))
                )

                for eventName in events do
                    es?addEventListener(eventName, fun (e: Event) ->
                        setEvent (Some eventName)
                        let eventData = e?data
                        setData (if isNull eventData then None else Some (unbox<string> eventData))
                    )

            with _ ->
                setStatus EventSourceStatus.Closed
                setError None

        let reconnect () =
            setReconnectAttempts 0
            connect()

        connect()
        Solid.onCleanup close

        {
            EventSource = eventSource
            Event = event
            Data = data
            Status = status
            Error = error
            ReconnectAttempts = reconnectAttempts
            Close = close
            Reconnect = reconnect
        }
