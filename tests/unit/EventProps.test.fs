/// Tests for Solid.js EventProps primitives
module TakinProfit.Solid.Primitives.EventProps.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventProps
open TakinProfit.Vitest

// =============================================================================
// createEventProps Tests
// =============================================================================

describe "createEventProps" (fun () ->

    it "is defined" (fun () ->
        expect(createEventProps).toBeDefined()
    )

    it "returns a tuple of store and props" (fun () ->
        let events, eventProps = createEventProps [| "click" |]
        expect(events).toBeDefined()
        expect(eventProps).toBeDefined()
    )

    it "works with multiple event names" (fun () ->
        let events, eventProps = createEventProps [| "mousedown"; "mousemove"; "mouseup" |]
        expect(events).toBeDefined()
        expect(eventProps).toBeDefined()
    )
)

// =============================================================================
// Preset Helpers Tests
// =============================================================================

describe "EventProps Preset Helpers" (fun () ->

    it "createMouseEventProps is defined" (fun () ->
        expect(createMouseEventProps).toBeDefined()
    )

    it "createMouseEventProps returns store and props" (fun () ->
        let events, eventProps = createMouseEventProps()
        expect(events).toBeDefined()
        expect(eventProps).toBeDefined()
    )

    it "createTouchEventProps is defined" (fun () ->
        expect(createTouchEventProps).toBeDefined()
    )

    it "createTouchEventProps returns store and props" (fun () ->
        let events, eventProps = createTouchEventProps()
        expect(events).toBeDefined()
        expect(eventProps).toBeDefined()
    )

    it "createPointerEventProps is defined" (fun () ->
        expect(createPointerEventProps).toBeDefined()
    )

    it "createPointerEventProps returns store and props" (fun () ->
        let events, eventProps = createPointerEventProps()
        expect(events).toBeDefined()
        expect(eventProps).toBeDefined()
    )

    it "createKeyboardEventProps is defined" (fun () ->
        expect(createKeyboardEventProps).toBeDefined()
    )

    it "createKeyboardEventProps returns store and props" (fun () ->
        let events, eventProps = createKeyboardEventProps()
        expect(events).toBeDefined()
        expect(eventProps).toBeDefined()
    )

    it "createFocusEventProps is defined" (fun () ->
        expect(createFocusEventProps).toBeDefined()
    )

    it "createFocusEventProps returns store and props" (fun () ->
        let events, eventProps = createFocusEventProps()
        expect(events).toBeDefined()
        expect(eventProps).toBeDefined()
    )

    it "createDragEventProps is defined" (fun () ->
        expect(createDragEventProps).toBeDefined()
    )

    it "createDragEventProps returns store and props" (fun () ->
        let events, eventProps = createDragEventProps()
        expect(events).toBeDefined()
        expect(eventProps).toBeDefined()
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "EventPropsHelpers" (fun () ->

    it "getEventTimestamp is defined" (fun () ->
        expect(getEventTimestamp).toBeDefined()
    )

    it "getEventTimestamp returns None for None" (fun () ->
        let result = getEventTimestamp None
        expect(result.IsNone).toBe true
    )

    it "isAfter is defined" (fun () ->
        expect(isAfter).toBeDefined()
    )

    it "isAfter returns false when both are None" (fun () ->
        let result = isAfter None None
        expect(result).toBe false
    )

    it "getClientX is defined" (fun () ->
        expect(getClientX).toBeDefined()
    )

    it "getClientY is defined" (fun () ->
        expect(getClientY).toBeDefined()
    )

    it "getClientPosition is defined" (fun () ->
        expect(getClientPosition).toBeDefined()
    )

    it "getKey is defined" (fun () ->
        expect(getKey).toBeDefined()
    )

    it "isKeyPressed is defined" (fun () ->
        expect(isKeyPressed).toBeDefined()
    )
)
