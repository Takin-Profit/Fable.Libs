/// Auto-generated tests for ion-tab
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonTabTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-TAB TESTS
// ============================================================================

describe "Ion.tab" (fun () ->

    it "creates an ion-tab element" (fun () ->
        let el = Ion.tab () { "" }
        expect(el).toBeDefined ())

    it "sets tab property" (fun () ->
        let el = Ion.tab (tab = "test-value") { "" }
        expect(el).toBeDefined ()))
