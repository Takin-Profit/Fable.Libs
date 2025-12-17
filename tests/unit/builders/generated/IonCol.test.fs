/// Auto-generated tests for ion-col
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonColTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-COL TESTS
// ============================================================================

describe "Ion.col" (fun () ->

    it "creates an ion-col element" (fun () ->
        let el = Ion.col { "" }

        expect(el?tagName).toBe "ION-COL")

    it "sets offset attribute" (fun () ->
        let el =
            Ion.col {
                offset "test-value"
                ""
            }

        expect(el?getAttribute "offset").toBe "test-value")

    it "sets offsetLg attribute" (fun () ->
        let el =
            Ion.col {
                offsetLg "test-value"
                ""
            }

        expect(el?getAttribute "offset-lg").toBe "test-value")

    it "sets offsetMd attribute" (fun () ->
        let el =
            Ion.col {
                offsetMd "test-value"
                ""
            }

        expect(el?getAttribute "offset-md").toBe "test-value")

    it "sets offsetSm attribute" (fun () ->
        let el =
            Ion.col {
                offsetSm "test-value"
                ""
            }

        expect(el?getAttribute "offset-sm").toBe "test-value")

    it "sets offsetXl attribute" (fun () ->
        let el =
            Ion.col {
                offsetXl "test-value"
                ""
            }

        expect(el?getAttribute "offset-xl").toBe "test-value")

    it "sets offsetXs attribute" (fun () ->
        let el =
            Ion.col {
                offsetXs "test-value"
                ""
            }

        expect(el?getAttribute "offset-xs").toBe "test-value")

    it "sets pull attribute" (fun () ->
        let el =
            Ion.col {
                pull "test-value"
                ""
            }

        expect(el?getAttribute "pull").toBe "test-value")

    it "sets pullLg attribute" (fun () ->
        let el =
            Ion.col {
                pullLg "test-value"
                ""
            }

        expect(el?getAttribute "pull-lg").toBe "test-value")

    it "sets pullMd attribute" (fun () ->
        let el =
            Ion.col {
                pullMd "test-value"
                ""
            }

        expect(el?getAttribute "pull-md").toBe "test-value")

    it "sets pullSm attribute" (fun () ->
        let el =
            Ion.col {
                pullSm "test-value"
                ""
            }

        expect(el?getAttribute "pull-sm").toBe "test-value")

    it "sets pullXl attribute" (fun () ->
        let el =
            Ion.col {
                pullXl "test-value"
                ""
            }

        expect(el?getAttribute "pull-xl").toBe "test-value")

    it "sets pullXs attribute" (fun () ->
        let el =
            Ion.col {
                pullXs "test-value"
                ""
            }

        expect(el?getAttribute "pull-xs").toBe "test-value")

    it "sets push attribute" (fun () ->
        let el =
            Ion.col {
                push "test-value"
                ""
            }

        expect(el?getAttribute "push").toBe "test-value")

    it "sets pushLg attribute" (fun () ->
        let el =
            Ion.col {
                pushLg "test-value"
                ""
            }

        expect(el?getAttribute "push-lg").toBe "test-value")

    it "sets pushMd attribute" (fun () ->
        let el =
            Ion.col {
                pushMd "test-value"
                ""
            }

        expect(el?getAttribute "push-md").toBe "test-value")

    it "sets pushSm attribute" (fun () ->
        let el =
            Ion.col {
                pushSm "test-value"
                ""
            }

        expect(el?getAttribute "push-sm").toBe "test-value")

    it "sets pushXl attribute" (fun () ->
        let el =
            Ion.col {
                pushXl "test-value"
                ""
            }

        expect(el?getAttribute "push-xl").toBe "test-value")

    it "sets pushXs attribute" (fun () ->
        let el =
            Ion.col {
                pushXs "test-value"
                ""
            }

        expect(el?getAttribute "push-xs").toBe "test-value")

    it "sets size attribute" (fun () ->
        let el =
            Ion.col {
                size "test-value"
                ""
            }

        expect(el?getAttribute "size").toBe "test-value")

    it "sets sizeLg attribute" (fun () ->
        let el =
            Ion.col {
                sizeLg "test-value"
                ""
            }

        expect(el?getAttribute "size-lg").toBe "test-value"))
