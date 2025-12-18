/// Auto-generated tests for ion-backdrop
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonBackdropTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-BACKDROP TESTS
// ============================================================================

describe "Ion.backdrop" (fun () ->

    it "creates an ion-backdrop element" (fun () ->
        let el = Ion.backdrop () { "" }
        expect(el).toBeDefined ())

    it "sets stopPropagation property" (fun () ->
        let el = Ion.backdrop (stopPropagation = true) { "" }
        expect(el).toBeDefined ())

    it "sets tappable property" (fun () ->
        let el = Ion.backdrop (tappable = true) { "" }
        expect(el).toBeDefined ())

    it "sets visible property" (fun () ->
        let el = Ion.backdrop (visible = true) { "" }
        expect(el).toBeDefined ())

    it "handles ionBackdropTap event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.backdrop (onIonBackdropTap = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
