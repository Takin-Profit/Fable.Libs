/// Tests for Solid.js MutationObserver primitives
module TakinProfit.Solid.Primitives.MutationObserver.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver
open TakinProfit.Vitest

// =============================================================================
// MutationObserverOptions Tests
// =============================================================================

describe "MutationObserverOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = MutationObserverOptions.empty
        expect(opts.attributes).toBe None
        expect(opts.childList).toBe None
        expect(opts.subtree).toBe None
    )

    it "attributes creates attribute-watching options" (fun () ->
        let opts = MutationObserverOptions.attributes
        expect(opts.attributes).toBe (Some true)
    )

    it "childList creates child-watching options" (fun () ->
        let opts = MutationObserverOptions.childList
        expect(opts.childList).toBe (Some true)
    )

    it "attributesSubtree includes subtree" (fun () ->
        let opts = MutationObserverOptions.attributesSubtree
        expect(opts.attributes).toBe (Some true)
        expect(opts.subtree).toBe (Some true)
    )

    it "childListSubtree includes subtree" (fun () ->
        let opts = MutationObserverOptions.childListSubtree
        expect(opts.childList).toBe (Some true)
        expect(opts.subtree).toBe (Some true)
    )

    it "characterData creates character-watching options" (fun () ->
        let opts = MutationObserverOptions.characterData
        expect(opts.characterData).toBe (Some true)
    )

    it "all enables all mutation types" (fun () ->
        let opts = MutationObserverOptions.all
        expect(opts.attributes).toBe (Some true)
        expect(opts.childList).toBe (Some true)
        expect(opts.characterData).toBe (Some true)
        expect(opts.subtree).toBe (Some true)
    )

    it "toJsObj converts to JavaScript object" (fun () ->
        let opts = MutationObserverOptions.attributes
        let jsObj = MutationObserverOptions.toJsObj opts
        expect(jsObj?attributes).toBe true
    )
)

// =============================================================================
// createMutationObserver Tests
// =============================================================================

describe "createMutationObserver" (fun () ->

    it "is defined" (fun () ->
        expect(createMutationObserver).toBeDefined()
    )

    it "createMutationObserverMany is defined" (fun () ->
        expect(createMutationObserverMany).toBeDefined()
    )

    it "createMutationObserverEmpty is defined" (fun () ->
        expect(createMutationObserverEmpty).toBeDefined()
    )
)

// =============================================================================
// Directive Tests
// =============================================================================

describe "mutationObserver directive" (fun () ->

    it "is defined" (fun () ->
        expect(mutationObserver).toBeDefined()
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "MutationObserverHelpers" (fun () ->

    it "observeAttributes is defined" (fun () ->
        expect(observeAttributes).toBeDefined()
    )

    it "observeChildList is defined" (fun () ->
        expect(observeChildList).toBeDefined()
    )

    it "observeSubtree is defined" (fun () ->
        expect(observeSubtree).toBeDefined()
    )

    it "nodeListToArray is defined" (fun () ->
        expect(nodeListToArray).toBeDefined()
    )

    it "getAddedNodes is defined" (fun () ->
        expect(getAddedNodes).toBeDefined()
    )

    it "getRemovedNodes is defined" (fun () ->
        expect(getRemovedNodes).toBeDefined()
    )

    it "getAttributeMutations is defined" (fun () ->
        expect(getAttributeMutations).toBeDefined()
    )

    it "getChildListMutations is defined" (fun () ->
        expect(getChildListMutations).toBeDefined()
    )

    it "getCharacterDataMutations is defined" (fun () ->
        expect(getCharacterDataMutations).toBeDefined()
    )
)
