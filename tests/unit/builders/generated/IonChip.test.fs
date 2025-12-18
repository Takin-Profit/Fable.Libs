/// Auto-generated tests for ion-chip
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonChipTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-CHIP TESTS
// ============================================================================

describe "Ion.chip" (fun () ->

    it "creates an ion-chip element" (fun () ->
        let el = Ion.chip () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.chip (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.chip (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.chip (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets outline property" (fun () ->
        let el = Ion.chip (outline = true) { "" }
        expect(el).toBeDefined ()))
