import { Record } from "../fable_modules/fable-library-js.4.28.0/Types.js";
import { int32_type, lambda_type, unit_type, class_type, bool_type, float64_type, option_type, record_type, array_type, tuple_type, obj_type, string_type } from "../fable_modules/fable-library-js.4.28.0/Reflection.js";
import { disposeSafe, getEnumerator } from "../fable_modules/fable-library-js.4.28.0/Util.js";

export class BuilderState extends Record {
    constructor(Attrs, Children) {
        super();
        this.Attrs = Attrs;
        this.Children = Children;
    }
}

export function BuilderState_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.BuilderState", [], BuilderState, () => [["Attrs", array_type(tuple_type(string_type, obj_type))], ["Children", array_type(obj_type)]]);
}

/**
 * Create empty builder state
 */
export function BuilderStateModule_empty() {
    return new BuilderState([], []);
}

/**
 * Add an attribute to the state
 */
export function BuilderStateModule_addAttr(key, value, state) {
    void (state.Attrs.push([key, value]));
    return state;
}

/**
 * Add a child to the state
 */
export function BuilderStateModule_addChild(child, state) {
    void (state.Children.push(child));
    return state;
}

/**
 * Combine two states
 */
export function BuilderStateModule_combine(state1, state2) {
    let enumerator = getEnumerator(state1.Attrs);
    try {
        while (enumerator["System.Collections.IEnumerator.MoveNext"]()) {
            const attr = enumerator["System.Collections.Generic.IEnumerator`1.get_Current"]();
            void (state2.Attrs.push(attr));
        }
    }
    finally {
        disposeSafe(enumerator);
    }
    let enumerator_1 = getEnumerator(state1.Children);
    try {
        while (enumerator_1["System.Collections.IEnumerator.MoveNext"]()) {
            const child = enumerator_1["System.Collections.Generic.IEnumerator`1.get_Current"]();
            void (state2.Children.push(child));
        }
    }
    finally {
        disposeSafe(enumerator_1);
    }
    return state2;
}

export class OverlayEventDetail$1 extends Record {
    constructor(data, role) {
        super();
        this.data = data;
        this.role = role;
    }
}

export function OverlayEventDetail$1_$reflection(gen0) {
    return record_type("TakinProfit.Fable.Solid.Ionic.OverlayEventDetail`1", [gen0], OverlayEventDetail$1, () => [["data", option_type(gen0)], ["role", option_type(string_type)]]);
}

export class ModalBreakpointChangeEventDetail extends Record {
    constructor(breakpoint) {
        super();
        this.breakpoint = breakpoint;
    }
}

export function ModalBreakpointChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.ModalBreakpointChangeEventDetail", [], ModalBreakpointChangeEventDetail, () => [["breakpoint", float64_type]]);
}

export class CheckboxChangeEventDetail extends Record {
    constructor(value, checked) {
        super();
        this.value = value;
        this.checked = checked;
    }
}

export function CheckboxChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.CheckboxChangeEventDetail", [], CheckboxChangeEventDetail, () => [["value", option_type(string_type)], ["checked", bool_type]]);
}

export class InputChangeEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function InputChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.InputChangeEventDetail", [], InputChangeEventDetail, () => [["value", option_type(string_type)]]);
}

export class InputInputEventDetail extends Record {
    constructor(value, event) {
        super();
        this.value = value;
        this.event = event;
    }
}

export function InputInputEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.InputInputEventDetail", [], InputInputEventDetail, () => [["value", option_type(string_type)], ["event", option_type(class_type("Browser.Types.Event", undefined))]]);
}

export class ToggleChangeEventDetail extends Record {
    constructor(value, checked) {
        super();
        this.value = value;
        this.checked = checked;
    }
}

export function ToggleChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.ToggleChangeEventDetail", [], ToggleChangeEventDetail, () => [["value", option_type(string_type)], ["checked", bool_type]]);
}

export class RadioGroupChangeEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function RadioGroupChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.RadioGroupChangeEventDetail", [], RadioGroupChangeEventDetail, () => [["value", option_type(obj_type)]]);
}

export class RangeChangeEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function RangeChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.RangeChangeEventDetail", [], RangeChangeEventDetail, () => [["value", float64_type]]);
}

export class RangeKnobMoveStartEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function RangeKnobMoveStartEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.RangeKnobMoveStartEventDetail", [], RangeKnobMoveStartEventDetail, () => [["value", float64_type]]);
}

export class RangeKnobMoveEndEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function RangeKnobMoveEndEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.RangeKnobMoveEndEventDetail", [], RangeKnobMoveEndEventDetail, () => [["value", float64_type]]);
}

export class SearchbarChangeEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function SearchbarChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.SearchbarChangeEventDetail", [], SearchbarChangeEventDetail, () => [["value", option_type(string_type)]]);
}

export class SearchbarInputEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function SearchbarInputEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.SearchbarInputEventDetail", [], SearchbarInputEventDetail, () => [["value", option_type(string_type)]]);
}

export class SegmentChangeEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function SegmentChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.SegmentChangeEventDetail", [], SegmentChangeEventDetail, () => [["value", option_type(string_type)]]);
}

export class SelectChangeEventDetail$1 extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function SelectChangeEventDetail$1_$reflection(gen0) {
    return record_type("TakinProfit.Fable.Solid.Ionic.SelectChangeEventDetail`1", [gen0], SelectChangeEventDetail$1, () => [["value", option_type(gen0)]]);
}

export class TextareaChangeEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function TextareaChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.TextareaChangeEventDetail", [], TextareaChangeEventDetail, () => [["value", option_type(string_type)]]);
}

export class TextareaInputEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function TextareaInputEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.TextareaInputEventDetail", [], TextareaInputEventDetail, () => [["value", option_type(string_type)]]);
}

export class DatetimeChangeEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function DatetimeChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.DatetimeChangeEventDetail", [], DatetimeChangeEventDetail, () => [["value", option_type(string_type)]]);
}

export class AccordionGroupChangeEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function AccordionGroupChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.AccordionGroupChangeEventDetail", [], AccordionGroupChangeEventDetail, () => [["value", option_type(string_type)]]);
}

export class RefresherEventDetail extends Record {
    constructor(complete) {
        super();
        this.complete = complete;
    }
}

export function RefresherEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.RefresherEventDetail", [], RefresherEventDetail, () => [["complete", lambda_type(unit_type, unit_type)]]);
}

export class ItemReorderEventDetail extends Record {
    constructor(from, to, complete) {
        super();
        this.from = (from | 0);
        this.to = (to | 0);
        this.complete = complete;
    }
}

export function ItemReorderEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.ItemReorderEventDetail", [], ItemReorderEventDetail, () => [["from", int32_type], ["to", int32_type], ["complete", lambda_type(array_type(obj_type), array_type(obj_type))]]);
}

export class ScrollEventDetail extends Record {
    constructor(scrollTop, scrollLeft, scrollHeight, scrollWidth, isScrolling) {
        super();
        this.scrollTop = scrollTop;
        this.scrollLeft = scrollLeft;
        this.scrollHeight = scrollHeight;
        this.scrollWidth = scrollWidth;
        this.isScrolling = isScrolling;
    }
}

export function ScrollEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.ScrollEventDetail", [], ScrollEventDetail, () => [["scrollTop", float64_type], ["scrollLeft", float64_type], ["scrollHeight", float64_type], ["scrollWidth", float64_type], ["isScrolling", bool_type]]);
}

export class BreadcrumbCollapsedClickEventDetail extends Record {
    constructor(collapsedBreadcrumbs) {
        super();
        this.collapsedBreadcrumbs = collapsedBreadcrumbs;
    }
}

export function BreadcrumbCollapsedClickEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.BreadcrumbCollapsedClickEventDetail", [], BreadcrumbCollapsedClickEventDetail, () => [["collapsedBreadcrumbs", array_type(obj_type)]]);
}

export class TabBarChangedEventDetail extends Record {
    constructor(tab) {
        super();
        this.tab = tab;
    }
}

export function TabBarChangedEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.TabBarChangedEventDetail", [], TabBarChangedEventDetail, () => [["tab", string_type]]);
}

export class TabButtonClickEventDetail extends Record {
    constructor(tab, selected) {
        super();
        this.tab = tab;
        this.selected = selected;
    }
}

export function TabButtonClickEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.TabButtonClickEventDetail", [], TabButtonClickEventDetail, () => [["tab", string_type], ["selected", bool_type]]);
}

export class MenuChangeEventDetail extends Record {
    constructor(open) {
        super();
        this.open = open;
    }
}

export function MenuChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.MenuChangeEventDetail", [], MenuChangeEventDetail, () => [["open", bool_type]]);
}

export class PickerChangeEventDetail extends Record {
    constructor(useInputMode) {
        super();
        this.useInputMode = useInputMode;
    }
}

export function PickerChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.PickerChangeEventDetail", [], PickerChangeEventDetail, () => [["useInputMode", bool_type]]);
}

export class PickerColumnChangeEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function PickerColumnChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.PickerColumnChangeEventDetail", [], PickerColumnChangeEventDetail, () => [["value", obj_type]]);
}

export class RouterEventDetail extends Record {
    constructor(from, redirectedFrom, to) {
        super();
        this.from = from;
        this.redirectedFrom = redirectedFrom;
        this.to = to;
    }
}

export function RouterEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.RouterEventDetail", [], RouterEventDetail, () => [["from", option_type(string_type)], ["redirectedFrom", option_type(string_type)], ["to", string_type]]);
}

export class SegmentViewScrollEvent extends Record {
    constructor(scrollRatio) {
        super();
        this.scrollRatio = scrollRatio;
    }
}

export function SegmentViewScrollEvent_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.SegmentViewScrollEvent", [], SegmentViewScrollEvent, () => [["scrollRatio", float64_type]]);
}

export class InputOtpChangeEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function InputOtpChangeEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.InputOtpChangeEventDetail", [], InputOtpChangeEventDetail, () => [["value", string_type]]);
}

export class InputOtpCompleteEventDetail extends Record {
    constructor(value) {
        super();
        this.value = value;
    }
}

export function InputOtpCompleteEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.InputOtpCompleteEventDetail", [], InputOtpCompleteEventDetail, () => [["value", string_type]]);
}

export class InputOtpInputEventDetail extends Record {
    constructor(value, event) {
        super();
        this.value = value;
        this.event = event;
    }
}

export function InputOtpInputEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.InputOtpInputEventDetail", [], InputOtpInputEventDetail, () => [["value", string_type], ["event", option_type(class_type("Browser.Types.Event", undefined))]]);
}

export class ReorderMoveEventDetail extends Record {
    constructor(from, to) {
        super();
        this.from = (from | 0);
        this.to = (to | 0);
    }
}

export function ReorderMoveEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.ReorderMoveEventDetail", [], ReorderMoveEventDetail, () => [["from", int32_type], ["to", int32_type]]);
}

export class ReorderEndEventDetail extends Record {
    constructor(from, to) {
        super();
        this.from = (from | 0);
        this.to = (to | 0);
    }
}

export function ReorderEndEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.ReorderEndEventDetail", [], ReorderEndEventDetail, () => [["from", int32_type], ["to", int32_type]]);
}

export class IonLifecycleEventDetail extends Record {
    constructor(direction) {
        super();
        this.direction = direction;
    }
}

export function IonLifecycleEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.IonLifecycleEventDetail", [], IonLifecycleEventDetail, () => [["direction", option_type(string_type)]]);
}

export class IonChangeEventDetail$1 extends Record {
    constructor(value, isChecked) {
        super();
        this.value = value;
        this.isChecked = isChecked;
    }
}

export function IonChangeEventDetail$1_$reflection(gen0) {
    return record_type("TakinProfit.Fable.Solid.Ionic.IonChangeEventDetail`1", [gen0], IonChangeEventDetail$1, () => [["value", gen0], ["isChecked", option_type(bool_type)]]);
}

export class IonDismissEventDetail$1 extends Record {
    constructor(data, role) {
        super();
        this.data = data;
        this.role = role;
    }
}

export function IonDismissEventDetail$1_$reflection(gen0) {
    return record_type("TakinProfit.Fable.Solid.Ionic.IonDismissEventDetail`1", [gen0], IonDismissEventDetail$1, () => [["data", option_type(gen0)], ["role", option_type(string_type)]]);
}

export class IonScrollEventDetail extends Record {
    constructor(scrollTop, scrollLeft, scrollHeight, scrollWidth, currentY, currentX, velocityY, velocityX, directionY, directionX) {
        super();
        this.scrollTop = scrollTop;
        this.scrollLeft = scrollLeft;
        this.scrollHeight = scrollHeight;
        this.scrollWidth = scrollWidth;
        this.currentY = currentY;
        this.currentX = currentX;
        this.velocityY = velocityY;
        this.velocityX = velocityX;
        this.directionY = directionY;
        this.directionX = directionX;
    }
}

export function IonScrollEventDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.IonScrollEventDetail", [], IonScrollEventDetail, () => [["scrollTop", float64_type], ["scrollLeft", float64_type], ["scrollHeight", float64_type], ["scrollWidth", float64_type], ["currentY", float64_type], ["currentX", float64_type], ["velocityY", float64_type], ["velocityX", float64_type], ["directionY", string_type], ["directionX", string_type]]);
}

export class IonGestureDetail extends Record {
    constructor(deltaX, deltaY, velocityX, velocityY) {
        super();
        this.deltaX = deltaX;
        this.deltaY = deltaY;
        this.velocityX = velocityX;
        this.velocityY = velocityY;
    }
}

export function IonGestureDetail_$reflection() {
    return record_type("TakinProfit.Fable.Solid.Ionic.IonGestureDetail", [], IonGestureDetail, () => [["deltaX", float64_type], ["deltaY", float64_type], ["velocityX", float64_type], ["velocityY", float64_type]]);
}

