/// Auto-generated tests for ion-badge
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonBadgeTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-BADGE TESTS
// ============================================================================

describe "Ion.badge" (fun () ->

    it "creates an ion-badge element" (fun () ->
        let el = Ion.badge { "" }

        expect(el?tagName).toBe "ION-BADGE")

    it "sets color attribute" (fun () ->
        let el =
            Ion.badge {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.badge {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios"))
