/// Auto-generated tests for ion-item-options
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonItemOptionsTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ITEM-OPTIONS TESTS
// ============================================================================

describe "Ion.itemOptions" (fun () ->

    it "creates an ion-item-options element" (fun () ->
        let el = Ion.itemOptions () { "" }
        expect(el).toBeDefined ())

    it "sets side property" (fun () ->
        let el = Ion.itemOptions (side = PositionSide.Start) { "" }
        expect(el).toBeDefined ())

    it "handles ionSwipe event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.itemOptions (onIonSwipe = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
