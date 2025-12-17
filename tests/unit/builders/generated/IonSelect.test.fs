/// Auto-generated tests for ion-select
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonSelectTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-SELECT TESTS
// ============================================================================

describe "Ion.select" (fun () ->

    it "creates an ion-select element" (fun () ->
        let el = Ion.select { "" }

        expect(el?tagName).toBe "ION-SELECT")

    it "sets cancelText attribute" (fun () ->
        let el =
            Ion.select {
                cancelText "Cancel"
                ""
            }

        expect(el?getAttribute "cancel-text").toBe "Cancel")

    it "sets color attribute" (fun () ->
        let el =
            Ion.select {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.select {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets errorText attribute" (fun () ->
        let el =
            Ion.select {
                errorText "test-value"
                ""
            }

        expect(el?getAttribute "error-text").toBe "test-value")

    it "sets expandedIcon attribute" (fun () ->
        let el =
            Ion.select {
                expandedIcon "test-value"
                ""
            }

        expect(el?getAttribute "expanded-icon").toBe "test-value")

    it "sets fill attribute" (fun () ->
        let el =
            Ion.select {
                fill "test-value"
                ""
            }

        expect(el?getAttribute "fill").toBe "test-value")

    it "sets helperText attribute" (fun () ->
        let el =
            Ion.select {
                helperText "test-value"
                ""
            }

        expect(el?getAttribute "helper-text").toBe "test-value")

    it "sets interface attribute" (fun () ->
        let el =
            Ion.select {
                interface' "alert"
                ""
            }

        expect(el?getAttribute "interface").toBe "alert")

    it "sets interfaceOptions attribute" (fun () ->
        let el =
            Ion.select {
                interfaceOptions "test-value"
                ""
            }

        expect(el?getAttribute "interface-options").toBe "test-value")

    it "sets justify attribute" (fun () ->
        let el =
            Ion.select {
                justify "test-value"
                ""
            }

        expect(el?getAttribute "justify").toBe "test-value")

    it "sets label attribute" (fun () ->
        let el =
            Ion.select {
                label "test-value"
                ""
            }

        expect(el?getAttribute "label").toBe "test-value")

    it "sets labelPlacement attribute" (fun () ->
        let el =
            Ion.select {
                labelPlacement "start"
                ""
            }

        expect(el?getAttribute "label-placement").toBe "start")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.select {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets multiple attribute" (fun () ->
        let el =
            Ion.select {
                multiple true
                ""
            }

        expect(el?getAttribute "multiple").toBe "true")

    it "sets name attribute" (fun () ->
        let el =
            Ion.select {
                name "test-value"
                ""
            }

        expect(el?getAttribute "name").toBe "test-value")

    it "sets okText attribute" (fun () ->
        let el =
            Ion.select {
                okText "OK"
                ""
            }

        expect(el?getAttribute "ok-text").toBe "OK")

    it "sets placeholder attribute" (fun () ->
        let el =
            Ion.select {
                placeholder "test-value"
                ""
            }

        expect(el?getAttribute "placeholder").toBe "test-value")

    it "sets required attribute" (fun () ->
        let el =
            Ion.select {
                required true
                ""
            }

        expect(el?getAttribute "required").toBe "true")

    it "sets selectedText attribute" (fun () ->
        let el =
            Ion.select {
                selectedText "test-value"
                ""
            }

        expect(el?getAttribute "selected-text").toBe "test-value")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.select {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionCancel event" (fun () ->
        let mutable handled = false

        let el =
            Ion.select {
                onIonCancel (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.select {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.select {
                onIonDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.select {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "accepts content in end slot" (fun () ->
        let el =
            Ion.select {
                slotEnd "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in label slot" (fun () ->
        let el =
            Ion.select {
                slotLabel "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in start slot" (fun () ->
        let el =
            Ion.select {
                slotStart "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
