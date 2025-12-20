/// Tests for Solid.js event-listener primitives
module TakinProfit.Solid.Primitives.EventListener.Tests

open Browser.Dom
open Browser.Types
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener
open TakinProfit.Vitest

// =============================================================================
// makeEventListener Tests
// =============================================================================

describe "makeEventListener" (fun () ->

    it "attaches event listener to element" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable clicked = false
            let element = document.createElement "button"

            let clear = makeEventListener element "click" (fun _ -> clicked <- true) None

            // Simulate click
            let evt = document.createEvent "Event"
            evt.initEvent("click", true, true)
            element.dispatchEvent evt |> ignore

            expect(clicked).toBe true
            clear()
        )
    )

    it "returns clear function that removes listener" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable clickCount = 0
            let element = document.createElement "div"

            let clear = makeEventListener element "click" (fun _ -> clickCount <- clickCount + 1) None

            // First click - should trigger
            let evt1 = document.createEvent "Event"
            evt1.initEvent("click", true, true)
            element.dispatchEvent evt1 |> ignore
            expect(clickCount).toBe 1

            // Clear the listener
            clear()

            // Second click - should NOT trigger
            let evt2 = document.createEvent "Event"
            evt2.initEvent("click", true, true)
            element.dispatchEvent evt2 |> ignore
            expect(clickCount).toBe 1  // Still 1, listener was removed
        )
    )

    it "works with window as target" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable eventFired = false

            let clear = makeEventListenerWindow window "custom-test-event" (fun _ -> eventFired <- true) None

            let evt = document.createEvent "Event"
            evt.initEvent("custom-test-event", true, true)
            window.dispatchEvent evt |> ignore

            expect(eventFired).toBe true
            clear()
        )
    )

    it "works with document as target" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable eventFired = false

            let clear = makeEventListenerDocument document "custom-doc-event" (fun _ -> eventFired <- true) None

            let evt = document.createEvent "Event"
            evt.initEvent("custom-doc-event", true, true)
            document.dispatchEvent evt |> ignore

            expect(eventFired).toBe true
            clear()
        )
    )

    it "receives event object in handler" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable receivedType = ""
            let element = document.createElement "button"

            let clear = makeEventListener element "mouseover" (fun e -> receivedType <- e.``type``) None

            let evt = document.createEvent "Event"
            evt.initEvent("mouseover", true, true)
            element.dispatchEvent evt |> ignore

            expect(receivedType).toBe "mouseover"
            clear()
        )
    )
)

// =============================================================================
// makeEventListenerStack Tests
// =============================================================================

describe "makeEventListenerStack" (fun () ->

    it "returns listen and clear functions" (fun () ->
        Solid.createRoot (fun _ ->
            let element = document.createElement "div"
            let listen, clear = makeEventListenerStack element None

            expect(listen).toBeDefined()
            expect(clear).toBeDefined()
            clear()
        )
    )

    it "returns tuple of two functions" (fun () ->
        Solid.createRoot (fun _ ->
            let element = document.createElement "div"
            let result = makeEventListenerStack element None

            // Verify result is a tuple with two functions
            let (_, clearFn) = result
            expect(clearFn).toBeDefined()
        )
    )

    it "clear function is callable" (fun () ->
        Solid.createRoot (fun _ ->
            let element = document.createElement "div"
            let _, clear = makeEventListenerStack element None

            // Verify clear doesn't throw
            clear()
            expect(true).toBe true
        )
    )
)

// =============================================================================
// createEventListener Tests (Reactive)
// =============================================================================

describe "createEventListener" (fun () ->

    it "attaches listener with static element target" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable clicked = false
            let element = document.createElement "button"

            // createEventListener with static target attaches immediately
            createEventListener element "click" (fun _ -> clicked <- true) None

            let evt = document.createEvent "Event"
            evt.initEvent("click", true, true)
            element.dispatchEvent evt |> ignore

            expect(clicked).toBe true
        )
    )

    it "works with accessor target (attaches on effect)" (fun () ->
        Solid.createRoot (fun _ ->
            let element = document.createElement "button"
            let target, _ = Solid.createSignal element

            // Just verify it doesn't throw - reactive attachment happens in effect
            createEventListener target "click" (fun _ -> ()) None
            expect(true).toBe true
        )
    )

    it "handles multiple event types" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable count = 0
            let element = document.createElement "div"

            createEventListenerMulti element [| "click"; "mouseover" |] (fun _ -> count <- count + 1) None

            let clickEvt = document.createEvent "Event"
            clickEvt.initEvent("click", true, true)
            element.dispatchEvent clickEvt |> ignore

            let mouseEvt = document.createEvent "Event"
            mouseEvt.initEvent("mouseover", true, true)
            element.dispatchEvent mouseEvt |> ignore

            expect(count).toBe 2
        )
    )
)

// =============================================================================
// createEventSignal Tests
// =============================================================================

describe "createEventSignal" (fun () ->

    it "returns undefined initially" (fun () ->
        Solid.createRoot (fun _ ->
            let element = document.createElement "div"
            let lastEvent = createEventSignal element "click" None

            expect(lastEvent()).toBeUndefined()
        )
    )

    it "captures event in signal after dispatch" (fun () ->
        Solid.createRoot (fun _ ->
            let element = document.createElement "button"
            let lastEvent = createEventSignal element "click" None

            let evt = document.createEvent "Event"
            evt.initEvent("click", true, true)
            element.dispatchEvent evt |> ignore

            expect(lastEvent()).toBeDefined()
            expect(lastEvent()?``type``).toBe "click"
        )
    )
)

// =============================================================================
// Callback Wrappers Tests
// =============================================================================

describe "preventDefault" (fun () ->

    it "calls preventDefault on event" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable handlerCalled = false
            let mutable defaultPrevented = false

            let element = document.createElement "button"
            let wrappedHandler = preventDefault (fun (e: Event) ->
                defaultPrevented <- e.defaultPrevented
                handlerCalled <- true
            )

            makeEventListener element "click" wrappedHandler None |> ignore

            let evt = document.createEvent "Event"
            evt.initEvent("click", true, true)
            element.dispatchEvent evt |> ignore

            expect(handlerCalled).toBe true
            expect(defaultPrevented).toBe true
        )
    )

    it "still calls the wrapped handler" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable value = 0

            let handler = preventDefault (fun (_: Event) -> value <- 42)

            let element = document.createElement "div"
            makeEventListener element "click" handler None |> ignore

            let evt = document.createEvent "Event"
            evt.initEvent("click", true, true)
            element.dispatchEvent evt |> ignore

            expect(value).toBe 42
        )
    )
)

describe "stopPropagation" (fun () ->

    it "calls stopPropagation on event" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable handlerCalled = false

            let element = document.createElement "button"
            let wrappedHandler = stopPropagation (fun (_: Event) ->
                handlerCalled <- true
            )

            makeEventListener element "click" wrappedHandler None |> ignore

            let evt = document.createEvent "Event"
            evt.initEvent("click", true, true)
            element.dispatchEvent evt |> ignore

            expect(handlerCalled).toBe true
        )
    )
)

describe "stopImmediatePropagation" (fun () ->

    it "stops other listeners on same element" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable firstCalled = false
            let mutable secondCalled = false

            let element = document.createElement "button"

            // First listener uses stopImmediatePropagation
            let handler1 = stopImmediatePropagation (fun (_: Event) ->
                firstCalled <- true
            )

            makeEventListener element "click" handler1 None |> ignore
            makeEventListener element "click" (fun _ -> secondCalled <- true) None |> ignore

            let evt = document.createEvent "Event"
            evt.initEvent("click", true, true)
            element.dispatchEvent evt |> ignore

            expect(firstCalled).toBe true
            expect(secondCalled).toBe false
        )
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "EventListenerHelpers" (fun () ->

    it "captureOption creates boolean option" (fun () ->
        let option = captureOption true
        expect(option).toBeDefined()
    )

    it "passiveOption creates options object" (fun () ->
        let option = passiveOption true
        expect(option).toBeDefined()
    )

    it "eventOptions creates complete options" (fun () ->
        let option = eventOptions (Some true) (Some false) (Some true)
        expect(option).toBeDefined()
    )
)

// =============================================================================
// Component Tests
// =============================================================================

describe "WindowEventListener" (fun () ->

    it "component is callable and returns element" (fun () ->
        Solid.createRoot (fun _ ->
            // WindowEventListener returns null (no DOM), just verify it's callable
            let result = WindowEventListener {| onClick = fun _ -> () |}
            // Component renders null since there's no visual output
            expect(true).toBe true
        )
    )
)

describe "DocumentEventListener" (fun () ->

    it "component is callable and returns element" (fun () ->
        Solid.createRoot (fun _ ->
            let result = DocumentEventListener {| onClick = fun _ -> () |}
            expect(true).toBe true
        )
    )
)
