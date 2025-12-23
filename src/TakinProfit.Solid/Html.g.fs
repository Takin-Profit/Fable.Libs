// Auto-generated from scripts/html/elements.json
// Do not edit manually - run: dotnet fsi scripts/html/GenerateHtmlElements.fsx
// Generated: 2025-12-23 00:10:47

namespace TakinProfit.Solid

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types

// ============================================================================
// HTML MODULE - Function-based element builders
// ============================================================================

/// HTML elements using function-based API with optional parameters.
/// Props are passed as function params to preserve SolidJS reactivity.
/// Children are collected via ElementBuilder computation expression.
type Html =
    /// <summary>Hyperlink to web pages, files, email addresses, locations, or anything else a...</summary>
    static member a (
            ?href: string,
            ?target: string,
            ?rel: string,
            ?download: string,
            ?hreflang: string,
            ?type': string,
            ?referrerpolicy: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (href, target, rel, download, hreflang, type', referrerpolicy, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <a
            {...($0 !== undefined ? {"href": $0} : {})}
            {...($1 !== undefined ? {"target": $1} : {})}
            {...($2 !== undefined ? {"rel": $2} : {})}
            {...($3 !== undefined ? {"download": $3} : {})}
            {...($4 !== undefined ? {"hreflang": $4} : {})}
            {...($5 !== undefined ? {"type": $5} : {})}
            {...($6 !== undefined ? {"referrerpolicy": $6} : {})}
            {...($7 !== undefined ? {"on:click": $7} : {})}
            {...($8 !== undefined ? {"on:dblclick": $8} : {})}
            {...($9 !== undefined ? {"on:mousedown": $9} : {})}
            {...($10 !== undefined ? {"on:mouseup": $10} : {})}
            {...($11 !== undefined ? {"on:mouseenter": $11} : {})}
            {...($12 !== undefined ? {"on:mouseleave": $12} : {})}
            {...($13 !== undefined ? {"on:mousemove": $13} : {})}
            {...($14 !== undefined ? {"on:mouseover": $14} : {})}
            {...($15 !== undefined ? {"on:mouseout": $15} : {})}
            {...($16 !== undefined ? {"on:contextmenu": $16} : {})}
            {...($17 !== undefined ? {"on:keydown": $17} : {})}
            {...($18 !== undefined ? {"on:keyup": $18} : {})}
            {...($19 !== undefined ? {"on:keypress": $19} : {})}
            {...($20 !== undefined ? {"on:focus": $20} : {})}
            {...($21 !== undefined ? {"on:blur": $21} : {})}
            {...($22 !== undefined ? {"on:input": $22} : {})}
            {...($23 !== undefined ? {"on:change": $23} : {})}
            {...($24 !== undefined ? {"on:submit": $24} : {})}
            {...($25 !== undefined ? {"on:scroll": $25} : {})}
            {...($26 !== undefined ? {"on:wheel": $26} : {})}
            {...($27 !== undefined ? {"on:touchstart": $27} : {})}
            {...($28 !== undefined ? {"on:touchmove": $28} : {})}
            {...($29 !== undefined ? {"on:touchend": $29} : {})}
            {...($30 !== undefined ? {"on:touchcancel": $30} : {})}
            {...($31 !== undefined ? {"on:pointerdown": $31} : {})}
            {...($32 !== undefined ? {"on:pointerup": $32} : {})}
            {...($33 !== undefined ? {"on:pointermove": $33} : {})}
            {...($34 !== undefined ? {"on:pointerenter": $34} : {})}
            {...($35 !== undefined ? {"on:pointerleave": $35} : {})}
            {...($36 !== undefined ? {"on:pointercancel": $36} : {})}
            {...($37 !== undefined ? {class: $37} : {})}
            {...($38 !== undefined ? {style: $38} : {})}
            {...($39 !== undefined ? {slot: $39} : {})}
            {...($40 !== undefined ? {id: $40} : {})}
            {...($41 !== undefined ? {title: $41} : {})}
            {...($42 !== undefined ? {lang: $42} : {})}
            {...($43 !== undefined ? {dir: $43} : {})}
            {...($44 !== undefined ? {hidden: $44} : {})}
            {...($45 !== undefined ? {tabindex: $45} : {})}
            {...($46 !== undefined ? {accesskey: $46} : {})}
            {...($47 !== undefined ? {contenteditable: $47} : {})}
            {...($48 !== undefined ? {draggable: $48} : {})}
            {...($49 !== undefined ? {spellcheck: $49} : {})}
            {...($50 !== undefined ? {translate: $50} : {})}
            {...($51 !== undefined ? {role: $51} : {})}
            {...($52 !== undefined ? {"aria-label": $52} : {})}
            {...($53 !== undefined ? {"aria-describedby": $53} : {})}
            {...($54 !== undefined ? {"aria-hidden": $54} : {})}
            {...($55 !== undefined ? {"aria-live": $55} : {})}
            {...($56 !== undefined ? {"aria-atomic": $56} : {})}
            {...($57 !== undefined ? {"aria-relevant": $57} : {})}
            {...($58 !== undefined ? {"aria-busy": $58} : {})}
            {...($59 !== undefined ? {classList: $59} : {})}
            {...$62}
            {...$63}
            {...$64}
            {...($65 !== undefined ? {classList: $65} : {})}
            ref={$60}
        >{$61}</a>;
    })()"""
        )

    /// <summary>Abbreviation or acronym</summary>
    static member abbr (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <abbr
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...($35 !== undefined ? {title: $35} : {})}
            {...($36 !== undefined ? {lang: $36} : {})}
            {...($37 !== undefined ? {dir: $37} : {})}
            {...($38 !== undefined ? {hidden: $38} : {})}
            {...($39 !== undefined ? {tabindex: $39} : {})}
            {...($40 !== undefined ? {accesskey: $40} : {})}
            {...($41 !== undefined ? {contenteditable: $41} : {})}
            {...($42 !== undefined ? {draggable: $42} : {})}
            {...($43 !== undefined ? {spellcheck: $43} : {})}
            {...($44 !== undefined ? {translate: $44} : {})}
            {...($45 !== undefined ? {role: $45} : {})}
            {...($46 !== undefined ? {"aria-label": $46} : {})}
            {...($47 !== undefined ? {"aria-describedby": $47} : {})}
            {...($48 !== undefined ? {"aria-hidden": $48} : {})}
            {...($49 !== undefined ? {"aria-live": $49} : {})}
            {...($50 !== undefined ? {"aria-atomic": $50} : {})}
            {...($51 !== undefined ? {"aria-relevant": $51} : {})}
            {...($52 !== undefined ? {"aria-busy": $52} : {})}
            {...($53 !== undefined ? {classList: $53} : {})}
            {...$56}
            {...$57}
            {...$58}
            {...($59 !== undefined ? {classList: $59} : {})}
            ref={$54}
        >{$55}</abbr>;
    })()"""
        )

    /// <summary>Self-contained composition</summary>
    static member article (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <article
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</article>;
    })()"""
        )

    /// <summary>Tangentially related content</summary>
    static member aside (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <aside
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</aside>;
    })()"""
        )

    /// <summary>Embeds sound content</summary>
    static member audio (
            ?src: string,
            ?controls: bool,
            ?autoplay: bool,
            ?loop: bool,
            ?muted: bool,
            ?preload: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (src, controls, autoplay, loop, muted, preload, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <audio
            {...($0 !== undefined ? {"src": $0} : {})}
            {...($1 !== undefined ? {"controls": $1} : {})}
            {...($2 !== undefined ? {"autoplay": $2} : {})}
            {...($3 !== undefined ? {"loop": $3} : {})}
            {...($4 !== undefined ? {"muted": $4} : {})}
            {...($5 !== undefined ? {"preload": $5} : {})}
            {...($6 !== undefined ? {"on:click": $6} : {})}
            {...($7 !== undefined ? {"on:dblclick": $7} : {})}
            {...($8 !== undefined ? {"on:mousedown": $8} : {})}
            {...($9 !== undefined ? {"on:mouseup": $9} : {})}
            {...($10 !== undefined ? {"on:mouseenter": $10} : {})}
            {...($11 !== undefined ? {"on:mouseleave": $11} : {})}
            {...($12 !== undefined ? {"on:mousemove": $12} : {})}
            {...($13 !== undefined ? {"on:mouseover": $13} : {})}
            {...($14 !== undefined ? {"on:mouseout": $14} : {})}
            {...($15 !== undefined ? {"on:contextmenu": $15} : {})}
            {...($16 !== undefined ? {"on:keydown": $16} : {})}
            {...($17 !== undefined ? {"on:keyup": $17} : {})}
            {...($18 !== undefined ? {"on:keypress": $18} : {})}
            {...($19 !== undefined ? {"on:focus": $19} : {})}
            {...($20 !== undefined ? {"on:blur": $20} : {})}
            {...($21 !== undefined ? {"on:input": $21} : {})}
            {...($22 !== undefined ? {"on:change": $22} : {})}
            {...($23 !== undefined ? {"on:submit": $23} : {})}
            {...($24 !== undefined ? {"on:scroll": $24} : {})}
            {...($25 !== undefined ? {"on:wheel": $25} : {})}
            {...($26 !== undefined ? {"on:touchstart": $26} : {})}
            {...($27 !== undefined ? {"on:touchmove": $27} : {})}
            {...($28 !== undefined ? {"on:touchend": $28} : {})}
            {...($29 !== undefined ? {"on:touchcancel": $29} : {})}
            {...($30 !== undefined ? {"on:pointerdown": $30} : {})}
            {...($31 !== undefined ? {"on:pointerup": $31} : {})}
            {...($32 !== undefined ? {"on:pointermove": $32} : {})}
            {...($33 !== undefined ? {"on:pointerenter": $33} : {})}
            {...($34 !== undefined ? {"on:pointerleave": $34} : {})}
            {...($35 !== undefined ? {"on:pointercancel": $35} : {})}
            {...($36 !== undefined ? {class: $36} : {})}
            {...($37 !== undefined ? {style: $37} : {})}
            {...($38 !== undefined ? {slot: $38} : {})}
            {...($39 !== undefined ? {id: $39} : {})}
            {...($40 !== undefined ? {title: $40} : {})}
            {...($41 !== undefined ? {lang: $41} : {})}
            {...($42 !== undefined ? {dir: $42} : {})}
            {...($43 !== undefined ? {hidden: $43} : {})}
            {...($44 !== undefined ? {tabindex: $44} : {})}
            {...($45 !== undefined ? {accesskey: $45} : {})}
            {...($46 !== undefined ? {contenteditable: $46} : {})}
            {...($47 !== undefined ? {draggable: $47} : {})}
            {...($48 !== undefined ? {spellcheck: $48} : {})}
            {...($49 !== undefined ? {translate: $49} : {})}
            {...($50 !== undefined ? {role: $50} : {})}
            {...($51 !== undefined ? {"aria-label": $51} : {})}
            {...($52 !== undefined ? {"aria-describedby": $52} : {})}
            {...($53 !== undefined ? {"aria-hidden": $53} : {})}
            {...($54 !== undefined ? {"aria-live": $54} : {})}
            {...($55 !== undefined ? {"aria-atomic": $55} : {})}
            {...($56 !== undefined ? {"aria-relevant": $56} : {})}
            {...($57 !== undefined ? {"aria-busy": $57} : {})}
            {...($58 !== undefined ? {classList: $58} : {})}
            {...$61}
            {...$62}
            {...$63}
            {...($64 !== undefined ? {classList: $64} : {})}
            ref={$59}
        >{$60}</audio>;
    })()"""
        )

    /// <summary>Extended quotation</summary>
    static member blockquote (
            ?cite: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (cite, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <blockquote
            {...($0 !== undefined ? {"cite": $0} : {})}
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...($35 !== undefined ? {title: $35} : {})}
            {...($36 !== undefined ? {lang: $36} : {})}
            {...($37 !== undefined ? {dir: $37} : {})}
            {...($38 !== undefined ? {hidden: $38} : {})}
            {...($39 !== undefined ? {tabindex: $39} : {})}
            {...($40 !== undefined ? {accesskey: $40} : {})}
            {...($41 !== undefined ? {contenteditable: $41} : {})}
            {...($42 !== undefined ? {draggable: $42} : {})}
            {...($43 !== undefined ? {spellcheck: $43} : {})}
            {...($44 !== undefined ? {translate: $44} : {})}
            {...($45 !== undefined ? {role: $45} : {})}
            {...($46 !== undefined ? {"aria-label": $46} : {})}
            {...($47 !== undefined ? {"aria-describedby": $47} : {})}
            {...($48 !== undefined ? {"aria-hidden": $48} : {})}
            {...($49 !== undefined ? {"aria-live": $49} : {})}
            {...($50 !== undefined ? {"aria-atomic": $50} : {})}
            {...($51 !== undefined ? {"aria-relevant": $51} : {})}
            {...($52 !== undefined ? {"aria-busy": $52} : {})}
            {...($53 !== undefined ? {classList: $53} : {})}
            {...$56}
            {...$57}
            {...$58}
            {...($59 !== undefined ? {classList: $59} : {})}
            ref={$54}
        >{$55}</blockquote>;
    })()"""
        )

    /// <summary>Line break</summary>
    static member br (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <br
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        />;
    })()"""
        )

    /// <summary>Clickable button</summary>
    static member button (
            ?type': string,
            ?disabled: bool,
            ?name: string,
            ?value: string,
            ?form: string,
            ?formaction: string,
            ?formenctype: string,
            ?formmethod: string,
            ?formnovalidate: bool,
            ?formtarget: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (type', disabled, name, value, form, formaction, formenctype, formmethod, formnovalidate, formtarget, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <button
            {...($0 !== undefined ? {"type": $0} : {})}
            {...($1 !== undefined ? {"disabled": $1} : {})}
            {...($2 !== undefined ? {"name": $2} : {})}
            {...($3 !== undefined ? {"value": $3} : {})}
            {...($4 !== undefined ? {"form": $4} : {})}
            {...($5 !== undefined ? {"formaction": $5} : {})}
            {...($6 !== undefined ? {"formenctype": $6} : {})}
            {...($7 !== undefined ? {"formmethod": $7} : {})}
            {...($8 !== undefined ? {"formnovalidate": $8} : {})}
            {...($9 !== undefined ? {"formtarget": $9} : {})}
            {...($10 !== undefined ? {"on:click": $10} : {})}
            {...($11 !== undefined ? {"on:dblclick": $11} : {})}
            {...($12 !== undefined ? {"on:mousedown": $12} : {})}
            {...($13 !== undefined ? {"on:mouseup": $13} : {})}
            {...($14 !== undefined ? {"on:mouseenter": $14} : {})}
            {...($15 !== undefined ? {"on:mouseleave": $15} : {})}
            {...($16 !== undefined ? {"on:mousemove": $16} : {})}
            {...($17 !== undefined ? {"on:mouseover": $17} : {})}
            {...($18 !== undefined ? {"on:mouseout": $18} : {})}
            {...($19 !== undefined ? {"on:contextmenu": $19} : {})}
            {...($20 !== undefined ? {"on:keydown": $20} : {})}
            {...($21 !== undefined ? {"on:keyup": $21} : {})}
            {...($22 !== undefined ? {"on:keypress": $22} : {})}
            {...($23 !== undefined ? {"on:focus": $23} : {})}
            {...($24 !== undefined ? {"on:blur": $24} : {})}
            {...($25 !== undefined ? {"on:input": $25} : {})}
            {...($26 !== undefined ? {"on:change": $26} : {})}
            {...($27 !== undefined ? {"on:submit": $27} : {})}
            {...($28 !== undefined ? {"on:scroll": $28} : {})}
            {...($29 !== undefined ? {"on:wheel": $29} : {})}
            {...($30 !== undefined ? {"on:touchstart": $30} : {})}
            {...($31 !== undefined ? {"on:touchmove": $31} : {})}
            {...($32 !== undefined ? {"on:touchend": $32} : {})}
            {...($33 !== undefined ? {"on:touchcancel": $33} : {})}
            {...($34 !== undefined ? {"on:pointerdown": $34} : {})}
            {...($35 !== undefined ? {"on:pointerup": $35} : {})}
            {...($36 !== undefined ? {"on:pointermove": $36} : {})}
            {...($37 !== undefined ? {"on:pointerenter": $37} : {})}
            {...($38 !== undefined ? {"on:pointerleave": $38} : {})}
            {...($39 !== undefined ? {"on:pointercancel": $39} : {})}
            {...($40 !== undefined ? {class: $40} : {})}
            {...($41 !== undefined ? {style: $41} : {})}
            {...($42 !== undefined ? {slot: $42} : {})}
            {...($43 !== undefined ? {id: $43} : {})}
            {...($44 !== undefined ? {title: $44} : {})}
            {...($45 !== undefined ? {lang: $45} : {})}
            {...($46 !== undefined ? {dir: $46} : {})}
            {...($47 !== undefined ? {hidden: $47} : {})}
            {...($48 !== undefined ? {tabindex: $48} : {})}
            {...($49 !== undefined ? {accesskey: $49} : {})}
            {...($50 !== undefined ? {contenteditable: $50} : {})}
            {...($51 !== undefined ? {draggable: $51} : {})}
            {...($52 !== undefined ? {spellcheck: $52} : {})}
            {...($53 !== undefined ? {translate: $53} : {})}
            {...($54 !== undefined ? {role: $54} : {})}
            {...($55 !== undefined ? {"aria-label": $55} : {})}
            {...($56 !== undefined ? {"aria-describedby": $56} : {})}
            {...($57 !== undefined ? {"aria-hidden": $57} : {})}
            {...($58 !== undefined ? {"aria-live": $58} : {})}
            {...($59 !== undefined ? {"aria-atomic": $59} : {})}
            {...($60 !== undefined ? {"aria-relevant": $60} : {})}
            {...($61 !== undefined ? {"aria-busy": $61} : {})}
            {...($62 !== undefined ? {classList: $62} : {})}
            {...$65}
            {...$66}
            {...$67}
            {...($68 !== undefined ? {classList: $68} : {})}
            ref={$63}
        >{$64}</button>;
    })()"""
        )

    /// <summary>Graphics drawing surface</summary>
    static member canvas (
            ?width: int,
            ?height: int,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (width, height, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <canvas
            {...($0 !== undefined ? {"width": $0} : {})}
            {...($1 !== undefined ? {"height": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...($36 !== undefined ? {title: $36} : {})}
            {...($37 !== undefined ? {lang: $37} : {})}
            {...($38 !== undefined ? {dir: $38} : {})}
            {...($39 !== undefined ? {hidden: $39} : {})}
            {...($40 !== undefined ? {tabindex: $40} : {})}
            {...($41 !== undefined ? {accesskey: $41} : {})}
            {...($42 !== undefined ? {contenteditable: $42} : {})}
            {...($43 !== undefined ? {draggable: $43} : {})}
            {...($44 !== undefined ? {spellcheck: $44} : {})}
            {...($45 !== undefined ? {translate: $45} : {})}
            {...($46 !== undefined ? {role: $46} : {})}
            {...($47 !== undefined ? {"aria-label": $47} : {})}
            {...($48 !== undefined ? {"aria-describedby": $48} : {})}
            {...($49 !== undefined ? {"aria-hidden": $49} : {})}
            {...($50 !== undefined ? {"aria-live": $50} : {})}
            {...($51 !== undefined ? {"aria-atomic": $51} : {})}
            {...($52 !== undefined ? {"aria-relevant": $52} : {})}
            {...($53 !== undefined ? {"aria-busy": $53} : {})}
            {...($54 !== undefined ? {classList: $54} : {})}
            {...$57}
            {...$58}
            {...$59}
            {...($60 !== undefined ? {classList: $60} : {})}
            ref={$55}
        >{$56}</canvas>;
    })()"""
        )

    /// <summary>Fragment of computer code</summary>
    static member code (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <code
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</code>;
    })()"""
        )

    /// <summary>Description details</summary>
    static member dd (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <dd
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</dd>;
    })()"""
        )

    /// <summary>Disclosure widget</summary>
    static member details (
            ?isOpen: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (isOpen, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <details
            {...($0 !== undefined ? {"open": $0} : {})}
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...($35 !== undefined ? {title: $35} : {})}
            {...($36 !== undefined ? {lang: $36} : {})}
            {...($37 !== undefined ? {dir: $37} : {})}
            {...($38 !== undefined ? {hidden: $38} : {})}
            {...($39 !== undefined ? {tabindex: $39} : {})}
            {...($40 !== undefined ? {accesskey: $40} : {})}
            {...($41 !== undefined ? {contenteditable: $41} : {})}
            {...($42 !== undefined ? {draggable: $42} : {})}
            {...($43 !== undefined ? {spellcheck: $43} : {})}
            {...($44 !== undefined ? {translate: $44} : {})}
            {...($45 !== undefined ? {role: $45} : {})}
            {...($46 !== undefined ? {"aria-label": $46} : {})}
            {...($47 !== undefined ? {"aria-describedby": $47} : {})}
            {...($48 !== undefined ? {"aria-hidden": $48} : {})}
            {...($49 !== undefined ? {"aria-live": $49} : {})}
            {...($50 !== undefined ? {"aria-atomic": $50} : {})}
            {...($51 !== undefined ? {"aria-relevant": $51} : {})}
            {...($52 !== undefined ? {"aria-busy": $52} : {})}
            {...($53 !== undefined ? {classList: $53} : {})}
            {...$56}
            {...$57}
            {...$58}
            {...($59 !== undefined ? {classList: $59} : {})}
            ref={$54}
        >{$55}</details>;
    })()"""
        )

    /// <summary>Dialog box or interactive component</summary>
    static member dialog (
            ?isOpen: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (isOpen, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <dialog
            {...($0 !== undefined ? {"open": $0} : {})}
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...($35 !== undefined ? {title: $35} : {})}
            {...($36 !== undefined ? {lang: $36} : {})}
            {...($37 !== undefined ? {dir: $37} : {})}
            {...($38 !== undefined ? {hidden: $38} : {})}
            {...($39 !== undefined ? {tabindex: $39} : {})}
            {...($40 !== undefined ? {accesskey: $40} : {})}
            {...($41 !== undefined ? {contenteditable: $41} : {})}
            {...($42 !== undefined ? {draggable: $42} : {})}
            {...($43 !== undefined ? {spellcheck: $43} : {})}
            {...($44 !== undefined ? {translate: $44} : {})}
            {...($45 !== undefined ? {role: $45} : {})}
            {...($46 !== undefined ? {"aria-label": $46} : {})}
            {...($47 !== undefined ? {"aria-describedby": $47} : {})}
            {...($48 !== undefined ? {"aria-hidden": $48} : {})}
            {...($49 !== undefined ? {"aria-live": $49} : {})}
            {...($50 !== undefined ? {"aria-atomic": $50} : {})}
            {...($51 !== undefined ? {"aria-relevant": $51} : {})}
            {...($52 !== undefined ? {"aria-busy": $52} : {})}
            {...($53 !== undefined ? {classList: $53} : {})}
            {...$56}
            {...$57}
            {...$58}
            {...($59 !== undefined ? {classList: $59} : {})}
            ref={$54}
        >{$55}</dialog>;
    })()"""
        )

    /// <summary>Generic container for flow content</summary>
    static member div (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <div
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</div>;
    })()"""
        )

    /// <summary>Description list</summary>
    static member dl (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <dl
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</dl>;
    })()"""
        )

    /// <summary>Description term</summary>
    static member dt (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <dt
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</dt>;
    })()"""
        )

    /// <summary>Stress emphasis</summary>
    static member em (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <em
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</em>;
    })()"""
        )

    /// <summary>Group of form controls</summary>
    static member fieldset (
            ?disabled: bool,
            ?name: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (disabled, name, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <fieldset
            {...($0 !== undefined ? {"disabled": $0} : {})}
            {...($1 !== undefined ? {"name": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...($36 !== undefined ? {title: $36} : {})}
            {...($37 !== undefined ? {lang: $37} : {})}
            {...($38 !== undefined ? {dir: $38} : {})}
            {...($39 !== undefined ? {hidden: $39} : {})}
            {...($40 !== undefined ? {tabindex: $40} : {})}
            {...($41 !== undefined ? {accesskey: $41} : {})}
            {...($42 !== undefined ? {contenteditable: $42} : {})}
            {...($43 !== undefined ? {draggable: $43} : {})}
            {...($44 !== undefined ? {spellcheck: $44} : {})}
            {...($45 !== undefined ? {translate: $45} : {})}
            {...($46 !== undefined ? {role: $46} : {})}
            {...($47 !== undefined ? {"aria-label": $47} : {})}
            {...($48 !== undefined ? {"aria-describedby": $48} : {})}
            {...($49 !== undefined ? {"aria-hidden": $49} : {})}
            {...($50 !== undefined ? {"aria-live": $50} : {})}
            {...($51 !== undefined ? {"aria-atomic": $51} : {})}
            {...($52 !== undefined ? {"aria-relevant": $52} : {})}
            {...($53 !== undefined ? {"aria-busy": $53} : {})}
            {...($54 !== undefined ? {classList: $54} : {})}
            {...$57}
            {...$58}
            {...$59}
            {...($60 !== undefined ? {classList: $60} : {})}
            ref={$55}
        >{$56}</fieldset>;
    })()"""
        )

    /// <summary>Caption for a figure element</summary>
    static member figcaption (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <figcaption
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</figcaption>;
    })()"""
        )

    /// <summary>Self-contained content with optional caption</summary>
    static member figure (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <figure
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</figure>;
    })()"""
        )

    /// <summary>Footer for nearest sectioning content</summary>
    static member footer (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <footer
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</footer>;
    })()"""
        )

    /// <summary>Interactive element containing interactive controls for submitting information</summary>
    static member form (
            ?action: string,
            ?method: string,
            ?enctype: string,
            ?target: string,
            ?novalidate: bool,
            ?autocomplete: string,
            ?name: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (action, method, enctype, target, novalidate, autocomplete, name, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <form
            {...($0 !== undefined ? {"action": $0} : {})}
            {...($1 !== undefined ? {"method": $1} : {})}
            {...($2 !== undefined ? {"enctype": $2} : {})}
            {...($3 !== undefined ? {"target": $3} : {})}
            {...($4 !== undefined ? {"novalidate": $4} : {})}
            {...($5 !== undefined ? {"autocomplete": $5} : {})}
            {...($6 !== undefined ? {"name": $6} : {})}
            {...($7 !== undefined ? {"on:click": $7} : {})}
            {...($8 !== undefined ? {"on:dblclick": $8} : {})}
            {...($9 !== undefined ? {"on:mousedown": $9} : {})}
            {...($10 !== undefined ? {"on:mouseup": $10} : {})}
            {...($11 !== undefined ? {"on:mouseenter": $11} : {})}
            {...($12 !== undefined ? {"on:mouseleave": $12} : {})}
            {...($13 !== undefined ? {"on:mousemove": $13} : {})}
            {...($14 !== undefined ? {"on:mouseover": $14} : {})}
            {...($15 !== undefined ? {"on:mouseout": $15} : {})}
            {...($16 !== undefined ? {"on:contextmenu": $16} : {})}
            {...($17 !== undefined ? {"on:keydown": $17} : {})}
            {...($18 !== undefined ? {"on:keyup": $18} : {})}
            {...($19 !== undefined ? {"on:keypress": $19} : {})}
            {...($20 !== undefined ? {"on:focus": $20} : {})}
            {...($21 !== undefined ? {"on:blur": $21} : {})}
            {...($22 !== undefined ? {"on:input": $22} : {})}
            {...($23 !== undefined ? {"on:change": $23} : {})}
            {...($24 !== undefined ? {"on:submit": $24} : {})}
            {...($25 !== undefined ? {"on:scroll": $25} : {})}
            {...($26 !== undefined ? {"on:wheel": $26} : {})}
            {...($27 !== undefined ? {"on:touchstart": $27} : {})}
            {...($28 !== undefined ? {"on:touchmove": $28} : {})}
            {...($29 !== undefined ? {"on:touchend": $29} : {})}
            {...($30 !== undefined ? {"on:touchcancel": $30} : {})}
            {...($31 !== undefined ? {"on:pointerdown": $31} : {})}
            {...($32 !== undefined ? {"on:pointerup": $32} : {})}
            {...($33 !== undefined ? {"on:pointermove": $33} : {})}
            {...($34 !== undefined ? {"on:pointerenter": $34} : {})}
            {...($35 !== undefined ? {"on:pointerleave": $35} : {})}
            {...($36 !== undefined ? {"on:pointercancel": $36} : {})}
            {...($37 !== undefined ? {class: $37} : {})}
            {...($38 !== undefined ? {style: $38} : {})}
            {...($39 !== undefined ? {slot: $39} : {})}
            {...($40 !== undefined ? {id: $40} : {})}
            {...($41 !== undefined ? {title: $41} : {})}
            {...($42 !== undefined ? {lang: $42} : {})}
            {...($43 !== undefined ? {dir: $43} : {})}
            {...($44 !== undefined ? {hidden: $44} : {})}
            {...($45 !== undefined ? {tabindex: $45} : {})}
            {...($46 !== undefined ? {accesskey: $46} : {})}
            {...($47 !== undefined ? {contenteditable: $47} : {})}
            {...($48 !== undefined ? {draggable: $48} : {})}
            {...($49 !== undefined ? {spellcheck: $49} : {})}
            {...($50 !== undefined ? {translate: $50} : {})}
            {...($51 !== undefined ? {role: $51} : {})}
            {...($52 !== undefined ? {"aria-label": $52} : {})}
            {...($53 !== undefined ? {"aria-describedby": $53} : {})}
            {...($54 !== undefined ? {"aria-hidden": $54} : {})}
            {...($55 !== undefined ? {"aria-live": $55} : {})}
            {...($56 !== undefined ? {"aria-atomic": $56} : {})}
            {...($57 !== undefined ? {"aria-relevant": $57} : {})}
            {...($58 !== undefined ? {"aria-busy": $58} : {})}
            {...($59 !== undefined ? {classList: $59} : {})}
            {...$62}
            {...$63}
            {...$64}
            {...($65 !== undefined ? {classList: $65} : {})}
            ref={$60}
        >{$61}</form>;
    })()"""
        )

    /// <summary>Section heading level 1</summary>
    static member h1 (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <h1
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</h1>;
    })()"""
        )

    /// <summary>Section heading level 2</summary>
    static member h2 (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <h2
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</h2>;
    })()"""
        )

    /// <summary>Section heading level 3</summary>
    static member h3 (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <h3
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</h3>;
    })()"""
        )

    /// <summary>Section heading level 4</summary>
    static member h4 (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <h4
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</h4>;
    })()"""
        )

    /// <summary>Section heading level 5</summary>
    static member h5 (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <h5
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</h5>;
    })()"""
        )

    /// <summary>Section heading level 6</summary>
    static member h6 (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <h6
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</h6>;
    })()"""
        )

    /// <summary>Introductory content</summary>
    static member header (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <header
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</header>;
    })()"""
        )

    /// <summary>Thematic break</summary>
    static member hr (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <hr
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        />;
    })()"""
        )

    /// <summary>Embeds another HTML page</summary>
    static member iframe (
            ?src: string,
            ?width: string,
            ?height: string,
            ?name: string,
            ?sandbox: string,
            ?allow: string,
            ?loading: string,
            ?referrerpolicy: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (src, width, height, name, sandbox, allow, loading, referrerpolicy, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <iframe
            {...($0 !== undefined ? {"src": $0} : {})}
            {...($1 !== undefined ? {"width": $1} : {})}
            {...($2 !== undefined ? {"height": $2} : {})}
            {...($3 !== undefined ? {"name": $3} : {})}
            {...($4 !== undefined ? {"sandbox": $4} : {})}
            {...($5 !== undefined ? {"allow": $5} : {})}
            {...($6 !== undefined ? {"loading": $6} : {})}
            {...($7 !== undefined ? {"referrerpolicy": $7} : {})}
            {...($8 !== undefined ? {"on:click": $8} : {})}
            {...($9 !== undefined ? {"on:dblclick": $9} : {})}
            {...($10 !== undefined ? {"on:mousedown": $10} : {})}
            {...($11 !== undefined ? {"on:mouseup": $11} : {})}
            {...($12 !== undefined ? {"on:mouseenter": $12} : {})}
            {...($13 !== undefined ? {"on:mouseleave": $13} : {})}
            {...($14 !== undefined ? {"on:mousemove": $14} : {})}
            {...($15 !== undefined ? {"on:mouseover": $15} : {})}
            {...($16 !== undefined ? {"on:mouseout": $16} : {})}
            {...($17 !== undefined ? {"on:contextmenu": $17} : {})}
            {...($18 !== undefined ? {"on:keydown": $18} : {})}
            {...($19 !== undefined ? {"on:keyup": $19} : {})}
            {...($20 !== undefined ? {"on:keypress": $20} : {})}
            {...($21 !== undefined ? {"on:focus": $21} : {})}
            {...($22 !== undefined ? {"on:blur": $22} : {})}
            {...($23 !== undefined ? {"on:input": $23} : {})}
            {...($24 !== undefined ? {"on:change": $24} : {})}
            {...($25 !== undefined ? {"on:submit": $25} : {})}
            {...($26 !== undefined ? {"on:scroll": $26} : {})}
            {...($27 !== undefined ? {"on:wheel": $27} : {})}
            {...($28 !== undefined ? {"on:touchstart": $28} : {})}
            {...($29 !== undefined ? {"on:touchmove": $29} : {})}
            {...($30 !== undefined ? {"on:touchend": $30} : {})}
            {...($31 !== undefined ? {"on:touchcancel": $31} : {})}
            {...($32 !== undefined ? {"on:pointerdown": $32} : {})}
            {...($33 !== undefined ? {"on:pointerup": $33} : {})}
            {...($34 !== undefined ? {"on:pointermove": $34} : {})}
            {...($35 !== undefined ? {"on:pointerenter": $35} : {})}
            {...($36 !== undefined ? {"on:pointerleave": $36} : {})}
            {...($37 !== undefined ? {"on:pointercancel": $37} : {})}
            {...($38 !== undefined ? {class: $38} : {})}
            {...($39 !== undefined ? {style: $39} : {})}
            {...($40 !== undefined ? {slot: $40} : {})}
            {...($41 !== undefined ? {id: $41} : {})}
            {...($42 !== undefined ? {title: $42} : {})}
            {...($43 !== undefined ? {lang: $43} : {})}
            {...($44 !== undefined ? {dir: $44} : {})}
            {...($45 !== undefined ? {hidden: $45} : {})}
            {...($46 !== undefined ? {tabindex: $46} : {})}
            {...($47 !== undefined ? {accesskey: $47} : {})}
            {...($48 !== undefined ? {contenteditable: $48} : {})}
            {...($49 !== undefined ? {draggable: $49} : {})}
            {...($50 !== undefined ? {spellcheck: $50} : {})}
            {...($51 !== undefined ? {translate: $51} : {})}
            {...($52 !== undefined ? {role: $52} : {})}
            {...($53 !== undefined ? {"aria-label": $53} : {})}
            {...($54 !== undefined ? {"aria-describedby": $54} : {})}
            {...($55 !== undefined ? {"aria-hidden": $55} : {})}
            {...($56 !== undefined ? {"aria-live": $56} : {})}
            {...($57 !== undefined ? {"aria-atomic": $57} : {})}
            {...($58 !== undefined ? {"aria-relevant": $58} : {})}
            {...($59 !== undefined ? {"aria-busy": $59} : {})}
            {...($60 !== undefined ? {classList: $60} : {})}
            {...$63}
            {...$64}
            {...$65}
            {...($66 !== undefined ? {classList: $66} : {})}
            ref={$61}
        >{$62}</iframe>;
    })()"""
        )

    /// <summary>Embeds an image into the document</summary>
    static member img (
            ?src: string,
            ?alt: string,
            ?width: string,
            ?height: string,
            ?loading: string,
            ?decoding: string,
            ?crossorigin: string,
            ?srcset: string,
            ?sizes: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (src, alt, width, height, loading, decoding, crossorigin, srcset, sizes, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <img
            {...($0 !== undefined ? {"src": $0} : {})}
            {...($1 !== undefined ? {"alt": $1} : {})}
            {...($2 !== undefined ? {"width": $2} : {})}
            {...($3 !== undefined ? {"height": $3} : {})}
            {...($4 !== undefined ? {"loading": $4} : {})}
            {...($5 !== undefined ? {"decoding": $5} : {})}
            {...($6 !== undefined ? {"crossorigin": $6} : {})}
            {...($7 !== undefined ? {"srcset": $7} : {})}
            {...($8 !== undefined ? {"sizes": $8} : {})}
            {...($9 !== undefined ? {"on:click": $9} : {})}
            {...($10 !== undefined ? {"on:dblclick": $10} : {})}
            {...($11 !== undefined ? {"on:mousedown": $11} : {})}
            {...($12 !== undefined ? {"on:mouseup": $12} : {})}
            {...($13 !== undefined ? {"on:mouseenter": $13} : {})}
            {...($14 !== undefined ? {"on:mouseleave": $14} : {})}
            {...($15 !== undefined ? {"on:mousemove": $15} : {})}
            {...($16 !== undefined ? {"on:mouseover": $16} : {})}
            {...($17 !== undefined ? {"on:mouseout": $17} : {})}
            {...($18 !== undefined ? {"on:contextmenu": $18} : {})}
            {...($19 !== undefined ? {"on:keydown": $19} : {})}
            {...($20 !== undefined ? {"on:keyup": $20} : {})}
            {...($21 !== undefined ? {"on:keypress": $21} : {})}
            {...($22 !== undefined ? {"on:focus": $22} : {})}
            {...($23 !== undefined ? {"on:blur": $23} : {})}
            {...($24 !== undefined ? {"on:input": $24} : {})}
            {...($25 !== undefined ? {"on:change": $25} : {})}
            {...($26 !== undefined ? {"on:submit": $26} : {})}
            {...($27 !== undefined ? {"on:scroll": $27} : {})}
            {...($28 !== undefined ? {"on:wheel": $28} : {})}
            {...($29 !== undefined ? {"on:touchstart": $29} : {})}
            {...($30 !== undefined ? {"on:touchmove": $30} : {})}
            {...($31 !== undefined ? {"on:touchend": $31} : {})}
            {...($32 !== undefined ? {"on:touchcancel": $32} : {})}
            {...($33 !== undefined ? {"on:pointerdown": $33} : {})}
            {...($34 !== undefined ? {"on:pointerup": $34} : {})}
            {...($35 !== undefined ? {"on:pointermove": $35} : {})}
            {...($36 !== undefined ? {"on:pointerenter": $36} : {})}
            {...($37 !== undefined ? {"on:pointerleave": $37} : {})}
            {...($38 !== undefined ? {"on:pointercancel": $38} : {})}
            {...($39 !== undefined ? {class: $39} : {})}
            {...($40 !== undefined ? {style: $40} : {})}
            {...($41 !== undefined ? {slot: $41} : {})}
            {...($42 !== undefined ? {id: $42} : {})}
            {...($43 !== undefined ? {title: $43} : {})}
            {...($44 !== undefined ? {lang: $44} : {})}
            {...($45 !== undefined ? {dir: $45} : {})}
            {...($46 !== undefined ? {hidden: $46} : {})}
            {...($47 !== undefined ? {tabindex: $47} : {})}
            {...($48 !== undefined ? {accesskey: $48} : {})}
            {...($49 !== undefined ? {contenteditable: $49} : {})}
            {...($50 !== undefined ? {draggable: $50} : {})}
            {...($51 !== undefined ? {spellcheck: $51} : {})}
            {...($52 !== undefined ? {translate: $52} : {})}
            {...($53 !== undefined ? {role: $53} : {})}
            {...($54 !== undefined ? {"aria-label": $54} : {})}
            {...($55 !== undefined ? {"aria-describedby": $55} : {})}
            {...($56 !== undefined ? {"aria-hidden": $56} : {})}
            {...($57 !== undefined ? {"aria-live": $57} : {})}
            {...($58 !== undefined ? {"aria-atomic": $58} : {})}
            {...($59 !== undefined ? {"aria-relevant": $59} : {})}
            {...($60 !== undefined ? {"aria-busy": $60} : {})}
            {...($61 !== undefined ? {classList: $61} : {})}
            {...$64}
            {...$65}
            {...$66}
            {...($67 !== undefined ? {classList: $67} : {})}
            ref={$62}
        />;
    })()"""
        )

    /// <summary>Interactive control for accepting data from the user</summary>
    static member input (
            ?type': string,
            ?value: string,
            ?name: string,
            ?placeholder: string,
            ?disabled: bool,
            ?readonly: bool,
            ?required: bool,
            ?isChecked: bool,
            ?min: string,
            ?max: string,
            ?step: string,
            ?minlength: int,
            ?maxlength: int,
            ?pattern: string,
            ?autocomplete: string,
            ?autofocus: bool,
            ?multiple: bool,
            ?accept: string,
            ?alt: string,
            ?size: int,
            ?src: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (type', value, name, placeholder, disabled, readonly, required, isChecked, min, max, step, minlength, maxlength, pattern, autocomplete, autofocus, multiple, accept, alt, size, src, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <input
            {...($0 !== undefined ? {"type": $0} : {})}
            {...($1 !== undefined ? {"value": $1} : {})}
            {...($2 !== undefined ? {"name": $2} : {})}
            {...($3 !== undefined ? {"placeholder": $3} : {})}
            {...($4 !== undefined ? {"disabled": $4} : {})}
            {...($5 !== undefined ? {"readonly": $5} : {})}
            {...($6 !== undefined ? {"required": $6} : {})}
            {...($7 !== undefined ? {"checked": $7} : {})}
            {...($8 !== undefined ? {"min": $8} : {})}
            {...($9 !== undefined ? {"max": $9} : {})}
            {...($10 !== undefined ? {"step": $10} : {})}
            {...($11 !== undefined ? {"minlength": $11} : {})}
            {...($12 !== undefined ? {"maxlength": $12} : {})}
            {...($13 !== undefined ? {"pattern": $13} : {})}
            {...($14 !== undefined ? {"autocomplete": $14} : {})}
            {...($15 !== undefined ? {"autofocus": $15} : {})}
            {...($16 !== undefined ? {"multiple": $16} : {})}
            {...($17 !== undefined ? {"accept": $17} : {})}
            {...($18 !== undefined ? {"alt": $18} : {})}
            {...($19 !== undefined ? {"size": $19} : {})}
            {...($20 !== undefined ? {"src": $20} : {})}
            {...($21 !== undefined ? {"on:click": $21} : {})}
            {...($22 !== undefined ? {"on:dblclick": $22} : {})}
            {...($23 !== undefined ? {"on:mousedown": $23} : {})}
            {...($24 !== undefined ? {"on:mouseup": $24} : {})}
            {...($25 !== undefined ? {"on:mouseenter": $25} : {})}
            {...($26 !== undefined ? {"on:mouseleave": $26} : {})}
            {...($27 !== undefined ? {"on:mousemove": $27} : {})}
            {...($28 !== undefined ? {"on:mouseover": $28} : {})}
            {...($29 !== undefined ? {"on:mouseout": $29} : {})}
            {...($30 !== undefined ? {"on:contextmenu": $30} : {})}
            {...($31 !== undefined ? {"on:keydown": $31} : {})}
            {...($32 !== undefined ? {"on:keyup": $32} : {})}
            {...($33 !== undefined ? {"on:keypress": $33} : {})}
            {...($34 !== undefined ? {"on:focus": $34} : {})}
            {...($35 !== undefined ? {"on:blur": $35} : {})}
            {...($36 !== undefined ? {"on:input": $36} : {})}
            {...($37 !== undefined ? {"on:change": $37} : {})}
            {...($38 !== undefined ? {"on:submit": $38} : {})}
            {...($39 !== undefined ? {"on:scroll": $39} : {})}
            {...($40 !== undefined ? {"on:wheel": $40} : {})}
            {...($41 !== undefined ? {"on:touchstart": $41} : {})}
            {...($42 !== undefined ? {"on:touchmove": $42} : {})}
            {...($43 !== undefined ? {"on:touchend": $43} : {})}
            {...($44 !== undefined ? {"on:touchcancel": $44} : {})}
            {...($45 !== undefined ? {"on:pointerdown": $45} : {})}
            {...($46 !== undefined ? {"on:pointerup": $46} : {})}
            {...($47 !== undefined ? {"on:pointermove": $47} : {})}
            {...($48 !== undefined ? {"on:pointerenter": $48} : {})}
            {...($49 !== undefined ? {"on:pointerleave": $49} : {})}
            {...($50 !== undefined ? {"on:pointercancel": $50} : {})}
            {...($51 !== undefined ? {class: $51} : {})}
            {...($52 !== undefined ? {style: $52} : {})}
            {...($53 !== undefined ? {slot: $53} : {})}
            {...($54 !== undefined ? {id: $54} : {})}
            {...($55 !== undefined ? {title: $55} : {})}
            {...($56 !== undefined ? {lang: $56} : {})}
            {...($57 !== undefined ? {dir: $57} : {})}
            {...($58 !== undefined ? {hidden: $58} : {})}
            {...($59 !== undefined ? {tabindex: $59} : {})}
            {...($60 !== undefined ? {accesskey: $60} : {})}
            {...($61 !== undefined ? {contenteditable: $61} : {})}
            {...($62 !== undefined ? {draggable: $62} : {})}
            {...($63 !== undefined ? {spellcheck: $63} : {})}
            {...($64 !== undefined ? {translate: $64} : {})}
            {...($65 !== undefined ? {role: $65} : {})}
            {...($66 !== undefined ? {"aria-label": $66} : {})}
            {...($67 !== undefined ? {"aria-describedby": $67} : {})}
            {...($68 !== undefined ? {"aria-hidden": $68} : {})}
            {...($69 !== undefined ? {"aria-live": $69} : {})}
            {...($70 !== undefined ? {"aria-atomic": $70} : {})}
            {...($71 !== undefined ? {"aria-relevant": $71} : {})}
            {...($72 !== undefined ? {"aria-busy": $72} : {})}
            {...($73 !== undefined ? {classList: $73} : {})}
            {...$76}
            {...$77}
            {...$78}
            {...($79 !== undefined ? {classList: $79} : {})}
            ref={$74}
        />;
    })()"""
        )

    /// <summary>Caption for an item in a user interface</summary>
    static member label (
            ?htmlFor: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (htmlFor, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <label
            {...($0 !== undefined ? {"htmlFor": $0} : {})}
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...($35 !== undefined ? {title: $35} : {})}
            {...($36 !== undefined ? {lang: $36} : {})}
            {...($37 !== undefined ? {dir: $37} : {})}
            {...($38 !== undefined ? {hidden: $38} : {})}
            {...($39 !== undefined ? {tabindex: $39} : {})}
            {...($40 !== undefined ? {accesskey: $40} : {})}
            {...($41 !== undefined ? {contenteditable: $41} : {})}
            {...($42 !== undefined ? {draggable: $42} : {})}
            {...($43 !== undefined ? {spellcheck: $43} : {})}
            {...($44 !== undefined ? {translate: $44} : {})}
            {...($45 !== undefined ? {role: $45} : {})}
            {...($46 !== undefined ? {"aria-label": $46} : {})}
            {...($47 !== undefined ? {"aria-describedby": $47} : {})}
            {...($48 !== undefined ? {"aria-hidden": $48} : {})}
            {...($49 !== undefined ? {"aria-live": $49} : {})}
            {...($50 !== undefined ? {"aria-atomic": $50} : {})}
            {...($51 !== undefined ? {"aria-relevant": $51} : {})}
            {...($52 !== undefined ? {"aria-busy": $52} : {})}
            {...($53 !== undefined ? {classList: $53} : {})}
            {...$56}
            {...$57}
            {...$58}
            {...($59 !== undefined ? {classList: $59} : {})}
            ref={$54}
        >{$55}</label>;
    })()"""
        )

    /// <summary>Caption for a fieldset</summary>
    static member legend (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <legend
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</legend>;
    })()"""
        )

    /// <summary>List item</summary>
    static member li (
            ?value: int,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (value, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <li
            {...($0 !== undefined ? {"value": $0} : {})}
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...($35 !== undefined ? {title: $35} : {})}
            {...($36 !== undefined ? {lang: $36} : {})}
            {...($37 !== undefined ? {dir: $37} : {})}
            {...($38 !== undefined ? {hidden: $38} : {})}
            {...($39 !== undefined ? {tabindex: $39} : {})}
            {...($40 !== undefined ? {accesskey: $40} : {})}
            {...($41 !== undefined ? {contenteditable: $41} : {})}
            {...($42 !== undefined ? {draggable: $42} : {})}
            {...($43 !== undefined ? {spellcheck: $43} : {})}
            {...($44 !== undefined ? {translate: $44} : {})}
            {...($45 !== undefined ? {role: $45} : {})}
            {...($46 !== undefined ? {"aria-label": $46} : {})}
            {...($47 !== undefined ? {"aria-describedby": $47} : {})}
            {...($48 !== undefined ? {"aria-hidden": $48} : {})}
            {...($49 !== undefined ? {"aria-live": $49} : {})}
            {...($50 !== undefined ? {"aria-atomic": $50} : {})}
            {...($51 !== undefined ? {"aria-relevant": $51} : {})}
            {...($52 !== undefined ? {"aria-busy": $52} : {})}
            {...($53 !== undefined ? {classList: $53} : {})}
            {...$56}
            {...$57}
            {...$58}
            {...($59 !== undefined ? {classList: $59} : {})}
            ref={$54}
        >{$55}</li>;
    })()"""
        )

    /// <summary>Dominant content of the document</summary>
    static member main (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <main
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</main>;
    })()"""
        )

    /// <summary>Marked or highlighted text</summary>
    static member mark (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <mark
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</mark>;
    })()"""
        )

    /// <summary>Scalar measurement within a known range</summary>
    static member meter (
            ?value: float,
            ?min: float,
            ?max: float,
            ?low: float,
            ?high: float,
            ?optimum: float,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (value, min, max, low, high, optimum, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <meter
            {...($0 !== undefined ? {"value": $0} : {})}
            {...($1 !== undefined ? {"min": $1} : {})}
            {...($2 !== undefined ? {"max": $2} : {})}
            {...($3 !== undefined ? {"low": $3} : {})}
            {...($4 !== undefined ? {"high": $4} : {})}
            {...($5 !== undefined ? {"optimum": $5} : {})}
            {...($6 !== undefined ? {"on:click": $6} : {})}
            {...($7 !== undefined ? {"on:dblclick": $7} : {})}
            {...($8 !== undefined ? {"on:mousedown": $8} : {})}
            {...($9 !== undefined ? {"on:mouseup": $9} : {})}
            {...($10 !== undefined ? {"on:mouseenter": $10} : {})}
            {...($11 !== undefined ? {"on:mouseleave": $11} : {})}
            {...($12 !== undefined ? {"on:mousemove": $12} : {})}
            {...($13 !== undefined ? {"on:mouseover": $13} : {})}
            {...($14 !== undefined ? {"on:mouseout": $14} : {})}
            {...($15 !== undefined ? {"on:contextmenu": $15} : {})}
            {...($16 !== undefined ? {"on:keydown": $16} : {})}
            {...($17 !== undefined ? {"on:keyup": $17} : {})}
            {...($18 !== undefined ? {"on:keypress": $18} : {})}
            {...($19 !== undefined ? {"on:focus": $19} : {})}
            {...($20 !== undefined ? {"on:blur": $20} : {})}
            {...($21 !== undefined ? {"on:input": $21} : {})}
            {...($22 !== undefined ? {"on:change": $22} : {})}
            {...($23 !== undefined ? {"on:submit": $23} : {})}
            {...($24 !== undefined ? {"on:scroll": $24} : {})}
            {...($25 !== undefined ? {"on:wheel": $25} : {})}
            {...($26 !== undefined ? {"on:touchstart": $26} : {})}
            {...($27 !== undefined ? {"on:touchmove": $27} : {})}
            {...($28 !== undefined ? {"on:touchend": $28} : {})}
            {...($29 !== undefined ? {"on:touchcancel": $29} : {})}
            {...($30 !== undefined ? {"on:pointerdown": $30} : {})}
            {...($31 !== undefined ? {"on:pointerup": $31} : {})}
            {...($32 !== undefined ? {"on:pointermove": $32} : {})}
            {...($33 !== undefined ? {"on:pointerenter": $33} : {})}
            {...($34 !== undefined ? {"on:pointerleave": $34} : {})}
            {...($35 !== undefined ? {"on:pointercancel": $35} : {})}
            {...($36 !== undefined ? {class: $36} : {})}
            {...($37 !== undefined ? {style: $37} : {})}
            {...($38 !== undefined ? {slot: $38} : {})}
            {...($39 !== undefined ? {id: $39} : {})}
            {...($40 !== undefined ? {title: $40} : {})}
            {...($41 !== undefined ? {lang: $41} : {})}
            {...($42 !== undefined ? {dir: $42} : {})}
            {...($43 !== undefined ? {hidden: $43} : {})}
            {...($44 !== undefined ? {tabindex: $44} : {})}
            {...($45 !== undefined ? {accesskey: $45} : {})}
            {...($46 !== undefined ? {contenteditable: $46} : {})}
            {...($47 !== undefined ? {draggable: $47} : {})}
            {...($48 !== undefined ? {spellcheck: $48} : {})}
            {...($49 !== undefined ? {translate: $49} : {})}
            {...($50 !== undefined ? {role: $50} : {})}
            {...($51 !== undefined ? {"aria-label": $51} : {})}
            {...($52 !== undefined ? {"aria-describedby": $52} : {})}
            {...($53 !== undefined ? {"aria-hidden": $53} : {})}
            {...($54 !== undefined ? {"aria-live": $54} : {})}
            {...($55 !== undefined ? {"aria-atomic": $55} : {})}
            {...($56 !== undefined ? {"aria-relevant": $56} : {})}
            {...($57 !== undefined ? {"aria-busy": $57} : {})}
            {...($58 !== undefined ? {classList: $58} : {})}
            {...$61}
            {...$62}
            {...$63}
            {...($64 !== undefined ? {classList: $64} : {})}
            ref={$59}
        >{$60}</meter>;
    })()"""
        )

    /// <summary>Navigation links</summary>
    static member nav (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <nav
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</nav>;
    })()"""
        )

    /// <summary>Ordered list</summary>
    static member ol (
            ?reversed: bool,
            ?start: int,
            ?type': string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (reversed, start, type', onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ol
            {...($0 !== undefined ? {"reversed": $0} : {})}
            {...($1 !== undefined ? {"start": $1} : {})}
            {...($2 !== undefined ? {"type": $2} : {})}
            {...($3 !== undefined ? {"on:click": $3} : {})}
            {...($4 !== undefined ? {"on:dblclick": $4} : {})}
            {...($5 !== undefined ? {"on:mousedown": $5} : {})}
            {...($6 !== undefined ? {"on:mouseup": $6} : {})}
            {...($7 !== undefined ? {"on:mouseenter": $7} : {})}
            {...($8 !== undefined ? {"on:mouseleave": $8} : {})}
            {...($9 !== undefined ? {"on:mousemove": $9} : {})}
            {...($10 !== undefined ? {"on:mouseover": $10} : {})}
            {...($11 !== undefined ? {"on:mouseout": $11} : {})}
            {...($12 !== undefined ? {"on:contextmenu": $12} : {})}
            {...($13 !== undefined ? {"on:keydown": $13} : {})}
            {...($14 !== undefined ? {"on:keyup": $14} : {})}
            {...($15 !== undefined ? {"on:keypress": $15} : {})}
            {...($16 !== undefined ? {"on:focus": $16} : {})}
            {...($17 !== undefined ? {"on:blur": $17} : {})}
            {...($18 !== undefined ? {"on:input": $18} : {})}
            {...($19 !== undefined ? {"on:change": $19} : {})}
            {...($20 !== undefined ? {"on:submit": $20} : {})}
            {...($21 !== undefined ? {"on:scroll": $21} : {})}
            {...($22 !== undefined ? {"on:wheel": $22} : {})}
            {...($23 !== undefined ? {"on:touchstart": $23} : {})}
            {...($24 !== undefined ? {"on:touchmove": $24} : {})}
            {...($25 !== undefined ? {"on:touchend": $25} : {})}
            {...($26 !== undefined ? {"on:touchcancel": $26} : {})}
            {...($27 !== undefined ? {"on:pointerdown": $27} : {})}
            {...($28 !== undefined ? {"on:pointerup": $28} : {})}
            {...($29 !== undefined ? {"on:pointermove": $29} : {})}
            {...($30 !== undefined ? {"on:pointerenter": $30} : {})}
            {...($31 !== undefined ? {"on:pointerleave": $31} : {})}
            {...($32 !== undefined ? {"on:pointercancel": $32} : {})}
            {...($33 !== undefined ? {class: $33} : {})}
            {...($34 !== undefined ? {style: $34} : {})}
            {...($35 !== undefined ? {slot: $35} : {})}
            {...($36 !== undefined ? {id: $36} : {})}
            {...($37 !== undefined ? {title: $37} : {})}
            {...($38 !== undefined ? {lang: $38} : {})}
            {...($39 !== undefined ? {dir: $39} : {})}
            {...($40 !== undefined ? {hidden: $40} : {})}
            {...($41 !== undefined ? {tabindex: $41} : {})}
            {...($42 !== undefined ? {accesskey: $42} : {})}
            {...($43 !== undefined ? {contenteditable: $43} : {})}
            {...($44 !== undefined ? {draggable: $44} : {})}
            {...($45 !== undefined ? {spellcheck: $45} : {})}
            {...($46 !== undefined ? {translate: $46} : {})}
            {...($47 !== undefined ? {role: $47} : {})}
            {...($48 !== undefined ? {"aria-label": $48} : {})}
            {...($49 !== undefined ? {"aria-describedby": $49} : {})}
            {...($50 !== undefined ? {"aria-hidden": $50} : {})}
            {...($51 !== undefined ? {"aria-live": $51} : {})}
            {...($52 !== undefined ? {"aria-atomic": $52} : {})}
            {...($53 !== undefined ? {"aria-relevant": $53} : {})}
            {...($54 !== undefined ? {"aria-busy": $54} : {})}
            {...($55 !== undefined ? {classList: $55} : {})}
            {...$58}
            {...$59}
            {...$60}
            {...($61 !== undefined ? {classList: $61} : {})}
            ref={$56}
        >{$57}</ol>;
    })()"""
        )

    /// <summary>Option in a select element</summary>
    static member option (
            ?value: string,
            ?selected: bool,
            ?disabled: bool,
            ?label: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (value, selected, disabled, label, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <option
            {...($0 !== undefined ? {"value": $0} : {})}
            {...($1 !== undefined ? {"selected": $1} : {})}
            {...($2 !== undefined ? {"disabled": $2} : {})}
            {...($3 !== undefined ? {"label": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...($38 !== undefined ? {title: $38} : {})}
            {...($39 !== undefined ? {lang: $39} : {})}
            {...($40 !== undefined ? {dir: $40} : {})}
            {...($41 !== undefined ? {hidden: $41} : {})}
            {...($42 !== undefined ? {tabindex: $42} : {})}
            {...($43 !== undefined ? {accesskey: $43} : {})}
            {...($44 !== undefined ? {contenteditable: $44} : {})}
            {...($45 !== undefined ? {draggable: $45} : {})}
            {...($46 !== undefined ? {spellcheck: $46} : {})}
            {...($47 !== undefined ? {translate: $47} : {})}
            {...($48 !== undefined ? {role: $48} : {})}
            {...($49 !== undefined ? {"aria-label": $49} : {})}
            {...($50 !== undefined ? {"aria-describedby": $50} : {})}
            {...($51 !== undefined ? {"aria-hidden": $51} : {})}
            {...($52 !== undefined ? {"aria-live": $52} : {})}
            {...($53 !== undefined ? {"aria-atomic": $53} : {})}
            {...($54 !== undefined ? {"aria-relevant": $54} : {})}
            {...($55 !== undefined ? {"aria-busy": $55} : {})}
            {...($56 !== undefined ? {classList: $56} : {})}
            {...$59}
            {...$60}
            {...$61}
            {...($62 !== undefined ? {classList: $62} : {})}
            ref={$57}
        >{$58}</option>;
    })()"""
        )

    /// <summary>Paragraph</summary>
    static member p (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <p
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</p>;
    })()"""
        )

    /// <summary>Preformatted text</summary>
    static member pre (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <pre
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</pre>;
    })()"""
        )

    /// <summary>Progress indicator</summary>
    static member progress (
            ?value: float,
            ?max: float,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (value, max, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <progress
            {...($0 !== undefined ? {"value": $0} : {})}
            {...($1 !== undefined ? {"max": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...($36 !== undefined ? {title: $36} : {})}
            {...($37 !== undefined ? {lang: $37} : {})}
            {...($38 !== undefined ? {dir: $38} : {})}
            {...($39 !== undefined ? {hidden: $39} : {})}
            {...($40 !== undefined ? {tabindex: $40} : {})}
            {...($41 !== undefined ? {accesskey: $41} : {})}
            {...($42 !== undefined ? {contenteditable: $42} : {})}
            {...($43 !== undefined ? {draggable: $43} : {})}
            {...($44 !== undefined ? {spellcheck: $44} : {})}
            {...($45 !== undefined ? {translate: $45} : {})}
            {...($46 !== undefined ? {role: $46} : {})}
            {...($47 !== undefined ? {"aria-label": $47} : {})}
            {...($48 !== undefined ? {"aria-describedby": $48} : {})}
            {...($49 !== undefined ? {"aria-hidden": $49} : {})}
            {...($50 !== undefined ? {"aria-live": $50} : {})}
            {...($51 !== undefined ? {"aria-atomic": $51} : {})}
            {...($52 !== undefined ? {"aria-relevant": $52} : {})}
            {...($53 !== undefined ? {"aria-busy": $53} : {})}
            {...($54 !== undefined ? {classList: $54} : {})}
            {...$57}
            {...$58}
            {...$59}
            {...($60 !== undefined ? {classList: $60} : {})}
            ref={$55}
        >{$56}</progress>;
    })()"""
        )

    /// <summary>Generic section of a document</summary>
    static member section (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <section
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</section>;
    })()"""
        )

    /// <summary>Control for selecting amongst a set of options</summary>
    static member select (
            ?name: string,
            ?disabled: bool,
            ?required: bool,
            ?multiple: bool,
            ?size: int,
            ?autofocus: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (name, disabled, required, multiple, size, autofocus, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <select
            {...($0 !== undefined ? {"name": $0} : {})}
            {...($1 !== undefined ? {"disabled": $1} : {})}
            {...($2 !== undefined ? {"required": $2} : {})}
            {...($3 !== undefined ? {"multiple": $3} : {})}
            {...($4 !== undefined ? {"size": $4} : {})}
            {...($5 !== undefined ? {"autofocus": $5} : {})}
            {...($6 !== undefined ? {"on:click": $6} : {})}
            {...($7 !== undefined ? {"on:dblclick": $7} : {})}
            {...($8 !== undefined ? {"on:mousedown": $8} : {})}
            {...($9 !== undefined ? {"on:mouseup": $9} : {})}
            {...($10 !== undefined ? {"on:mouseenter": $10} : {})}
            {...($11 !== undefined ? {"on:mouseleave": $11} : {})}
            {...($12 !== undefined ? {"on:mousemove": $12} : {})}
            {...($13 !== undefined ? {"on:mouseover": $13} : {})}
            {...($14 !== undefined ? {"on:mouseout": $14} : {})}
            {...($15 !== undefined ? {"on:contextmenu": $15} : {})}
            {...($16 !== undefined ? {"on:keydown": $16} : {})}
            {...($17 !== undefined ? {"on:keyup": $17} : {})}
            {...($18 !== undefined ? {"on:keypress": $18} : {})}
            {...($19 !== undefined ? {"on:focus": $19} : {})}
            {...($20 !== undefined ? {"on:blur": $20} : {})}
            {...($21 !== undefined ? {"on:input": $21} : {})}
            {...($22 !== undefined ? {"on:change": $22} : {})}
            {...($23 !== undefined ? {"on:submit": $23} : {})}
            {...($24 !== undefined ? {"on:scroll": $24} : {})}
            {...($25 !== undefined ? {"on:wheel": $25} : {})}
            {...($26 !== undefined ? {"on:touchstart": $26} : {})}
            {...($27 !== undefined ? {"on:touchmove": $27} : {})}
            {...($28 !== undefined ? {"on:touchend": $28} : {})}
            {...($29 !== undefined ? {"on:touchcancel": $29} : {})}
            {...($30 !== undefined ? {"on:pointerdown": $30} : {})}
            {...($31 !== undefined ? {"on:pointerup": $31} : {})}
            {...($32 !== undefined ? {"on:pointermove": $32} : {})}
            {...($33 !== undefined ? {"on:pointerenter": $33} : {})}
            {...($34 !== undefined ? {"on:pointerleave": $34} : {})}
            {...($35 !== undefined ? {"on:pointercancel": $35} : {})}
            {...($36 !== undefined ? {class: $36} : {})}
            {...($37 !== undefined ? {style: $37} : {})}
            {...($38 !== undefined ? {slot: $38} : {})}
            {...($39 !== undefined ? {id: $39} : {})}
            {...($40 !== undefined ? {title: $40} : {})}
            {...($41 !== undefined ? {lang: $41} : {})}
            {...($42 !== undefined ? {dir: $42} : {})}
            {...($43 !== undefined ? {hidden: $43} : {})}
            {...($44 !== undefined ? {tabindex: $44} : {})}
            {...($45 !== undefined ? {accesskey: $45} : {})}
            {...($46 !== undefined ? {contenteditable: $46} : {})}
            {...($47 !== undefined ? {draggable: $47} : {})}
            {...($48 !== undefined ? {spellcheck: $48} : {})}
            {...($49 !== undefined ? {translate: $49} : {})}
            {...($50 !== undefined ? {role: $50} : {})}
            {...($51 !== undefined ? {"aria-label": $51} : {})}
            {...($52 !== undefined ? {"aria-describedby": $52} : {})}
            {...($53 !== undefined ? {"aria-hidden": $53} : {})}
            {...($54 !== undefined ? {"aria-live": $54} : {})}
            {...($55 !== undefined ? {"aria-atomic": $55} : {})}
            {...($56 !== undefined ? {"aria-relevant": $56} : {})}
            {...($57 !== undefined ? {"aria-busy": $57} : {})}
            {...($58 !== undefined ? {classList: $58} : {})}
            {...$61}
            {...$62}
            {...$63}
            {...($64 !== undefined ? {classList: $64} : {})}
            ref={$59}
        >{$60}</select>;
    })()"""
        )

    /// <summary>Side comments and small print</summary>
    static member small (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <small
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</small>;
    })()"""
        )

    /// <summary>Generic inline container</summary>
    static member span (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <span
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</span>;
    })()"""
        )

    /// <summary>Strong importance</summary>
    static member strong (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <strong
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</strong>;
    })()"""
        )

    /// <summary>Summary for details element</summary>
    static member summary (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <summary
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</summary>;
    })()"""
        )

    /// <summary>Container for SVG graphics</summary>
    static member svg (
            ?width: string,
            ?height: string,
            ?viewBox: string,
            ?xmlns: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (width, height, viewBox, xmlns, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <svg
            {...($0 !== undefined ? {"width": $0} : {})}
            {...($1 !== undefined ? {"height": $1} : {})}
            {...($2 !== undefined ? {"viewBox": $2} : {})}
            {...($3 !== undefined ? {"xmlns": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...($38 !== undefined ? {title: $38} : {})}
            {...($39 !== undefined ? {lang: $39} : {})}
            {...($40 !== undefined ? {dir: $40} : {})}
            {...($41 !== undefined ? {hidden: $41} : {})}
            {...($42 !== undefined ? {tabindex: $42} : {})}
            {...($43 !== undefined ? {accesskey: $43} : {})}
            {...($44 !== undefined ? {contenteditable: $44} : {})}
            {...($45 !== undefined ? {draggable: $45} : {})}
            {...($46 !== undefined ? {spellcheck: $46} : {})}
            {...($47 !== undefined ? {translate: $47} : {})}
            {...($48 !== undefined ? {role: $48} : {})}
            {...($49 !== undefined ? {"aria-label": $49} : {})}
            {...($50 !== undefined ? {"aria-describedby": $50} : {})}
            {...($51 !== undefined ? {"aria-hidden": $51} : {})}
            {...($52 !== undefined ? {"aria-live": $52} : {})}
            {...($53 !== undefined ? {"aria-atomic": $53} : {})}
            {...($54 !== undefined ? {"aria-relevant": $54} : {})}
            {...($55 !== undefined ? {"aria-busy": $55} : {})}
            {...($56 !== undefined ? {classList: $56} : {})}
            {...$59}
            {...$60}
            {...$61}
            {...($62 !== undefined ? {classList: $62} : {})}
            ref={$57}
        >{$58}</svg>;
    })()"""
        )

    /// <summary>Tabular data</summary>
    static member table (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <table
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</table>;
    })()"""
        )

    /// <summary>Table body group</summary>
    static member tbody (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <tbody
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</tbody>;
    })()"""
        )

    /// <summary>Table data cell</summary>
    static member td (
            ?colspan: int,
            ?rowspan: int,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (colspan, rowspan, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <td
            {...($0 !== undefined ? {"colspan": $0} : {})}
            {...($1 !== undefined ? {"rowspan": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...($36 !== undefined ? {title: $36} : {})}
            {...($37 !== undefined ? {lang: $37} : {})}
            {...($38 !== undefined ? {dir: $38} : {})}
            {...($39 !== undefined ? {hidden: $39} : {})}
            {...($40 !== undefined ? {tabindex: $40} : {})}
            {...($41 !== undefined ? {accesskey: $41} : {})}
            {...($42 !== undefined ? {contenteditable: $42} : {})}
            {...($43 !== undefined ? {draggable: $43} : {})}
            {...($44 !== undefined ? {spellcheck: $44} : {})}
            {...($45 !== undefined ? {translate: $45} : {})}
            {...($46 !== undefined ? {role: $46} : {})}
            {...($47 !== undefined ? {"aria-label": $47} : {})}
            {...($48 !== undefined ? {"aria-describedby": $48} : {})}
            {...($49 !== undefined ? {"aria-hidden": $49} : {})}
            {...($50 !== undefined ? {"aria-live": $50} : {})}
            {...($51 !== undefined ? {"aria-atomic": $51} : {})}
            {...($52 !== undefined ? {"aria-relevant": $52} : {})}
            {...($53 !== undefined ? {"aria-busy": $53} : {})}
            {...($54 !== undefined ? {classList: $54} : {})}
            {...$57}
            {...$58}
            {...$59}
            {...($60 !== undefined ? {classList: $60} : {})}
            ref={$55}
        >{$56}</td>;
    })()"""
        )

    /// <summary>Multi-line plain-text editing control</summary>
    static member textarea (
            ?value: string,
            ?name: string,
            ?placeholder: string,
            ?disabled: bool,
            ?readonly: bool,
            ?required: bool,
            ?rows: int,
            ?cols: int,
            ?minlength: int,
            ?maxlength: int,
            ?wrap: string,
            ?autocomplete: string,
            ?autofocus: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (value, name, placeholder, disabled, readonly, required, rows, cols, minlength, maxlength, wrap, autocomplete, autofocus, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <textarea
            {...($0 !== undefined ? {"value": $0} : {})}
            {...($1 !== undefined ? {"name": $1} : {})}
            {...($2 !== undefined ? {"placeholder": $2} : {})}
            {...($3 !== undefined ? {"disabled": $3} : {})}
            {...($4 !== undefined ? {"readonly": $4} : {})}
            {...($5 !== undefined ? {"required": $5} : {})}
            {...($6 !== undefined ? {"rows": $6} : {})}
            {...($7 !== undefined ? {"cols": $7} : {})}
            {...($8 !== undefined ? {"minlength": $8} : {})}
            {...($9 !== undefined ? {"maxlength": $9} : {})}
            {...($10 !== undefined ? {"wrap": $10} : {})}
            {...($11 !== undefined ? {"autocomplete": $11} : {})}
            {...($12 !== undefined ? {"autofocus": $12} : {})}
            {...($13 !== undefined ? {"on:click": $13} : {})}
            {...($14 !== undefined ? {"on:dblclick": $14} : {})}
            {...($15 !== undefined ? {"on:mousedown": $15} : {})}
            {...($16 !== undefined ? {"on:mouseup": $16} : {})}
            {...($17 !== undefined ? {"on:mouseenter": $17} : {})}
            {...($18 !== undefined ? {"on:mouseleave": $18} : {})}
            {...($19 !== undefined ? {"on:mousemove": $19} : {})}
            {...($20 !== undefined ? {"on:mouseover": $20} : {})}
            {...($21 !== undefined ? {"on:mouseout": $21} : {})}
            {...($22 !== undefined ? {"on:contextmenu": $22} : {})}
            {...($23 !== undefined ? {"on:keydown": $23} : {})}
            {...($24 !== undefined ? {"on:keyup": $24} : {})}
            {...($25 !== undefined ? {"on:keypress": $25} : {})}
            {...($26 !== undefined ? {"on:focus": $26} : {})}
            {...($27 !== undefined ? {"on:blur": $27} : {})}
            {...($28 !== undefined ? {"on:input": $28} : {})}
            {...($29 !== undefined ? {"on:change": $29} : {})}
            {...($30 !== undefined ? {"on:submit": $30} : {})}
            {...($31 !== undefined ? {"on:scroll": $31} : {})}
            {...($32 !== undefined ? {"on:wheel": $32} : {})}
            {...($33 !== undefined ? {"on:touchstart": $33} : {})}
            {...($34 !== undefined ? {"on:touchmove": $34} : {})}
            {...($35 !== undefined ? {"on:touchend": $35} : {})}
            {...($36 !== undefined ? {"on:touchcancel": $36} : {})}
            {...($37 !== undefined ? {"on:pointerdown": $37} : {})}
            {...($38 !== undefined ? {"on:pointerup": $38} : {})}
            {...($39 !== undefined ? {"on:pointermove": $39} : {})}
            {...($40 !== undefined ? {"on:pointerenter": $40} : {})}
            {...($41 !== undefined ? {"on:pointerleave": $41} : {})}
            {...($42 !== undefined ? {"on:pointercancel": $42} : {})}
            {...($43 !== undefined ? {class: $43} : {})}
            {...($44 !== undefined ? {style: $44} : {})}
            {...($45 !== undefined ? {slot: $45} : {})}
            {...($46 !== undefined ? {id: $46} : {})}
            {...($47 !== undefined ? {title: $47} : {})}
            {...($48 !== undefined ? {lang: $48} : {})}
            {...($49 !== undefined ? {dir: $49} : {})}
            {...($50 !== undefined ? {hidden: $50} : {})}
            {...($51 !== undefined ? {tabindex: $51} : {})}
            {...($52 !== undefined ? {accesskey: $52} : {})}
            {...($53 !== undefined ? {contenteditable: $53} : {})}
            {...($54 !== undefined ? {draggable: $54} : {})}
            {...($55 !== undefined ? {spellcheck: $55} : {})}
            {...($56 !== undefined ? {translate: $56} : {})}
            {...($57 !== undefined ? {role: $57} : {})}
            {...($58 !== undefined ? {"aria-label": $58} : {})}
            {...($59 !== undefined ? {"aria-describedby": $59} : {})}
            {...($60 !== undefined ? {"aria-hidden": $60} : {})}
            {...($61 !== undefined ? {"aria-live": $61} : {})}
            {...($62 !== undefined ? {"aria-atomic": $62} : {})}
            {...($63 !== undefined ? {"aria-relevant": $63} : {})}
            {...($64 !== undefined ? {"aria-busy": $64} : {})}
            {...($65 !== undefined ? {classList: $65} : {})}
            {...$68}
            {...$69}
            {...$70}
            {...($71 !== undefined ? {classList: $71} : {})}
            ref={$66}
        >{$67}</textarea>;
    })()"""
        )

    /// <summary>Table footer group</summary>
    static member tfoot (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <tfoot
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</tfoot>;
    })()"""
        )

    /// <summary>Table header cell</summary>
    static member th (
            ?colspan: int,
            ?rowspan: int,
            ?scope: string,
            ?abbr: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (colspan, rowspan, scope, abbr, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <th
            {...($0 !== undefined ? {"colspan": $0} : {})}
            {...($1 !== undefined ? {"rowspan": $1} : {})}
            {...($2 !== undefined ? {"scope": $2} : {})}
            {...($3 !== undefined ? {"abbr": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...($38 !== undefined ? {title: $38} : {})}
            {...($39 !== undefined ? {lang: $39} : {})}
            {...($40 !== undefined ? {dir: $40} : {})}
            {...($41 !== undefined ? {hidden: $41} : {})}
            {...($42 !== undefined ? {tabindex: $42} : {})}
            {...($43 !== undefined ? {accesskey: $43} : {})}
            {...($44 !== undefined ? {contenteditable: $44} : {})}
            {...($45 !== undefined ? {draggable: $45} : {})}
            {...($46 !== undefined ? {spellcheck: $46} : {})}
            {...($47 !== undefined ? {translate: $47} : {})}
            {...($48 !== undefined ? {role: $48} : {})}
            {...($49 !== undefined ? {"aria-label": $49} : {})}
            {...($50 !== undefined ? {"aria-describedby": $50} : {})}
            {...($51 !== undefined ? {"aria-hidden": $51} : {})}
            {...($52 !== undefined ? {"aria-live": $52} : {})}
            {...($53 !== undefined ? {"aria-atomic": $53} : {})}
            {...($54 !== undefined ? {"aria-relevant": $54} : {})}
            {...($55 !== undefined ? {"aria-busy": $55} : {})}
            {...($56 !== undefined ? {classList: $56} : {})}
            {...$59}
            {...$60}
            {...$61}
            {...($62 !== undefined ? {classList: $62} : {})}
            ref={$57}
        >{$58}</th>;
    })()"""
        )

    /// <summary>Table header group</summary>
    static member thead (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <thead
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</thead>;
    })()"""
        )

    /// <summary>Machine-readable time or date</summary>
    static member time (
            ?datetime: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (datetime, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <time
            {...($0 !== undefined ? {"datetime": $0} : {})}
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...($35 !== undefined ? {title: $35} : {})}
            {...($36 !== undefined ? {lang: $36} : {})}
            {...($37 !== undefined ? {dir: $37} : {})}
            {...($38 !== undefined ? {hidden: $38} : {})}
            {...($39 !== undefined ? {tabindex: $39} : {})}
            {...($40 !== undefined ? {accesskey: $40} : {})}
            {...($41 !== undefined ? {contenteditable: $41} : {})}
            {...($42 !== undefined ? {draggable: $42} : {})}
            {...($43 !== undefined ? {spellcheck: $43} : {})}
            {...($44 !== undefined ? {translate: $44} : {})}
            {...($45 !== undefined ? {role: $45} : {})}
            {...($46 !== undefined ? {"aria-label": $46} : {})}
            {...($47 !== undefined ? {"aria-describedby": $47} : {})}
            {...($48 !== undefined ? {"aria-hidden": $48} : {})}
            {...($49 !== undefined ? {"aria-live": $49} : {})}
            {...($50 !== undefined ? {"aria-atomic": $50} : {})}
            {...($51 !== undefined ? {"aria-relevant": $51} : {})}
            {...($52 !== undefined ? {"aria-busy": $52} : {})}
            {...($53 !== undefined ? {classList: $53} : {})}
            {...$56}
            {...$57}
            {...$58}
            {...($59 !== undefined ? {classList: $59} : {})}
            ref={$54}
        >{$55}</time>;
    })()"""
        )

    /// <summary>Table row</summary>
    static member tr (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <tr
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</tr>;
    })()"""
        )

    /// <summary>Unordered list</summary>
    static member ul (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ul
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...($34 !== undefined ? {title: $34} : {})}
            {...($35 !== undefined ? {lang: $35} : {})}
            {...($36 !== undefined ? {dir: $36} : {})}
            {...($37 !== undefined ? {hidden: $37} : {})}
            {...($38 !== undefined ? {tabindex: $38} : {})}
            {...($39 !== undefined ? {accesskey: $39} : {})}
            {...($40 !== undefined ? {contenteditable: $40} : {})}
            {...($41 !== undefined ? {draggable: $41} : {})}
            {...($42 !== undefined ? {spellcheck: $42} : {})}
            {...($43 !== undefined ? {translate: $43} : {})}
            {...($44 !== undefined ? {role: $44} : {})}
            {...($45 !== undefined ? {"aria-label": $45} : {})}
            {...($46 !== undefined ? {"aria-describedby": $46} : {})}
            {...($47 !== undefined ? {"aria-hidden": $47} : {})}
            {...($48 !== undefined ? {"aria-live": $48} : {})}
            {...($49 !== undefined ? {"aria-atomic": $49} : {})}
            {...($50 !== undefined ? {"aria-relevant": $50} : {})}
            {...($51 !== undefined ? {"aria-busy": $51} : {})}
            {...($52 !== undefined ? {classList: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</ul>;
    })()"""
        )

    /// <summary>Embeds video content</summary>
    static member video (
            ?src: string,
            ?controls: bool,
            ?autoplay: bool,
            ?loop: bool,
            ?muted: bool,
            ?preload: string,
            ?poster: string,
            ?width: string,
            ?height: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?title: string,
            ?lang: string,
            ?dir: string,
            ?hidden: bool,
            ?tabindex: int,
            ?accesskey: string,
            ?contenteditable: bool,
            ?draggable: bool,
            ?spellcheck: bool,
            ?translate: bool,
            ?role: string,
            ?ariaLabel: string,
            ?ariaDescribedBy: string,
            ?ariaHidden: bool,
            ?ariaLive: string,
            ?ariaAtomic: bool,
            ?ariaRelevant: string,
            ?ariaBusy: bool,
            ?classList: obj,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (src, controls, autoplay, loop, muted, preload, poster, width, height, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, title, lang, dir, hidden, tabindex, accesskey, contenteditable, draggable, spellcheck, translate, role, ariaLabel, ariaDescribedBy, ariaHidden, ariaLive, ariaAtomic, ariaRelevant, ariaBusy, classList, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <video
            {...($0 !== undefined ? {"src": $0} : {})}
            {...($1 !== undefined ? {"controls": $1} : {})}
            {...($2 !== undefined ? {"autoplay": $2} : {})}
            {...($3 !== undefined ? {"loop": $3} : {})}
            {...($4 !== undefined ? {"muted": $4} : {})}
            {...($5 !== undefined ? {"preload": $5} : {})}
            {...($6 !== undefined ? {"poster": $6} : {})}
            {...($7 !== undefined ? {"width": $7} : {})}
            {...($8 !== undefined ? {"height": $8} : {})}
            {...($9 !== undefined ? {"on:click": $9} : {})}
            {...($10 !== undefined ? {"on:dblclick": $10} : {})}
            {...($11 !== undefined ? {"on:mousedown": $11} : {})}
            {...($12 !== undefined ? {"on:mouseup": $12} : {})}
            {...($13 !== undefined ? {"on:mouseenter": $13} : {})}
            {...($14 !== undefined ? {"on:mouseleave": $14} : {})}
            {...($15 !== undefined ? {"on:mousemove": $15} : {})}
            {...($16 !== undefined ? {"on:mouseover": $16} : {})}
            {...($17 !== undefined ? {"on:mouseout": $17} : {})}
            {...($18 !== undefined ? {"on:contextmenu": $18} : {})}
            {...($19 !== undefined ? {"on:keydown": $19} : {})}
            {...($20 !== undefined ? {"on:keyup": $20} : {})}
            {...($21 !== undefined ? {"on:keypress": $21} : {})}
            {...($22 !== undefined ? {"on:focus": $22} : {})}
            {...($23 !== undefined ? {"on:blur": $23} : {})}
            {...($24 !== undefined ? {"on:input": $24} : {})}
            {...($25 !== undefined ? {"on:change": $25} : {})}
            {...($26 !== undefined ? {"on:submit": $26} : {})}
            {...($27 !== undefined ? {"on:scroll": $27} : {})}
            {...($28 !== undefined ? {"on:wheel": $28} : {})}
            {...($29 !== undefined ? {"on:touchstart": $29} : {})}
            {...($30 !== undefined ? {"on:touchmove": $30} : {})}
            {...($31 !== undefined ? {"on:touchend": $31} : {})}
            {...($32 !== undefined ? {"on:touchcancel": $32} : {})}
            {...($33 !== undefined ? {"on:pointerdown": $33} : {})}
            {...($34 !== undefined ? {"on:pointerup": $34} : {})}
            {...($35 !== undefined ? {"on:pointermove": $35} : {})}
            {...($36 !== undefined ? {"on:pointerenter": $36} : {})}
            {...($37 !== undefined ? {"on:pointerleave": $37} : {})}
            {...($38 !== undefined ? {"on:pointercancel": $38} : {})}
            {...($39 !== undefined ? {class: $39} : {})}
            {...($40 !== undefined ? {style: $40} : {})}
            {...($41 !== undefined ? {slot: $41} : {})}
            {...($42 !== undefined ? {id: $42} : {})}
            {...($43 !== undefined ? {title: $43} : {})}
            {...($44 !== undefined ? {lang: $44} : {})}
            {...($45 !== undefined ? {dir: $45} : {})}
            {...($46 !== undefined ? {hidden: $46} : {})}
            {...($47 !== undefined ? {tabindex: $47} : {})}
            {...($48 !== undefined ? {accesskey: $48} : {})}
            {...($49 !== undefined ? {contenteditable: $49} : {})}
            {...($50 !== undefined ? {draggable: $50} : {})}
            {...($51 !== undefined ? {spellcheck: $51} : {})}
            {...($52 !== undefined ? {translate: $52} : {})}
            {...($53 !== undefined ? {role: $53} : {})}
            {...($54 !== undefined ? {"aria-label": $54} : {})}
            {...($55 !== undefined ? {"aria-describedby": $55} : {})}
            {...($56 !== undefined ? {"aria-hidden": $56} : {})}
            {...($57 !== undefined ? {"aria-live": $57} : {})}
            {...($58 !== undefined ? {"aria-atomic": $58} : {})}
            {...($59 !== undefined ? {"aria-relevant": $59} : {})}
            {...($60 !== undefined ? {"aria-busy": $60} : {})}
            {...($61 !== undefined ? {classList: $61} : {})}
            {...$64}
            {...$65}
            {...$66}
            {...($67 !== undefined ? {classList: $67} : {})}
            ref={$62}
        >{$63}</video>;
    })()"""
        )


// ============================================================================
// MODULE-LEVEL BINDINGS - Direct access without Html. prefix
// ============================================================================

[<AutoOpen>]
module HtmlElements =
    let a = Html.a
    let abbr = Html.abbr
    let article = Html.article
    let aside = Html.aside
    let audio = Html.audio
    let blockquote = Html.blockquote
    let br = Html.br
    let button = Html.button
    let canvas = Html.canvas
    let code = Html.code
    let dd = Html.dd
    let details = Html.details
    let dialog = Html.dialog
    let div = Html.div
    let dl = Html.dl
    let dt = Html.dt
    let em = Html.em
    let fieldset = Html.fieldset
    let figcaption = Html.figcaption
    let figure = Html.figure
    let footer = Html.footer
    let form = Html.form
    let h1 = Html.h1
    let h2 = Html.h2
    let h3 = Html.h3
    let h4 = Html.h4
    let h5 = Html.h5
    let h6 = Html.h6
    let header = Html.header
    let hr = Html.hr
    let iframe = Html.iframe
    let img = Html.img
    let input = Html.input
    let label = Html.label
    let legend = Html.legend
    let li = Html.li
    let main = Html.main
    let mark = Html.mark
    let meter = Html.meter
    let nav = Html.nav
    let ol = Html.ol
    let option = Html.option
    let p = Html.p
    let pre = Html.pre
    let progress = Html.progress
    let section = Html.section
    let select = Html.select
    let small = Html.small
    let span = Html.span
    let strong = Html.strong
    let summary = Html.summary
    let svg = Html.svg
    let table = Html.table
    let tbody = Html.tbody
    let td = Html.td
    let textarea = Html.textarea
    let tfoot = Html.tfoot
    let th = Html.th
    let thead = Html.thead
    let time = Html.time
    let tr = Html.tr
    let ul = Html.ul
    let video = Html.video
