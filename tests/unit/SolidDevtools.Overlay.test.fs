/// Tests for solid-devtools Overlay bindings
module TakinProfit.SolidDevtools.Overlay.Tests

open TakinProfit.SolidDevtools.Overlay
open TakinProfit.Vitest

// =============================================================================
// OverlayOptions Tests
// =============================================================================

describe "OverlayOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = OverlayOptions.empty
        expect(opts.defaultOpen).toBe None
        expect(opts.alwaysOpen).toBe None
        expect(opts.noPadding).toBe None
    )

    it "defaultOpen creates options with defaultOpen" (fun () ->
        let opts = OverlayOptions.defaultOpen
        expect(opts.defaultOpen).toBe (Some true)
    )

    it "alwaysOpen creates options with alwaysOpen" (fun () ->
        let opts = OverlayOptions.alwaysOpen
        expect(opts.alwaysOpen).toBe (Some true)
    )

    it "withDefaultOpen sets defaultOpen" (fun () ->
        let opts = OverlayOptions.empty |> OverlayOptions.withDefaultOpen true
        expect(opts.defaultOpen).toBe (Some true)
    )

    it "withAlwaysOpen sets alwaysOpen" (fun () ->
        let opts = OverlayOptions.empty |> OverlayOptions.withAlwaysOpen true
        expect(opts.alwaysOpen).toBe (Some true)
    )

    it "withNoPadding sets noPadding" (fun () ->
        let opts = OverlayOptions.empty |> OverlayOptions.withNoPadding true
        expect(opts.noPadding).toBe (Some true)
    )

    it "toJsObj is defined" (fun () ->
        expect(OverlayOptions.toJsObj).toBeDefined()
    )
)

// =============================================================================
// Overlay Functions Tests
// =============================================================================

describe "Overlay Functions" (fun () ->

    it "attachDevtoolsOverlay is defined" (fun () ->
        expect(attachDevtoolsOverlay).toBeDefined()
    )

    it "attachDevtoolsOverlayWith is defined" (fun () ->
        expect(attachDevtoolsOverlayWith).toBeDefined()
    )

    it "attachAndShowOverlay is defined" (fun () ->
        expect(attachAndShowOverlay).toBeDefined()
    )

    it "attachPermanentOverlay is defined" (fun () ->
        expect(attachPermanentOverlay).toBeDefined()
    )
)
