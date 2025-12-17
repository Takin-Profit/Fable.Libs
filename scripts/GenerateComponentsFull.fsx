#!/usr/bin/env dotnet fsi
// GenerateComponentsFull.fsx - Generate COMPLETE type-safe F# component builders
// Includes: properties, events (typed), methods, slots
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

type ComponentAPI =
    { tag: string
      description: string
      props: PropInfo array
      events: EventInfo array
      methods: MethodInfo array
      slots: SlotInfo array }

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
        [ "type"
          "class"
          "module"
          "open"
          "let"
          "in"
          "for"
          "while"
          "do"
          "done"
          "if"
          "then"
          "else"
          "elif"
          "match"
          "with"
          "function"
          "fun"
          "try"
          "finally"
          "raise"
          "exception"
          "val"
          "mutable"
          "override"
          "abstract"
          "virtual"
          "default"
          "static"
          "member"
          "interface"
          "inherit"
          "base"
          "as"
          "when"
          "true"
          "false"
          "null"
          "and"
          "or"
          "not"
          "of"
          "rec"
          "use"
          "yield"
          "return"
          "to"
          "downto"
          "begin"
          "end"
          "new"
          "lazy"
          "assert"
          "upcast"
          "downcast"
          "namespace"
          "extern"
          "void"
          "public"
          "private"
          "internal"
          "global"
          // Special keywords that require escaping for computation expressions
          "fixed"
          "checked"
          "component" ]

let escapeName (name: string) =
    if fsharpKeywords.Contains name then name + "'" else name

// ============================================================================
// TYPE MAPPING
// ============================================================================

/// Map TypeScript type to F# type
let rec mapType (tsType: string) (propName: string) : string =
    let t = tsType.Trim()

    // Boolean types
    if t = "boolean" || t.StartsWith("boolean") then
        "bool"
    // Number types
    elif t = "number" || t.StartsWith("number") then
        "float"
    // String literal union for mode
    elif t = "\"ios\" | \"md\"" || t.Contains("\"ios\"") && t.Contains("\"md\"") then
        "IonMode"
    // Color type
    elif propName = "color" && t.Contains("Color") then
        "IonColor"
    // RouterDirection
    elif propName = "routerDirection" then
        "RouterDirection"
    // Size literals
    elif t.Contains("'small'") && t.Contains("'large'") then
        "IonSize"
    // Fill literals
    elif t.Contains("'clear'") && t.Contains("'solid'") then
        "IonFill"
    // Expand literals
    elif t.Contains("'block'") && t.Contains("'full'") then
        "ButtonExpand"
    // Shape literals
    elif t = "\"round\" | undefined" || t = "'round' | undefined" then
        "ButtonShape"
    // Handle behavior
    elif t.Contains("\"cycle\"") && t.Contains("\"none\"") then
        "HandleBehavior"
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
// CODE GENERATION
// ============================================================================

/// Enum types that should have string overloads
let enumTypes =
    Set.ofList
        [ "IonMode"
          "IonColor"
          "IonSize"
          "IonFill"
          "ButtonExpand"
          "ButtonShape"
          "HandleBehavior"
          "RouterDirection"
          "IonSlot"
          "LabelPlacement"
          "InputType"
          "SpinnerName"
          "ToastPosition"
          "SelectInterface"
          "AlertButtonRole"
          "Justification"
          "AnimationDirection"
          "TextAlign"
          "ListLines"
          "ItemLines"
          "SegmentButtonLayout"
          "PopoverSize"
          "SearchbarType" ]

/// Generate property custom operation
let generateProp (prop: PropInfo) : string list =
    let opName = escapeName (toCamelCase prop.name)
    let methodName = toPascalCase prop.name
    let fsharpType = mapType prop.type_ prop.name
    let attrName = prop.attribute |> Option.defaultValue prop.name

    let lines =
        [ sprintf "    /// %s" (prop.description.Replace("\n", " ").Substring(0, min 80 prop.description.Length))
          sprintf "    [<CustomOperation(\"%s\")>]" opName
          sprintf "    member _.%s(state: BuilderState, value: %s) =" methodName fsharpType
          sprintf "        state.Attrs.Add(\"%s\", box value)" attrName
          "        state"
          "" ]

    // Add string overload for enum types (with different operation name for Fable compatibility)
    let withStringOverload =
        if enumTypes.Contains fsharpType then
            lines
            @ [ sprintf "    [<CustomOperation(\"%sStr\")>]" opName
                sprintf "    member _.%sStr(state: BuilderState, value: string) =" methodName
                sprintf "        state.Attrs.Add(\"%s\", box value)" attrName
                "        state"
                "" ]
        else
            lines

    // Add reactive variant for bool/color
    if fsharpType = "bool" || fsharpType = "IonColor" then
        withStringOverload
        @ [ sprintf "    [<CustomOperation(\"%s'\")>]" opName
            sprintf "    member _.%sReactive(state: BuilderState, accessor: unit -> %s) =" methodName fsharpType
            sprintf "        state.Attrs.Add(\"%s\", box accessor)" attrName
            "        state"
            "" ]
    else
        withStringOverload

/// Generate event custom operation
let generateEvent (event: EventInfo) : string list =
    let eventName = "on" + toPascalCase event.name
    let opName = toCamelCase eventName
    let detailType = mapEventDetailType event.detail

    let handlerType =
        if detailType = "unit" then
            "(Browser.Types.Event -> unit)"
        else
            sprintf "(CustomEvent<%s> -> unit)" detailType

    [ sprintf "    /// %s" (event.description.Replace("\n", " ").Substring(0, min 80 event.description.Length))
      sprintf "    [<CustomOperation(\"%s\")>]" opName
      sprintf "    member _.%s(state: BuilderState, handler: %s) =" (toPascalCase eventName) handlerType
      sprintf "        state.Attrs.Add(\"%s\", box handler)" opName
      "        state"
      "" ]

/// Generate slot helper operation
/// Instead of wrapping with JSX.create (which needs compile-time props),
/// we add a helper that consumers can use with the slot attribute pattern
let generateSlot (slot: SlotInfo) : string list =
    if String.IsNullOrEmpty(slot.name) then
        [] // Default slot doesn't need explicit operation
    else
        let slotName = slot.name
        let opName = "slot" + toPascalCase slotName

        // Generate a simple slot marker - consumers use standard slot attribute
        [ sprintf "    /// Slot: %s - %s" slotName (slot.description.Replace("\n", " "))
          sprintf "    /// Usage: Add slot=\"%s\" attribute to child element" slotName
          sprintf "    [<CustomOperation(\"%s\")>]" opName
          sprintf "    member _.%s(state: BuilderState, content: obj) =" (toPascalCase opName)
          sprintf "        // Add content to children - user should add slot=\"%s\" to the child" slotName
          sprintf "        state.Children.Add(content)"
          "        state"
          "" ]

/// Generate complete component builder
let generateBuilder (api: ComponentAPI) : string =
    let builderName = (toPascalCase api.tag).Replace("Ion", "Ion") + "Builder"
    let tagName = api.tag

    let header =
        [ sprintf "/// Builder for <%s>" tagName
          sprintf "/// %s" (api.description.Replace("\n", " "))
          sprintf "type %s() =" builderName
          sprintf "    inherit IonBuilderBase(\"%s\")" tagName
          "" ]

    let props = api.props |> Array.toList |> List.collect generateProp
    let events = api.events |> Array.toList |> List.collect generateEvent
    let slots = api.slots |> Array.toList |> List.collect generateSlot

    String.concat nl (header @ props @ events @ slots)

/// Generate module file
let generateModuleFile (api: ComponentAPI) : string =
    let header =
        [ "// Auto-generated from @ionic/core docs.json"
          "// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx"
          ""
          "namespace TakinProfit.Fable.Solid.Ionic.Components"
          ""
          "open Fable.Core"
          "open Fable.Core.JsInterop"
          "open Browser.Types"
          "open TakinProfit.Fable.Solid.Ionic"
          "" ]

    let builder = generateBuilder api

    String.concat nl (header @ [ builder ])

// ============================================================================
// JSON PARSING
// ============================================================================

let tryGetString (element: JsonElement) (propName: string) : string option =
    let mutable result = Unchecked.defaultof<JsonElement>

    if element.TryGetProperty(propName, &result) then
        try
            Some(result.GetString())
        with _ ->
            None
    else
        None

let tryGetBool (element: JsonElement) (propName: string) : bool =
    let mutable result = Unchecked.defaultof<JsonElement>

    if element.TryGetProperty(propName, &result) then
        try
            result.GetBoolean()
        with _ ->
            false
    else
        false

let tryGetArray (element: JsonElement) (propName: string) : JsonElement array =
    let mutable result = Unchecked.defaultof<JsonElement>

    if
        element.TryGetProperty(propName, &result)
        && result.ValueKind = JsonValueKind.Array
    then
        [| for item in result.EnumerateArray() -> item |]
    else
        [||]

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

                    ret
                    |> Option.bind (fun r -> tryGetString r "type")
                    |> Option.defaultValue "unit" })

        let slots =
            tryGetArray root "slots"
            |> Array.map (fun s ->
                { name = tryGetString s "name" |> Option.defaultValue ""
                  description = tryGetString s "description" |> Option.defaultValue "" })

        Some
            { tag = tag
              description = description
              props = props
              events = events
              methods = methods
              slots = slots }
    with ex ->
        printfn "Error parsing %s: %s" filePath ex.Message
        None

// ============================================================================
// MAIN
// ============================================================================

let main () =
    let scriptDir = __SOURCE_DIRECTORY__
    let apiDir = Path.Combine(scriptDir, "api-full")
    let outputDir = Path.Combine(scriptDir, "..", "src", "Components", "Generated")

    // Create output directory
    Directory.CreateDirectory(outputDir) |> ignore

    // Get all JSON files (excluding index.json)
    let jsonFiles =
        Directory.GetFiles(apiDir, "*.json")
        |> Array.filter (fun f -> not (f.EndsWith("index.json")))

    printfn "Found %d component API files" jsonFiles.Length

    // Parse and generate
    let mutable generated = 0

    for file in jsonFiles do
        match parseComponent file with
        | Some api ->
            let fileName = sprintf "%s.g.fs" (toPascalCase api.tag)
            let filePath = Path.Combine(outputDir, fileName)
            let content = generateModuleFile api
            File.WriteAllText(filePath, content)

            printfn
                "✓ %s: %d props, %d events, %d methods, %d slots"
                api.tag
                api.props.Length
                api.events.Length
                api.methods.Length
                api.slots.Length

            generated <- generated + 1
        | None -> ()

    printfn "\nDone! Generated %d component builder files" generated

main ()
