/// Auto-generated tests for ion-skeleton-text
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonSkeletonTextTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-SKELETON-TEXT TESTS
// ============================================================================

describe "Ion.skeletonText" (fun () ->

    it "creates an ion-skeleton-text element" (fun () ->
        let el = Ion.skeletonText () { "" }
        expect(el).toBeDefined ())

    it "sets animated property" (fun () ->
        let el = Ion.skeletonText (animated = true) { "" }
        expect(el).toBeDefined ()))
