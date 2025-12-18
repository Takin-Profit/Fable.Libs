/// Auto-generated tests for ion-avatar
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonAvatarTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-AVATAR TESTS
// ============================================================================

describe "Ion.avatar" (fun () ->

    it "creates an ion-avatar element" (fun () ->
        let el = Ion.avatar () { "" }
        expect(el).toBeDefined ())

)
