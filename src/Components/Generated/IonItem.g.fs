// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-item>
/// 
type IonItemBuilder() =
    inherit IonBuilderBase("ion-item")

    /// If `true`, a button tag will be rendered and the item will be tappable.
    [<CustomOperation("button")>]
    member _.Button(state: BuilderState, value: bool) =
        state.Attrs.Add("button", box value)
        state

    [<CustomOperation("button'")>]
    member _.ButtonReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("button", box accessor)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// If `true`, a detail arrow will appear on the item. Defaults to `false` unless th
    [<CustomOperation("detail")>]
    member _.Detail(state: BuilderState, value: bool) =
        state.Attrs.Add("detail", box value)
        state

    [<CustomOperation("detail'")>]
    member _.DetailReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("detail", box accessor)
        state

    /// The icon to use when `detail` is set to `true`.
    [<CustomOperation("detailIcon")>]
    member _.DetailIcon(state: BuilderState, value: string) =
        state.Attrs.Add("detail-icon", box value)
        state

    /// If `true`, the user cannot interact with the item.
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

    /// How the bottom border should be displayed on the item.
    [<CustomOperation("lines")>]
    member _.Lines(state: BuilderState, value: string) =
        state.Attrs.Add("lines", box value)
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

    /// Specifies where to display the linked URL. Only applies when an `href` is provid
    [<CustomOperation("target")>]
    member _.Target(state: BuilderState, value: string) =
        state.Attrs.Add("target", box value)
        state

    /// The type of the button. Only used when an `onclick` or `button` property is pres
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state

    /// Slot: end - Content is placed to the right of the item text in LTR, and to the left in RTL.
    /// Usage: Add slot="end" attribute to child element
    [<CustomOperation("slotEnd")>]
    member _.SlotEnd(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="end" to the child
        state.Children.Add(content)
        state

    /// Slot: start - Content is placed to the left of the item text in LTR, and to the right in RTL.
    /// Usage: Add slot="start" attribute to child element
    [<CustomOperation("slotStart")>]
    member _.SlotStart(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="start" to the child
        state.Children.Add(content)
        state
