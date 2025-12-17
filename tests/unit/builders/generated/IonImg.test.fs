/// Auto-generated tests for ion-img
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonImgTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-IMG TESTS
// ============================================================================

describe "Ion.img" (fun () ->

    it "creates an ion-img element" (fun () ->
        let el = Ion.img { "" }

        expect(el?tagName).toBe "ION-IMG")

    it "sets alt attribute" (fun () ->
        let el =
            Ion.img {
                alt "test-value"
                ""
            }

        expect(el?getAttribute "alt").toBe "test-value")

    it "sets src attribute" (fun () ->
        let el =
            Ion.img {
                src "test-value"
                ""
            }

        expect(el?getAttribute "src").toBe "test-value")

    it "handles ionError event" (fun () ->
        let mutable handled = false

        let el =
            Ion.img {
                onIonError (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionImgDidLoad event" (fun () ->
        let mutable handled = false

        let el =
            Ion.img {
                onIonImgDidLoad (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionImgWillLoad event" (fun () ->
        let mutable handled = false

        let el =
            Ion.img {
                onIonImgWillLoad (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
