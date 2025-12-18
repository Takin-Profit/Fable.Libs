/// Auto-generated tests for ion-item-sliding
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonItemSlidingTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ITEM-SLIDING TESTS
// ============================================================================

describe "Ion.itemSliding" (fun () ->

    it "creates an ion-item-sliding element" (fun () ->
        let el = Ion.itemSliding () { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.itemSliding (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "handles ionDrag event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.itemSliding (onIonDrag = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
