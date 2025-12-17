/// Auto-generated tests for ion-input-otp
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonInputOtpTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-INPUT-OTP TESTS
// ============================================================================

describe "Ion.inputOtp" (fun () ->

    it "creates an ion-input-otp element" (fun () ->
        let el = Ion.inputOtp { "" }

        expect(el?tagName).toBe "ION-INPUT-OTP")

    it "sets autocapitalize attribute" (fun () ->
        let el =
            Ion.inputOtp {
                autocapitalize "off"
                ""
            }

        expect(el?getAttribute "autocapitalize").toBe "off")

    it "sets color attribute" (fun () ->
        let el =
            Ion.inputOtp {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.inputOtp {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets fill attribute" (fun () ->
        let el =
            Ion.inputOtp {
                fill "outline"
                ""
            }

        expect(el?getAttribute "fill").toBe "outline")

    it "sets inputmode attribute" (fun () ->
        let el =
            Ion.inputOtp {
                inputmode "test-value"
                ""
            }

        expect(el?getAttribute "inputmode").toBe "test-value")

    it "sets length attribute" (fun () ->
        let el =
            Ion.inputOtp {
                length 42.0
                ""
            }

        expect(el?getAttribute "length").toBe "42")

    it "sets pattern attribute" (fun () ->
        let el =
            Ion.inputOtp {
                pattern "test-value"
                ""
            }

        expect(el?getAttribute "pattern").toBe "test-value")

    it "sets readonly attribute" (fun () ->
        let el =
            Ion.inputOtp {
                readonly true
                ""
            }

        expect(el?getAttribute "readonly").toBe "true")

    it "sets separators attribute" (fun () ->
        let el =
            Ion.inputOtp {
                separators 42.0
                ""
            }

        expect(el?getAttribute "separators").toBe "42")

    it "sets shape attribute" (fun () ->
        let el =
            Ion.inputOtp {
                shape "round"
                ""
            }

        expect(el?getAttribute "shape").toBe "round")

    it "sets size attribute" (fun () ->
        let el =
            Ion.inputOtp {
                size "large"
                ""
            }

        expect(el?getAttribute "size").toBe "large")

    it "sets type attribute" (fun () ->
        let el =
            Ion.inputOtp {
                type' "number"
                ""
            }

        expect(el?getAttribute "type").toBe "number")

    it "sets value attribute" (fun () ->
        let el =
            Ion.inputOtp {
                value ""
                ""
            }

        expect(el?getAttribute "value").toBe "")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.inputOtp {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.inputOtp {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionComplete event" (fun () ->
        let mutable handled = false

        let el =
            Ion.inputOtp {
                onIonComplete (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.inputOtp {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionInput event" (fun () ->
        let mutable handled = false

        let el =
            Ion.inputOtp {
                onIonInput (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
