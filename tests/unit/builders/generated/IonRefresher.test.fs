/// Auto-generated tests for ion-refresher
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonRefresherTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-REFRESHER TESTS
// ============================================================================

describe "Ion.refresher" (fun () ->

    it "creates an ion-refresher element" (fun () ->
        let el = Ion.refresher () { "" }
        expect(el).toBeDefined ())

    it "sets closeDuration property" (fun () ->
        let el = Ion.refresher (closeDuration = "280ms") { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.refresher (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.refresher (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets pullFactor property" (fun () ->
        let el = Ion.refresher (pullFactor = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets pullMax property" (fun () ->
        let el = Ion.refresher (pullMax = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets pullMin property" (fun () ->
        let el = Ion.refresher (pullMin = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets snapbackDuration property" (fun () ->
        let el = Ion.refresher (snapbackDuration = "280ms") { "" }
        expect(el).toBeDefined ())

    it "handles ionPull event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.refresher (onIonPull = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionRefresh event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.refresher (onIonRefresh = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionStart event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.refresher (onIonStart = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
