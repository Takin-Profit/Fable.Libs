/// Tests for unplugin-icons bindings
/// Note: Generated icon collection modules (CircleFlags, FaBrands, etc.) use virtual imports
/// like `~icons/circle-flags/ac` that require the unplugin-icons vite plugin.
/// These are build-time only - compilation success verifies the generated code is correct.
/// Runtime tests here only verify the Icon bindings module API.
module TakinProfit.UnpluginIcons.Tests

open TakinProfit.UnpluginIcons
open TakinProfit.Vitest

// =============================================================================
// Icon Collection Compilation Tests
// Note: The actual icon collection modules (CircleFlags, FaBrands, etc.) cannot
// be imported at test runtime because they use virtual imports like ~icons/...
// that require the unplugin-icons vite plugin. Compilation success of those
// modules is sufficient verification that the generated code is correct.
// =============================================================================

describe "unplugin-icons bindings" (fun () ->

    it "Icon module is defined" (fun () ->
        // Icon module compiles and is accessible
        expect(typeof<Icon>).toBeDefined()
    )

    it "Icon.icon function is defined" (fun () ->
        // Dynamic icon loading function
        expect(Icon.icon).toBeDefined()
    )

    it "Icon.custom function is defined" (fun () ->
        // Custom icon function
        expect(Icon.custom).toBeDefined()
    )
)

// =============================================================================
// Loaders Tests
// Note: Loaders module uses [<Import>] from "unplugin-icons/loaders" which is
// only available at build time (vite.config.ts). Runtime tests cannot import it.
// The Loaders module structure is verified by compilation success only.
// =============================================================================

