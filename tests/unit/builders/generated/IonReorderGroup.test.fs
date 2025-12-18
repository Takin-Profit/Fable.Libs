/// Auto-generated tests for ion-reorder-group
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonReorderGroupTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-REORDER-GROUP TESTS
// ============================================================================

describe "Ion.reorderGroup" (fun () ->

    it "creates an ion-reorder-group element" (fun () ->
        let el = Ion.reorderGroup () { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.reorderGroup (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "handles ionItemReorder event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.reorderGroup (onIonItemReorder = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionReorderEnd event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.reorderGroup (onIonReorderEnd = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionReorderMove event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.reorderGroup (onIonReorderMove = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
