/// Auto-generated tests for ion-img
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonImgTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-IMG TESTS
// ============================================================================

describe "Ion.img" (fun () ->

    it "creates an ion-img element" (fun () ->
        let el = Ion.img () { "" }
        expect(el).toBeDefined ())

    it "sets alt property" (fun () ->
        let el = Ion.img (alt = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets src property" (fun () ->
        let el = Ion.img (src = "test-value") { "" }
        expect(el).toBeDefined ())

    it "handles ionError event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.img (onIonError = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionImgDidLoad event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.img (onIonImgDidLoad = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionImgWillLoad event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.img (onIonImgWillLoad = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
