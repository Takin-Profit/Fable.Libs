/// Tests for solid-devtools main bindings
module TakinProfit.SolidDevtools.Tests

open TakinProfit.SolidDevtools
open TakinProfit.Vitest

// =============================================================================
// SolidDevtools Module Tests
// =============================================================================

describe "SolidDevtools" (fun () ->

    it "setup is defined" (fun () ->
        expect(SolidDevtools.setup).toBeDefined()
    )

    it "isAvailable is defined" (fun () ->
        expect(SolidDevtools.isAvailable).toBeDefined()
    )

    it "isAvailable returns a boolean" (fun () ->
        let result = SolidDevtools.isAvailable()
        expect(result = true || result = false).toBe true
    )
)
