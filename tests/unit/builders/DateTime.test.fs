/// Tests for Ion datetime and specialized input component builders
module TakinProfit.Fable.Solid.Ionic.Tests.DateTimeTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-DATETIME TESTS
// ============================================================================

describe "Ion.datetime" (fun () ->

    it "creates an ion-datetime element" (fun () ->
        let el = Ion.datetime { () }

        expect(el?tagName).toBe "ION-DATETIME")

    it "sets value attribute" (fun () ->
        let el = Ion.datetime { value "2025-12-17" }

        expect(el?getAttribute "value").toBe "2025-12-17")

    it "sets min attribute" (fun () ->
        let el = Ion.datetime { min "2020-01-01" }

        expect(el?getAttribute "min").toBe "2020-01-01")

    it "sets max attribute" (fun () ->
        let el = Ion.datetime { max "2030-12-31" }

        expect(el?getAttribute "max").toBe "2030-12-31")

    it "sets presentation attribute" (fun () ->
        let el = Ion.datetime { presentation "date" }

        expect(el?getAttribute "presentation").toBe "date")

    it "sets preferWheel attribute" (fun () ->
        let el = Ion.datetime { preferWheel true }

        expect(el?getAttribute "prefer-wheel").toBe "true")

    it "sets showDefaultButtons attribute" (fun () ->
        let el = Ion.datetime { showDefaultButtons true }

        expect(el?getAttribute "show-default-buttons").toBe "true")

    it "sets disabled attribute" (fun () ->
        let el = Ion.datetime { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets readonly attribute" (fun () ->
        let el = Ion.datetime { readonly true }

        expect(el?getAttribute "readonly").toBe "true")

    it "sets hourCycle attribute" (fun () ->
        let el = Ion.datetime { hourCycle "h23" }

        expect(el?getAttribute "hour-cycle").toBe "h23")

    it "sets showDefaultTimeLabel attribute" (fun () ->
        let el = Ion.datetime { showDefaultTimeLabel false }

        expect(el?getAttribute "show-default-time-label").toBe "false")

    it "sets showDefaultTitle attribute" (fun () ->
        let el = Ion.datetime { showDefaultTitle false }

        expect(el?getAttribute "show-default-title").toBe "false"))

// ============================================================================
// ION-DATETIME-BUTTON TESTS
// ============================================================================

describe "Ion.datetimeButton" (fun () ->

    it "creates an ion-datetime-button element" (fun () ->
        let el = Ion.datetimeButton { () }

        expect(el?tagName).toBe "ION-DATETIME-BUTTON")

    it "sets datetime attribute" (fun () ->
        let el = Ion.datetimeButton { datetime "datetime-1" }

        expect(el?getAttribute "datetime").toBe "datetime-1")

    it "sets disabled attribute" (fun () ->
        let el = Ion.datetimeButton { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets color attribute" (fun () ->
        let el = Ion.datetimeButton { color "primary" }

        expect(el?getAttribute "color").toBe "primary"))

// ============================================================================
// ION-INPUT-OTP TESTS
// ============================================================================

describe "Ion.inputOtp" (fun () ->

    it "creates an ion-input-otp element" (fun () ->
        let el = Ion.inputOtp { () }

        expect(el?tagName).toBe "ION-INPUT-OTP")

    it "sets length attribute" (fun () ->
        let el = Ion.inputOtp { length 6.0 }

        expect(el?getAttribute "length").toBe "6")

    it "sets value attribute" (fun () ->
        let el = Ion.inputOtp { value "123456" }

        expect(el?getAttribute "value").toBe "123456")

    it "sets disabled attribute" (fun () ->
        let el = Ion.inputOtp { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets type attribute" (fun () ->
        let el = Ion.inputOtp { type' "number" }

        expect(el?getAttribute "type").toBe "number"))

// ============================================================================
// ION-INPUT-PASSWORD-TOGGLE TESTS
// ============================================================================

describe "Ion.inputPasswordToggle" (fun () ->

    it "creates an ion-input-password-toggle element" (fun () ->
        let el = Ion.inputPasswordToggle { () }

        expect(el?tagName).toBe "ION-INPUT-PASSWORD-TOGGLE")

    it "sets color attribute" (fun () ->
        let el = Ion.inputPasswordToggle { color "medium" }

        expect(el?getAttribute "color").toBe "medium")

    it "sets hideIcon attribute" (fun () ->
        let el = Ion.inputPasswordToggle { hideIcon "eye-off" }

        expect(el?getAttribute "hide-icon").toBe "eye-off")

    it "sets showIcon attribute" (fun () ->
        let el = Ion.inputPasswordToggle { showIcon "eye" }

        expect(el?getAttribute "show-icon").toBe "eye"))
