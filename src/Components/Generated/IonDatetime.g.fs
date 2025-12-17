// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-datetime>
/// 
type IonDatetimeBuilder() =
    inherit IonBuilderBase("ion-datetime")

    /// The text to display on the picker's cancel button.
    [<CustomOperation("cancelText")>]
    member _.CancelText(state: BuilderState, value: string) =
        state.Attrs.Add("cancel-text", box value)
        state

    /// The text to display on the picker's "Clear" button.
    [<CustomOperation("clearText")>]
    member _.ClearText(state: BuilderState, value: string) =
        state.Attrs.Add("clear-text", box value)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// Values used to create the list of selectable days. By default every day is shown
    [<CustomOperation("dayValues")>]
    member _.DayValues(state: BuilderState, value: float) =
        state.Attrs.Add("day-values", box value)
        state

    /// If `true`, the user cannot interact with the datetime.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// The text to display on the picker's "Done" button.
    [<CustomOperation("doneText")>]
    member _.DoneText(state: BuilderState, value: string) =
        state.Attrs.Add("done-text", box value)
        state

    /// The first day of the week to use for `ion-datetime`. The default value is `0` an
    [<CustomOperation("firstDayOfWeek")>]
    member _.FirstDayOfWeek(state: BuilderState, value: float) =
        state.Attrs.Add("first-day-of-week", box value)
        state

    /// Formatting options for dates and times. Should include a 'date' and/or 'time' ob
    [<CustomOperation("formatOptions")>]
    member _.FormatOptions(state: BuilderState, value: obj) =
        state.Attrs.Add("formatOptions", box value)
        state

    /// Used to apply custom text and background colors to specific dates.  Can be eithe
    [<CustomOperation("highlightedDates")>]
    member _.HighlightedDates(state: BuilderState, value: obj) =
        state.Attrs.Add("highlightedDates", box value)
        state

    /// The hour cycle of the `ion-datetime`. If no value is set, this is specified by t
    [<CustomOperation("hourCycle")>]
    member _.HourCycle(state: BuilderState, value: string) =
        state.Attrs.Add("hour-cycle", box value)
        state

    /// Values used to create the list of selectable hours. By default the hour values r
    [<CustomOperation("hourValues")>]
    member _.HourValues(state: BuilderState, value: float) =
        state.Attrs.Add("hour-values", box value)
        state

    /// Returns if an individual date (calendar day) is enabled or disabled.  If `true`,
    [<CustomOperation("isDateEnabled")>]
    member _.IsDateEnabled(state: BuilderState, value: obj) =
        state.Attrs.Add("isDateEnabled", box value)
        state

    /// The locale to use for `ion-datetime`. This impacts month and day name formatting
    [<CustomOperation("locale")>]
    member _.Locale(state: BuilderState, value: string) =
        state.Attrs.Add("locale", box value)
        state

    /// The maximum datetime allowed. Value must be a date string following the [ISO 860
    [<CustomOperation("max")>]
    member _.Max(state: BuilderState, value: string) =
        state.Attrs.Add("max", box value)
        state

    /// The minimum datetime allowed. Value must be a date string following the [ISO 860
    [<CustomOperation("min")>]
    member _.Min(state: BuilderState, value: string) =
        state.Attrs.Add("min", box value)
        state

    /// Values used to create the list of selectable minutes. By default the minutes ran
    [<CustomOperation("minuteValues")>]
    member _.MinuteValues(state: BuilderState, value: float) =
        state.Attrs.Add("minute-values", box value)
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

    /// Values used to create the list of selectable months. By default the month values
    [<CustomOperation("monthValues")>]
    member _.MonthValues(state: BuilderState, value: float) =
        state.Attrs.Add("month-values", box value)
        state

    /// If `true`, multiple dates can be selected at once. Only applies to `presentation
    [<CustomOperation("multiple")>]
    member _.Multiple(state: BuilderState, value: bool) =
        state.Attrs.Add("multiple", box value)
        state

    [<CustomOperation("multiple'")>]
    member _.MultipleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("multiple", box accessor)
        state

    /// The name of the control, which is submitted with the form data.
    [<CustomOperation("name")>]
    member _.Name(state: BuilderState, value: string) =
        state.Attrs.Add("name", box value)
        state

    /// If `true`, a wheel picker will be rendered instead of a calendar grid where poss
    [<CustomOperation("preferWheel")>]
    member _.PreferWheel(state: BuilderState, value: bool) =
        state.Attrs.Add("prefer-wheel", box value)
        state

    [<CustomOperation("preferWheel'")>]
    member _.PreferWheelReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("prefer-wheel", box accessor)
        state

    /// Which values you want to select. `"date"` will show a calendar picker to select 
    [<CustomOperation("presentation")>]
    member _.Presentation(state: BuilderState, value: string) =
        state.Attrs.Add("presentation", box value)
        state

    /// If `true`, the datetime appears normal but the selected date cannot be changed.
    [<CustomOperation("readonly")>]
    member _.Readonly(state: BuilderState, value: bool) =
        state.Attrs.Add("readonly", box value)
        state

    [<CustomOperation("readonly'")>]
    member _.ReadonlyReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("readonly", box accessor)
        state

    /// If `true`, the datetime calendar displays a six-week (42-day) layout, including 
    [<CustomOperation("showAdjacentDays")>]
    member _.ShowAdjacentDays(state: BuilderState, value: bool) =
        state.Attrs.Add("show-adjacent-days", box value)
        state

    [<CustomOperation("showAdjacentDays'")>]
    member _.ShowAdjacentDaysReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("show-adjacent-days", box accessor)
        state

    /// If `true`, a "Clear" button will be rendered alongside the default "Cancel" and 
    [<CustomOperation("showClearButton")>]
    member _.ShowClearButton(state: BuilderState, value: bool) =
        state.Attrs.Add("show-clear-button", box value)
        state

    [<CustomOperation("showClearButton'")>]
    member _.ShowClearButtonReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("show-clear-button", box accessor)
        state

    /// If `true`, the default "Cancel" and "OK" buttons will be rendered at the bottom 
    [<CustomOperation("showDefaultButtons")>]
    member _.ShowDefaultButtons(state: BuilderState, value: bool) =
        state.Attrs.Add("show-default-buttons", box value)
        state

    [<CustomOperation("showDefaultButtons'")>]
    member _.ShowDefaultButtonsReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("show-default-buttons", box accessor)
        state

    /// If `true`, the default "Time" label will be rendered for the time selector of th
    [<CustomOperation("showDefaultTimeLabel")>]
    member _.ShowDefaultTimeLabel(state: BuilderState, value: bool) =
        state.Attrs.Add("show-default-time-label", box value)
        state

    [<CustomOperation("showDefaultTimeLabel'")>]
    member _.ShowDefaultTimeLabelReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("show-default-time-label", box accessor)
        state

    /// If `true`, a header will be shown above the calendar picker. This will include b
    [<CustomOperation("showDefaultTitle")>]
    member _.ShowDefaultTitle(state: BuilderState, value: bool) =
        state.Attrs.Add("show-default-title", box value)
        state

    [<CustomOperation("showDefaultTitle'")>]
    member _.ShowDefaultTitleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("show-default-title", box accessor)
        state

    /// If `cover`, the `ion-datetime` will expand to cover the full width of its contai
    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: string) =
        state.Attrs.Add("size", box value)
        state

    /// A callback used to format the header text that shows how many dates are selected
    [<CustomOperation("titleSelectedDatesFormatter")>]
    member _.TitleSelectedDatesFormatter(state: BuilderState, value: obj) =
        state.Attrs.Add("titleSelectedDatesFormatter", box value)
        state

    /// The value of the datetime as a valid ISO 8601 datetime string. This should be an
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state

    /// Values used to create the list of selectable years. By default the year values r
    [<CustomOperation("yearValues")>]
    member _.YearValues(state: BuilderState, value: float) =
        state.Attrs.Add("year-values", box value)
        state

    /// Emitted when the datetime loses focus.
    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBlur", box handler)
        state

    /// Emitted when the datetime selection was cancelled.
    [<CustomOperation("onIonCancel")>]
    member _.OnIonCancel(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonCancel", box handler)
        state

    /// Emitted when the value (selected date) has changed.  This event will not emit wh
    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, handler: (CustomEvent<DatetimeChangeEventDetail> -> unit)) =
        state.Attrs.Add("onIonChange", box handler)
        state

    /// Emitted when the datetime has focus.
    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonFocus", box handler)
        state

    /// Slot: buttons - The buttons in the datetime.
    /// Usage: Add slot="buttons" attribute to child element
    [<CustomOperation("slotButtons")>]
    member _.SlotButtons(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="buttons" to the child
        state.Children.Add(content)
        state

    /// Slot: time-label - The label for the time selector in the datetime.
    /// Usage: Add slot="time-label" attribute to child element
    [<CustomOperation("slotTimeLabel")>]
    member _.SlotTimeLabel(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="time-label" to the child
        state.Children.Add(content)
        state

    /// Slot: title - The title of the datetime.
    /// Usage: Add slot="title" attribute to child element
    [<CustomOperation("slotTitle")>]
    member _.SlotTitle(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="title" to the child
        state.Children.Add(content)
        state
