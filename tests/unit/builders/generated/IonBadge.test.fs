/// Auto-generated tests for ion-badge
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonBadgeTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-BADGE TESTS
// ============================================================================

describe "Ion.badge" (fun () ->

    it "creates an ion-badge element" (fun () ->
        let el = Ion.badge () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.badge (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.badge (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ()))
