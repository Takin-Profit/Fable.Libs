/// Solid.js permission primitives for reactive browser permission status
///
/// Bindings for @solid-primitives/permission
/// Creates a primitive to query user permissions via the browser Permissions API.
///
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/permission
namespace TakinProfit.Solid.Primitives.Permission

open Fable.Core
open Browser.Types
open TakinProfit.Solid

// =============================================================================
// Permission Primitives
// =============================================================================

[<AutoOpen>]
module Permission =

    /// Querying the permission API.
    ///
    /// Returns a reactive accessor with the permission state:
    /// "granted" | "denied" | "prompt" | "unknown"
    ///
    /// Usage with permission name string:
    ///   let state = createPermission "microphone"
    ///
    ///   Solid.createEffect (fun () ->
    ///       match state() with
    ///       | "granted" -> printfn "Microphone access granted"
    ///       | "denied" -> printfn "Microphone access denied"
    ///       | "prompt" -> printfn "Will prompt for microphone access"
    ///       | _ -> printfn "Unknown permission state"
    ///   )
    [<Import("createPermission", "@solid-primitives/permission")>]
    let createPermission (name: string) : Accessor<string> = jsNative

    /// Querying the permission API with a PermissionDescriptor object.
    /// Uses Browser.Types.PermissionDescriptor from Fable.Browser.Navigator.
    ///
    /// Usage:
    ///   let descriptor = createEmpty<PermissionDescriptor>
    ///   descriptor.name <- PermissionName.Geolocation
    ///   let state = createPermissionWithDescriptor descriptor
    [<Import("createPermission", "@solid-primitives/permission")>]
    let createPermissionWithDescriptor (descriptor: PermissionDescriptor) : Accessor<string> = jsNative

    /// Querying the permission API with a typed PermissionName.
    /// Uses Browser.Types.PermissionName from Fable.Browser.Navigator.
    ///
    /// Usage:
    ///   let state = createPermissionTyped PermissionName.Camera
    ///
    ///   Solid.createEffect (fun () ->
    ///       printfn "Camera permission: %s" (state())
    ///   )
    [<Import("createPermission", "@solid-primitives/permission")>]
    let createPermissionTyped (name: PermissionName) : Accessor<string> = jsNative
