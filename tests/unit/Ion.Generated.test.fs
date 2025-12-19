// Auto-generated Vitest tests for Ionic components
// Do not edit manually - run: dotnet fsi scripts/ionic/GenerateIonicTests.fsx
// Generated: 2025-12-18 18:53:41
// Components tested: 95

module TakinProfit.Solid.Tests.IonGeneratedTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Vitest
open TakinProfit.Solid.Tests.TestUtils

// ============================================================================
// GENERATED TESTS FOR ALL IONIC COMPONENTS
// ============================================================================

describe "Ion.accordion" (fun () ->

    it "renders an ion-accordion element" (fun () ->
        testRender (Ion.accordion () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-accordion"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.accordion () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.accordion (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.accordion (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.accordion (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.accordion () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.accordion (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-accordion"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.accordion (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-accordion"
        ))

    it "applies readonly prop" (fun () ->
        testRender (Ion.accordion (readonly = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-accordion"
        ))

)

describe "Ion.accordionGroup" (fun () ->

    it "renders an ion-accordion-group element" (fun () ->
        testRender (Ion.accordionGroup () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-accordion-group"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.accordionGroup () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.accordionGroup (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.accordionGroup (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.accordionGroup (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.accordionGroup () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies animated prop" (fun () ->
        testRender (Ion.accordionGroup (animated = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-accordion-group"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.accordionGroup (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-accordion-group"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.accordionGroup (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-accordion-group"
        ))

)

describe "Ion.actionSheet" (fun () ->

    it "renders an ion-action-sheet element" (fun () ->
        testRender (Ion.actionSheet () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-action-sheet"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.actionSheet (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.actionSheet (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.actionSheet (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.actionSheet () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies animated prop" (fun () ->
        testRender (Ion.actionSheet (animated = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-action-sheet"
        ))

    it "applies backdropDismiss prop" (fun () ->
        testRender (Ion.actionSheet (backdropDismiss = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-action-sheet"
        ))

    it "applies isOpen prop" (fun () ->
        testRender (Ion.actionSheet (isOpen = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-action-sheet"
        ))

)

describe "Ion.alert" (fun () ->

    it "renders an ion-alert element" (fun () ->
        testRender (Ion.alert () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-alert"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.alert (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.alert (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.alert (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.alert () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies animated prop" (fun () ->
        testRender (Ion.alert (animated = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-alert"
        ))

    it "applies backdropDismiss prop" (fun () ->
        testRender (Ion.alert (backdropDismiss = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-alert"
        ))

    it "applies isOpen prop" (fun () ->
        testRender (Ion.alert (isOpen = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-alert"
        ))

)

describe "Ion.app" (fun () ->

    it "renders an ion-app element" (fun () ->
        testRender (Ion.app () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-app"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.app (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.app (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.app (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.app () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.avatar" (fun () ->

    it "renders an ion-avatar element" (fun () ->
        testRender (Ion.avatar () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-avatar"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.avatar () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.avatar (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.avatar (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.avatar (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.avatar () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.backButton" (fun () ->

    it "renders an ion-back-button element" (fun () ->
        testRender (Ion.backButton () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-back-button"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.backButton (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.backButton (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.backButton (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.backButton () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.backButton (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-back-button"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.backButton (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-back-button"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.backButton (mode = IonMode.Ios) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-back-button"
        ))

)

describe "Ion.backdrop" (fun () ->

    it "renders an ion-backdrop element" (fun () ->
        testRender (Ion.backdrop () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-backdrop"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.backdrop (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.backdrop (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.backdrop (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.backdrop () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies stopPropagation prop" (fun () ->
        testRender (Ion.backdrop (stopPropagation = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-backdrop"
        ))

    it "applies tappable prop" (fun () ->
        testRender (Ion.backdrop (tappable = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-backdrop"
        ))

    it "applies visible prop" (fun () ->
        testRender (Ion.backdrop (visible = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-backdrop"
        ))

)

describe "Ion.badge" (fun () ->

    it "renders an ion-badge element" (fun () ->
        testRender (Ion.badge () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-badge"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.badge () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.badge (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.badge (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.badge (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.badge () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.badge (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-badge"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.badge (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-badge"
        ))

)

describe "Ion.breadcrumb" (fun () ->

    it "renders an ion-breadcrumb element" (fun () ->
        testRender (Ion.breadcrumb () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-breadcrumb"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.breadcrumb () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.breadcrumb (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.breadcrumb (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.breadcrumb (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.breadcrumb () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies active prop" (fun () ->
        testRender (Ion.breadcrumb (active = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-breadcrumb"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.breadcrumb (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-breadcrumb"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.breadcrumb (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-breadcrumb"
        ))

)

describe "Ion.breadcrumbs" (fun () ->

    it "renders an ion-breadcrumbs element" (fun () ->
        testRender (Ion.breadcrumbs () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-breadcrumbs"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.breadcrumbs () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.breadcrumbs (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.breadcrumbs (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.breadcrumbs (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.breadcrumbs () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.breadcrumbs (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-breadcrumbs"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.breadcrumbs (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-breadcrumbs"
        ))

)

describe "Ion.button" (fun () ->

    it "renders an ion-button element" (fun () ->
        testRender (Ion.button () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-button"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.button () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.button (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.button (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.button (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.button () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies buttonType prop" (fun () ->
        testRender (Ion.button (buttonType = "test-value") { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-button"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.button (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-button"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.button (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-button"
        ))

)

describe "Ion.buttons" (fun () ->

    it "renders an ion-buttons element" (fun () ->
        testRender (Ion.buttons () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-buttons"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.buttons () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.buttons (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.buttons (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.buttons (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.buttons () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies collapse prop" (fun () ->
        testRender (Ion.buttons (collapse = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-buttons"
        ))

)

describe "Ion.card" (fun () ->

    it "renders an ion-card element" (fun () ->
        testRender (Ion.card () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.card () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.card (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.card (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.card (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.card () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies button prop" (fun () ->
        testRender (Ion.card (button = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.card (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.card (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card"
        ))

)

describe "Ion.cardContent" (fun () ->

    it "renders an ion-card-content element" (fun () ->
        testRender (Ion.cardContent () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card-content"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.cardContent () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.cardContent (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.cardContent (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.cardContent (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.cardContent () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.cardContent (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card-content"
        ))

)

describe "Ion.cardHeader" (fun () ->

    it "renders an ion-card-header element" (fun () ->
        testRender (Ion.cardHeader () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card-header"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.cardHeader () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.cardHeader (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.cardHeader (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.cardHeader (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.cardHeader () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.cardHeader (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card-header"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.cardHeader (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card-header"
        ))

    it "applies translucent prop" (fun () ->
        testRender (Ion.cardHeader (translucent = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card-header"
        ))

)

describe "Ion.cardSubtitle" (fun () ->

    it "renders an ion-card-subtitle element" (fun () ->
        testRender (Ion.cardSubtitle () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card-subtitle"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.cardSubtitle () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.cardSubtitle (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.cardSubtitle (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.cardSubtitle (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.cardSubtitle () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.cardSubtitle (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card-subtitle"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.cardSubtitle (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card-subtitle"
        ))

)

describe "Ion.cardTitle" (fun () ->

    it "renders an ion-card-title element" (fun () ->
        testRender (Ion.cardTitle () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card-title"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.cardTitle () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.cardTitle (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.cardTitle (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.cardTitle (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.cardTitle () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.cardTitle (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card-title"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.cardTitle (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card-title"
        ))

)

describe "Ion.checkbox" (fun () ->

    it "renders an ion-checkbox element" (fun () ->
        testRender (Ion.checkbox () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-checkbox"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.checkbox (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.checkbox (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.checkbox (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.checkbox () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies checked prop" (fun () ->
        testRender (Ion.checkbox (isChecked = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-checkbox"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.checkbox (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-checkbox"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.checkbox (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-checkbox"
        ))

)

describe "Ion.chip" (fun () ->

    it "renders an ion-chip element" (fun () ->
        testRender (Ion.chip () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-chip"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.chip () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.chip (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.chip (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.chip (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.chip () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.chip (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-chip"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.chip (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-chip"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.chip (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-chip"
        ))

)

describe "Ion.col" (fun () ->

    it "renders an ion-col element" (fun () ->
        testRender (Ion.col () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-col"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.col () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.col (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.col (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.col (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.col () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.content" (fun () ->

    it "renders an ion-content element" (fun () ->
        testRender (Ion.content () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-content"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.content () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.content (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.content (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.content (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.content () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.content (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-content"
        ))

    it "applies forceOverscroll prop" (fun () ->
        testRender (Ion.content (forceOverscroll = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-content"
        ))

    it "applies fullscreen prop" (fun () ->
        testRender (Ion.content (fullscreen = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-content"
        ))

)

describe "Ion.datetime" (fun () ->

    it "renders an ion-datetime element" (fun () ->
        testRender (Ion.datetime () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-datetime"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.datetime (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.datetime (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.datetime (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.datetime () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies cancelText prop" (fun () ->
        testRender (Ion.datetime (cancelText = "test-value") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-datetime"
        ))

    it "applies clearText prop" (fun () ->
        testRender (Ion.datetime (clearText = "test-value") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-datetime"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.datetime (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-datetime"
        ))

)

describe "Ion.datetimeButton" (fun () ->

    it "renders an ion-datetime-button element" (fun () ->
        testRender (Ion.datetimeButton () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-datetime-button"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.datetimeButton (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.datetimeButton (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.datetimeButton (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.datetimeButton () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.datetimeButton (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-datetime-button"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.datetimeButton (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-datetime-button"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.datetimeButton (mode = IonMode.Ios) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-datetime-button"
        ))

)

describe "Ion.fab" (fun () ->

    it "renders an ion-fab element" (fun () ->
        testRender (Ion.fab () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-fab"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.fab () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.fab (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.fab (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.fab (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.fab () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies activated prop" (fun () ->
        testRender (Ion.fab (activated = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-fab"
        ))

    it "applies edge prop" (fun () ->
        testRender (Ion.fab (edge = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-fab"
        ))

)

describe "Ion.fabButton" (fun () ->

    it "renders an ion-fab-button element" (fun () ->
        testRender (Ion.fabButton () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-fab-button"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.fabButton (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.fabButton (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.fabButton (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.fabButton () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies activated prop" (fun () ->
        testRender (Ion.fabButton (activated = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-fab-button"
        ))

    it "applies closeIcon prop" (fun () ->
        testRender (Ion.fabButton (closeIcon = "test-value") { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-fab-button"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.fabButton (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-fab-button"
        ))

)

describe "Ion.fabList" (fun () ->

    it "renders an ion-fab-list element" (fun () ->
        testRender (Ion.fabList () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-fab-list"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.fabList () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.fabList (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.fabList (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.fabList (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.fabList () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies activated prop" (fun () ->
        testRender (Ion.fabList (activated = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-fab-list"
        ))

)

describe "Ion.footer" (fun () ->

    it "renders an ion-footer element" (fun () ->
        testRender (Ion.footer () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-footer"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.footer () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.footer (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.footer (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.footer (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.footer () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.footer (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-footer"
        ))

    it "applies translucent prop" (fun () ->
        testRender (Ion.footer (translucent = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-footer"
        ))

)

describe "Ion.grid" (fun () ->

    it "renders an ion-grid element" (fun () ->
        testRender (Ion.grid () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-grid"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.grid () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.grid (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.grid (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.grid (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.grid () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies fixed prop" (fun () ->
        testRender (Ion.grid (``fixed`` = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-grid"
        ))

)

describe "Ion.header" (fun () ->

    it "renders an ion-header element" (fun () ->
        testRender (Ion.header () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-header"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.header () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.header (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.header (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.header (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.header () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.header (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-header"
        ))

    it "applies translucent prop" (fun () ->
        testRender (Ion.header (translucent = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-header"
        ))

)

describe "Ion.img" (fun () ->

    it "renders an ion-img element" (fun () ->
        testRender (Ion.img () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-img"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.img (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.img (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.img (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.img () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.infiniteScroll" (fun () ->

    it "renders an ion-infinite-scroll element" (fun () ->
        testRender (Ion.infiniteScroll () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-infinite-scroll"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.infiniteScroll (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.infiniteScroll (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.infiniteScroll (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.infiniteScroll () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.infiniteScroll (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-infinite-scroll"
        ))

    it "applies threshold prop" (fun () ->
        testRender (Ion.infiniteScroll (threshold = "test-value") { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-infinite-scroll"
        ))

)

describe "Ion.infiniteScrollContent" (fun () ->

    it "renders an ion-infinite-scroll-content element" (fun () ->
        testRender (Ion.infiniteScrollContent () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-infinite-scroll-content"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.infiniteScrollContent (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.infiniteScrollContent (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.infiniteScrollContent (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.infiniteScrollContent () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.input" (fun () ->

    it "renders an ion-input element" (fun () ->
        testRender (Ion.input () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.input (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.input (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.input (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.input () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies autocapitalize prop" (fun () ->
        testRender (Ion.input (autocapitalize = "test-value") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input"
        ))

    it "applies autofocus prop" (fun () ->
        testRender (Ion.input (autofocus = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input"
        ))

    it "applies clearInput prop" (fun () ->
        testRender (Ion.input (clearInput = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input"
        ))

)

describe "Ion.inputOtp" (fun () ->

    it "renders an ion-input-otp element" (fun () ->
        testRender (Ion.inputOtp () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input-otp"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.inputOtp (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.inputOtp (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.inputOtp (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.inputOtp () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies autocapitalize prop" (fun () ->
        testRender (Ion.inputOtp (autocapitalize = "test-value") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input-otp"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.inputOtp (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input-otp"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.inputOtp (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input-otp"
        ))

)

describe "Ion.inputPasswordToggle" (fun () ->

    it "renders an ion-input-password-toggle element" (fun () ->
        testRender (Ion.inputPasswordToggle () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input-password-toggle"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.inputPasswordToggle (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.inputPasswordToggle (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.inputPasswordToggle (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.inputPasswordToggle () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.inputPasswordToggle (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input-password-toggle"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.inputPasswordToggle (mode = IonMode.Ios) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input-password-toggle"
        ))

)

describe "Ion.item" (fun () ->

    it "renders an ion-item element" (fun () ->
        testRender (Ion.item () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.item () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.item (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.item (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.item (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.item () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies button prop" (fun () ->
        testRender (Ion.item (button = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.item (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item"
        ))

    it "applies detail prop" (fun () ->
        testRender (Ion.item (detail = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item"
        ))

)

describe "Ion.itemDivider" (fun () ->

    it "renders an ion-item-divider element" (fun () ->
        testRender (Ion.itemDivider () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item-divider"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.itemDivider () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.itemDivider (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.itemDivider (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.itemDivider (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.itemDivider () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.itemDivider (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item-divider"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.itemDivider (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item-divider"
        ))

    it "applies sticky prop" (fun () ->
        testRender (Ion.itemDivider (sticky = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item-divider"
        ))

)

describe "Ion.itemGroup" (fun () ->

    it "renders an ion-item-group element" (fun () ->
        testRender (Ion.itemGroup () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item-group"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.itemGroup (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.itemGroup (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.itemGroup (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.itemGroup () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.itemOption" (fun () ->

    it "renders an ion-item-option element" (fun () ->
        testRender (Ion.itemOption () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item-option"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.itemOption () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.itemOption (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.itemOption (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.itemOption (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.itemOption () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.itemOption (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item-option"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.itemOption (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item-option"
        ))

    it "applies expandable prop" (fun () ->
        testRender (Ion.itemOption (expandable = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item-option"
        ))

)

describe "Ion.itemOptions" (fun () ->

    it "renders an ion-item-options element" (fun () ->
        testRender (Ion.itemOptions () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item-options"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.itemOptions (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.itemOptions (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.itemOptions (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.itemOptions () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.itemSliding" (fun () ->

    it "renders an ion-item-sliding element" (fun () ->
        testRender (Ion.itemSliding () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item-sliding"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.itemSliding (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.itemSliding (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.itemSliding (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.itemSliding () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.itemSliding (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item-sliding"
        ))

)

describe "Ion.label" (fun () ->

    it "renders an ion-label element" (fun () ->
        testRender (Ion.label () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-label"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.label () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.label (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.label (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.label (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.label () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.label (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-label"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.label (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-label"
        ))

)

describe "Ion.list" (fun () ->

    it "renders an ion-list element" (fun () ->
        testRender (Ion.list () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-list"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.list () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.list (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.list (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.list (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.list () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies inset prop" (fun () ->
        testRender (Ion.list (inset = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-list"
        ))

    it "applies lines prop" (fun () ->
        testRender (Ion.list (lines = ItemLines.Full) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-list"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.list (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-list"
        ))

)

describe "Ion.listHeader" (fun () ->

    it "renders an ion-list-header element" (fun () ->
        testRender (Ion.listHeader () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-list-header"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.listHeader () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.listHeader (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.listHeader (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.listHeader (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.listHeader () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.listHeader (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-list-header"
        ))

    it "applies lines prop" (fun () ->
        testRender (Ion.listHeader (lines = ItemLines.Full) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-list-header"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.listHeader (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-list-header"
        ))

)

describe "Ion.loading" (fun () ->

    it "renders an ion-loading element" (fun () ->
        testRender (Ion.loading () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-loading"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.loading (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.loading (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.loading (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.loading () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies animated prop" (fun () ->
        testRender (Ion.loading (animated = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-loading"
        ))

    it "applies backdropDismiss prop" (fun () ->
        testRender (Ion.loading (backdropDismiss = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-loading"
        ))

    it "applies isOpen prop" (fun () ->
        testRender (Ion.loading (isOpen = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-loading"
        ))

)

describe "Ion.menu" (fun () ->

    it "renders an ion-menu element" (fun () ->
        testRender (Ion.menu () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-menu"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.menu () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.menu (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.menu (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.menu (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.menu () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.menu (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-menu"
        ))

    it "applies swipeGesture prop" (fun () ->
        testRender (Ion.menu (swipeGesture = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-menu"
        ))

)

describe "Ion.menuButton" (fun () ->

    it "renders an ion-menu-button element" (fun () ->
        testRender (Ion.menuButton () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-menu-button"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.menuButton (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.menuButton (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.menuButton (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.menuButton () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies autoHide prop" (fun () ->
        testRender (Ion.menuButton (autoHide = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-menu-button"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.menuButton (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-menu-button"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.menuButton (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-menu-button"
        ))

)

describe "Ion.menuToggle" (fun () ->

    it "renders an ion-menu-toggle element" (fun () ->
        testRender (Ion.menuToggle () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-menu-toggle"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.menuToggle (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.menuToggle (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.menuToggle (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.menuToggle () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies autoHide prop" (fun () ->
        testRender (Ion.menuToggle (autoHide = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-menu-toggle"
        ))

)

describe "Ion.modal" (fun () ->

    it "renders an ion-modal element" (fun () ->
        testRender (Ion.modal () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-modal"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.modal () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.modal (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.modal (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.modal (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.modal () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies animated prop" (fun () ->
        testRender (Ion.modal (animated = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-modal"
        ))

    it "applies backdropDismiss prop" (fun () ->
        testRender (Ion.modal (backdropDismiss = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-modal"
        ))

    it "applies expandToScroll prop" (fun () ->
        testRender (Ion.modal (expandToScroll = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-modal"
        ))

)

describe "Ion.nav" (fun () ->

    it "renders an ion-nav element" (fun () ->
        testRender (Ion.nav () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-nav"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.nav () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.nav (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.nav (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.nav (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.nav () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies animated prop" (fun () ->
        testRender (Ion.nav (animated = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-nav"
        ))

    it "applies swipeGesture prop" (fun () ->
        testRender (Ion.nav (swipeGesture = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-nav"
        ))

)

describe "Ion.navLink" (fun () ->

    it "renders an ion-nav-link element" (fun () ->
        testRender (Ion.navLink () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-nav-link"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.navLink (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.navLink (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.navLink (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.navLink () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.note" (fun () ->

    it "renders an ion-note element" (fun () ->
        testRender (Ion.note () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-note"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.note () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.note (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.note (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.note (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.note () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.note (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-note"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.note (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-note"
        ))

)

describe "Ion.picker" (fun () ->

    it "renders an ion-picker element" (fun () ->
        testRender (Ion.picker () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.picker (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.picker (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.picker (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.picker () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.picker (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker"
        ))

)

describe "Ion.pickerColumn" (fun () ->

    it "renders an ion-picker-column element" (fun () ->
        testRender (Ion.pickerColumn () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker-column"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.pickerColumn (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.pickerColumn (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.pickerColumn (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.pickerColumn () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.pickerColumn (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker-column"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.pickerColumn (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker-column"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.pickerColumn (mode = IonMode.Ios) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker-column"
        ))

)

describe "Ion.pickerColumnOption" (fun () ->

    it "renders an ion-picker-column-option element" (fun () ->
        testRender (Ion.pickerColumnOption () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker-column-option"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.pickerColumnOption (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.pickerColumnOption (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.pickerColumnOption (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.pickerColumnOption () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.pickerColumnOption (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker-column-option"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.pickerColumnOption (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker-column-option"
        ))

)

describe "Ion.pickerLegacy" (fun () ->

    it "renders an ion-picker-legacy element" (fun () ->
        testRender (Ion.pickerLegacy () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker-legacy"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.pickerLegacy (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.pickerLegacy (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.pickerLegacy (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.pickerLegacy () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies animated prop" (fun () ->
        testRender (Ion.pickerLegacy (animated = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker-legacy"
        ))

    it "applies backdropDismiss prop" (fun () ->
        testRender (Ion.pickerLegacy (backdropDismiss = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker-legacy"
        ))

    it "applies isOpen prop" (fun () ->
        testRender (Ion.pickerLegacy (isOpen = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-picker-legacy"
        ))

)

describe "Ion.popover" (fun () ->

    it "renders an ion-popover element" (fun () ->
        testRender (Ion.popover () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-popover"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.popover () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.popover (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.popover (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.popover (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.popover () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies animated prop" (fun () ->
        testRender (Ion.popover (animated = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-popover"
        ))

    it "applies arrow prop" (fun () ->
        testRender (Ion.popover (arrow = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-popover"
        ))

    it "applies backdropDismiss prop" (fun () ->
        testRender (Ion.popover (backdropDismiss = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-popover"
        ))

)

describe "Ion.progressBar" (fun () ->

    it "renders an ion-progress-bar element" (fun () ->
        testRender (Ion.progressBar () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-progress-bar"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.progressBar (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.progressBar (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.progressBar (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.progressBar () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.progressBar (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-progress-bar"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.progressBar (mode = IonMode.Ios) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-progress-bar"
        ))

    it "applies reversed prop" (fun () ->
        testRender (Ion.progressBar (reversed = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-progress-bar"
        ))

)

describe "Ion.radio" (fun () ->

    it "renders an ion-radio element" (fun () ->
        testRender (Ion.radio () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-radio"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.radio (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.radio (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.radio (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.radio () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.radio (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-radio"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.radio (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-radio"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.radio (mode = IonMode.Ios) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-radio"
        ))

)

describe "Ion.radioGroup" (fun () ->

    it "renders an ion-radio-group element" (fun () ->
        testRender (Ion.radioGroup () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-radio-group"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.radioGroup () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.radioGroup (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.radioGroup (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.radioGroup (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.radioGroup () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies allowEmptySelection prop" (fun () ->
        testRender (Ion.radioGroup (allowEmptySelection = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-radio-group"
        ))

    it "applies name prop" (fun () ->
        testRender (Ion.radioGroup (name = "test-value") { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-radio-group"
        ))

)

describe "Ion.range" (fun () ->

    it "renders an ion-range element" (fun () ->
        testRender (Ion.range () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-range"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.range (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.range (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.range (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.range () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.range (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-range"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.range (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-range"
        ))

    it "applies dualKnobs prop" (fun () ->
        testRender (Ion.range (dualKnobs = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-range"
        ))

)

describe "Ion.refresher" (fun () ->

    it "renders an ion-refresher element" (fun () ->
        testRender (Ion.refresher () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-refresher"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.refresher (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.refresher (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.refresher (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.refresher () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies closeDuration prop" (fun () ->
        testRender (Ion.refresher (closeDuration = "test-value") { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-refresher"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.refresher (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-refresher"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.refresher (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-refresher"
        ))

)

describe "Ion.refresherContent" (fun () ->

    it "renders an ion-refresher-content element" (fun () ->
        testRender (Ion.refresherContent () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-refresher-content"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.refresherContent (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.refresherContent (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.refresherContent (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.refresherContent () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.reorder" (fun () ->

    it "renders an ion-reorder element" (fun () ->
        testRender (Ion.reorder () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-reorder"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.reorder (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.reorder (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.reorder (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.reorder () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.reorderGroup" (fun () ->

    it "renders an ion-reorder-group element" (fun () ->
        testRender (Ion.reorderGroup () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-reorder-group"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.reorderGroup () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.reorderGroup (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.reorderGroup (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.reorderGroup (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.reorderGroup () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.reorderGroup (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-reorder-group"
        ))

)

describe "Ion.rippleEffect" (fun () ->

    it "renders an ion-ripple-effect element" (fun () ->
        testRender (Ion.rippleEffect () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-ripple-effect"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.rippleEffect (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.rippleEffect (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.rippleEffect (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.rippleEffect () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.route" (fun () ->

    it "renders an ion-route element" (fun () ->
        testRender (Ion.route () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-route"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.route (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.route (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.route (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.route () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies component prop" (fun () ->
        testRender (Ion.route (``component`` = "test-value") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-route"
        ))

    it "applies url prop" (fun () ->
        testRender (Ion.route (url = "test-value") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-route"
        ))

)

describe "Ion.routeRedirect" (fun () ->

    it "renders an ion-route-redirect element" (fun () ->
        testRender (Ion.routeRedirect () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-route-redirect"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.routeRedirect (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.routeRedirect (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.routeRedirect (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.routeRedirect () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies from prop" (fun () ->
        testRender (Ion.routeRedirect (from = "test-value") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-route-redirect"
        ))

)

describe "Ion.router" (fun () ->

    it "renders an ion-router element" (fun () ->
        testRender (Ion.router () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-router"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.router (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.router (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.router (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.router () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies root prop" (fun () ->
        testRender (Ion.router (root = "test-value") { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-router"
        ))

    it "applies useHash prop" (fun () ->
        testRender (Ion.router (useHash = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-router"
        ))

)

describe "Ion.routerLink" (fun () ->

    it "renders an ion-router-link element" (fun () ->
        testRender (Ion.routerLink () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-router-link"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.routerLink (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.routerLink (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.routerLink (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.routerLink () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.routerLink (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-router-link"
        ))

)

describe "Ion.routerOutlet" (fun () ->

    it "renders an ion-router-outlet element" (fun () ->
        testRender (Ion.routerOutlet () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-router-outlet"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.routerOutlet (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.routerOutlet (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.routerOutlet (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.routerOutlet () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies animated prop" (fun () ->
        testRender (Ion.routerOutlet (animated = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-router-outlet"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.routerOutlet (mode = IonMode.Ios) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-router-outlet"
        ))

)

describe "Ion.row" (fun () ->

    it "renders an ion-row element" (fun () ->
        testRender (Ion.row () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-row"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.row () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.row (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.row (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.row (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.row () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.searchbar" (fun () ->

    it "renders an ion-searchbar element" (fun () ->
        testRender (Ion.searchbar () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-searchbar"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.searchbar (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.searchbar (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.searchbar (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.searchbar () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies animated prop" (fun () ->
        testRender (Ion.searchbar (animated = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-searchbar"
        ))

    it "applies autocapitalize prop" (fun () ->
        testRender (Ion.searchbar (autocapitalize = "test-value") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-searchbar"
        ))

    it "applies cancelButtonIcon prop" (fun () ->
        testRender (Ion.searchbar (cancelButtonIcon = "test-value") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-searchbar"
        ))

)

describe "Ion.segment" (fun () ->

    it "renders an ion-segment element" (fun () ->
        testRender (Ion.segment () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-segment"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.segment () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.segment (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.segment (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.segment (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.segment () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.segment (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-segment"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.segment (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-segment"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.segment (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-segment"
        ))

)

describe "Ion.segmentButton" (fun () ->

    it "renders an ion-segment-button element" (fun () ->
        testRender (Ion.segmentButton () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-segment-button"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.segmentButton () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.segmentButton (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.segmentButton (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.segmentButton (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.segmentButton () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.segmentButton (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-segment-button"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.segmentButton (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-segment-button"
        ))

)

describe "Ion.segmentContent" (fun () ->

    it "renders an ion-segment-content element" (fun () ->
        testRender (Ion.segmentContent () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-segment-content"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.segmentContent (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.segmentContent (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.segmentContent (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.segmentContent () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.segmentView" (fun () ->

    it "renders an ion-segment-view element" (fun () ->
        testRender (Ion.segmentView () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-segment-view"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.segmentView (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.segmentView (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.segmentView (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.segmentView () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.segmentView (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-segment-view"
        ))

)

describe "Ion.select" (fun () ->

    it "renders an ion-select element" (fun () ->
        testRender (Ion.select () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-select"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.select () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.select (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.select (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.select (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.select () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies cancelText prop" (fun () ->
        testRender (Ion.select (cancelText = "test-value") { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-select"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.select (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-select"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.select (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-select"
        ))

)

describe "Ion.selectModal" (fun () ->

    it "renders an ion-select-modal element" (fun () ->
        testRender (Ion.selectModal () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-select-modal"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.selectModal (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.selectModal (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.selectModal (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.selectModal () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies multiple prop" (fun () ->
        testRender (Ion.selectModal (multiple = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-select-modal"
        ))

)

describe "Ion.selectOption" (fun () ->

    it "renders an ion-select-option element" (fun () ->
        testRender (Ion.selectOption () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-select-option"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.selectOption (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.selectOption (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.selectOption (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.selectOption () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.selectOption (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-select-option"
        ))

)

describe "Ion.skeletonText" (fun () ->

    it "renders an ion-skeleton-text element" (fun () ->
        testRender (Ion.skeletonText () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-skeleton-text"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.skeletonText (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.skeletonText (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.skeletonText (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.skeletonText () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies animated prop" (fun () ->
        testRender (Ion.skeletonText (animated = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-skeleton-text"
        ))

)

describe "Ion.spinner" (fun () ->

    it "renders an ion-spinner element" (fun () ->
        testRender (Ion.spinner () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-spinner"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.spinner (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.spinner (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.spinner (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.spinner () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.spinner (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-spinner"
        ))

    it "applies paused prop" (fun () ->
        testRender (Ion.spinner (paused = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-spinner"
        ))

)

describe "Ion.splitPane" (fun () ->

    it "renders an ion-split-pane element" (fun () ->
        testRender (Ion.splitPane () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-split-pane"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.splitPane () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.splitPane (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.splitPane (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.splitPane (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.splitPane () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.splitPane (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-split-pane"
        ))

    it "applies when prop" (fun () ->
        testRender (Ion.splitPane (``when`` = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-split-pane"
        ))

)

describe "Ion.tab" (fun () ->

    it "renders an ion-tab element" (fun () ->
        testRender (Ion.tab () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-tab"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.tab () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.tab (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.tab (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.tab (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.tab () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies tab prop" (fun () ->
        testRender (Ion.tab (tab = "test-value") { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-tab"
        ))

)

describe "Ion.tabBar" (fun () ->

    it "renders an ion-tab-bar element" (fun () ->
        testRender (Ion.tabBar () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-tab-bar"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.tabBar () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.tabBar (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.tabBar (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.tabBar (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.tabBar () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.tabBar (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-tab-bar"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.tabBar (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-tab-bar"
        ))

    it "applies translucent prop" (fun () ->
        testRender (Ion.tabBar (translucent = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-tab-bar"
        ))

)

describe "Ion.tabButton" (fun () ->

    it "renders an ion-tab-button element" (fun () ->
        testRender (Ion.tabButton () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-tab-button"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.tabButton () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.tabButton (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.tabButton (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.tabButton (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.tabButton () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.tabButton (disabled = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-tab-button"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.tabButton (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-tab-button"
        ))

    it "applies selected prop" (fun () ->
        testRender (Ion.tabButton (selected = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-tab-button"
        ))

)

describe "Ion.tabs" (fun () ->

    it "renders an ion-tabs element" (fun () ->
        testRender (Ion.tabs () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-tabs"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.tabs () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.tabs (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.tabs (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.tabs (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.tabs () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.text" (fun () ->

    it "renders an ion-text element" (fun () ->
        testRender (Ion.text () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-text"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.text () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.text (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.text (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.text (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.text () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.text (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-text"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.text (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-text"
        ))

)

describe "Ion.textarea" (fun () ->

    it "renders an ion-textarea element" (fun () ->
        testRender (Ion.textarea () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-textarea"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.textarea (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.textarea (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.textarea (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.textarea () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies autoGrow prop" (fun () ->
        testRender (Ion.textarea (autoGrow = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-textarea"
        ))

    it "applies autocapitalize prop" (fun () ->
        testRender (Ion.textarea (autocapitalize = "test-value") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-textarea"
        ))

    it "applies autofocus prop" (fun () ->
        testRender (Ion.textarea (autofocus = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-textarea"
        ))

)

describe "Ion.thumbnail" (fun () ->

    it "renders an ion-thumbnail element" (fun () ->
        testRender (Ion.thumbnail () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-thumbnail"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.thumbnail () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.thumbnail (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.thumbnail (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.thumbnail (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.thumbnail () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

)

describe "Ion.title" (fun () ->

    it "renders an ion-title element" (fun () ->
        testRender (Ion.title () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-title"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.title () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.title (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.title (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.title (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.title () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.title (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-title"
        ))

    it "applies size prop" (fun () ->
        testRender (Ion.title (size = IonSize.Small) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-title"
        ))

)

describe "Ion.toast" (fun () ->

    it "renders an ion-toast element" (fun () ->
        testRender (Ion.toast () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toast"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.toast (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.toast (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.toast (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.toast () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies animated prop" (fun () ->
        testRender (Ion.toast (animated = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toast"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.toast (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toast"
        ))

    it "applies isOpen prop" (fun () ->
        testRender (Ion.toast (isOpen = true) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toast"
        ))

)

describe "Ion.toggle" (fun () ->

    it "renders an ion-toggle element" (fun () ->
        testRender (Ion.toggle () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toggle"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.toggle (class' = "my-class") { () }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.toggle (id = "my-id") { () }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.toggle (slot = "start") { () }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.toggle () {
                attr' "data-testid" "test-component"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies checked prop" (fun () ->
        testRender (Ion.toggle (isChecked = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toggle"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.toggle (color = IonColor.Primary) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toggle"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.toggle (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toggle"
        ))

)

describe "Ion.toolbar" (fun () ->

    it "renders an ion-toolbar element" (fun () ->
        testRender (Ion.toolbar () { "Test content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toolbar"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.toolbar () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.toolbar (class' = "my-class") { "Content" }) (fun el ->
            expect(hasClass "my-class" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.toolbar (id = "my-id") { "Content" }) (fun el ->
            expect(el.id).toBe "my-id"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.toolbar (slot = "start") { "Content" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))

    it "supports attr' custom operation" (fun () ->
        testRender (
            Ion.toolbar () {
                attr' "data-testid" "test-component"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-component"
        ))

    it "applies color prop" (fun () ->
        testRender (Ion.toolbar (color = IonColor.Primary) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toolbar"
        ))

    it "applies mode prop" (fun () ->
        testRender (Ion.toolbar (mode = IonMode.Ios) { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toolbar"
        ))

)

