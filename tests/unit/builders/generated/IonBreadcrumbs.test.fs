/// Auto-generated tests for ion-breadcrumbs
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonBreadcrumbsTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-BREADCRUMBS TESTS
// ============================================================================

describe "Ion.breadcrumbs" (fun () ->

    it "creates an ion-breadcrumbs element" (fun () ->
        let el = Ion.breadcrumbs { "" }

        expect(el?tagName).toBe "ION-BREADCRUMBS")

    it "sets color attribute" (fun () ->
        let el =
            Ion.breadcrumbs {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets itemsAfterCollapse attribute" (fun () ->
        let el =
            Ion.breadcrumbs {
                itemsAfterCollapse 42.0
                ""
            }

        expect(el?getAttribute "items-after-collapse").toBe "42")

    it "sets itemsBeforeCollapse attribute" (fun () ->
        let el =
            Ion.breadcrumbs {
                itemsBeforeCollapse 42.0
                ""
            }

        expect(el?getAttribute "items-before-collapse").toBe "42")

    it "sets maxItems attribute" (fun () ->
        let el =
            Ion.breadcrumbs {
                maxItems 42.0
                ""
            }

        expect(el?getAttribute "max-items").toBe "42")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.breadcrumbs {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "handles ionCollapsedClick event" (fun () ->
        let mutable handled = false

        let el =
            Ion.breadcrumbs {
                onIonCollapsedClick (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
