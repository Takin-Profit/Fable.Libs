/// Auto-generated tests for ion-item-divider
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonItemDividerTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ITEM-DIVIDER TESTS
// ============================================================================

describe "Ion.itemDivider" (fun () ->

    it "creates an ion-item-divider element" (fun () ->
        let el = Ion.itemDivider () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.itemDivider (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.itemDivider (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets sticky property" (fun () ->
        let el = Ion.itemDivider (sticky = true) { "" }
        expect(el).toBeDefined ()))
