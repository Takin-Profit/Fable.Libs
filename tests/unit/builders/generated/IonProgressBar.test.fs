/// Auto-generated tests for ion-progress-bar
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonProgressBarTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-PROGRESS-BAR TESTS
// ============================================================================

describe "Ion.progressBar" (fun () ->

    it "creates an ion-progress-bar element" (fun () ->
        let el = Ion.progressBar () { "" }
        expect(el).toBeDefined ())

    it "sets buffer property" (fun () ->
        let el = Ion.progressBar (buffer = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.progressBar (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.progressBar (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets reversed property" (fun () ->
        let el = Ion.progressBar (reversed = true) { "" }
        expect(el).toBeDefined ())

    it "sets type property" (fun () ->
        let el = Ion.progressBar (type' = "determinate") { "" }
        expect(el).toBeDefined ())

    it "sets value property" (fun () ->
        let el = Ion.progressBar (value = 42.0) { "" }
        expect(el).toBeDefined ()))
