// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-datetime>
type IonDatetimeBuilder() =
    inherit IonBuilderBase("ion-datetime")

    [<CustomOperation("cancelText")>]
    member _.CancelText(state: BuilderState, value: string) =
        state.Attrs.Add("cancelText", box value)
        state

    [<CustomOperation("clearText")>]
    member _.ClearText(state: BuilderState, value: string) =
        state.Attrs.Add("clearText", box value)
        state

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
        state

    [<CustomOperation("dayValues")>]
    member _.DayValues(state: BuilderState, value: obj array) =
        state.Attrs.Add("dayValues", box value)
        state

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("doneText")>]
    member _.DoneText(state: BuilderState, value: string) =
        state.Attrs.Add("doneText", box value)
        state

    [<CustomOperation("firstDayOfWeek")>]
    member _.FirstDayOfWeek(state: BuilderState, value: float) =
        state.Attrs.Add("firstDayOfWeek", box value)
        state

    [<CustomOperation("formatOptions")>]
    member _.FormatOptions(state: BuilderState, value: string) =
        state.Attrs.Add("formatOptions", box value)
        state

    [<CustomOperation("highlightedDates")>]
    member _.HighlightedDates(state: BuilderState, value: obj array) =
        state.Attrs.Add("highlightedDates", box value)
        state

    [<CustomOperation("hourCycle")>]
    member _.HourCycle(state: BuilderState, value: string) =
        state.Attrs.Add("hourCycle", box value)
        state

    [<CustomOperation("hourValues")>]
    member _.HourValues(state: BuilderState, value: obj array) =
        state.Attrs.Add("hourValues", box value)
        state

    [<CustomOperation("isDateEnabled")>]
    member _.IsDateEnabled(state: BuilderState, value: bool) =
        state.Attrs.Add("isDateEnabled", box value)
        state

    [<CustomOperation("isDateEnabled'")>]
    member _.IsDateEnabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("isDateEnabled", box accessor)
        state

    [<CustomOperation("locale")>]
    member _.Locale(state: BuilderState, value: string) =
        state.Attrs.Add("locale", box value)
        state

    [<CustomOperation("max")>]
    member _.Max(state: BuilderState, value: string) =
        state.Attrs.Add("max", box value)
        state

    [<CustomOperation("min")>]
    member _.Min(state: BuilderState, value: string) =
        state.Attrs.Add("min", box value)
        state

    [<CustomOperation("minuteValues")>]
    member _.MinuteValues(state: BuilderState, value: obj array) =
        state.Attrs.Add("minuteValues", box value)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("monthValues")>]
    member _.MonthValues(state: BuilderState, value: obj array) =
        state.Attrs.Add("monthValues", box value)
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

    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonFocus", box value)
        state

    [<CustomOperation("preferWheel")>]
    member _.PreferWheel(state: BuilderState, value: bool) =
        state.Attrs.Add("preferWheel", box value)
        state

    [<CustomOperation("preferWheel'")>]
    member _.PreferWheelReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("preferWheel", box accessor)
        state

    [<CustomOperation("presentation")>]
    member _.Presentation(state: BuilderState, value: string) =
        state.Attrs.Add("presentation", box value)
        state

    [<CustomOperation("readonly")>]
    member _.Readonly(state: BuilderState, value: bool) =
        state.Attrs.Add("readonly", box value)
        state

    [<CustomOperation("readonly'")>]
    member _.ReadonlyReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("readonly", box accessor)
        state

    [<CustomOperation("showAdjacentDays")>]
    member _.ShowAdjacentDays(state: BuilderState, value: bool) =
        state.Attrs.Add("showAdjacentDays", box value)
        state

    [<CustomOperation("showAdjacentDays'")>]
    member _.ShowAdjacentDaysReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("showAdjacentDays", box accessor)
        state

    [<CustomOperation("showClearButton")>]
    member _.ShowClearButton(state: BuilderState, value: bool) =
        state.Attrs.Add("showClearButton", box value)
        state

    [<CustomOperation("showClearButton'")>]
    member _.ShowClearButtonReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("showClearButton", box accessor)
        state

    [<CustomOperation("showDefaultButtons")>]
    member _.ShowDefaultButtons(state: BuilderState, value: bool) =
        state.Attrs.Add("showDefaultButtons", box value)
        state

    [<CustomOperation("showDefaultButtons'")>]
    member _.ShowDefaultButtonsReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("showDefaultButtons", box accessor)
        state

    [<CustomOperation("showDefaultTimeLabel")>]
    member _.ShowDefaultTimeLabel(state: BuilderState, value: bool) =
        state.Attrs.Add("showDefaultTimeLabel", box value)
        state

    [<CustomOperation("showDefaultTimeLabel'")>]
    member _.ShowDefaultTimeLabelReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("showDefaultTimeLabel", box accessor)
        state

    [<CustomOperation("showDefaultTitle")>]
    member _.ShowDefaultTitle(state: BuilderState, value: bool) =
        state.Attrs.Add("showDefaultTitle", box value)
        state

    [<CustomOperation("showDefaultTitle'")>]
    member _.ShowDefaultTitleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("showDefaultTitle", box accessor)
        state

    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: string) =
        state.Attrs.Add("size", box value)
        state

    [<CustomOperation("titleSelectedDatesFormatter")>]
    member _.TitleSelectedDatesFormatter(state: BuilderState, value: string) =
        state.Attrs.Add("titleSelectedDatesFormatter", box value)
        state

    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: obj array) =
        state.Attrs.Add("value", box value)
        state

    [<CustomOperation("yearValues")>]
    member _.YearValues(state: BuilderState, value: obj array) =
        state.Attrs.Add("yearValues", box value)
        state
