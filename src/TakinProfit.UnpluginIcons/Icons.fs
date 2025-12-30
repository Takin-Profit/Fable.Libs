/// Dynamic icon loading for unplugin-icons
/// Use for runtime-determined icon names or unsupported collections
namespace TakinProfit.UnpluginIcons

open Fable.Core
open Fable.Core.JsInterop

/// Dynamic icon component for runtime-determined icons
/// For type-safe icons, use the collection-specific packages (e.g., TakinProfit.UnpluginIcons.Mdi)
type Icon =
    /// Load an icon dynamically by collection and name
    /// Note: This uses dynamic import which may not tree-shake as well
    static member icon (
            collection: string,
            name: string,
            ?width: string,
            ?height: string,
            ?color: string,
            ?class': string,
            ?style: string,
            ?id: string
        ) : JSX.Element =
        let props = createObj [
            if width.IsSome then "width" ==> width.Value
            if height.IsSome then "height" ==> height.Value
            if color.IsSome then "color" ==> color.Value
            if class'.IsSome then "class" ==> class'.Value
            if style.IsSome then "style" ==> style.Value
            if id.IsSome then "id" ==> id.Value
        ]
        emitJsExpr (collection, name, props) """(() => {
            const IconComponent = require(`~icons/${$0}/${$1}`).default;
            return <IconComponent {...$2} />;
        })()"""

    /// Load a custom icon from a custom collection
    static member custom (
            customCollection: string,
            name: string,
            ?width: string,
            ?height: string,
            ?color: string,
            ?class': string,
            ?style: string,
            ?id: string
        ) : JSX.Element =
        Icon.icon(customCollection, name, ?width=width, ?height=height, ?color=color, ?class'=class', ?style=style, ?id=id)
