/// Tests for Solid.js active element primitives
module TakinProfit.Solid.Primitives.ActiveElement.Tests

open Browser.Dom
open Browser.Types
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement
open TakinProfit.Vitest

// =============================================================================
// makeActiveElementListener Tests
// =============================================================================

describe "makeActiveElementListener" (fun () ->

    it "returns a clear function" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable lastElement: Element option = None
            let clear = makeActiveElementListener (fun el -> lastElement <- el)
            expect(clear).toBeDefined()
            clear()
        )
    )

    it "can be cleared immediately" (fun () ->
        Solid.createRoot (fun _ ->
            let clear = makeActiveElementListener (fun _ -> ())
            clear()
            expect(true).toBe true
        )
    )
)

// =============================================================================
// makeFocusListener Tests
// =============================================================================

describe "makeFocusListener" (fun () ->

    it "returns a clear function" (fun () ->
        Solid.createRoot (fun _ ->
            let el = document.createElement("input")
            let mutable focused = false
            let clear = makeFocusListener el (fun f -> focused <- f) true
            expect(clear).toBeDefined()
            clear()
        )
    )

    it "accepts useCapture parameter" (fun () ->
        Solid.createRoot (fun _ ->
            let el = document.createElement("input")
            let clear1 = makeFocusListener el (fun _ -> ()) true
            let clear2 = makeFocusListener el (fun _ -> ()) false
            expect(clear1).toBeDefined()
            expect(clear2).toBeDefined()
            clear1()
            clear2()
        )
    )
)

describe "makeFocusListenerDefault" (fun () ->

    it "works without useCapture" (fun () ->
        Solid.createRoot (fun _ ->
            let el = document.createElement("input")
            let clear = makeFocusListenerDefault el (fun _ -> ())
            expect(clear).toBeDefined()
            clear()
        )
    )
)

// =============================================================================
// createActiveElement Tests
// =============================================================================

describe "createActiveElement" (fun () ->

    it "returns an accessor" (fun () ->
        Solid.createRoot (fun _ ->
            let activeEl = createActiveElement()
            expect(activeEl).toBeDefined()
        )
    )

    it "accessor returns Element option" (fun () ->
        Solid.createRoot (fun _ ->
            let activeEl = createActiveElement()
            // Initially may be None if no element is focused
            let _result = activeEl()
            expect(true).toBe true // Just verify it doesn't throw
        )
    )
)

// =============================================================================
// createFocusSignal Tests
// =============================================================================

describe "createFocusSignal" (fun () ->

    it "returns a boolean accessor" (fun () ->
        Solid.createRoot (fun _ ->
            let el = document.createElement("input")
            let isFocused = createFocusSignal el
            expect(isFocused).toBeDefined()
        )
    )

    it "starts as false for unfocused element" (fun () ->
        Solid.createRoot (fun _ ->
            let el = document.createElement("input")
            let isFocused = createFocusSignal el
            // Element not in DOM so not focused
            expect(isFocused()).toBe false
        )
    )
)

describe "createFocusSignalAccessor" (fun () ->

    it "works with accessor target" (fun () ->
        Solid.createRoot (fun _ ->
            let el = document.createElement("input") :> Element
            let elAccessor : Accessor<Element> = fun () -> el
            let isFocused = createFocusSignalAccessor elAccessor
            expect(isFocused).toBeDefined()
        )
    )
)

// =============================================================================
// focus Directive Tests
// =============================================================================

describe "focus directive" (fun () ->

    it "focus directive is defined" (fun () ->
        expect(focus).toBeDefined()
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "ActiveElementHelpers" (fun () ->

    it "trackFocus returns accessor and clear function" (fun () ->
        Solid.createRoot (fun _ ->
            let el = document.createElement("input")
            let isFocused, clear = trackFocus el
            expect(isFocused).toBeDefined()
            expect(clear).toBeDefined()
            clear()
        )
    )

    it "trackFocus starts as false" (fun () ->
        Solid.createRoot (fun _ ->
            let el = document.createElement("input")
            let isFocused, clear = trackFocus el
            expect(isFocused()).toBe false
            clear()
        )
    )

    it "trackActiveElement returns accessor and clear function" (fun () ->
        Solid.createRoot (fun _ ->
            let activeEl, clear = trackActiveElement()
            expect(activeEl).toBeDefined()
            expect(clear).toBeDefined()
            clear()
        )
    )
)
