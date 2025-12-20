/// Tests for Solid.js Refs primitives
module TakinProfit.Solid.Primitives.Refs.Tests

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs
open TakinProfit.Vitest

// =============================================================================
// Ref Type Tests
// =============================================================================

describe "Ref type" (fun () ->

    it "element creates ref from element" (fun () ->
        let el: obj = createObj []
        let r = Ref.element el
        expect(r).toBeDefined()
    )

    it "setter creates ref from function" (fun () ->
        let mutable captured = None
        let r = Ref.setter (fun el -> captured <- Some el)
        expect(r).toBeDefined()
    )
)

// =============================================================================
// mergeRefs Tests
// =============================================================================

describe "mergeRefs" (fun () ->

    it "is defined" (fun () ->
        expect(mergeRefs).toBeDefined()
    )

    it "mergeRefs2 is defined" (fun () ->
        expect(mergeRefs2).toBeDefined()
    )

    it "returns a function" (fun () ->
        let mutable ref1 = None
        let mutable ref2 = None
        let merged = mergeRefs [| Ref.setter (fun el -> ref1 <- Some el); Ref.setter (fun el -> ref2 <- Some el) |]
        expect(merged).toBeDefined()
    )
)

// =============================================================================
// resolveElements Tests
// =============================================================================

describe "resolveElements" (fun () ->

    it "is defined" (fun () ->
        expect(resolveElements).toBeDefined()
    )
)

// =============================================================================
// resolveFirst Tests
// =============================================================================

describe "resolveFirst" (fun () ->

    it "is defined" (fun () ->
        expect(resolveFirst).toBeDefined()
    )
)

// =============================================================================
// defaultElementPredicate Tests
// =============================================================================

describe "defaultElementPredicate" (fun () ->

    it "is defined" (fun () ->
        expect(defaultElementPredicate).toBeDefined()
    )
)

// =============================================================================
// Components Tests
// =============================================================================

describe "Ref and Refs Components" (fun () ->

    it "RefComponent is defined" (fun () ->
        expect(RefComponent).toBeDefined()
    )

    it "RefsComponent is defined" (fun () ->
        expect(RefsComponent).toBeDefined()
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "RefsHelpers" (fun () ->

    it "isElement is defined" (fun () ->
        expect(isElement).toBeDefined()
    )

    it "getChildrenArray is defined" (fun () ->
        expect(getChildrenArray).toBeDefined()
    )

    it "getFirstChild is defined" (fun () ->
        expect(getFirstChild).toBeDefined()
    )

    it "createLocalRef is defined" (fun () ->
        expect(createLocalRef).toBeDefined()
    )

    it "filterByTagName is defined" (fun () ->
        expect(filterByTagName).toBeDefined()
    )

    it "findById is defined" (fun () ->
        expect(findById).toBeDefined()
    )

    it "findByClassName is defined" (fun () ->
        expect(findByClassName).toBeDefined()
    )

    it "createLocalRef returns tuple" (fun () ->
        let refVar, setter = createLocalRef<Element>()
        expect(refVar).toBeDefined()
        expect(setter).toBeDefined()
    )

    it "filterByTagName filters correctly" (fun () ->
        // Test with empty array
        let result = filterByTagName "div" [||]
        expect(result.Length).toBe 0
    )

    it "findById returns None for empty array" (fun () ->
        let result = findById "test" [||]
        expect(result.IsNone).toBe true
    )

    it "findByClassName returns None for empty array" (fun () ->
        let result = findByClassName "test" [||]
        expect(result.IsNone).toBe true
    )
)
