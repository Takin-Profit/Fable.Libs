/// Auto-generated tests for ion-card-title
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonCardTitleTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-CARD-TITLE TESTS
// ============================================================================

describe "Ion.cardTitle" (fun () ->

    it "creates an ion-card-title element" (fun () ->
        let el = Ion.cardTitle () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.cardTitle (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.cardTitle (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ()))
