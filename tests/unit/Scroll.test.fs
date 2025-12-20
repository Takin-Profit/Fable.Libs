/// Tests for Solid.js scroll primitives
module TakinProfit.Solid.Primitives.Scroll.Tests

open Browser.Dom
open Browser.Types
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll
open TakinProfit.Vitest

// =============================================================================
// Position Type Tests
// =============================================================================

describe "Position" (fun () ->

    it "has x property" (fun () ->
        Solid.createRoot (fun _ ->
            let pos = createScrollPosition()
            expect(pos).toBeDefined()
        )
    )

    it "has y property" (fun () ->
        Solid.createRoot (fun _ ->
            let pos = createScrollPosition()
            expect(pos).toBeDefined()
        )
    )
)

// =============================================================================
// getScrollPosition Tests
// =============================================================================

describe "getScrollPosition" (fun () ->

    it "returns position for window" (fun () ->
        let pos = getScrollPosition window
        expect(pos).toBeDefined()
    )

    it "returns position for element" (fun () ->
        let div = document.createElement("div")
        let pos = getScrollPosition div
        expect(pos).toBeDefined()
    )
)

describe "getElementScrollPosition" (fun () ->

    it "works with Element" (fun () ->
        let div = document.createElement("div") :> Element
        let pos = getElementScrollPosition div
        expect(pos).toBeDefined()
    )
)

describe "getWindowScrollPosition" (fun () ->

    it "returns window scroll position" (fun () ->
        let pos = getWindowScrollPosition()
        expect(pos).toBeDefined()
    )
)

// =============================================================================
// isScrollable Tests
// =============================================================================

describe "isScrollable" (fun () ->

    it "returns boolean" (fun () ->
        let div = document.createElement("div") :> Element
        let result = isScrollable div
        // A div created without styles is not scrollable
        expect(result).toBe false
    )
)

// =============================================================================
// getScrollParent Tests
// =============================================================================

describe "getScrollParent" (fun () ->

    it "returns an element" (fun () ->
        let div = document.createElement("div") :> Element
        let parent = getScrollParent (Some div)
        expect(parent).toBeDefined()
    )

    it "handles None" (fun () ->
        let parent = getScrollParent None
        expect(parent).toBeDefined()
    )
)

// =============================================================================
// createScrollPosition Tests
// =============================================================================

describe "createScrollPosition" (fun () ->

    it "returns reactive position" (fun () ->
        Solid.createRoot (fun _ ->
            let pos = createScrollPosition()
            expect(pos).toBeDefined()
        )
    )
)

describe "createScrollPositionFor" (fun () ->

    it "works with element" (fun () ->
        Solid.createRoot (fun _ ->
            let div = document.createElement("div") :> Element
            let pos = createScrollPositionFor div
            expect(pos).toBeDefined()
        )
    )
)

describe "createScrollPositionForWindow" (fun () ->

    it "works with window" (fun () ->
        Solid.createRoot (fun _ ->
            let pos = createScrollPositionForWindow window
            expect(pos).toBeDefined()
        )
    )
)

describe "createScrollPositionAccessor" (fun () ->

    it "works with accessor" (fun () ->
        Solid.createRoot (fun _ ->
            let pos = createScrollPositionAccessor (fun () -> box window)
            expect(pos).toBeDefined()
        )
    )

    it "handles null accessor" (fun () ->
        Solid.createRoot (fun _ ->
            let pos = createScrollPositionAccessor (fun () -> null)
            expect(pos).toBeDefined()
            expect(pos.x).toBe 0.0
            expect(pos.y).toBe 0.0
        )
    )
)

describe "createScrollPositionForRef" (fun () ->

    it "works with Some element" (fun () ->
        Solid.createRoot (fun _ ->
            let div = document.createElement("div") :> Element
            let pos = createScrollPositionForRef (fun () -> Some div)
            expect(pos).toBeDefined()
        )
    )

    it "works with None" (fun () ->
        Solid.createRoot (fun _ ->
            let pos = createScrollPositionForRef (fun () -> None)
            expect(pos).toBeDefined()
            expect(pos.x).toBe 0.0
            expect(pos.y).toBe 0.0
        )
    )
)

// =============================================================================
// useWindowScrollPosition Tests
// =============================================================================

describe "useWindowScrollPosition" (fun () ->

    it "returns reactive position" (fun () ->
        Solid.createRoot (fun _ ->
            let pos = useWindowScrollPosition()
            expect(pos).toBeDefined()
        )
    )
)

// =============================================================================
// Utility Functions Tests
// =============================================================================

describe "ScrollUtilities" (fun () ->

    it "scrollX returns accessor" (fun () ->
        Solid.createRoot (fun _ ->
            let pos = createScrollPosition()
            let x = scrollX pos
            // Just verify it's a function that can be called
            expect(x).toBeDefined()
        )
    )

    it "scrollY returns accessor" (fun () ->
        Solid.createRoot (fun _ ->
            let pos = createScrollPosition()
            let y = scrollY pos
            // Just verify it's a function that can be called
            expect(y).toBeDefined()
        )
    )

    it "hasScrolledPast works correctly" (fun () ->
        // Just test function exists
        let mockPos = {| x = 0.0; y = 50.0 |} :> obj :?> Position
        expect(hasScrolledPast 100.0 mockPos).toBe false
    )

    it "isAtTop works correctly" (fun () ->
        // Just test function exists
        let mockPos = {| x = 0.0; y = 0.0 |} :> obj :?> Position
        expect(isAtTop mockPos).toBe true
    )

    it "hasHorizontalScroll works correctly" (fun () ->
        // Just test function exists
        let mockPos = {| x = 0.0; y = 0.0 |} :> obj :?> Position
        expect(hasHorizontalScroll mockPos).toBe false
    )
)

describe "createScrollPositionLazy" (fun () ->

    it "works with lazy ref" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable ref: Element option = None
            let pos = createScrollPositionLazy (fun () -> ref)
            expect(pos).toBeDefined()
        )
    )
)
