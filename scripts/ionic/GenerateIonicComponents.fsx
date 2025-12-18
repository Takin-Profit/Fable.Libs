#!/usr/bin/env dotnet fsi
// GenerateComponentsFull.fsx - Generate function-based Ion module
// Produces: src/Ion.g.fs with static methods using ElementBuilder pattern
// Run with: dotnet fsi scripts/GenerateComponentsFull.fsx

#r "nuget: System.Text.Json"

open System
open System.IO
open System.Text.Json

let nl = Environment.NewLine

// ============================================================================
// JSON TYPES
// ============================================================================

type PropInfo =
    { name: string
      type_: string
      description: string
      default_: string option
      required: bool
      attribute: string option }

type EventInfo =
    { name: string
      detail: string
      description: string }

type MethodParam =
    { name: string
      type_: string
      description: string }

type MethodInfo =
    { name: string
      signature: string
      description: string
      parameters: MethodParam array
      returns: string }

type SlotInfo = { name: string; description: string }

type CssVarInfo = { name: string; description: string }

type ComponentAPI =
    { tag: string
      description: string
      props: PropInfo array
      events: EventInfo array
      methods: MethodInfo array
      slots: SlotInfo array
      cssVars: CssVarInfo array }

// ============================================================================
// F# NAME HELPERS
// ============================================================================

let toPascalCase (s: string) =
    s.Split([| '-'; '_' |], StringSplitOptions.RemoveEmptyEntries)
    |> Array.map (fun part ->
        if part.Length > 0 then
            Char.ToUpperInvariant(part.[0]).ToString() + part.Substring(1)
        else
            part)
    |> String.concat ""

let toCamelCase (s: string) =
    let pascal = toPascalCase s

    if pascal.Length > 0 then
        Char.ToLowerInvariant(pascal.[0]).ToString() + pascal.Substring(1)
    else
        pascal

let fsharpKeywords =
    Set.ofList
        [ "type"; "class"; "module"; "open"; "let"; "in"; "for"; "while"; "do"; "done"
          "if"; "then"; "else"; "elif"; "match"; "with"; "function"; "fun"; "try"
          "finally"; "raise"; "exception"; "val"; "mutable"; "override"; "abstract"
          "virtual"; "default"; "static"; "member"; "interface"; "inherit"; "base"
          "as"; "when"; "true"; "false"; "null"; "and"; "or"; "not"; "of"; "rec"
          "use"; "yield"; "return"; "to"; "downto"; "begin"; "end"; "new"; "lazy"
          "assert"; "upcast"; "downcast"; "namespace"; "extern"; "void"; "public"
          "private"; "internal"; "global"; "fixed"; "component"; "class'" ]

/// Rename certain props to avoid F# reserved words or improve ergonomics
let renameParam (name: string) : string =
    match name with
    | "checked" -> "isChecked"  // Avoid F# reserved word
    | "type" -> "type'"         // Avoid F# reserved word  
    | "open" -> "isOpen"        // Avoid F# reserved word
    | "default" -> "defaultValue" // Avoid F# reserved word
    | _ -> name

let escapeParamName (name: string) =
    let renamed = renameParam name
    let camel = toCamelCase renamed
    if fsharpKeywords.Contains camel then
        sprintf "``%s``" camel
    else
        camel

// ============================================================================
// TYPE MAPPING - Updated for StringEnum types
// ============================================================================

/// Map TypeScript type to F# type for function parameters
let rec mapType (tsType: string) (propName: string) : string =
    let t = tsType.Trim()

    // Boolean types
    if t = "boolean" || t.StartsWith("boolean") then
        "bool"
    // Number types - use int for integer-like props, float otherwise
    elif t = "number" || t.StartsWith("number") then
        if propName.EndsWith("Count") || propName.EndsWith("Index") || propName = "length" then
            "int"
        else
            "float"
    // Color type - check propName first since color types can be complex union types
    elif propName = "color" then
        "IonColor"
    // Mode type
    elif t = "\"ios\" | \"md\"" || t.Contains("\"ios\"") && t.Contains("\"md\"") then
        "IonMode"
    // RouterDirection
    elif propName = "routerDirection" then
        "RouterDirection"
    // Fill type
    elif propName = "fill" && (t.Contains("clear") || t.Contains("solid")) then
        "ButtonFill"
    // Size type
    elif propName = "size" && (t.Contains("small") || t.Contains("large")) then
        "IonSize"
    // Expand type
    elif propName = "expand" && (t.Contains("block") || t.Contains("full")) then
        "ButtonExpand"
    // Shape type
    elif propName = "shape" && t.Contains("round") then
        "ButtonShape"
    // Handle behavior
    elif propName = "handleBehavior" && (t.Contains("cycle") || t.Contains("none")) then
        "HandleBehavior"
    // Label placement (for ion-label position prop and other labelPlacement props)
    elif propName = "labelPlacement" then
        "LabelPlacement"
    elif propName = "position" && (t.Contains("fixed") || t.Contains("floating") || t.Contains("stacked")) then
        "LabelPlacement"
    // Input type
    elif propName = "type" && t.Contains("text") && t.Contains("email") then
        "TextFieldType"
    // Spinner
    elif propName = "spinner" || propName = "name" && t.Contains("bubbles") then
        "SpinnerName"
    // Toast position
    elif propName = "position" && t.Contains("top") && t.Contains("bottom") then
        "ToastPosition"
    // Fab position vertical
    elif propName = "vertical" && (t.Contains("top") || t.Contains("bottom") || t.Contains("center")) then
        "VerticalPosition"
    // Fab position horizontal
    elif propName = "horizontal" && (t.Contains("start") || t.Contains("end") || t.Contains("center")) then
        "HorizontalPosition"
    // Toast layout
    elif propName = "layout" && t.Contains("stacked") then
        "ToastLayout"
    // Segment layout
    elif propName = "layout" && t.Contains("icon-top") then
        "SegmentButtonLayout"
    // Tab button layout
    elif propName = "layout" && t.Contains("icon-start") then
        "TabButtonLayout"
    // Select interface
    elif propName = "interface" && t.Contains("alert") then
        "SelectInterface"
    // Popover size
    elif propName = "size" && t.Contains("cover") && t.Contains("auto") then
        "PopoverSize"
    // Trigger action
    elif propName = "triggerAction" then
        "TriggerAction"
    // Position side
    elif propName = "side" && (t.Contains("start") || t.Contains("end") || t.Contains("top")) then
        "PositionSide"
    // Position align
    elif propName = "alignment" || propName = "align" then
        "PositionAlign"
    // Lines type
    elif propName = "lines" && (t.Contains("full") || t.Contains("inset") || t.Contains("none")) then
        "ItemLines"
    // Datetime presentation
    elif propName = "presentation" && t.Contains("date") then
        "DatetimePresentation"
    // Autocomplete
    elif propName = "autocomplete" then
        "AutocompleteType"
    // Breakpoints array
    elif t = "number[] | undefined" || t = "number[]" then
        "float array"
    // Animation builder (function type)
    elif t.Contains("Animation") || t.Contains("=>") then
        "obj"
    // HTMLElement
    elif t.Contains("HTMLElement") then
        "Browser.Types.HTMLElement"
    // Generic object types
    elif t.Contains("{ [key:") || t.Contains("{") then
        "obj"
    // Undefined union - extract base type
    elif t.EndsWith(" | undefined") then
        mapType (t.Replace(" | undefined", "")) propName
    // String or unknown
    else
        "string"

/// Map event detail type to F# type
let mapEventDetailType (detail: string) : string =
    match detail with
    | "void" -> "unit"
    | "OverlayEventDetail<any>" -> "OverlayEventDetail<obj>"
    | "OverlayEventDetail" -> "OverlayEventDetail<obj>"
    | d when d.StartsWith("OverlayEventDetail<") -> d.Replace("<any>", "<obj>")
    | "ModalBreakpointChangeEventDetail" -> "ModalBreakpointChangeEventDetail"
    | "CheckboxChangeEventDetail" -> "CheckboxChangeEventDetail"
    | "InputChangeEventDetail" -> "InputChangeEventDetail"
    | "InputInputEventDetail" -> "InputInputEventDetail"
    | "ToggleChangeEventDetail" -> "ToggleChangeEventDetail"
    | "RadioGroupChangeEventDetail" -> "RadioGroupChangeEventDetail"
    | "RangeChangeEventDetail" -> "RangeChangeEventDetail"
    | "RangeKnobMoveStartEventDetail" -> "RangeKnobMoveStartEventDetail"
    | "RangeKnobMoveEndEventDetail" -> "RangeKnobMoveEndEventDetail"
    | "SearchbarChangeEventDetail" -> "SearchbarChangeEventDetail"
    | "SearchbarInputEventDetail" -> "SearchbarInputEventDetail"
    | "SegmentChangeEventDetail" -> "SegmentChangeEventDetail"
    | "SelectChangeEventDetail" -> "SelectChangeEventDetail<obj>"
    | "TextareaChangeEventDetail" -> "TextareaChangeEventDetail"
    | "TextareaInputEventDetail" -> "TextareaInputEventDetail"
    | "DatetimeChangeEventDetail" -> "DatetimeChangeEventDetail"
    | "AccordionGroupChangeEventDetail" -> "AccordionGroupChangeEventDetail"
    | "RefresherEventDetail" -> "RefresherEventDetail"
    | "ItemReorderEventDetail" -> "ItemReorderEventDetail"
    | "ScrollDetail" -> "ScrollEventDetail"
    | "BreadcrumbCollapsedClickEventDetail" -> "BreadcrumbCollapsedClickEventDetail"
    | "TabBarChangedEventDetail" -> "TabBarChangedEventDetail"
    | "TabButtonClickEventDetail" -> "TabButtonClickEventDetail"
    | "MenuChangeEventDetail" -> "MenuChangeEventDetail"
    | "MenuCloseEventDetail" -> "MenuChangeEventDetail"
    | "PickerChangeEventDetail" -> "PickerChangeEventDetail"
    | "PickerColumnChangeEventDetail" -> "PickerColumnChangeEventDetail"
    | "RouterEventDetail" -> "RouterEventDetail"
    | "SegmentViewScrollEvent" -> "SegmentViewScrollEvent"
    | "InputOtpChangeEventDetail" -> "InputOtpChangeEventDetail"
    | "InputOtpCompleteEventDetail" -> "InputOtpCompleteEventDetail"
    | "InputOtpInputEventDetail" -> "InputOtpInputEventDetail"
    | "ReorderMoveEventDetail" -> "ReorderMoveEventDetail"
    | "ReorderEndEventDetail" -> "ReorderEndEventDetail"
    | "FocusEvent" -> "Browser.Types.FocusEvent"
    | _ -> "obj"

// ============================================================================
// CODE GENERATION - Function-based pattern
// ============================================================================

/// Generate method name from tag (ion-button -> button)
let tagToMethodName (tag: string) : string =
    let withoutIon =
        if tag.StartsWith("ion-") then tag.Substring(4)
        else tag
    toCamelCase withoutIon

/// Generate define function name from tag
let tagToDefineName (tag: string) : string =
    "define" + toPascalCase tag

/// Generate parameter list for a component
let generateParams (api: ComponentAPI) : string =
    let props =
        api.props
        |> Array.filter (fun p ->
            // Skip internal/deprecated props
            not (p.name.StartsWith("_")) &&
            not (p.description.Contains("deprecated")))
        |> Array.map (fun p ->
            let paramName = escapeParamName p.name
            let fsharpType = mapType p.type_ p.name
            sprintf "?%s: %s" paramName fsharpType)

    let events =
        api.events
        |> Array.map (fun e ->
            let paramName = "on" + toPascalCase e.name
            let detailType = mapEventDetailType e.detail
            let handlerType =
                if detailType = "unit" then
                    "Browser.Types.Event -> unit"
                else
                    sprintf "CustomEvent<%s> -> unit" detailType
            sprintf "?%s: %s" paramName handlerType)

    // Add standard DOM events (available on all elements)
    let standardDomEvents = [|
        "?onClick: Browser.Types.MouseEvent -> unit"
        "?onDblClick: Browser.Types.MouseEvent -> unit"
        "?onMouseDown: Browser.Types.MouseEvent -> unit"
        "?onMouseUp: Browser.Types.MouseEvent -> unit"
        "?onMouseEnter: Browser.Types.MouseEvent -> unit"
        "?onMouseLeave: Browser.Types.MouseEvent -> unit"
        "?onMouseMove: Browser.Types.MouseEvent -> unit"
        "?onMouseOver: Browser.Types.MouseEvent -> unit"
        "?onMouseOut: Browser.Types.MouseEvent -> unit"
        "?onContextMenu: Browser.Types.MouseEvent -> unit"
        "?onKeyDown: Browser.Types.KeyboardEvent -> unit"
        "?onKeyUp: Browser.Types.KeyboardEvent -> unit"
        "?onKeyPress: Browser.Types.KeyboardEvent -> unit"
        "?onFocus: Browser.Types.FocusEvent -> unit"
        "?onBlur: Browser.Types.FocusEvent -> unit"
        "?onInput: Browser.Types.Event -> unit"
        "?onChange: Browser.Types.Event -> unit"
        "?onSubmit: Browser.Types.Event -> unit"
        "?onScroll: Browser.Types.UIEvent -> unit"
        "?onWheel: Browser.Types.WheelEvent -> unit"
        "?onTouchStart: Browser.Types.TouchEvent -> unit"
        "?onTouchMove: Browser.Types.TouchEvent -> unit"
        "?onTouchEnd: Browser.Types.TouchEvent -> unit"
        "?onTouchCancel: Browser.Types.TouchEvent -> unit"
        "?onPointerDown: Browser.Types.PointerEvent -> unit"
        "?onPointerUp: Browser.Types.PointerEvent -> unit"
        "?onPointerMove: Browser.Types.PointerEvent -> unit"
        "?onPointerEnter: Browser.Types.PointerEvent -> unit"
        "?onPointerLeave: Browser.Types.PointerEvent -> unit"
        "?onPointerCancel: Browser.Types.PointerEvent -> unit"
    |]

    // Add universal HTML attributes (common to all elements)
    let universalAttrs = [|
        "?class': string"  // class is keyword, use class'
        "?style: string"
        "?slot: string"
        "?id: string"
    |]

    // Note: Solid-specific JSX attributes (use:, attr:, bool:, classList, @once)
    // are handled via ElementBuilder custom operations, not as function parameters.
    // Users can use: use' "directiveName" value, attr' "name" value, etc.

    // Add ref parameter
    let refParam = [| "?ref': Browser.Types.Element -> unit" |]

    let allParams = Array.concat [| props; events; standardDomEvents; universalAttrs; refParam |]

    if allParams.Length = 0 then
        "()"
    else
        // Format with line breaks for readability when > 3 params
        if allParams.Length <= 3 then
            "(" + String.Join(", ", allParams) + ")"
        else
            let indent = "            "
            sprintf "(\n%s%s\n        )" indent (String.Join(",\n" + indent, allParams))

/// Escape XML special characters for doc comments
let escapeXml (s: string) =
    s.Replace("&", "&amp;")
     .Replace("<", "&lt;")
     .Replace(">", "&gt;")
     .Replace("\"", "&quot;")

/// Generate CSS custom properties documentation
let generateCssVarsDoc (cssVars: CssVarInfo array) : string =
    if cssVars.Length = 0 then ""
    else
        let sb = System.Text.StringBuilder()
        sb.AppendLine("    /// <remarks>") |> ignore
        sb.AppendLine("    /// CSS Custom Properties:") |> ignore
        // Limit to first 10 for readability
        let varsToShow = if cssVars.Length > 10 then Array.take 10 cssVars else cssVars
        for v in varsToShow do
            let desc = escapeXml v.description
            sb.AppendLine(sprintf "    /// <para>%s - %s</para>" v.name desc) |> ignore
        if cssVars.Length > 10 then
            sb.AppendLine(sprintf "    /// <para>... and %d more CSS properties</para>" (cssVars.Length - 10)) |> ignore
        sb.AppendLine("    /// </remarks>") |> ignore
        sb.ToString()

/// Generate conditional spread entries for props
let generatePropSpreads (api: ComponentAPI) : string array =
    api.props
    |> Array.filter (fun p ->
        not (p.name.StartsWith("_")) &&
        not (p.description.Contains("deprecated")))
    |> Array.mapi (fun i p ->
        let paramIndex = i
        // No /*@once*/ here - user may pass reactive values
        sprintf "{...($%d !== undefined ? {\"prop:%s\": $%d} : {})}" paramIndex p.name paramIndex)

/// Generate conditional spread entries for Ionic events
let generateIonEventSpreads (api: ComponentAPI) (startIndex: int) : string array =
    api.events
    |> Array.mapi (fun i e ->
        let paramIndex = startIndex + i
        sprintf "{...($%d !== undefined ? {\"on:%s\": $%d} : {})}" paramIndex e.name paramIndex)

/// Generate conditional spread entries for DOM events
/// Uses "on:eventname" format for SolidJS custom element event binding
let generateDomEventSpreads (startIndex: int) : string array =
    // Map F# param names to lowercase event names for on: prefix
    let domEvents = [|
        ("onClick", "click"); ("onDblClick", "dblclick"); ("onMouseDown", "mousedown")
        ("onMouseUp", "mouseup"); ("onMouseEnter", "mouseenter"); ("onMouseLeave", "mouseleave")
        ("onMouseMove", "mousemove"); ("onMouseOver", "mouseover"); ("onMouseOut", "mouseout")
        ("onContextMenu", "contextmenu"); ("onKeyDown", "keydown"); ("onKeyUp", "keyup")
        ("onKeyPress", "keypress"); ("onFocus", "focus"); ("onBlur", "blur")
        ("onInput", "input"); ("onChange", "change"); ("onSubmit", "submit")
        ("onScroll", "scroll"); ("onWheel", "wheel"); ("onTouchStart", "touchstart")
        ("onTouchMove", "touchmove"); ("onTouchEnd", "touchend"); ("onTouchCancel", "touchcancel")
        ("onPointerDown", "pointerdown"); ("onPointerUp", "pointerup"); ("onPointerMove", "pointermove")
        ("onPointerEnter", "pointerenter"); ("onPointerLeave", "pointerleave"); ("onPointerCancel", "pointercancel")
    |]
    domEvents
    |> Array.mapi (fun i (_, eventName) ->
        let paramIndex = startIndex + i
        sprintf "{...($%d !== undefined ? {\"on:%s\": $%d} : {})}" paramIndex eventName paramIndex)

/// Generate conditional spread entries for attributes
let generateAttrSpreads (startIndex: int) : string array =
    [|
        sprintf "{...($%d !== undefined ? {class: $%d} : {})}" startIndex startIndex
        sprintf "{...($%d !== undefined ? {style: $%d} : {})}" (startIndex + 1) (startIndex + 1)
        sprintf "{...($%d !== undefined ? {slot: $%d} : {})}" (startIndex + 2) (startIndex + 2)
        sprintf "{...($%d !== undefined ? {id: $%d} : {})}" (startIndex + 3) (startIndex + 3)
    |]

/// Count non-deprecated props
let countProps (api: ComponentAPI) : int =
    api.props
    |> Array.filter (fun p ->
        not (p.name.StartsWith("_")) &&
        not (p.description.Contains("deprecated")))
    |> Array.length

/// Generate the Emit template string for JSX with conditional spreads
let generateEmitTemplate (api: ComponentAPI) : string =
    let tag = api.tag
    let propCount = countProps api
    let ionEventCount = api.events.Length
    let domEventCount = 30 // Fixed number of DOM events
    let attrCount = 4 // class, style, slot, id
    
    // Calculate parameter indices for function params
    let ionEventStart = propCount
    let domEventStart = ionEventStart + ionEventCount
    let attrStart = domEventStart + domEventCount
    let refIndex = attrStart + attrCount
    
    // After ref, we have state-derived params:
    // childrenIndex, directivesIndex, forcedAttrsIndex, boolAttrsIndex, classListIndex
    let childrenIndex = refIndex + 1
    let directivesIndex = childrenIndex + 1
    let forcedAttrsIndex = directivesIndex + 1
    let boolAttrsIndex = forcedAttrsIndex + 1
    let classListIndex = boolAttrsIndex + 1
    
    // Generate all spreads for function params
    let propSpreads = generatePropSpreads api
    let ionEventSpreads = generateIonEventSpreads api ionEventStart
    let domEventSpreads = generateDomEventSpreads domEventStart
    let attrSpreads = generateAttrSpreads attrStart
    
    // Add spreads for Solid-specific attributes from BuilderState
    let solidSpreads = [|
        // Spread directives object (use:name)
        sprintf "{...$%d}" directivesIndex
        // Spread forced attrs object (attr:name)
        sprintf "{...$%d}" forcedAttrsIndex
        // Spread bool attrs object (bool:name)
        sprintf "{...$%d}" boolAttrsIndex
        // classList if present
        sprintf "{...($%d !== undefined ? {classList: $%d} : {})}" classListIndex classListIndex
    |]
    
    let allSpreads = Array.concat [| propSpreads; ionEventSpreads; domEventSpreads; attrSpreads; solidSpreads |]
    
    // Build JSX template
    let spreadsStr = 
        if allSpreads.Length > 0 then
            "\n            " + String.Join("\n            ", allSpreads)
        else
            ""
    
    sprintf "<%s%s\n            ref={$%d}\n        >{$%d}</%s>" tag spreadsStr refIndex childrenIndex tag

/// Generate parameter tuple for Emit call
let generateEmitParams (api: ComponentAPI) : string =
    let props =
        api.props
        |> Array.filter (fun p ->
            not (p.name.StartsWith("_")) &&
            not (p.description.Contains("deprecated")))
        |> Array.map (fun p -> escapeParamName p.name)
    
    let ionEvents =
        api.events
        |> Array.map (fun e -> "on" + toPascalCase e.name)
    
    let domEvents = [|
        "onClick"; "onDblClick"; "onMouseDown"; "onMouseUp"; "onMouseEnter"
        "onMouseLeave"; "onMouseMove"; "onMouseOver"; "onMouseOut"; "onContextMenu"
        "onKeyDown"; "onKeyUp"; "onKeyPress"; "onFocus"; "onBlur"
        "onInput"; "onChange"; "onSubmit"; "onScroll"; "onWheel"
        "onTouchStart"; "onTouchMove"; "onTouchEnd"; "onTouchCancel"
        "onPointerDown"; "onPointerUp"; "onPointerMove"; "onPointerEnter"
        "onPointerLeave"; "onPointerCancel"
    |]
    
    let attrs = [| "class'"; "style"; "slot"; "id" |]
    let refParam = [| "ref'" |]
    
    // State-derived params: children, directives obj, forced attrs obj, bool attrs obj, classList
    let stateParams = [| "c"; "directivesObj"; "forcedAttrsObj"; "boolAttrsObj"; "classListObj" |]
    
    let allParams = Array.concat [| props; ionEvents; domEvents; attrs; refParam; stateParams |]
    String.Join(", ", allParams)

/// Generate the component function body with Emit-based JSX
let generateComponent (api: ComponentAPI) : string =
    let methodName = tagToMethodName api.tag
    let defineName = tagToDefineName api.tag
    let paramList = generateParams api

    // Truncate description
    let desc =
        let d = api.description.Replace("\n", " ").Replace("\r", "")
        if d.Length > 80 then d.Substring(0, 77) + "..." else d

    // Generate CSS vars doc
    let cssVarsDoc = generateCssVarsDoc api.cssVars
    
    // Generate Emit template and params
    let emitTemplate = generateEmitTemplate api
    let emitParams = generateEmitParams api

    // Build the method string
    let sb = System.Text.StringBuilder()
    sb.AppendLine(sprintf "    /// <summary>%s</summary>" (escapeXml desc)) |> ignore
    if cssVarsDoc.Length > 0 then
        sb.Append(cssVarsDoc) |> ignore
    sb.AppendLine(sprintf "    static member %s %s =" methodName paramList) |> ignore
    sb.AppendLine(sprintf "        %s()" defineName) |> ignore
    sb.AppendLine("        ElementBuilder(fun state ->") |> ignore
    sb.AppendLine("            let c = frag state.Children") |> ignore
    sb.AppendLine("            let directivesObj = directivesToObj state.Directives") |> ignore
    sb.AppendLine("            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs") |> ignore
    sb.AppendLine("            let boolAttrsObj = boolAttrsToObj state.BoolAttrs") |> ignore
    sb.AppendLine("            let classListObj = state.ClassList") |> ignore
    // Use Emit attribute with conditional spreads - produces valid JSX
    sb.AppendLine(sprintf "            emitJsExpr (%s) \"\"\"(() => {" emitParams) |> ignore
    sb.AppendLine(sprintf "        return %s;" emitTemplate) |> ignore
    sb.AppendLine("    })()\"\"\"") |> ignore
    sb.AppendLine("        )") |> ignore
    sb.AppendLine() |> ignore
    sb.ToString()

// ============================================================================
// JSON PARSING
// ============================================================================

let tryGetString (element: JsonElement) (propName: string) : string option =
    let mutable result = Unchecked.defaultof<JsonElement>
    if element.TryGetProperty(propName, &result) then
        try Some(result.GetString()) with _ -> None
    else None

let tryGetBool (element: JsonElement) (propName: string) : bool =
    let mutable result = Unchecked.defaultof<JsonElement>
    if element.TryGetProperty(propName, &result) then
        try result.GetBoolean() with _ -> false
    else false

let tryGetArray (element: JsonElement) (propName: string) : JsonElement array =
    let mutable result = Unchecked.defaultof<JsonElement>
    if element.TryGetProperty(propName, &result) && result.ValueKind = JsonValueKind.Array then
        [| for item in result.EnumerateArray() -> item |]
    else [||]

let parseComponent (filePath: string) : ComponentAPI option =
    try
        let json = File.ReadAllText(filePath)
        use doc = JsonDocument.Parse(json)
        let root = doc.RootElement

        let tag = root.GetProperty("tag").GetString()
        let description = tryGetString root "description" |> Option.defaultValue ""

        let props =
            tryGetArray root "props"
            |> Array.map (fun p ->
                { name = p.GetProperty("name").GetString()
                  type_ = tryGetString p "type" |> Option.defaultValue "string"
                  description = tryGetString p "description" |> Option.defaultValue ""
                  default_ = tryGetString p "default"
                  required = tryGetBool p "required"
                  attribute = tryGetString p "attribute" })

        let events =
            tryGetArray root "events"
            |> Array.map (fun e ->
                { name = e.GetProperty("name").GetString()
                  detail = tryGetString e "detail" |> Option.defaultValue "void"
                  description = tryGetString e "description" |> Option.defaultValue "" })

        let methods =
            tryGetArray root "methods"
            |> Array.map (fun m ->
                { name = m.GetProperty("name").GetString()
                  signature = tryGetString m "signature" |> Option.defaultValue ""
                  description = tryGetString m "description" |> Option.defaultValue ""
                  parameters =
                    tryGetArray m "parameters"
                    |> Array.map (fun p ->
                        { name = p.GetProperty("name").GetString()
                          type_ = tryGetString p "type" |> Option.defaultValue "obj"
                          description = tryGetString p "description" |> Option.defaultValue "" })
                  returns =
                    let ret = tryGetArray m "returns" |> Array.tryHead
                    ret |> Option.bind (fun r -> tryGetString r "type") |> Option.defaultValue "unit" })

        let slots =
            tryGetArray root "slots"
            |> Array.map (fun s ->
                { SlotInfo.name = tryGetString s "name" |> Option.defaultValue ""
                  description = tryGetString s "description" |> Option.defaultValue "" })

        let cssVars =
            tryGetArray root "cssVars"
            |> Array.map (fun c ->
                { CssVarInfo.name = tryGetString c "name" |> Option.defaultValue ""
                  description = tryGetString c "description" |> Option.defaultValue "" })
            |> Array.distinctBy (fun c -> c.name) // Remove duplicates

        Some { tag = tag; description = description; props = props; events = events; methods = methods; slots = slots; cssVars = cssVars }
    with ex ->
        printfn "Error parsing %s: %s" filePath ex.Message
        None

// ============================================================================
// FILE GENERATION
// ============================================================================

let generateFile (apis: ComponentAPI array) : string =
    let sb = System.Text.StringBuilder()

    // Header
    sb.AppendLine("// Auto-generated from @ionic/core docs.json") |> ignore
    sb.AppendLine("// Do not edit manually - run: dotnet fsi scripts/ionic/GenerateIonicComponents.fsx") |> ignore
    sb.AppendLine(sprintf "// Generated: %s" (DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))) |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("namespace TakinProfit.Solid.Ionic") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("open Fable.Core") |> ignore
    sb.AppendLine("open Fable.Core.JsInterop") |> ignore
    sb.AppendLine("open Browser.Types") |> ignore
    sb.AppendLine("open TakinProfit.Solid") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine("// DEFINE CUSTOM ELEMENT IMPORTS") |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("[<AutoOpen>]") |> ignore
    sb.AppendLine("module private IonInternal =") |> ignore

    // Define imports (indented inside module)
    for api in apis do
        let defineName = tagToDefineName api.tag
        sb.AppendLine(sprintf "    [<Import(\"defineCustomElement\", \"@ionic/core/components/%s\")>]" api.tag) |> ignore
        sb.AppendLine(sprintf "    let %s: unit -> unit = jsNative" defineName) |> ignore
        sb.AppendLine() |> ignore

    // Ion type header
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine("// ION MODULE - Function-based component builders") |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("/// Ionic components using function-based API with optional parameters.") |> ignore
    sb.AppendLine("/// Props are passed as function params to preserve SolidJS reactivity.") |> ignore
    sb.AppendLine("/// Children are collected via ElementBuilder computation expression.") |> ignore
    sb.AppendLine("type Ion =") |> ignore

    // Components
    for api in apis do
        sb.Append(generateComponent api) |> ignore

    sb.ToString()

// ============================================================================
// MAIN
// ============================================================================

let main () =
    let scriptDir = __SOURCE_DIRECTORY__
    let apiDir = Path.Combine(scriptDir, "api")
    let outputPath = Path.Combine(scriptDir, "..", "..", "src", "TakinProfit.Solid.Ionic", "Ion.g.fs")

    // Get all JSON files (excluding index.json)
    let jsonFiles =
        Directory.GetFiles(apiDir, "*.json")
        |> Array.filter (fun f -> not (f.EndsWith("index.json")))
        |> Array.sort

    printfn "Found %d component API files" jsonFiles.Length

    // Parse all components
    let apis =
        jsonFiles
        |> Array.choose parseComponent
        |> Array.sortBy (fun api -> api.tag)

    printfn "Successfully parsed %d components" apis.Length

    // Generate the file
    let content = generateFile apis
    File.WriteAllText(outputPath, content)

    printfn "✓ Generated %s" outputPath
    printfn "  Components: %d" apis.Length

    // Summary stats
    let totalProps = apis |> Array.sumBy (fun a -> a.props.Length)
    let totalEvents = apis |> Array.sumBy (fun a -> a.events.Length)
    printfn "  Total props: %d" totalProps
    printfn "  Total events: %d" totalEvents

main ()
