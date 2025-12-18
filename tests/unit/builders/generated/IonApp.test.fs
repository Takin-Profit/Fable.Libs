/// Auto-generated tests for ion-app
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonAppTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-APP TESTS
// ============================================================================

describe "Ion.app" (fun () ->

    it "creates an ion-app element" (fun () ->
        let el = Ion.app () { "" }
        expect(el).toBeDefined ())

)
