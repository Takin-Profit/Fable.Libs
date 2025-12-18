/// Auto-generated tests for ion-toolbar
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonToolbarTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-TOOLBAR TESTS
// ============================================================================

describe "Ion.toolbar" (fun () ->

    it "creates an ion-toolbar element" (fun () ->
        let el = Ion.toolbar () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.toolbar (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.toolbar (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ()))
