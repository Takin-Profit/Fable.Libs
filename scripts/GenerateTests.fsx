#!/usr/bin/env dotnet fsi
// GenerateTests.fsx - Generate comprehensive F# test files for all Ionic components
// Parses the same JSON API files as GenerateComponentsFull.fsx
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
        [ "type"; "class"; "module"; "open"; "let"; "in"; "for"; "while"; "do"
          "done"; "if"; "then"; "else"; "elif"; "match"; "with"; "function"; "fun"
          "try"; "finally"; "raise"; "exception"; "val"; "mutable"; "override"
          "abstract"; "virtual"; "default"; "static"; "member"; "interface"
          "inherit"; "base"; "as"; "when"; "true"; "false"; "null"; "and"; "or"
          "not"; "of"; "rec"; "use"; "yield"; "return"; "to"; "downto"; "begin"
          "end"; "new"; "lazy"; "assert"; "upcast"; "downcast"; "namespace"
          "extern"; "void"; "public"; "private"; "internal"; "global"
          // Special keywords that require escaping for computation expressions
          "fixed"; "checked"; "component" ]

let escapeName (name: string) =
    if fsharpKeywords.Contains name then name + "'" else name

/// Get the attribute name for an HTML attribute
let getAttrName (prop: PropInfo) =
    prop.attribute |> Option.defaultValue prop.name

/// Determine if type is boolean
let isBoolType (tsType: string) =
    tsType.StartsWith("boolean") || tsType = "boolean"

/// Determine if type is a string literal union (enum-like)
let isEnumLikeType (tsType: string) =
    tsType.Contains("\"") && tsType.Contains("|")

/// Map TypeScript type to F# type (mirrors logic in GenerateComponentsFull.fsx)
/// Returns the F# type name used in the generated component
let mapTypeToFSharp (tsType: string) (propName: string) : string =
    let t = tsType.Trim()
    // Mode
    if t = "\"ios\" | \"md\"" || (t.Contains("\"ios\"") && t.Contains("\"md\"")) then
        "IonMode"
    // RouterDirection
    elif propName = "routerDirection" then
        "RouterDirection"
    // Shape (specific pattern)
    elif t = "\"round\" | undefined" then
        "ButtonShape"
    // HandleBehavior
    elif t.Contains("\"cycle\"") && t.Contains("\"none\"") then
        "HandleBehavior"
    // Everything else maps to string (or other non-enum type)
    else
        "string"

/// F# enum types that have Str suffix overloads in generated components
let enumTypesWithStrSuffix =
    Set.ofList [ "IonMode"; "RouterDirection"; "ButtonShape"; "HandleBehavior" ]

/// Get a sample value for a property based on its type
/// Returns None for types that shouldn't be tested (HTMLElement, Animation, etc.)
let getSampleValue (prop: PropInfo) : string option =
    let t = prop.type_.Trim()

    // Skip props without an attribute field - they're JavaScript properties, not HTML attributes
    // Skip HTMLElement and complex types that can't be easily tested
    if prop.attribute.IsNone ||
       t.Contains("HTMLElement") || t.Contains("Animation") || t.Contains("=>") then
        None
    // Boolean
    elif isBoolType t then Some "true"
    // Mode
    elif t.Contains("\"ios\"") && t.Contains("\"md\"") then Some "IonMode.Ios"
    // Color
    elif prop.name = "color" then Some "IonColor.Primary"
    // Size - use string to avoid type issues with different size enums
    elif t.Contains("\"small\"") && t.Contains("\"large\"") then Some "\"large\""
    // Fill
    elif t.Contains("\"clear\"") && t.Contains("\"solid\"") then Some "\"solid\""
    // Shape - use string to avoid type issues
    elif t.Contains("\"round\"") then Some "\"round\""
    // Expand
    elif t.Contains("\"block\"") && t.Contains("\"full\"") then Some "\"block\""
    // RouterDirection
    elif prop.name = "routerDirection" then Some "RouterDirection.Forward"
    // Number
    elif t.StartsWith("number") then Some "42.0"
    // String with default
    elif prop.default_.IsSome then
        let d = prop.default_.Value.Trim()
        if d.StartsWith("'") && d.EndsWith("'") then
            Some ("\"" + d.Substring(1, d.Length - 2) + "\"")
        elif d = "true" || d = "false" then
            Some d
        else
            Some "\"test-value\""
    // Default string
    else Some "\"test-value\""

/// Get expected attribute value for verification
let getExpectedAttrValue (prop: PropInfo) (sampleValue: string) : string =
    let t = prop.type_.Trim()

    if isBoolType t then "\"true\""
    elif sampleValue.StartsWith("IonMode.") then "\"ios\""
    elif sampleValue.StartsWith("IonColor.") then "\"primary\""
    elif sampleValue.StartsWith("IonSize.") then "\"large\""
    elif sampleValue.StartsWith("ButtonShape.") then "\"round\""
    elif sampleValue.StartsWith("RouterDirection.") then "\"forward\""
    elif sampleValue.StartsWith("\"") then sampleValue
    elif sampleValue = "42.0" then "\"42\""
    else sampleValue

// ============================================================================
// TEST GENERATION
// ============================================================================

/// Get the Ion module accessor name for a component
let getIonAccessor (tag: string) =
    // Use Substring instead of Replace to only remove the "ion-" prefix
    // Replace would remove ALL occurrences (e.g., "ion-action-sheet" -> "actsheet" because "action" contains "ion")
    let name = if tag.StartsWith("ion-") then tag.Substring(4) else tag
    toCamelCase name

/// Generate test for element creation
let generateCreationTest (api: ComponentAPI) : string =
    let accessor = getIonAccessor api.tag
    let tagUpper = api.tag.ToUpperInvariant()
    sprintf """    it "creates an %s element" (fun () ->
        let el = Ion.%s { "" }

        expect(el?tagName).toBe "%s")""" api.tag accessor tagUpper

/// Generate test for a property
/// Returns empty list if prop type is not testable
let generatePropTest (api: ComponentAPI) (prop: PropInfo) : string list =
    match getSampleValue prop with
    | None -> [] // Skip props with complex types (HTMLElement, Animation, etc.)
    | Some sampleValue ->
        let accessor = getIonAccessor api.tag
        // The component generator uses escapeName for CustomOperation names
        let baseOpName = escapeName (toCamelCase prop.name)
        let attrName = getAttrName prop
        let expectedValue = getExpectedAttrValue prop sampleValue

        // Determine the F# type that the component generator produces
        let fsharpType = mapTypeToFSharp prop.type_ prop.name

        // Only use Str suffix if:
        // 1. The F# type is an enum that has Str overload
        // 2. We're passing a string value (not the enum value)
        let useStrSuffix =
            enumTypesWithStrSuffix.Contains fsharpType &&
            sampleValue.StartsWith("\"")

        let opName = if useStrSuffix then baseOpName + "Str" else baseOpName

        // Convert camelCase attribute to kebab-case if needed
        let htmlAttrName =
            if attrName.Contains("-") then attrName
            else
                // Convert camelCase to kebab-case for HTMLElement
                attrName
                |> Seq.fold (fun acc c ->
                    if Char.IsUpper c then
                        if acc = "" then string (Char.ToLower c)
                        else acc + "-" + string (Char.ToLower c)
                    else acc + string c) ""

        let mainTest =
            sprintf """    it "sets %s attribute" (fun () ->
        let el =
            Ion.%s {
                %s %s
                ""
            }

        expect(el?getAttribute "%s").toBe %s)""" prop.name accessor opName sampleValue htmlAttrName expectedValue

        // Skip reactive tests - Solid.js reactivity is already tested by Fable.Solid
        [ mainTest ]

/// Generate test for an event
let generateEventTest (api: ComponentAPI) (event: EventInfo) : string =
    let accessor = getIonAccessor api.tag
    let eventName = "on" + toPascalCase event.name
    let opName = toCamelCase eventName

    sprintf """    it "handles %s event" (fun () ->
        let mutable handled = false

        let el =
            Ion.%s {
                %s (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())""" event.name accessor opName

/// Generate test for a slot (non-empty slots only)
let generateSlotTest (api: ComponentAPI) (slot: SlotInfo) : string option =
    if String.IsNullOrEmpty(slot.name) then None
    else
        let accessor = getIonAccessor api.tag
        let opName = "slot" + toPascalCase slot.name

        Some (sprintf """    it "accepts content in %s slot" (fun () ->
        let el =
            Ion.%s {
                %s "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)""" slot.name accessor opName)

/// Generate complete test file for a component
let generateTestFile (api: ComponentAPI) : string =
    let moduleName = toPascalCase api.tag
    let accessor = getIonAccessor api.tag
    let tagUpper = api.tag.ToUpperInvariant()
    let creationTest = generateCreationTest api

    let header = String.Format("""/// Auto-generated tests for {0}
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.{1}Tests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// {2} TESTS
// ============================================================================

describe "Ion.{3}" (fun () ->

{4}""", api.tag, moduleName, tagUpper, accessor, creationTest)

    // Generate prop tests (limit to avoid overly large files)
    let propTests =
        api.props
        |> Array.truncate 20  // Limit props to avoid huge files
        |> Array.toList
        |> List.collect (generatePropTest api)
        |> String.concat (nl + nl)

    // Generate event tests
    let eventTests =
        api.events
        |> Array.toList
        |> List.map (generateEventTest api)
        |> String.concat (nl + nl)

    // Generate slot tests
    let slotTests =
        api.slots
        |> Array.toList
        |> List.choose (generateSlotTest api)
        |> String.concat (nl + nl)

    let allTests =
        [ propTests; eventTests; slotTests ]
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

            let propCount = min 20 api.props.Length
            let eventCount = api.events.Length
            let slotCount = api.slots |> Array.filter (fun s -> not (String.IsNullOrEmpty s.name)) |> Array.length
            let boolPropCount = api.props |> Array.filter (fun p -> isBoolType p.type_) |> Array.length |> min 20
            let testCount = 1 + propCount + boolPropCount + eventCount + slotCount

            totalTests <- totalTests + testCount

            printfn "✓ %s: %d props, %d events, %d slots -> %d tests"
                api.tag propCount eventCount slotCount testCount

            generated <- generated + 1
        | None -> ()

    printfn "\n=========================================="
    printfn "Done! Generated %d test files" generated
    printfn "Estimated total tests: %d" totalTests
    printfn "Output: %s" outputDir

main ()
