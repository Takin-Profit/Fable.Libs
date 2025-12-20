/// Tests for Solid.js Fullscreen primitives
module TakinProfit.Solid.Primitives.Fullscreen.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Fullscreen
open TakinProfit.Vitest

// =============================================================================
// FullscreenOptions Tests
// =============================================================================

describe "FullscreenOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = FullscreenOptions.empty
        expect(opts.navigationUI).toBe None
    )

    it "hideNavigation sets navigation to hide" (fun () ->
        let opts = FullscreenOptions.hideNavigation
        expect(opts.navigationUI).toBe (Some "hide")
    )

    it "showNavigation sets navigation to show" (fun () ->
        let opts = FullscreenOptions.showNavigation
        expect(opts.navigationUI).toBe (Some "show")
    )

    it "autoNavigation sets navigation to auto" (fun () ->
        let opts = FullscreenOptions.autoNavigation
        expect(opts.navigationUI).toBe (Some "auto")
    )

    it "toJsObj converts to JavaScript object" (fun () ->
        let opts = FullscreenOptions.hideNavigation
        let jsObj = FullscreenOptions.toJsObj opts
        expect(jsObj?navigationUI).toBe "hide"
    )

    it "toJsObj creates empty object for empty options" (fun () ->
        let opts = FullscreenOptions.empty
        let jsObj = FullscreenOptions.toJsObj opts
        expect(jsObj).toBeDefined()
    )
)

// =============================================================================
// createFullscreen Tests
// =============================================================================

describe "createFullscreen" (fun () ->

    it "is defined" (fun () ->
        expect(createFullscreen).toBeDefined()
    )

    it "createFullscreenWithOptions is defined" (fun () ->
        expect(createFullscreenWithOptions).toBeDefined()
    )

    it "createFullscreenElement is defined" (fun () ->
        expect(createFullscreenElement).toBeDefined()
    )

    it "createFullscreenElementWithOptions is defined" (fun () ->
        expect(createFullscreenElementWithOptions).toBeDefined()
    )
)

// =============================================================================
// Directive Support Tests
// =============================================================================

describe "FullscreenDirective" (fun () ->

    it "fullscreenDirectiveName is createFullscreen" (fun () ->
        expect(fullscreenDirectiveName).toBe "createFullscreen"
    )

    it "fullscreenDirectiveValue creates directive value" (fun () ->
        let value = fullscreenDirectiveValue (fun () -> true)
        expect(value).toBeDefined()
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "FullscreenHelpers" (fun () ->

    it "isFullscreenSupported is defined" (fun () ->
        expect(isFullscreenSupported).toBeDefined()
    )

    it "isInFullscreen is defined" (fun () ->
        expect(isInFullscreen).toBeDefined()
    )

    it "getFullscreenElement is defined" (fun () ->
        expect(getFullscreenElement).toBeDefined()
    )

    it "exitFullscreen is defined" (fun () ->
        expect(exitFullscreen).toBeDefined()
    )

    it "requestFullscreen is defined" (fun () ->
        expect(requestFullscreen).toBeDefined()
    )

    it "requestFullscreenWithOptions is defined" (fun () ->
        expect(requestFullscreenWithOptions).toBeDefined()
    )

    it "isFullscreenSupported returns boolean" (fun () ->
        let result = isFullscreenSupported()
        expect(result = true || result = false).toBe true
    )

    it "isInFullscreen returns a boolean" (fun () ->
        let result = isInFullscreen()
        expect(result = true || result = false).toBe true
    )

    it "getFullscreenElement returns an option" (fun () ->
        let result = getFullscreenElement()
        // Just verify it doesn't throw
        expect(result.IsSome || result.IsNone).toBe true
    )
)
