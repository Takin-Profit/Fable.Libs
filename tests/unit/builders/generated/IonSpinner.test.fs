/// Auto-generated tests for ion-spinner
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonSpinnerTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-SPINNER TESTS
// ============================================================================

describe "Ion.spinner" (fun () ->

    it "creates an ion-spinner element" (fun () ->
        let el = Ion.spinner () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.spinner (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets duration property" (fun () ->
        let el = Ion.spinner (duration = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets name property" (fun () ->
        let el = Ion.spinner (name = SpinnerName.Dots) { "" }
        expect(el).toBeDefined ())

    it "sets paused property" (fun () ->
        let el = Ion.spinner (paused = true) { "" }
        expect(el).toBeDefined ()))
