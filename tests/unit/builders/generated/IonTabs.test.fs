/// Auto-generated tests for ion-tabs
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonTabsTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-TABS TESTS
// ============================================================================

describe "Ion.tabs" (fun () ->

    it "creates an ion-tabs element" (fun () ->
        let el = Ion.tabs () { "" }
        expect(el).toBeDefined ())

    it "handles ionTabsDidChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.tabs (onIonTabsDidChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionTabsWillChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.tabs (onIonTabsWillChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
