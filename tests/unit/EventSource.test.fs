/// Tests for EventSource primitives
/// Verifies bindings generate correct JavaScript and work at runtime
module TakinProfit.Solid.Primitives.EventSource.Tests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventSource
open type Sse  // This enables unqualified access: useEventSource(url = "...")
open TakinProfit.Vitest

// =============================================================================
// Type Tests
// =============================================================================

describe "EventSourceStatus" (fun () ->

    it "Connecting has correct compiled name" (fun () ->
        let status = EventSourceStatus.Connecting
        expect(unbox<string> status).toEqual("CONNECTING")
    )

    it "Open has correct compiled name" (fun () ->
        let status = EventSourceStatus.Open
        expect(unbox<string> status).toEqual("OPEN")
    )

    it "Closed has correct compiled name" (fun () ->
        let status = EventSourceStatus.Closed
        expect(unbox<string> status).toEqual("CLOSED")
    )
)

// =============================================================================
// useEventSource Function Tests
// =============================================================================

describe "Sse.useEventSource" (fun () ->

    it "returns a record with all expected properties" (fun () ->
        Solid.createRoot (fun _ ->
            let result = Sse.useEventSource(url = "http://localhost:9999/nonexistent")

            expect(result.Data).toBeDefined()
            expect(result.Event).toBeDefined()
            expect(result.Status).toBeDefined()
            expect(result.Error).toBeDefined()
            expect(result.ReconnectAttempts).toBeDefined()
            expect(result.Close).toBeDefined()
            expect(result.Reconnect).toBeDefined()

            result.Close()
        )
    )

    it "returns accessors that are callable" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(url = "http://localhost:9999/test")

            expect(jsTypeof result.Data).toEqual("function")
            expect(jsTypeof result.Event).toEqual("function")
            expect(jsTypeof result.Status).toEqual("function")
            expect(jsTypeof result.Error).toEqual("function")
            expect(jsTypeof result.ReconnectAttempts).toEqual("function")
            expect(jsTypeof result.Close).toEqual("function")

            result.Close()
        )
    )

    it "status transitions to Closed on connection failure" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(url = "http://localhost:9999/test")

            // EventSource immediately fails to connect to non-existent URL
            expect(unbox<string> (result.Status())).toEqual("CLOSED")

            result.Close()
        )
    )

    it "initial data is None" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(url = "http://localhost:9999/test")

            expect(result.Data()).toBeUndefined()

            result.Close()
        )
    )

    it "initial event is None" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(url = "http://localhost:9999/test")

            expect(result.Event()).toBeUndefined()

            result.Close()
        )
    )

    it "initial reconnect attempts is 0" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(url = "http://localhost:9999/test")

            expect(result.ReconnectAttempts()).toEqual(0)

            result.Close()
        )
    )
)

// =============================================================================
// useEventSource with Options Tests
// =============================================================================

describe "useEventSource with options (unqualified)" (fun () ->

    it "accepts events parameter" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(
                url = "http://localhost:9999/test",
                events = [| "notification"; "alert" |]
            )

            expect(result.Close).toBeDefined()
            result.Close()
        )
    )

    it "accepts withCredentials parameter" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(
                url = "http://localhost:9999/test",
                withCredentials = true
            )

            expect(result.Close).toBeDefined()
            result.Close()
        )
    )

    it "accepts autoReconnect parameter" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(
                url = "http://localhost:9999/test",
                autoReconnect = true
            )

            expect(result.Close).toBeDefined()
            result.Close()
        )
    )

    it "accepts maxReconnectAttempts parameter" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(
                url = "http://localhost:9999/test",
                autoReconnect = true,
                maxReconnectAttempts = 3
            )

            expect(result.Close).toBeDefined()
            result.Close()
        )
    )

    it "accepts reconnectDelay parameter" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(
                url = "http://localhost:9999/test",
                autoReconnect = true,
                reconnectDelay = 1000
            )

            expect(result.Close).toBeDefined()
            result.Close()
        )
    )

    it "accepts all parameters together" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(
                url = "http://localhost:9999/test",
                events = [| "custom-event" |],
                withCredentials = true,
                autoReconnect = true,
                maxReconnectAttempts = 5,
                reconnectDelay = 2000
            )

            expect(result.Data).toBeDefined()
            expect(result.Event).toBeDefined()
            expect(result.Status).toBeDefined()
            expect(result.Close).toBeDefined()

            result.Close()
        )
    )
)

// =============================================================================
// Close and Reconnect Tests
// =============================================================================

describe "useEventSource Close and Reconnect (unqualified)" (fun () ->

    it "Close sets status to Closed" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(url = "http://localhost:9999/test")

            result.Close()

            expect(unbox<string> (result.Status())).toEqual("CLOSED")
        )
    )

    it "Reconnect is callable" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(url = "http://localhost:9999/test")

            expect(jsTypeof result.Reconnect).toEqual("function")

            result.Close()
        )
    )

    it "Reconnect resets attempt counter" (fun () ->
        Solid.createRoot (fun _ ->
            let result = useEventSource(url = "http://localhost:9999/test")

            result.Close()
            expect(unbox<string> (result.Status())).toEqual("CLOSED")

            result.Reconnect()
            // Reconnect resets the attempt counter
            expect(result.ReconnectAttempts()).toEqual(0)
            // Status will be CLOSED since connection to non-existent URL fails immediately
            expect(unbox<string> (result.Status())).toEqual("CLOSED")

            result.Close()
        )
    )
)
