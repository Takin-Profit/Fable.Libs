/// Auto-generated tests for ion-ripple-effect
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonRippleEffectTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-RIPPLE-EFFECT TESTS
// ============================================================================

describe "Ion.rippleEffect" (fun () ->

    it "creates an ion-ripple-effect element" (fun () ->
        let el = Ion.rippleEffect () { "" }
        expect(el).toBeDefined ())

    it "sets type property" (fun () ->
        let el = Ion.rippleEffect (type' = "bounded") { "" }
        expect(el).toBeDefined ()))
