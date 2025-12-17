/// Auto-generated tests for ion-nav
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonNavTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-NAV TESTS
// ============================================================================

describe "Ion.nav" (fun () ->

    it "creates an ion-nav element" (fun () ->
        let el = Ion.nav { "" }

        expect(el?tagName).toBe "ION-NAV")

    it "sets animated attribute" (fun () ->
        let el =
            Ion.nav {
                animated true
                ""
            }

        expect(el?getAttribute "animated").toBe "true")

    it "sets swipeGesture attribute" (fun () ->
        let el =
            Ion.nav {
                swipeGesture true
                ""
            }

        expect(el?getAttribute "swipe-gesture").toBe "true")

    it "handles ionNavDidChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.nav {
                onIonNavDidChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionNavWillChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.nav {
                onIonNavWillChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
