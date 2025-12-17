// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-button>
/// 
type IonButtonBuilder() =
    inherit IonBuilderBase("ion-button")

    /// The type of button.
    [<CustomOperation("buttonType")>]
    member _.ButtonType(state: BuilderState, value: string) =
        state.Attrs.Add("button-type", box value)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// If `true`, the user cannot interact with the button.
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

    /// Set to `"block"` for a full-width button or to `"full"` for a full-width button 
    [<CustomOperation("expand")>]
    member _.Expand(state: BuilderState, value: string) =
        state.Attrs.Add("expand", box value)
        state

    /// Set to `"clear"` for a transparent button that resembles a flat button, to `"out
    [<CustomOperation("fill")>]
    member _.Fill(state: BuilderState, value: string) =
        state.Attrs.Add("fill", box value)
        state

    /// The HTML form element or form element id. Used to submit a form when the button 
    [<CustomOperation("form")>]
    member _.Form(state: BuilderState, value: string) =
        state.Attrs.Add("form", box value)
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

    /// Set to `"round"` for a button with more rounded corners.
    [<CustomOperation("shape")>]
    member _.Shape(state: BuilderState, value: ButtonShape) =
        state.Attrs.Add("shape", box value)
        state

    [<CustomOperation("shapeStr")>]
    member _.ShapeStr(state: BuilderState, value: string) =
        state.Attrs.Add("shape", box value)
        state

    /// Set to `"small"` for a button with less height and padding, to `"default"` for a
    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: string) =
        state.Attrs.Add("size", box value)
        state

    /// If `true`, activates a button with a heavier font weight.
    [<CustomOperation("strong")>]
    member _.Strong(state: BuilderState, value: bool) =
        state.Attrs.Add("strong", box value)
        state

    [<CustomOperation("strong'")>]
    member _.StrongReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("strong", box accessor)
        state

    /// Specifies where to display the linked URL. Only applies when an `href` is provid
    [<CustomOperation("target")>]
    member _.Target(state: BuilderState, value: string) =
        state.Attrs.Add("target", box value)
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

    /// Slot: end - Content is placed to the right of the button text in LTR, and to the left in RTL.
    /// Usage: Add slot="end" attribute to child element
    [<CustomOperation("slotEnd")>]
    member _.SlotEnd(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="end" to the child
        state.Children.Add(content)
        state

    /// Slot: icon-only - Should be used on an icon in a button that has no text.
    /// Usage: Add slot="icon-only" attribute to child element
    [<CustomOperation("slotIconOnly")>]
    member _.SlotIconOnly(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="icon-only" to the child
        state.Children.Add(content)
        state

    /// Slot: start - Content is placed to the left of the button text in LTR, and to the right in RTL.
    /// Usage: Add slot="start" attribute to child element
    [<CustomOperation("slotStart")>]
    member _.SlotStart(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="start" to the child
        state.Children.Add(content)
        state
