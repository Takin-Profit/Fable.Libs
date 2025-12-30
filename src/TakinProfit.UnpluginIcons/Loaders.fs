/// Loader bindings for unplugin-icons custom icon loading
module TakinProfit.UnpluginIcons.Loaders

open Fable.Core

/// Load icons from the file system (for use in vite.config.ts)
[<Import("FileSystemIconLoader", "unplugin-icons/loaders")>]
let FileSystemIconLoader: string -> obj = jsNative

/// Load icons from the file system with a transform function
[<Import("FileSystemIconLoader", "unplugin-icons/loaders")>]
let FileSystemIconLoaderWithTransform: string * (string -> string) -> obj = jsNative

/// Load icons from an external npm package
[<Import("ExternalPackageIconLoader", "unplugin-icons/loaders")>]
let ExternalPackageIconLoader: string -> obj = jsNative
