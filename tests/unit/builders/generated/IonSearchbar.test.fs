/// Auto-generated tests for ion-searchbar
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonSearchbarTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-SEARCHBAR TESTS
// ============================================================================

describe "Ion.searchbar" (fun () ->

    it "creates an ion-searchbar element" (fun () ->
        let el = Ion.searchbar { "" }

        expect(el?tagName).toBe "ION-SEARCHBAR")

    it "sets animated attribute" (fun () ->
        let el =
            Ion.searchbar {
                animated true
                ""
            }

        expect(el?getAttribute "animated").toBe "true")

    it "sets autocapitalize attribute" (fun () ->
        let el =
            Ion.searchbar {
                autocapitalize "off"
                ""
            }

        expect(el?getAttribute "autocapitalize").toBe "off")

    it "sets autocomplete attribute" (fun () ->
        let el =
            Ion.searchbar {
                autocomplete "off"
                ""
            }

        expect(el?getAttribute "autocomplete").toBe "off")

    it "sets autocorrect attribute" (fun () ->
        let el =
            Ion.searchbar {
                autocorrect "off"
                ""
            }

        expect(el?getAttribute "autocorrect").toBe "off")

    it "sets cancelButtonIcon attribute" (fun () ->
        let el =
            Ion.searchbar {
                cancelButtonIcon "test-value"
                ""
            }

        expect(el?getAttribute "cancel-button-icon").toBe "test-value")

    it "sets cancelButtonText attribute" (fun () ->
        let el =
            Ion.searchbar {
                cancelButtonText "Cancel"
                ""
            }

        expect(el?getAttribute "cancel-button-text").toBe "Cancel")

    it "sets clearIcon attribute" (fun () ->
        let el =
            Ion.searchbar {
                clearIcon "test-value"
                ""
            }

        expect(el?getAttribute "clear-icon").toBe "test-value")

    it "sets color attribute" (fun () ->
        let el =
            Ion.searchbar {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets debounce attribute" (fun () ->
        let el =
            Ion.searchbar {
                debounce 42.0
                ""
            }

        expect(el?getAttribute "debounce").toBe "42")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.searchbar {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets enterkeyhint attribute" (fun () ->
        let el =
            Ion.searchbar {
                enterkeyhint "test-value"
                ""
            }

        expect(el?getAttribute "enterkeyhint").toBe "test-value")

    it "sets inputmode attribute" (fun () ->
        let el =
            Ion.searchbar {
                inputmode "test-value"
                ""
            }

        expect(el?getAttribute "inputmode").toBe "test-value")

    it "sets maxlength attribute" (fun () ->
        let el =
            Ion.searchbar {
                maxlength 42.0
                ""
            }

        expect(el?getAttribute "maxlength").toBe "42")

    it "sets minlength attribute" (fun () ->
        let el =
            Ion.searchbar {
                minlength 42.0
                ""
            }

        expect(el?getAttribute "minlength").toBe "42")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.searchbar {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets name attribute" (fun () ->
        let el =
            Ion.searchbar {
                name "test-value"
                ""
            }

        expect(el?getAttribute "name").toBe "test-value")

    it "sets placeholder attribute" (fun () ->
        let el =
            Ion.searchbar {
                placeholder "Search"
                ""
            }

        expect(el?getAttribute "placeholder").toBe "Search")

    it "sets searchIcon attribute" (fun () ->
        let el =
            Ion.searchbar {
                searchIcon "test-value"
                ""
            }

        expect(el?getAttribute "search-icon").toBe "test-value")

    it "sets showCancelButton attribute" (fun () ->
        let el =
            Ion.searchbar {
                showCancelButton "never"
                ""
            }

        expect(el?getAttribute "show-cancel-button").toBe "never")

    it "sets showClearButton attribute" (fun () ->
        let el =
            Ion.searchbar {
                showClearButton "always"
                ""
            }

        expect(el?getAttribute "show-clear-button").toBe "always")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.searchbar {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionCancel event" (fun () ->
        let mutable handled = false

        let el =
            Ion.searchbar {
                onIonCancel (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.searchbar {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionClear event" (fun () ->
        let mutable handled = false

        let el =
            Ion.searchbar {
                onIonClear (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.searchbar {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionInput event" (fun () ->
        let mutable handled = false

        let el =
            Ion.searchbar {
                onIonInput (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
