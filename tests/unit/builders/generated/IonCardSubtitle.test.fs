/// Auto-generated tests for ion-card-subtitle
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonCardSubtitleTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-CARD-SUBTITLE TESTS
// ============================================================================

describe "Ion.cardSubtitle" (fun () ->

    it "creates an ion-card-subtitle element" (fun () ->
        let el = Ion.cardSubtitle () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.cardSubtitle (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.cardSubtitle (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ()))
