#!/usr/bin/env dotnet fsi
// GenerateHtmlElements.fsx - Generate HTML element builders for TakinProfit.Solid
// Produces: src/TakinProfit.Solid/Html.g.fs with static methods using ElementBuilder pattern
// Run with: dotnet fsi scripts/html/GenerateHtmlElements.fsx

#r "nuget: System.Text.Json"

open System
open System.IO
open System.Text.Json

let nl = Environment.NewLine

// ============================================================================
// JSON TYPES
// ============================================================================

type AttributeInfo =
    { name: string
      type_: string
      description: string }

type ElementAPI =
    { tag: string
      description: string
      category: string
      attributes: AttributeInfo array }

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
    | "for" -> "htmlFor"        // Avoid F# reserved word
    | _ -> name

let escapeParamName (name: string) =
    let renamed = renameParam name
    let camel = toCamelCase renamed
    if fsharpKeywords.Contains camel then
        sprintf "``%s``" camel
    else
        camel

// ============================================================================
// TYPE MAPPING
// ============================================================================

/// Map attribute type to F# type for function parameters
let mapType (tsType: string) : string =
    match tsType.Trim() with
    | "boolean" -> "bool"
    | "int" -> "int"
    | "float" -> "float"
    | _ -> "string"

// ============================================================================
// CODE GENERATION
// ============================================================================

/// Generate method name from tag (div -> div, h1 -> h1)
let tagToMethodName (tag: string) : string =
    toCamelCase tag

/// Generate parameter list for an HTML element
let generateParams (api: ElementAPI) : string =
    let attrs =
        api.attributes
        |> Array.filter (fun a ->
            // Skip attributes that are already in universal attributes
            not (a.name = "title" || a.name = "id" || a.name = "class" || a.name = "style" || a.name = "slot"))
        |> Array.map (fun a ->
            let paramName = escapeParamName a.name
            let fsharpType = mapType a.type_
            sprintf "?%s: %s" paramName fsharpType)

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
        "?title: string"
        "?lang: string"
        "?dir: string"
        "?hidden: bool"
        "?tabindex: int"
        "?accesskey: string"
        "?contenteditable: bool"
        "?draggable: bool"
        "?spellcheck: bool"
        "?translate: bool"
        "?role: string"
        "?ariaLabel: string"
        "?ariaDescribedBy: string"
        "?ariaHidden: bool"
        "?ariaLive: string"
        "?ariaAtomic: bool"
        "?ariaRelevant: string"
        "?ariaBusy: bool"
        "?classList: obj"  // Accepts anonymous record, record, Map, etc.
    |]

    // Add ref parameter
    let refParam = [| "?ref': Browser.Types.Element -> unit" |]

    let allParams = Array.concat [| attrs; standardDomEvents; universalAttrs; refParam |]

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

/// Generate conditional spread entries for attributes
let generateAttrSpreads (api: ElementAPI) : string array =
    api.attributes
    |> Array.filter (fun a ->
        // Skip attributes that are already in universal attributes
        not (a.name = "title" || a.name = "id" || a.name = "class" || a.name = "style" || a.name = "slot"))
    |> Array.mapi (fun i a ->
        let attrName = if a.name = "for" then "htmlFor" else a.name
        let paramIndex = i
        sprintf "{...($%d !== undefined ? {\"%s\": $%d} : {})}" paramIndex attrName paramIndex)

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

/// Generate conditional spread entries for universal attributes
let generateUniversalAttrSpreads (startIndex: int) : string array =
    [|
        sprintf "{...($%d !== undefined ? {class: $%d} : {})}" startIndex startIndex
        sprintf "{...($%d !== undefined ? {style: $%d} : {})}" (startIndex + 1) (startIndex + 1)
        sprintf "{...($%d !== undefined ? {slot: $%d} : {})}" (startIndex + 2) (startIndex + 2)
        sprintf "{...($%d !== undefined ? {id: $%d} : {})}" (startIndex + 3) (startIndex + 3)
        sprintf "{...($%d !== undefined ? {title: $%d} : {})}" (startIndex + 4) (startIndex + 4)
        sprintf "{...($%d !== undefined ? {lang: $%d} : {})}" (startIndex + 5) (startIndex + 5)
        sprintf "{...($%d !== undefined ? {dir: $%d} : {})}" (startIndex + 6) (startIndex + 6)
        sprintf "{...($%d !== undefined ? {hidden: $%d} : {})}" (startIndex + 7) (startIndex + 7)
        sprintf "{...($%d !== undefined ? {tabindex: $%d} : {})}" (startIndex + 8) (startIndex + 8)
        sprintf "{...($%d !== undefined ? {accesskey: $%d} : {})}" (startIndex + 9) (startIndex + 9)
        sprintf "{...($%d !== undefined ? {contenteditable: $%d} : {})}" (startIndex + 10) (startIndex + 10)
        sprintf "{...($%d !== undefined ? {draggable: $%d} : {})}" (startIndex + 11) (startIndex + 11)
        sprintf "{...($%d !== undefined ? {spellcheck: $%d} : {})}" (startIndex + 12) (startIndex + 12)
        sprintf "{...($%d !== undefined ? {translate: $%d} : {})}" (startIndex + 13) (startIndex + 13)
        sprintf "{...($%d !== undefined ? {role: $%d} : {})}" (startIndex + 14) (startIndex + 14)
        sprintf "{...($%d !== undefined ? {\"aria-label\": $%d} : {})}" (startIndex + 15) (startIndex + 15)
        sprintf "{...($%d !== undefined ? {\"aria-describedby\": $%d} : {})}" (startIndex + 16) (startIndex + 16)
        sprintf "{...($%d !== undefined ? {\"aria-hidden\": $%d} : {})}" (startIndex + 17) (startIndex + 17)
        sprintf "{...($%d !== undefined ? {\"aria-live\": $%d} : {})}" (startIndex + 18) (startIndex + 18)
        sprintf "{...($%d !== undefined ? {\"aria-atomic\": $%d} : {})}" (startIndex + 19) (startIndex + 19)
        sprintf "{...($%d !== undefined ? {\"aria-relevant\": $%d} : {})}" (startIndex + 20) (startIndex + 20)
        sprintf "{...($%d !== undefined ? {\"aria-busy\": $%d} : {})}" (startIndex + 21) (startIndex + 21)
        sprintf "{...($%d !== undefined ? {classList: $%d} : {})}" (startIndex + 22) (startIndex + 22)
    |]

/// Generate the Emit template string for JSX with conditional spreads
let generateEmitTemplate (api: ElementAPI) : string =
    let tag = api.tag
    let attrCount = api.attributes.Length
    let domEventCount = 30 // Fixed number of DOM events
    let universalAttrCount = 23 // Fixed number of universal attributes (including classList)

    // Calculate parameter indices for function params
    let domEventStart = attrCount
    let universalAttrStart = domEventStart + domEventCount
    let refIndex = universalAttrStart + universalAttrCount

    // After ref, we have state-derived params:
    // childrenIndex, directivesIndex, forcedAttrsIndex, boolAttrsIndex, classListIndex
    let childrenIndex = refIndex + 1
    let directivesIndex = childrenIndex + 1
    let forcedAttrsIndex = directivesIndex + 1
    let boolAttrsIndex = forcedAttrsIndex + 1
    let classListIndex = boolAttrsIndex + 1

    // Generate all spreads for function params
    let attrSpreads = generateAttrSpreads api
    let domEventSpreads = generateDomEventSpreads domEventStart
    let universalAttrSpreads = generateUniversalAttrSpreads universalAttrStart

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

    let allSpreads = Array.concat [| attrSpreads; domEventSpreads; universalAttrSpreads; solidSpreads |]

    // Build JSX template
    let spreadsStr =
        if allSpreads.Length > 0 then
            "\n            " + String.Join("\n            ", allSpreads)
        else
            ""

    // Check if element is self-closing (void elements)
    let voidElements = Set.ofList ["br"; "hr"; "img"; "input"; "meta"; "link"; "area"; "base"; "col"; "embed"; "param"; "source"; "track"; "wbr"]

    if voidElements.Contains tag then
        sprintf "<%s%s\n            ref={$%d}\n        />" tag spreadsStr refIndex
    else
        sprintf "<%s%s\n            ref={$%d}\n        >{$%d}</%s>" tag spreadsStr refIndex childrenIndex tag

/// Generate parameter tuple for Emit call
let generateEmitParams (api: ElementAPI) : string =
    let attrs =
        api.attributes
        |> Array.filter (fun a ->
            // Skip attributes that are already in universal attributes
            not (a.name = "title" || a.name = "id" || a.name = "class" || a.name = "style" || a.name = "slot"))
        |> Array.map (fun a -> escapeParamName a.name)

    let domEvents = [|
        "onClick"; "onDblClick"; "onMouseDown"; "onMouseUp"; "onMouseEnter"
        "onMouseLeave"; "onMouseMove"; "onMouseOver"; "onMouseOut"; "onContextMenu"
        "onKeyDown"; "onKeyUp"; "onKeyPress"; "onFocus"; "onBlur"
        "onInput"; "onChange"; "onSubmit"; "onScroll"; "onWheel"
        "onTouchStart"; "onTouchMove"; "onTouchEnd"; "onTouchCancel"
        "onPointerDown"; "onPointerUp"; "onPointerMove"; "onPointerEnter"
        "onPointerLeave"; "onPointerCancel"
    |]

    let universalAttrs = [|
        "class'"; "style"; "slot"; "id"; "title"; "lang"; "dir"; "hidden"
        "tabindex"; "accesskey"; "contenteditable"; "draggable"; "spellcheck"
        "translate"; "role"; "ariaLabel"; "ariaDescribedBy"; "ariaHidden"
        "ariaLive"; "ariaAtomic"; "ariaRelevant"; "ariaBusy"; "classList"
    |]
    let refParam = [| "ref'" |]

    // State-derived params: children, directives obj, forced attrs obj, bool attrs obj, classList
    let stateParams = [| "c"; "directivesObj"; "forcedAttrsObj"; "boolAttrsObj"; "classListObj" |]

    let allParams = Array.concat [| attrs; domEvents; universalAttrs; refParam; stateParams |]
    String.Join(", ", allParams)

/// Generate the component function body with Emit-based JSX
let generateComponent (api: ElementAPI) : string =
    let methodName = tagToMethodName api.tag
    let paramList = generateParams api

    // Truncate description
    let desc = if api.description.Length > 80 then api.description.Substring(0, 77) + "..." else api.description

    // Generate Emit template and params
    let emitTemplate = generateEmitTemplate api
    let emitParams = generateEmitParams api

    // Build the method string
    let sb = System.Text.StringBuilder()
    sb.AppendLine(sprintf "    /// <summary>%s</summary>" (escapeXml desc)) |> ignore
    sb.AppendLine(sprintf "    static member %s %s =" methodName paramList) |> ignore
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

let tryGetArray (element: JsonElement) (propName: string) : JsonElement array =
    let mutable result = Unchecked.defaultof<JsonElement>
    if element.TryGetProperty(propName, &result) && result.ValueKind = JsonValueKind.Array then
        [| for item in result.EnumerateArray() -> item |]
    else [||]

let parseElements (filePath: string) : ElementAPI array =
    try
        let json = File.ReadAllText(filePath)
        use doc = JsonDocument.Parse(json)
        let root = doc.RootElement

        [| for element in root.EnumerateArray() do
            let tag = element.GetProperty("tag").GetString()
            let description = tryGetString element "description" |> Option.defaultValue ""
            let category = tryGetString element "category" |> Option.defaultValue "other"

            let attributes =
                tryGetArray element "attributes"
                |> Array.map (fun a ->
                    { name = a.GetProperty("name").GetString()
                      type_ = tryGetString a "type" |> Option.defaultValue "string"
                      description = tryGetString a "description" |> Option.defaultValue "" })

            { tag = tag; description = description; category = category; attributes = attributes }
        |]
    with ex ->
        printfn "Error parsing %s: %s" filePath ex.Message
        [||]

// ============================================================================
// FILE GENERATION
// ============================================================================

let generateFile (apis: ElementAPI array) : string =
    let sb = System.Text.StringBuilder()

    // Header
    sb.AppendLine("// Auto-generated from scripts/html/elements.json") |> ignore
    sb.AppendLine("// Do not edit manually - run: dotnet fsi scripts/html/GenerateHtmlElements.fsx") |> ignore
    sb.AppendLine(sprintf "// Generated: %s" (DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))) |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("namespace TakinProfit.Solid") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("open Fable.Core") |> ignore
    sb.AppendLine("open Fable.Core.JsInterop") |> ignore
    sb.AppendLine("open Browser.Types") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine("// HTML MODULE - Function-based element builders") |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("/// HTML elements using function-based API with optional parameters.") |> ignore
    sb.AppendLine("/// Props are passed as function params to preserve SolidJS reactivity.") |> ignore
    sb.AppendLine("/// Children are collected via ElementBuilder computation expression.") |> ignore
    sb.AppendLine("type Html =") |> ignore

    // Components
    for api in apis do
        sb.Append(generateComponent api) |> ignore

    sb.ToString()

let generateModuleLevelBindings (apis: ElementAPI array) : string =
    let sb = System.Text.StringBuilder()

    sb.AppendLine() |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine("// MODULE-LEVEL BINDINGS - Direct access without Html. prefix") |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("[<AutoOpen>]") |> ignore
    sb.AppendLine("module HtmlElements =") |> ignore

    for api in apis do
        let methodName = tagToMethodName api.tag
        sb.AppendLine(sprintf "    let %s = Html.%s" methodName methodName) |> ignore

    sb.ToString()

// ============================================================================
// MAIN
// ============================================================================

let main () =
    let scriptDir = __SOURCE_DIRECTORY__
    let elementsPath = Path.Combine(scriptDir, "elements.json")
    let outputPath = Path.Combine(scriptDir, "..", "..", "src", "TakinProfit.Solid", "Html.g.fs")

    printfn "Reading HTML element definitions from: %s" elementsPath

    // Parse all elements
    let apis = parseElements elementsPath |> Array.sortBy (fun api -> api.tag)

    printfn "Successfully parsed %d HTML elements" apis.Length

    // Generate the file
    let htmlClass = generateFile apis
    let moduleBindings = generateModuleLevelBindings apis
    let content = htmlClass + moduleBindings

    File.WriteAllText(outputPath, content)

    printfn "✓ Generated %s" outputPath
    printfn "  Elements: %d" apis.Length

    // Summary stats by category
    let categories = apis |> Array.groupBy (fun a -> a.category)
    printfn "  By category:"
    for (cat, elements) in categories do
        printfn "    - %s: %d" cat elements.Length

main ()
