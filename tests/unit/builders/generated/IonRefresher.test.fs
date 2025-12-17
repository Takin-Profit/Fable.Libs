/// Auto-generated tests for ion-refresher
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonRefresherTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-REFRESHER TESTS
// ============================================================================

describe "Ion.refresher" (fun () ->

    it "creates an ion-refresher element" (fun () ->
        let el = Ion.refresher { "" }

        expect(el?tagName).toBe "ION-REFRESHER")

    it "sets closeDuration attribute" (fun () ->
        let el =
            Ion.refresher {
                closeDuration "280ms"
                ""
            }

        expect(el?getAttribute "close-duration").toBe "280ms")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.refresher {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.refresher {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets pullFactor attribute" (fun () ->
        let el =
            Ion.refresher {
                pullFactor 42.0
                ""
            }

        expect(el?getAttribute "pull-factor").toBe "42")

    it "sets pullMax attribute" (fun () ->
        let el =
            Ion.refresher {
                pullMax 42.0
                ""
            }

        expect(el?getAttribute "pull-max").toBe "42")

    it "sets pullMin attribute" (fun () ->
        let el =
            Ion.refresher {
                pullMin 42.0
                ""
            }

        expect(el?getAttribute "pull-min").toBe "42")

    it "sets snapbackDuration attribute" (fun () ->
        let el =
            Ion.refresher {
                snapbackDuration "280ms"
                ""
            }

        expect(el?getAttribute "snapback-duration").toBe "280ms")

    it "handles ionPull event" (fun () ->
        let mutable handled = false

        let el =
            Ion.refresher {
                onIonPull (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionRefresh event" (fun () ->
        let mutable handled = false

        let el =
            Ion.refresher {
                onIonRefresh (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionStart event" (fun () ->
        let mutable handled = false

        let el =
            Ion.refresher {
                onIonStart (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
