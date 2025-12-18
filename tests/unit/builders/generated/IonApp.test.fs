/// Auto-generated tests for ion-app
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonAppTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-APP TESTS
// ============================================================================

describe "Ion.app" (fun () ->

    it "creates an ion-app element" (fun () ->
        let el = Ion.app () { "" }
        expect(el).toBeDefined ())

)
