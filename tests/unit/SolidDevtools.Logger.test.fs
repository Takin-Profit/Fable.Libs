/// Tests for solid-devtools Logger bindings
module TakinProfit.SolidDevtools.Logger.Tests

open TakinProfit.SolidDevtools.Logger
open TakinProfit.Vitest

// =============================================================================
// DebugComputationOptions Tests
// =============================================================================

describe "DebugComputationOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = DebugComputationOptions.empty
        expect(opts.initialRun).toBe None
    )

    it "withInitialRun creates options" (fun () ->
        let opts = DebugComputationOptions.withInitialRun true
        expect(opts.initialRun).toBe (Some true)
    )

    it "skipInitialRun skips initial run" (fun () ->
        let opts = DebugComputationOptions.skipInitialRun
        expect(opts.initialRun).toBe (Some false)
    )

    it "toJsObj is defined" (fun () ->
        expect(DebugComputationOptions.toJsObj).toBeDefined()
    )
)

// =============================================================================
// DebugSignalOptions Tests
// =============================================================================

describe "DebugSignalOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = DebugSignalOptions.empty
        expect(opts.trackObservers).toBe None
        expect(opts.logInitialValue).toBe None
    )

    it "skipObservers disables observer tracking" (fun () ->
        let opts = DebugSignalOptions.skipObservers
        expect(opts.trackObservers).toBe (Some false)
    )

    it "skipInitialValue disables initial value logging" (fun () ->
        let opts = DebugSignalOptions.skipInitialValue
        expect(opts.logInitialValue).toBe (Some false)
    )

    it "toJsObj is defined" (fun () ->
        expect(DebugSignalOptions.toJsObj).toBeDefined()
    )
)

// =============================================================================
// Logger Functions Tests
// =============================================================================

describe "Logger Functions" (fun () ->

    it "debugComputation is defined" (fun () ->
        expect(debugComputation).toBeDefined()
    )

    it "debugComputationWith is defined" (fun () ->
        expect(debugComputationWith).toBeDefined()
    )

    it "debugOwnerComputations is defined" (fun () ->
        expect(debugOwnerComputations).toBeDefined()
    )

    it "debugSignal is defined" (fun () ->
        expect(debugSignal).toBeDefined()
    )

    it "debugSignalWith is defined" (fun () ->
        expect(debugSignalWith).toBeDefined()
    )

    it "debugSignals is defined" (fun () ->
        expect(debugSignals).toBeDefined()
    )

    it "debugSignalsWith is defined" (fun () ->
        expect(debugSignalsWith).toBeDefined()
    )

    it "debugOwnerSignals is defined" (fun () ->
        expect(debugOwnerSignals).toBeDefined()
    )

    it "debugOwnerSignalsWith is defined" (fun () ->
        expect(debugOwnerSignalsWith).toBeDefined()
    )

    it "debugProps is defined" (fun () ->
        expect(debugProps).toBeDefined()
    )
)
