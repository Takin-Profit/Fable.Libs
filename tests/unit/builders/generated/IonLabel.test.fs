/// Auto-generated tests for ion-label
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonLabelTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-LABEL TESTS
// ============================================================================

describe "Ion.label" (fun () ->

    it "creates an ion-label element" (fun () ->
        let el = Ion.label () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.label (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.label (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets position property" (fun () ->
        let el = Ion.label (position = LabelPlacement.Start) { "" }
        expect(el).toBeDefined ()))
