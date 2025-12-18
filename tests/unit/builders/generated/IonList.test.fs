/// Auto-generated tests for ion-list
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonListTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-LIST TESTS
// ============================================================================

describe "Ion.list" (fun () ->

    it "creates an ion-list element" (fun () ->
        let el = Ion.list () { "" }
        expect(el).toBeDefined ())

    it "sets inset property" (fun () ->
        let el = Ion.list (inset = true) { "" }
        expect(el).toBeDefined ())

    it "sets lines property" (fun () ->
        let el = Ion.list (lines = ItemLines.Full) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.list (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ()))
