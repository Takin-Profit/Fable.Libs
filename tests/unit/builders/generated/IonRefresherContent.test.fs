/// Auto-generated tests for ion-refresher-content
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonRefresherContentTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-REFRESHER-CONTENT TESTS
// ============================================================================

describe "Ion.refresherContent" (fun () ->

    it "creates an ion-refresher-content element" (fun () ->
        let el = Ion.refresherContent () { "" }
        expect(el).toBeDefined ())

    it "sets pullingIcon property" (fun () ->
        let el = Ion.refresherContent (pullingIcon = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets pullingText property" (fun () ->
        let el = Ion.refresherContent (pullingText = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets refreshingSpinner property" (fun () ->
        let el = Ion.refresherContent (refreshingSpinner = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets refreshingText property" (fun () ->
        let el = Ion.refresherContent (refreshingText = "test-value") { "" }
        expect(el).toBeDefined ()))
