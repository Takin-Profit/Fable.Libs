// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-select>
type IonSelectBuilder() =
    inherit IonBuilderBase("ion-select")

    [<CustomOperation("cancelText")>]
    member _.CancelText(state: BuilderState, value: string) =
        state.Attrs.Add("cancelText", box value)
        state

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
        state

    [<CustomOperation("compareWith")>]
    member _.CompareWith(state: BuilderState, value: string) =
        state.Attrs.Add("compareWith", box value)
        state

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("errorText")>]
    member _.ErrorText(state: BuilderState, value: string) =
        state.Attrs.Add("errorText", box value)
        state

    [<CustomOperation("expandedIcon")>]
    member _.ExpandedIcon(state: BuilderState, value: string) =
        state.Attrs.Add("expandedIcon", box value)
        state

    [<CustomOperation("fill")>]
    member _.Fill(state: BuilderState, value: IonFill) =
        state.Attrs.Add("fill", box value)
        state

    [<CustomOperation("helperText")>]
    member _.HelperText(state: BuilderState, value: string) =
        state.Attrs.Add("helperText", box value)
        state

    [<CustomOperation("interface'")>]
    member _.Interface(state: BuilderState, value: string) =
        state.Attrs.Add("interface", box value)
        state

    [<CustomOperation("interfaceOptions")>]
    member _.InterfaceOptions(state: BuilderState, value: string) =
        state.Attrs.Add("interfaceOptions", box value)
        state

    [<CustomOperation("justify")>]
    member _.Justify(state: BuilderState, value: string) =
        state.Attrs.Add("justify", box value)
        state

    [<CustomOperation("label")>]
    member _.Label(state: BuilderState, value: string) =
        state.Attrs.Add("label", box value)
        state

    [<CustomOperation("labelPlacement")>]
    member _.LabelPlacement(state: BuilderState, value: LabelPlacement) =
        state.Attrs.Add("labelPlacement", box value)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("multiple")>]
    member _.Multiple(state: BuilderState, value: bool) =
        state.Attrs.Add("multiple", box value)
        state

    [<CustomOperation("multiple'")>]
    member _.MultipleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("multiple", box accessor)
        state

    [<CustomOperation("name")>]
    member _.Name(state: BuilderState, value: string) =
        state.Attrs.Add("name", box value)
        state

    [<CustomOperation("okText")>]
    member _.OkText(state: BuilderState, value: string) =
        state.Attrs.Add("okText", box value)
        state

    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBlur", box value)
        state

    [<CustomOperation("onIonCancel")>]
    member _.OnIonCancel(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonCancel", box value)
        state

    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonChange", box value)
        state

    [<CustomOperation("onIonDismiss")>]
    member _.OnIonDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonDismiss", box value)
        state

    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonFocus", box value)
        state

    [<CustomOperation("placeholder")>]
    member _.Placeholder(state: BuilderState, value: string) =
        state.Attrs.Add("placeholder", box value)
        state

    [<CustomOperation("required")>]
    member _.Required(state: BuilderState, value: bool) =
        state.Attrs.Add("required", box value)
        state

    [<CustomOperation("required'")>]
    member _.RequiredReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("required", box accessor)
        state

    [<CustomOperation("selectedText")>]
    member _.SelectedText(state: BuilderState, value: string) =
        state.Attrs.Add("selectedText", box value)
        state

    [<CustomOperation("shape")>]
    member _.Shape(state: BuilderState, value: ButtonShape) =
        state.Attrs.Add("shape", box value)
        state

    [<CustomOperation("toggleIcon")>]
    member _.ToggleIcon(state: BuilderState, value: string) =
        state.Attrs.Add("toggleIcon", box value)
        state

    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state
