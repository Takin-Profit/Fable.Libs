/// Tests for Solid.js permission primitives
module TakinProfit.Solid.Primitives.Permission.Tests

open Browser.Types
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Permission
open TakinProfit.Vitest

// =============================================================================
// Permission Primitives Tests
// =============================================================================

describe "createPermission" (fun () ->

    it "returns an accessor function" (fun () ->
        Solid.createRoot (fun _ ->
            let state = createPermission "geolocation"
            // The accessor is a function
            expect(state).toBeDefined()
        )
    )

    it "accessor returns a string state value" (fun () ->
        Solid.createRoot (fun _ ->
            let state = createPermission "notifications"
            let value = state()
            // Value should be one of: "granted", "denied", "prompt", "unknown"
            let validStates = [| "granted"; "denied"; "prompt"; "unknown" |]
            expect(validStates |> Array.contains value).toBe true
        )
    )
)

describe "createPermissionTyped" (fun () ->

    it "works with PermissionName.Camera" (fun () ->
        Solid.createRoot (fun _ ->
            let state = createPermissionTyped PermissionName.Camera
            let value = state()
            let validStates = [| "granted"; "denied"; "prompt"; "unknown" |]
            expect(validStates |> Array.contains value).toBe true
        )
    )

    it "works with PermissionName.Microphone" (fun () ->
        Solid.createRoot (fun _ ->
            let state = createPermissionTyped PermissionName.Microphone
            let value = state()
            let validStates = [| "granted"; "denied"; "prompt"; "unknown" |]
            expect(validStates |> Array.contains value).toBe true
        )
    )

    it "works with PermissionName.Geolocation" (fun () ->
        Solid.createRoot (fun _ ->
            let state = createPermissionTyped PermissionName.Geolocation
            let value = state()
            let validStates = [| "granted"; "denied"; "prompt"; "unknown" |]
            expect(validStates |> Array.contains value).toBe true
        )
    )
)

describe "createPermissionWithDescriptor" (fun () ->

    it "works with descriptor object" (fun () ->
        Solid.createRoot (fun _ ->
            let descriptor = {| name = "geolocation" |}
            let state = createPermissionWithDescriptor (unbox descriptor)
            let value = state()
            let validStates = [| "granted"; "denied"; "prompt"; "unknown" |]
            expect(validStates |> Array.contains value).toBe true
        )
    )
)
