/// Auto-generated tests for ion-footer
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonFooterTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-FOOTER TESTS
// ============================================================================

describe "Ion.footer" (fun () ->

    it "creates an ion-footer element" (fun () ->
        let el = Ion.footer { "" }

        expect(el?tagName).toBe "ION-FOOTER")

    it "sets collapse attribute" (fun () ->
        let el =
            Ion.footer {
                collapse "test-value"
                ""
            }

        expect(el?getAttribute "collapse").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.footer {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets translucent attribute" (fun () ->
        let el =
            Ion.footer {
                translucent true
                ""
            }

        expect(el?getAttribute "translucent").toBe "true"))
