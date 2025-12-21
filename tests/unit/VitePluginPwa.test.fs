/// Tests for vite-plugin-pwa/solid bindings
module TakinProfit.Solid.VitePluginPwa.Tests

open TakinProfit.Solid.VitePluginPwa
open TakinProfit.Vitest

// =============================================================================
// RegisterSWOptions Tests
// =============================================================================

describe "RegisterSWOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = RegisterSWOptions.empty
        expect(opts.immediate).toBe None
        expect(opts.onNeedRefresh).toBe None
        expect(opts.onOfflineReady).toBe None
        expect(opts.onRegistered).toBe None
        expect(opts.onRegisteredSW).toBe None
        expect(opts.onRegisterError).toBe None
    )

    it "immediate creates options with immediate true" (fun () ->
        let opts = RegisterSWOptions.immediate
        expect(opts.immediate).toBe (Some true)
    )

    it "withOnNeedRefresh adds callback" (fun () ->
        let opts = RegisterSWOptions.empty |> RegisterSWOptions.withOnNeedRefresh (fun () -> ())
        expect(opts.onNeedRefresh.IsSome).toBe true
    )

    it "withOnOfflineReady adds callback" (fun () ->
        let opts = RegisterSWOptions.empty |> RegisterSWOptions.withOnOfflineReady (fun () -> ())
        expect(opts.onOfflineReady.IsSome).toBe true
    )

    it "withOnRegisteredSW adds callback" (fun () ->
        let opts = RegisterSWOptions.empty |> RegisterSWOptions.withOnRegisteredSW (fun _ _ -> ())
        expect(opts.onRegisteredSW.IsSome).toBe true
    )

    it "withOnRegisterError adds callback" (fun () ->
        let opts = RegisterSWOptions.empty |> RegisterSWOptions.withOnRegisterError (fun _ -> ())
        expect(opts.onRegisterError.IsSome).toBe true
    )

    it "toJsObj is defined" (fun () ->
        expect(RegisterSWOptions.toJsObj).toBeDefined()
    )
)

// =============================================================================
// PwaRegisterHook Tests
// =============================================================================

describe "PwaRegisterHook" (fun () ->

    it "useRegisterSW is defined" (fun () ->
        expect(useRegisterSW).toBeDefined()
    )

    it "useRegisterSWWith is defined" (fun () ->
        expect(useRegisterSWWith).toBeDefined()
    )
)

// =============================================================================
// PwaHelpers Tests
// =============================================================================

describe "PwaHelpers" (fun () ->

    it "setupPeriodicUpdates is defined" (fun () ->
        expect(setupPeriodicUpdates).toBeDefined()
    )

    it "hourlyUpdateInterval is 3600000ms" (fun () ->
        expect(hourlyUpdateInterval).toBe (60 * 60 * 1000)
    )

    it "quarterHourlyUpdateInterval is 900000ms" (fun () ->
        expect(quarterHourlyUpdateInterval).toBe (15 * 60 * 1000)
    )

    it "fiveMinuteUpdateInterval is 300000ms" (fun () ->
        expect(fiveMinuteUpdateInterval).toBe (5 * 60 * 1000)
    )
)
