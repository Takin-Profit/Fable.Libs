/// Auto-generated tests for ion-refresher-content
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonRefresherContentTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-REFRESHER-CONTENT TESTS
// ============================================================================

describe "Ion.refresherContent" (fun () ->

    it "creates an ion-refresher-content element" (fun () ->
        let el = Ion.refresherContent { "" }

        expect(el?tagName).toBe "ION-REFRESHER-CONTENT")

    it "sets pullingIcon attribute" (fun () ->
        let el =
            Ion.refresherContent {
                pullingIcon "test-value"
                ""
            }

        expect(el?getAttribute "pulling-icon").toBe "test-value")

    it "sets pullingText attribute" (fun () ->
        let el =
            Ion.refresherContent {
                pullingText "test-value"
                ""
            }

        expect(el?getAttribute "pulling-text").toBe "test-value")

    it "sets refreshingSpinner attribute" (fun () ->
        let el =
            Ion.refresherContent {
                refreshingSpinner "test-value"
                ""
            }

        expect(el?getAttribute "refreshing-spinner").toBe "test-value")

    it "sets refreshingText attribute" (fun () ->
        let el =
            Ion.refresherContent {
                refreshingText "test-value"
                ""
            }

        expect(el?getAttribute "refreshing-text").toBe "test-value"))
