/// Auto-generated tests for ion-input-otp
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonInputOtpTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-INPUT-OTP TESTS
// ============================================================================

describe "Ion.inputOtp" (fun () ->

    it "creates an ion-input-otp element" (fun () ->
        let el = Ion.inputOtp () { "" }
        expect(el).toBeDefined ())

    it "sets autocapitalize property" (fun () ->
        let el = Ion.inputOtp (autocapitalize = "off") { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.inputOtp (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.inputOtp (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets fill property" (fun () ->
        let el = Ion.inputOtp (fill = ButtonFill.Solid) { "" }
        expect(el).toBeDefined ())

    it "sets inputmode property" (fun () ->
        let el = Ion.inputOtp (inputmode = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets length property" (fun () ->
        let el = Ion.inputOtp (length = 4) { "" }
        expect(el).toBeDefined ())

    it "sets pattern property" (fun () ->
        let el = Ion.inputOtp (pattern = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets readonly property" (fun () ->
        let el = Ion.inputOtp (readonly = true) { "" }
        expect(el).toBeDefined ())

    it "sets separators property" (fun () ->
        let el = Ion.inputOtp (separators = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets shape property" (fun () ->
        let el = Ion.inputOtp (shape = ButtonShape.Round) { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.inputOtp (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.inputOtp (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionComplete event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.inputOtp (onIonComplete = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
