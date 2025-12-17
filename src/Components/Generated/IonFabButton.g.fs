// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-fab-button>
/// 
type IonFabButtonBuilder() =
    inherit IonBuilderBase("ion-fab-button")

    /// If `true`, the fab button will be show a close icon.
    [<CustomOperation("activated")>]
    member _.Activated(state: BuilderState, value: bool) =
        state.Attrs.Add("activated", box value)
        state

    [<CustomOperation("activated'")>]
    member _.ActivatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("activated", box accessor)
        state

    /// The icon name to use for the close icon. This will appear when the fab button is
    [<CustomOperation("closeIcon")>]
    member _.CloseIcon(state: BuilderState, value: string) =
        state.Attrs.Add("close-icon", box value)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// If `true`, the user cannot interact with the fab button.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// This attribute instructs browsers to download a URL instead of navigating to it,
    [<CustomOperation("download")>]
    member _.Download(state: BuilderState, value: string) =
        state.Attrs.Add("download", box value)
        state

    /// Contains a URL or a URL fragment that the hyperlink points to. If this property 
    [<CustomOperation("href")>]
    member _.Href(state: BuilderState, value: string) =
        state.Attrs.Add("href", box value)
        state

    /// The mode determines which platform styles to use.
    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("modeStr")>]
    member _.ModeStr(state: BuilderState, value: string) =
        state.Attrs.Add("mode", box value)
        state

    /// Specifies the relationship of the target object to the link object. The value is
    [<CustomOperation("rel")>]
    member _.Rel(state: BuilderState, value: string) =
        state.Attrs.Add("rel", box value)
        state

    /// When using a router, it specifies the transition animation when navigating to an
    [<CustomOperation("routerAnimation")>]
    member _.RouterAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("routerAnimation", box value)
        state

    /// When using a router, it specifies the transition direction when navigating to an
    [<CustomOperation("routerDirection")>]
    member _.RouterDirection(state: BuilderState, value: RouterDirection) =
        state.Attrs.Add("router-direction", box value)
        state

    [<CustomOperation("routerDirectionStr")>]
    member _.RouterDirectionStr(state: BuilderState, value: string) =
        state.Attrs.Add("router-direction", box value)
        state

    /// If `true`, the fab button will show when in a fab-list.
    [<CustomOperation("show")>]
    member _.Show(state: BuilderState, value: bool) =
        state.Attrs.Add("show", box value)
        state

    [<CustomOperation("show'")>]
    member _.ShowReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("show", box accessor)
        state

    /// The size of the button. Set this to `small` in order to have a mini fab button.
    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: string) =
        state.Attrs.Add("size", box value)
        state

    /// Specifies where to display the linked URL. Only applies when an `href` is provid
    [<CustomOperation("target")>]
    member _.Target(state: BuilderState, value: string) =
        state.Attrs.Add("target", box value)
        state

    /// If `true`, the fab button will be translucent. Only applies when the mode is `"i
    [<CustomOperation("translucent")>]
    member _.Translucent(state: BuilderState, value: bool) =
        state.Attrs.Add("translucent", box value)
        state

    [<CustomOperation("translucent'")>]
    member _.TranslucentReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("translucent", box accessor)
        state

    /// The type of the button.
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state

    /// Emitted when the button loses focus.
    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBlur", box handler)
        state

    /// Emitted when the button has focus.
    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonFocus", box handler)
        state
