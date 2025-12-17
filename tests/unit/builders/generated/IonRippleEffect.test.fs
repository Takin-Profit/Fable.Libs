/// Auto-generated tests for ion-ripple-effect
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonRippleEffectTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-RIPPLE-EFFECT TESTS
// ============================================================================

describe "Ion.rippleEffect" (fun () ->

    it "creates an ion-ripple-effect element" (fun () ->
        let el = Ion.rippleEffect { "" }

        expect(el?tagName).toBe "ION-RIPPLE-EFFECT")

    it "sets type attribute" (fun () ->
        let el =
            Ion.rippleEffect {
                type' "bounded"
                ""
            }

        expect(el?getAttribute "type").toBe "bounded"))
