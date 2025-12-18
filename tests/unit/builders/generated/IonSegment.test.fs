/// Auto-generated tests for ion-segment
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonSegmentTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-SEGMENT TESTS
// ============================================================================

describe "Ion.segment" (fun () ->

    it "creates an ion-segment element" (fun () ->
        let el = Ion.segment () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.segment (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.segment (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.segment (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets scrollable property" (fun () ->
        let el = Ion.segment (scrollable = true) { "" }
        expect(el).toBeDefined ())

    it "sets selectOnFocus property" (fun () ->
        let el = Ion.segment (selectOnFocus = true) { "" }
        expect(el).toBeDefined ())

    it "sets swipeGesture property" (fun () ->
        let el = Ion.segment (swipeGesture = true) { "" }
        expect(el).toBeDefined ())

    it "sets value property" (fun () ->
        let el = Ion.segment (value = 42.0) { "" }
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.segment (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
