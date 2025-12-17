/// Tests for Ion overlay component builders (modal, alert, toast, popover, action-sheet, loading, backdrop)
module TakinProfit.Fable.Solid.Ionic.Tests.OverlaysTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-MODAL TESTS
// ============================================================================

describe "Ion.modal" (fun () ->

    it "creates an ion-modal element" (fun () ->
        let el = Ion.modal { "" }

        expect(el?tagName).toBe "ION-MODAL")

    it "sets isOpen attribute" (fun () ->
        let el = Ion.modal { isOpen true }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets animated attribute" (fun () ->
        let el = Ion.modal { animated true }

        expect(el?getAttribute "animated").toBe "true")

    it "sets backdropDismiss attribute" (fun () ->
        let el = Ion.modal { backdropDismiss false }

        expect(el?getAttribute "backdrop-dismiss").toBe "false")

    it "sets backdropBreakpoint attribute" (fun () ->
        let el = Ion.modal { backdropBreakpoint 0.5 }

        expect(el?getAttribute "backdrop-breakpoint").toBe "0.5")

    it "sets initialBreakpoint attribute" (fun () ->
        let el = Ion.modal { initialBreakpoint 0.25 }

        expect(el?getAttribute "initial-breakpoint").toBe "0.25")

    it "sets handle attribute" (fun () ->
        let el = Ion.modal { handle true }

        expect(el?getAttribute "handle").toBe "true")

    it "sets keepContentsMounted attribute" (fun () ->
        let el = Ion.modal { keepContentsMounted true }

        expect(el?getAttribute "keep-contents-mounted").toBe "true")

    it "sets showBackdrop attribute" (fun () ->
        let el = Ion.modal { showBackdrop true }

        expect(el?getAttribute "show-backdrop").toBe "true"))

// ============================================================================
// ION-ALERT TESTS
// ============================================================================

describe "Ion.alert" (fun () ->

    it "creates an ion-alert element" (fun () ->
        let el = Ion.alert { () }

        expect(el?tagName).toBe "ION-ALERT")

    it "sets isOpen attribute" (fun () ->
        let el = Ion.alert { isOpen true }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets header attribute" (fun () ->
        let el = Ion.alert { header "Confirm Action" }

        expect(el?getAttribute "header").toBe "Confirm Action")

    it "sets subHeader attribute" (fun () ->
        let el = Ion.alert { subHeader "Please confirm" }

        expect(el?getAttribute "sub-header").toBe "Please confirm")

    it "sets message attribute" (fun () ->
        let el = Ion.alert { message "Are you sure?" }

        expect(el?getAttribute "message").toBe "Are you sure?")

    it "sets backdropDismiss attribute" (fun () ->
        let el = Ion.alert { backdropDismiss false }

        expect(el?getAttribute "backdrop-dismiss").toBe "false")

    it "sets animated attribute" (fun () ->
        let el = Ion.alert { animated false }

        expect(el?getAttribute "animated").toBe "false")

    it "sets keyboardClose attribute" (fun () ->
        let el = Ion.alert { keyboardClose true }

        expect(el?getAttribute "keyboard-close").toBe "true")

    it "sets cssClass attribute" (fun () ->
        let el = Ion.alert { cssClass "custom-alert" }

        expect(el?getAttribute "css-class").toBe "custom-alert"))

// ============================================================================
// ION-TOAST TESTS
// ============================================================================

describe "Ion.toast" (fun () ->

    it "creates an ion-toast element" (fun () ->
        let el = Ion.toast { () }

        expect(el?tagName).toBe "ION-TOAST")

    it "sets isOpen attribute" (fun () ->
        let el = Ion.toast { isOpen true }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets message attribute" (fun () ->
        let el = Ion.toast { message "Operation successful" }

        expect(el?getAttribute "message").toBe "Operation successful")

    it "sets header attribute" (fun () ->
        let el = Ion.toast { header "Success" }

        expect(el?getAttribute "header").toBe "Success")

    it "sets duration attribute" (fun () ->
        let el = Ion.toast { duration 2000.0 }

        expect(el?getAttribute "duration").toBe "2000")

    it "sets position attribute" (fun () ->
        let el = Ion.toast { position "top" }

        expect(el?getAttribute "position").toBe "top")

    it "sets color attribute" (fun () ->
        let el = Ion.toast { color "success" }

        expect(el?getAttribute "color").toBe "success")

    it "sets icon attribute" (fun () ->
        let el = Ion.toast { icon "checkmark-circle" }

        expect(el?getAttribute "icon").toBe "checkmark-circle")

    it "sets animated attribute" (fun () ->
        let el = Ion.toast { animated true }

        expect(el?getAttribute "animated").toBe "true")

    it "sets keyboardClose attribute" (fun () ->
        let el = Ion.toast { keyboardClose true }

        expect(el?getAttribute "keyboard-close").toBe "true")

    it "sets layout attribute" (fun () ->
        let el = Ion.toast { layout "stacked" }

        expect(el?getAttribute "layout").toBe "stacked")

    it "sets cssClass attribute" (fun () ->
        let el = Ion.toast { cssClass "custom-toast" }

        expect(el?getAttribute "css-class").toBe "custom-toast"))

// ============================================================================
// ION-POPOVER TESTS
// ============================================================================

describe "Ion.popover" (fun () ->

    it "creates an ion-popover element" (fun () ->
        let el = Ion.popover { "" }

        expect(el?tagName).toBe "ION-POPOVER")

    it "sets isOpen attribute" (fun () ->
        let el = Ion.popover { isOpen true }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets trigger attribute" (fun () ->
        let el = Ion.popover { trigger "button-id" }

        expect(el?getAttribute "trigger").toBe "button-id")

    it "sets triggerAction attribute" (fun () ->
        let el = Ion.popover { triggerAction "click" }

        expect(el?getAttribute "trigger-action").toBe "click")

    it "sets dismissOnSelect attribute" (fun () ->
        let el = Ion.popover { dismissOnSelect true }

        expect(el?getAttribute "dismiss-on-select").toBe "true")

    it "sets showBackdrop attribute" (fun () ->
        let el = Ion.popover { showBackdrop false }

        expect(el?getAttribute "show-backdrop").toBe "false")

    it "sets backdropDismiss attribute" (fun () ->
        let el = Ion.popover { backdropDismiss true }

        expect(el?getAttribute "backdrop-dismiss").toBe "true")

    it "sets animated attribute" (fun () ->
        let el = Ion.popover { animated false }

        expect(el?getAttribute "animated").toBe "false")

    it "sets keyboardClose attribute" (fun () ->
        let el = Ion.popover { keyboardClose true }

        expect(el?getAttribute "keyboard-close").toBe "true")

    it "sets size attribute" (fun () ->
        let el = Ion.popover { size "cover" }

        expect(el?getAttribute "size").toBe "cover")

    it "sets side attribute" (fun () ->
        let el = Ion.popover { side "bottom" }

        expect(el?getAttribute "side").toBe "bottom")

    it "sets alignment attribute" (fun () ->
        let el = Ion.popover { alignment "center" }

        expect(el?getAttribute "alignment").toBe "center"))

// ============================================================================
// ION-ACTION-SHEET TESTS
// ============================================================================

describe "Ion.actionSheet" (fun () ->

    it "creates an ion-action-sheet element" (fun () ->
        let el = Ion.actionSheet { () }

        expect(el?tagName).toBe "ION-ACTION-SHEET")

    it "sets isOpen attribute" (fun () ->
        let el = Ion.actionSheet { isOpen true }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets header attribute" (fun () ->
        let el = Ion.actionSheet { header "Choose an action" }

        expect(el?getAttribute "header").toBe "Choose an action")

    it "sets subHeader attribute" (fun () ->
        let el = Ion.actionSheet { subHeader "Select one option" }

        expect(el?getAttribute "sub-header").toBe "Select one option")

    it "sets backdropDismiss attribute" (fun () ->
        let el = Ion.actionSheet { backdropDismiss false }

        expect(el?getAttribute "backdrop-dismiss").toBe "false")

    it "sets animated attribute" (fun () ->
        let el = Ion.actionSheet { animated true }

        expect(el?getAttribute "animated").toBe "true")

    it "sets keyboardClose attribute" (fun () ->
        let el = Ion.actionSheet { keyboardClose true }

        expect(el?getAttribute "keyboard-close").toBe "true")

    it "sets cssClass attribute" (fun () ->
        let el = Ion.actionSheet { cssClass "custom-action-sheet" }

        expect(el?getAttribute "css-class").toBe "custom-action-sheet"))

// ============================================================================
// ION-LOADING TESTS
// ============================================================================

describe "Ion.loading" (fun () ->

    it "creates an ion-loading element" (fun () ->
        let el = Ion.loading { () }

        expect(el?tagName).toBe "ION-LOADING")

    it "sets isOpen attribute" (fun () ->
        let el = Ion.loading { isOpen true }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets message attribute" (fun () ->
        let el = Ion.loading { message "Loading..." }

        expect(el?getAttribute "message").toBe "Loading...")

    it "sets duration attribute" (fun () ->
        let el = Ion.loading { duration 3000.0 }

        expect(el?getAttribute "duration").toBe "3000")

    it "sets spinner attribute" (fun () ->
        let el = Ion.loading { spinner "crescent" }

        expect(el?getAttribute "spinner").toBe "crescent")

    it "sets backdropDismiss attribute" (fun () ->
        let el = Ion.loading { backdropDismiss false }

        expect(el?getAttribute "backdrop-dismiss").toBe "false")

    it "sets animated attribute" (fun () ->
        let el = Ion.loading { animated true }

        expect(el?getAttribute "animated").toBe "true")

    it "sets keyboardClose attribute" (fun () ->
        let el = Ion.loading { keyboardClose true }

        expect(el?getAttribute "keyboard-close").toBe "true")

    it "sets showBackdrop attribute" (fun () ->
        let el = Ion.loading { showBackdrop true }

        expect(el?getAttribute "show-backdrop").toBe "true")

    it "sets cssClass attribute" (fun () ->
        let el = Ion.loading { cssClass "custom-loading" }

        expect(el?getAttribute "css-class").toBe "custom-loading"))

// ============================================================================
// ION-BACKDROP TESTS
// ============================================================================

describe "Ion.backdrop" (fun () ->

    it "creates an ion-backdrop element" (fun () ->
        let el = Ion.backdrop { () }

        expect(el?tagName).toBe "ION-BACKDROP")

    it "sets visible attribute" (fun () ->
        let el = Ion.backdrop { visible true }

        expect(el?getAttribute "visible").toBe "true")

    it "sets tappable attribute" (fun () ->
        let el = Ion.backdrop { tappable true }

        expect(el?getAttribute "tappable").toBe "true")

    it "sets stopPropagation attribute" (fun () ->
        let el = Ion.backdrop { stopPropagation false }

        expect(el?getAttribute "stop-propagation").toBe "false"))
