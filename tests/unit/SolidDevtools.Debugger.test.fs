/// Tests for solid-devtools Debugger bindings
module TakinProfit.SolidDevtools.Debugger.Tests

open TakinProfit.SolidDevtools.Debugger
open TakinProfit.Vitest

// =============================================================================
// LocatorOptions Tests
// =============================================================================

describe "LocatorOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = LocatorOptions.empty
        expect(opts.targetIDE).toBe None
        expect(opts.key).toBe None
    )

    it "vscode creates vscode options" (fun () ->
        let opts = LocatorOptions.vscode
        expect(opts.targetIDE).toBe (Some TargetIDE.VSCode)
    )

    it "webstorm creates webstorm options" (fun () ->
        let opts = LocatorOptions.webstorm
        expect(opts.targetIDE).toBe (Some TargetIDE.WebStorm)
    )

    it "withIDE creates options with IDE" (fun () ->
        let opts = LocatorOptions.withIDE TargetIDE.Atom
        expect(opts.targetIDE).toBe (Some TargetIDE.Atom)
    )

    it "withKey sets the key" (fun () ->
        let opts = LocatorOptions.vscode |> LocatorOptions.withKey LocatorKey.Ctrl
        expect(opts.key).toBe (Some LocatorKey.Ctrl)
    )

    it "toJsObj is defined" (fun () ->
        expect(LocatorOptions.toJsObj).toBeDefined()
    )
)

// =============================================================================
// Setup Functions Tests
// =============================================================================

describe "Debugger Setup Functions" (fun () ->

    it "setLocatorOptions is defined" (fun () ->
        expect(setLocatorOptions).toBeDefined()
    )

    it "setLocatorOpts is defined" (fun () ->
        expect(setLocatorOpts).toBeDefined()
    )

    it "setElementInterface is defined" (fun () ->
        expect(setElementInterface).toBeDefined()
    )

    it "setClientVersion is defined" (fun () ->
        expect(setClientVersion).toBeDefined()
    )

    it "setSolidVersion is defined" (fun () ->
        expect(setSolidVersion).toBeDefined()
    )
)

// =============================================================================
// Debugger Functions Tests
// =============================================================================

describe "Debugger Functions" (fun () ->

    it "useDebugger is defined" (fun () ->
        expect(useDebugger).toBeDefined()
    )

    it "attachDebugger is defined" (fun () ->
        expect(attachDebugger).toBeDefined()
    )

    it "addSolidUpdateListener is defined" (fun () ->
        expect(addSolidUpdateListener).toBeDefined()
    )
)

// =============================================================================
// Type Guards Tests
// =============================================================================

describe "Type Guards" (fun () ->

    it "isSolidComputation is defined" (fun () ->
        expect(isSolidComputation).toBeDefined()
    )

    it "isSolidMemo is defined" (fun () ->
        expect(isSolidMemo).toBeDefined()
    )

    it "isSolidSignal is defined" (fun () ->
        expect(isSolidSignal).toBeDefined()
    )

    it "isSolidOwner is defined" (fun () ->
        expect(isSolidOwner).toBeDefined()
    )

    it "isSolidRoot is defined" (fun () ->
        expect(isSolidRoot).toBeDefined()
    )

    it "isSolidStore is defined" (fun () ->
        expect(isSolidStore).toBeDefined()
    )
)

// =============================================================================
// Utility Functions Tests
// =============================================================================

describe "Debugger Utilities" (fun () ->

    it "getNodeName is defined" (fun () ->
        expect(getNodeName).toBeDefined()
    )

    it "getNodeType is defined" (fun () ->
        expect(getNodeType).toBeDefined()
    )

    it "getOwnerType is defined" (fun () ->
        expect(getOwnerType).toBeDefined()
    )

    it "lookupOwner is defined" (fun () ->
        expect(lookupOwner).toBeDefined()
    )

    it "onOwnerCleanup is defined" (fun () ->
        expect(onOwnerCleanup).toBeDefined()
    )

    it "onParentCleanup is defined" (fun () ->
        expect(onParentCleanup).toBeDefined()
    )
)
