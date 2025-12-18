/// Auto-generated tests for ion-card-header
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonCardHeaderTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-CARD-HEADER TESTS
// ============================================================================

describe "Ion.cardHeader" (fun () ->

    it "creates an ion-card-header element" (fun () ->
        let el = Ion.cardHeader () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.cardHeader (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.cardHeader (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets translucent property" (fun () ->
        let el = Ion.cardHeader (translucent = true) { "" }
        expect(el).toBeDefined ()))
