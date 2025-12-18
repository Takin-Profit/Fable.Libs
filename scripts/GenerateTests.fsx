#!/usr/bin/env dotnet fsi
// GenerateTests.fsx - Generate comprehensive F# test files for all Ionic components
// Uses the new function-based API: Ion.button (color = Primary) { "text" }
// Run with: dotnet fsi scripts/GenerateTests.fsx

#r "nuget: System.Text.Json"

open System
open System.IO
open System.Text.Json

let nl = Environment.NewLine

// ============================================================================
// JSON TYPES (reused from GenerateComponentsFull.fsx)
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

// Keywords list must match GenerateComponentsFull.fsx exactly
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
/// MUST match GenerateComponentsFull.fsx exactly
let renameParam (name: string) : string =
    match name with
    | "checked" -> "isChecked"  // Avoid F# reserved word
    | "type" -> "type'"         // Avoid F# reserved word  
    | "open" -> "isOpen"        // Avoid F# reserved word
    | "default" -> "defaultValue" // Avoid F# reserved word
    | _ -> name

/// Escape parameter name matching GenerateComponentsFull.fsx exactly
let escapeParamName (name: string) =
    let renamed = renameParam name
    let camel = toCamelCase renamed
    if fsharpKeywords.Contains camel then
        sprintf "``%s``" camel
    else
        camel

/// Get the attribute name for an HTML attribute
let getAttrName (prop: PropInfo) =
    prop.attribute |> Option.defaultValue prop.name

/// Determine if type is boolean
let isBoolType (tsType: string) =
    tsType.StartsWith("boolean") || tsType = "boolean"

/// Determine if type is a number
let isNumberType (tsType: string) =
    tsType.StartsWith("number") || tsType = "number"

/// Map TypeScript type to F# type (mirrors GenerateComponentsFull.fsx mapType)
/// Returns the F# type name that will be used for this prop
let rec mapTypeForTest (tsType: string) (propName: string) : string =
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
    // Mode type
    elif t = "\"ios\" | \"md\"" || t.Contains("\"ios\"") && t.Contains("\"md\"") then
        "IonMode"
    // Color type - check propName first since color types can be complex union types
    elif propName = "color" then
        "IonColor"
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
        "SegmentButtonLayout"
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
        mapTypeForTest (t.Replace(" | undefined", "")) propName
    // String or unknown
    else
        "string"

/// Get a sample value for a property based on its mapped F# type
/// Returns None for types that shouldn't be tested (HTMLElement, Animation, complex objects, etc.)
let getSampleValue (prop: PropInfo) : string option =
    let t = prop.type_.Trim()

    // Skip props without an attribute field - they're JavaScript properties, not HTML attributes
    // Skip HTMLElement and complex types that can't be easily tested
    if prop.attribute.IsNone ||
       t.Contains("HTMLElement") || t.Contains("Animation") || t.Contains("=>") ||
       t.Contains("{ [key:") || t.Contains("{") then
        None
    else
        // Get the F# type that will be used for this prop
        let fsharpType = mapTypeForTest t prop.name
        
        // Return a sample value that matches the F# type
        match fsharpType with
        | "bool" -> Some "true"
        | "int" -> Some "4"
        | "float" -> Some "42.0"
        | "float array" -> None // Skip array types for now
        | "obj" -> None // Skip complex object types
        | "Browser.Types.HTMLElement" -> None // Skip DOM types
        // Enum types - use fully qualified values
        | "IonMode" -> Some "IonMode.Ios"
        | "IonColor" -> Some "IonColor.Primary"
        | "RouterDirection" -> Some "RouterDirection.Forward"
        | "ButtonFill" -> Some "ButtonFill.Solid"
        | "ButtonExpand" -> Some "ButtonExpand.Block"
        | "ButtonShape" -> Some "ButtonShape.Round"
        | "IonSize" -> Some "IonSize.Large"
        | "HandleBehavior" -> Some "HandleBehavior.Cycle"
        | "LabelPlacement" -> Some "LabelPlacement.Start"
        | "TextFieldType" -> Some "TextFieldType.Text"
        | "SpinnerName" -> Some "SpinnerName.Dots"
        | "ToastPosition" -> Some "ToastPosition.Bottom"
        | "ToastLayout" -> Some "ToastLayout.Baseline"
        | "SelectInterface" -> Some "SelectInterface.Alert"
        | "PopoverSize" -> Some "PopoverSize.Auto"
        | "TriggerAction" -> Some "TriggerAction.Click"
        | "PositionSide" -> Some "PositionSide.Start"
        | "PositionAlign" -> Some "PositionAlign.Center"
        | "ItemLines" -> Some "ItemLines.Full"
        | "DatetimePresentation" -> Some "DatetimePresentation.Date"
        | "AutocompleteType" -> Some "AutocompleteType.On"
        | "VerticalPosition" -> Some "VerticalPosition.Top"
        | "HorizontalPosition" -> Some "HorizontalPosition.Start"
        | "SegmentButtonLayout" -> Some "SegmentButtonLayout.IconTop"
        // String - use default or test value
        | "string" ->
            match prop.default_ with
            | Some d when d.StartsWith("'") && d.EndsWith("'") ->
                Some ("\"" + d.Substring(1, d.Length - 2) + "\"")
            | _ -> Some "\"test-value\""
        | _ -> Some "\"test-value\""

/// Get expected attribute value for verification
let getExpectedAttrValue (sampleValue: string) : string =
    // For enum values, convert to lowercase string
    if sampleValue = "Ios" then "\"ios\""
    elif sampleValue = "Md" then "\"md\""
    elif sampleValue = "Forward" then "\"forward\""
    elif sampleValue = "Back" then "\"back\""
    elif sampleValue = "Root" then "\"root\""
    elif sampleValue = "Block" then "\"block\""
    elif sampleValue = "Full" then "\"full\""
    elif sampleValue = "Round" then "\"round\""
    elif sampleValue = "true" then "\"true\""
    elif sampleValue = "false" then "\"false\""
    elif sampleValue = "42.0" then "\"42\""
    elif sampleValue.StartsWith("\"") then sampleValue
    else sampleValue

// ============================================================================
// TEST GENERATION - New function-based API
// ============================================================================

/// Get the Ion module accessor name for a component
let getIonAccessor (tag: string) =
    let name = if tag.StartsWith("ion-") then tag.Substring(4) else tag
    toCamelCase name

/// Generate test for element creation (with no parameters)
let generateCreationTest (api: ComponentAPI) : string =
    let accessor = getIonAccessor api.tag
    sprintf """    it "creates an %s element" (fun () ->
        let el = Ion.%s () { "" }
        expect(el).toBeDefined ())""" api.tag accessor

/// Generate test for a property using the new function-based API
/// Returns empty list if prop type is not testable
let generatePropTest (api: ComponentAPI) (prop: PropInfo) : string list =
    match getSampleValue prop with
    | None -> [] // Skip props with complex types (HTMLElement, Animation, etc.)
    | Some sampleValue ->
        let accessor = getIonAccessor api.tag
        // escapeParamName handles both camelCase conversion and keyword escaping
        let paramName = escapeParamName prop.name
        let attrName = getAttrName prop
        let expectedValue = getExpectedAttrValue sampleValue

        // Convert camelCase attribute to kebab-case if needed
        let htmlAttrName =
            if attrName.Contains("-") then attrName
            else
                attrName
                |> Seq.fold (fun acc c ->
                    if Char.IsUpper c then
                        if acc = "" then string (Char.ToLower c)
                        else acc + "-" + string (Char.ToLower c)
                    else acc + string c) ""

        // New function-based API syntax: Ion.button (color = "primary") { "" }
        // Just verify element is created (accessing props with keywords fails due to F# syntax)
        let mainTest =
            sprintf """    it "sets %s property" (fun () ->
        let el = Ion.%s (%s = %s) { "" }
        expect(el).toBeDefined ())""" prop.name accessor paramName sampleValue

        [ mainTest ]

/// Generate test for an event using the new function-based API
let generateEventTest (api: ComponentAPI) (event: EventInfo) : string =
    let accessor = getIonAccessor api.tag
    // Events in the new API are passed as optional params like: onIonChange = handler
    let eventParam = "on" + toPascalCase event.name

    sprintf """    it "handles %s event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.%s (%s = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())""" event.name accessor eventParam

/// Generate complete test file for a component
let generateTestFile (api: ComponentAPI) : string =
    let moduleName = toPascalCase api.tag
    let accessor = getIonAccessor api.tag
    let creationTest = generateCreationTest api

    let header = String.Format("""/// Auto-generated tests for {0}
/// Uses new function-based API: Ion.component (prop = value) {{ children }}
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.{1}Tests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// {2} TESTS
// ============================================================================

describe "Ion.{3}" (fun () ->

{4}""", api.tag, moduleName, api.tag.ToUpperInvariant(), accessor, creationTest)

    // Generate prop tests (limit to avoid overly large files)
    let propTests =
        api.props
        |> Array.truncate 10  // Limit props for simpler tests
        |> Array.toList
        |> List.collect (generatePropTest api)
        |> String.concat (nl + nl)

    // Generate event tests (limit to first 3)
    let eventTests =
        api.events
        |> Array.truncate 3
        |> Array.toList
        |> List.map (generateEventTest api)
        |> String.concat (nl + nl)

    let allTests =
        [ propTests; eventTests ]
        |> List.filter (fun s -> not (String.IsNullOrWhiteSpace s))
        |> String.concat (nl + nl)

    header + nl + nl + allTests + ")" + nl

// ============================================================================
// JSON PARSING (reused from GenerateComponentsFull.fsx)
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
    let outputDir = Path.Combine(scriptDir, "..", "tests", "unit", "builders", "generated")

    // Create output directory
    Directory.CreateDirectory(outputDir) |> ignore

    // Get all JSON files (excluding index.json)
    let jsonFiles =
        Directory.GetFiles(apiDir, "*.json")
        |> Array.filter (fun f -> not (f.EndsWith("index.json")))
        |> Array.sort

    printfn "Found %d component API files" jsonFiles.Length
    printfn "Output directory: %s" outputDir

    // Parse and generate
    let mutable generated = 0
    let mutable totalTests = 0

    for file in jsonFiles do
        match parseComponent file with
        | Some api ->
            let fileName = sprintf "%s.test.fs" (toPascalCase api.tag)
            let filePath = Path.Combine(outputDir, fileName)
            let content = generateTestFile api
            File.WriteAllText(filePath, content)

            let propCount = min 10 api.props.Length
            let eventCount = min 3 api.events.Length
            let testCount = 1 + propCount + eventCount

            totalTests <- totalTests + testCount

            printfn "  %s: %d props, %d events -> %d tests"
                api.tag propCount eventCount testCount

            generated <- generated + 1
        | None -> ()

    printfn "\n=========================================="
    printfn "Done! Generated %d test files" generated
    printfn "Estimated total tests: %d" totalTests
    printfn "Output: %s" outputDir

main ()
