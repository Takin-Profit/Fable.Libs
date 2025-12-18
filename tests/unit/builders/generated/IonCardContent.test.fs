/// Auto-generated tests for ion-card-content
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonCardContentTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-CARD-CONTENT TESTS
// ============================================================================

describe "Ion.cardContent" (fun () ->

    it "creates an ion-card-content element" (fun () ->
        let el = Ion.cardContent () { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.cardContent (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ()))
