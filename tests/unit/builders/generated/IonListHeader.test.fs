/// Auto-generated tests for ion-list-header
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonListHeaderTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-LIST-HEADER TESTS
// ============================================================================

describe "Ion.listHeader" (fun () ->

    it "creates an ion-list-header element" (fun () ->
        let el = Ion.listHeader () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.listHeader (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets lines property" (fun () ->
        let el = Ion.listHeader (lines = ItemLines.Full) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.listHeader (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ()))
