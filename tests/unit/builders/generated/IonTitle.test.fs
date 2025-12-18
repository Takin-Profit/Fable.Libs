/// Auto-generated tests for ion-title
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonTitleTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-TITLE TESTS
// ============================================================================

describe "Ion.title" (fun () ->

    it "creates an ion-title element" (fun () ->
        let el = Ion.title () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.title (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets size property" (fun () ->
        let el = Ion.title (size = IonSize.Large) { "" }
        expect(el).toBeDefined ()))
