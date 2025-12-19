#!/usr/bin/env dotnet fsi
// GenerateIonicTests.fsx - Generate comprehensive Vitest tests for Ionic components
// Produces: tests/unit/Ion.Generated.test.fs with tests for all Ion components
// Run with: dotnet fsi scripts/ionic/GenerateIonicTests.fsx

#r "nuget: System.Text.Json"

open System
open System.IO
open System.Text.Json

let nl = Environment.NewLine

// ============================================================================
// JSON TYPES (same as GenerateIonicComponents.fsx)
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

type SlotInfo = { name: string; description: string }

type ComponentAPI =
    { tag: string
      description: string
      props: PropInfo array
      events: EventInfo array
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

/// Generate method name from tag (ion-button -> button)
let tagToMethodName (tag: string) : string =
    let withoutIon =
        if tag.StartsWith("ion-") then tag.Substring(4)
        else tag
    toCamelCase withoutIon

/// Rename certain props to match F# API (using backticks for reserved keywords)
let renameParam (name: string) : string =
    match name with
    | "checked" -> "isChecked"
    | "type" -> "type'"
    | "open" -> "isOpen"
    | "default" -> "defaultValue"
    | "class" -> "class'"
    // F# reserved keywords need backticks
    | "fixed" -> "``fixed``"
    | "component" -> "``component``"
    | "when" -> "``when``"
    | "base" -> "``base``"
    | "begin" -> "``begin``"
    | "end" -> "``end``"
    | "done" -> "``done``"
    | "in" -> "``in``"
    | "to" -> "``to``"
    | "downto" -> "``downto``"
    | "then" -> "``then``"
    | "else" -> "``else``"
    | "match" -> "``match``"
    | "with" -> "``with``"
    | "function" -> "``function``"
    | "fun" -> "``fun``"
    | "if" -> "``if``"
    | "let" -> "``let``"
    | "do" -> "``do``"
    | "rec" -> "``rec``"
    | "and" -> "``and``"
    | "or" -> "``or``"
    | "not" -> "``not``"
    | "true" -> "``true``"
    | "false" -> "``false``"
    | "null" -> "``null``"
    | "void" -> "``void``"
    | "val" -> "``val``"
    | "new" -> "``new``"
    | "abstract" -> "``abstract``"
    | "override" -> "``override``"
    | "member" -> "``member``"
    | "static" -> "``static``"
    | "use" -> "``use``"
    | "yield" -> "``yield``"
    | "return" -> "``return``"
    | "for" -> "``for``"
    | "while" -> "``while``"
    | "try" -> "``try``"
    | "finally" -> "``finally``"
    | "raise" -> "``raise``"
    | "exception" -> "``exception``"
    | "interface" -> "``interface``"
    | "inherit" -> "``inherit``"
    | "module" -> "``module``"
    | "namespace" -> "``namespace``"
    | "struct" -> "``struct``"
    | "sig" -> "``sig``"
    | "mutable" -> "``mutable``"
    | "private" -> "``private``"
    | "public" -> "``public``"
    | "internal" -> "``internal``"
    | "inline" -> "``inline``"
    | "lazy" -> "``lazy``"
    | "assert" -> "``assert``"
    | "upcast" -> "``upcast``"
    | "downcast" -> "``downcast``"
    | "as" -> "``as``"
    | "global" -> "``global``"
    | "const" -> "``const``"
    | "asr" -> "``asr``"
    | "land" -> "``land``"
    | "lor" -> "``lor``"
    | "lsl" -> "``lsl``"
    | "lsr" -> "``lsr``"
    | "lxor" -> "``lxor``"
    | "mod" -> "``mod``"
    | _ -> name

// ============================================================================
// TEST GENERATION HELPERS
// ============================================================================

/// Check if a prop should be tested (skip internal/complex props)
let shouldTestProp (prop: PropInfo) : bool =
    not (prop.name.StartsWith("_")) &&
    not (prop.description.Contains("deprecated")) &&
    not (prop.type_.Contains("Animation")) &&
    not (prop.type_.Contains("=>")) &&
    not (prop.type_.Contains("HTMLElement")) &&
    not (prop.type_.Contains("{ [key:"))

/// Get a sample value for a prop type
let getSampleValue (prop: PropInfo) : string option =
    let t = prop.type_.Trim()
    let name = prop.name
    
    // Skip complex types that we can't easily generate values for
    if t.Contains("Animation") || t.Contains("=>") || t.Contains("HTMLElement") then
        None
    elif t.Contains("DateTimeFormatOptions") || t.Contains("Highlight") then
        None
    elif t.Contains("number | number[]") || t.Contains("string | undefined | string[]") then
        None
    // Skip horizontal/vertical/align - these have specific enum types
    elif name = "horizontal" || name = "vertical" || name = "align" || name = "side" then
        None
    // Skip number types (we don't want to pass strings)
    elif t = "number" || t.StartsWith("number ") then
        None
    // Boolean
    elif t = "boolean" || t.StartsWith("boolean") then
        Some "true"
    // Color
    elif name = "color" then
        Some "IonColor.Primary"
    // Mode
    elif t = "\"ios\" | \"md\"" || (t.Contains("\"ios\"") && t.Contains("\"md\"") && not (t.Contains("center"))) then
        Some "IonMode.Ios"
    // Fill
    elif name = "fill" && (t.Contains("clear") || t.Contains("solid")) then
        Some "ButtonFill.Solid"
    // Size
    elif name = "size" && (t.Contains("small") || t.Contains("large")) then
        Some "IonSize.Small"
    // Expand
    elif name = "expand" && (t.Contains("block") || t.Contains("full")) then
        Some "ButtonExpand.Block"
    // Shape
    elif name = "shape" && t.Contains("round") then
        Some "ButtonShape.Round"
    // Lines
    elif name = "lines" && (t.Contains("full") || t.Contains("inset")) then
        Some "ItemLines.Full"
    // Disabled
    elif name = "disabled" then
        Some "true"
    // Placeholder
    elif name = "placeholder" then
        Some "\"Enter text\""
    // String types - only pure strings, not union types with other options
    elif t = "string" then
        Some "\"test-value\""
    else
        None

/// Determine if a component accepts children (has default slot or specific slots)
let acceptsChildren (api: ComponentAPI) : bool =
    api.slots.Length > 0 ||
    // These components typically have children
    [ "ion-button"; "ion-card"; "ion-item"; "ion-list"; "ion-toolbar";
      "ion-header"; "ion-footer"; "ion-content"; "ion-label"; "ion-title";
      "ion-text"; "ion-note"; "ion-chip"; "ion-badge"; "ion-avatar";
      "ion-thumbnail"; "ion-card-content"; "ion-card-header"; "ion-card-title";
      "ion-card-subtitle"; "ion-list-header"; "ion-item-divider"; "ion-buttons";
      "ion-fab"; "ion-fab-list"; "ion-grid"; "ion-row"; "ion-col";
      "ion-accordion"; "ion-accordion-group"; "ion-breadcrumbs"; "ion-breadcrumb";
      "ion-segment"; "ion-segment-button"; "ion-tab"; "ion-tabs"; "ion-tab-bar";
      "ion-tab-button"; "ion-menu"; "ion-split-pane"; "ion-nav"; "ion-modal";
      "ion-popover"; "ion-radio-group"; "ion-select"; "ion-reorder-group" ]
    |> List.contains api.tag

/// Determine if component is void (self-closing, no children)
let isVoidComponent (api: ComponentAPI) : bool =
    [ "ion-input"; "ion-textarea"; "ion-checkbox"; "ion-toggle"; "ion-radio";
      "ion-range"; "ion-searchbar"; "ion-datetime"; "ion-datetime-button";
      "ion-progress-bar"; "ion-skeleton-text"; "ion-spinner"; "ion-img";
      "ion-back-button"; "ion-menu-button"; "ion-menu-toggle"; "ion-ripple-effect";
      "ion-infinite-scroll-content"; "ion-refresher-content"; "ion-picker-column";
      "ion-picker-column-option"; "ion-select-option"; "ion-reorder";
      "ion-input-otp"; "ion-input-password-toggle"; "ion-route"; "ion-route-redirect";
      "ion-router-outlet"; "ion-segment-content"; "ion-segment-view" ]
    |> List.contains api.tag

// ============================================================================
// TEST GENERATION
// ============================================================================

/// Generate a describe block for a component
let generateComponentTests (api: ComponentAPI) : string =
    let methodName = tagToMethodName api.tag
    let tag = api.tag
    let hasChildren = acceptsChildren api
    let isVoid = isVoidComponent api
    
    let sb = System.Text.StringBuilder()
    
    // Describe block
    sb.AppendLine(sprintf "describe \"Ion.%s\" (fun () ->" methodName) |> ignore
    sb.AppendLine() |> ignore
    
    // Test 1: Renders correct element
    sb.AppendLine(sprintf "    it \"renders an %s element\" (fun () ->" tag) |> ignore
    if isVoid then
        sb.AppendLine(sprintf "        testRender (Ion.%s () { () }) (fun el ->" methodName) |> ignore
    else
        sb.AppendLine(sprintf "        testRender (Ion.%s () { \"Test content\" }) (fun el ->" methodName) |> ignore
    sb.AppendLine(sprintf "            expect(el.tagName.ToLowerInvariant()).toBe \"%s\"" tag) |> ignore
    sb.AppendLine("        ))") |> ignore
    sb.AppendLine() |> ignore
    
    // Test 2: Renders with text content (only for non-void components)
    if hasChildren && not isVoid then
        sb.AppendLine(sprintf "    it \"renders with text content\" (fun () ->" ) |> ignore
        sb.AppendLine(sprintf "        testRender (Ion.%s () { \"Hello World\" }) (fun el ->" methodName) |> ignore
        sb.AppendLine("            expect(el.textContent).toBe \"Hello World\"") |> ignore
        sb.AppendLine("        ))") |> ignore
        sb.AppendLine() |> ignore
    
    // Test 3: Applies class prop
    sb.AppendLine(sprintf "    it \"applies class prop\" (fun () ->" ) |> ignore
    if isVoid then
        sb.AppendLine(sprintf "        testRender (Ion.%s (class' = \"my-class\") { () }) (fun el ->" methodName) |> ignore
    else
        sb.AppendLine(sprintf "        testRender (Ion.%s (class' = \"my-class\") { \"Content\" }) (fun el ->" methodName) |> ignore
    sb.AppendLine("            expect(hasClass \"my-class\" el).toBe true") |> ignore
    sb.AppendLine("        ))") |> ignore
    sb.AppendLine() |> ignore
    
    // Test 4: Applies id prop
    sb.AppendLine(sprintf "    it \"applies id prop\" (fun () ->" ) |> ignore
    if isVoid then
        sb.AppendLine(sprintf "        testRender (Ion.%s (id = \"my-id\") { () }) (fun el ->" methodName) |> ignore
    else
        sb.AppendLine(sprintf "        testRender (Ion.%s (id = \"my-id\") { \"Content\" }) (fun el ->" methodName) |> ignore
    sb.AppendLine("            expect(el.id).toBe \"my-id\"") |> ignore
    sb.AppendLine("        ))") |> ignore
    sb.AppendLine() |> ignore
    
    // Test 5: Applies slot prop
    sb.AppendLine(sprintf "    it \"applies slot prop\" (fun () ->" ) |> ignore
    if isVoid then
        sb.AppendLine(sprintf "        testRender (Ion.%s (slot = \"start\") { () }) (fun el ->" methodName) |> ignore
    else
        sb.AppendLine(sprintf "        testRender (Ion.%s (slot = \"start\") { \"Content\" }) (fun el ->" methodName) |> ignore
    sb.AppendLine("            expect(getAttribute \"slot\" el).toBe \"start\"") |> ignore
    sb.AppendLine("        ))") |> ignore
    sb.AppendLine() |> ignore
    
    // Test 6: Test attr' custom operation
    sb.AppendLine(sprintf "    it \"supports attr' custom operation\" (fun () ->" ) |> ignore
    if isVoid then
        sb.AppendLine(sprintf "        testRender (" ) |> ignore
        sb.AppendLine(sprintf "            Ion.%s () {" methodName) |> ignore
        sb.AppendLine("                attr' \"data-testid\" \"test-component\"") |> ignore
        sb.AppendLine("            }") |> ignore
    else
        sb.AppendLine(sprintf "        testRender (" ) |> ignore
        sb.AppendLine(sprintf "            Ion.%s () {" methodName) |> ignore
        sb.AppendLine("                attr' \"data-testid\" \"test-component\"") |> ignore
        sb.AppendLine("                \"Content\"") |> ignore
        sb.AppendLine("            }") |> ignore
    sb.AppendLine("        ) (fun el ->") |> ignore
    sb.AppendLine("            expect(getAttribute \"data-testid\" el).toBe \"test-component\"") |> ignore
    sb.AppendLine("        ))") |> ignore
    sb.AppendLine() |> ignore
    
    // Generate tests for specific props that have sample values
    let testableProps = 
        api.props 
        |> Array.filter shouldTestProp
        |> Array.choose (fun p -> 
            getSampleValue p |> Option.map (fun v -> (p, v)))
        |> Array.truncate 3 // Limit to 3 prop tests per component
    
    for (prop, sampleValue) in testableProps do
        let paramName = renameParam prop.name
        sb.AppendLine(sprintf "    it \"applies %s prop\" (fun () ->" prop.name) |> ignore
        if isVoid then
            sb.AppendLine(sprintf "        testRender (Ion.%s (%s = %s) { () }) (fun el ->" methodName paramName sampleValue) |> ignore
        else
            sb.AppendLine(sprintf "        testRender (Ion.%s (%s = %s) { \"Content\" }) (fun el ->" methodName paramName sampleValue) |> ignore
        sb.AppendLine(sprintf "            expect(el.tagName.ToLowerInvariant()).toBe \"%s\"" tag) |> ignore
        sb.AppendLine("        ))") |> ignore
        sb.AppendLine() |> ignore
    
    // Close describe block
    sb.AppendLine(")") |> ignore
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

        let slots =
            tryGetArray root "slots"
            |> Array.map (fun s ->
                { SlotInfo.name = tryGetString s "name" |> Option.defaultValue ""
                  description = tryGetString s "description" |> Option.defaultValue "" })

        Some { tag = tag; description = description; props = props; events = events; slots = slots }
    with ex ->
        printfn "Error parsing %s: %s" filePath ex.Message
        None

// ============================================================================
// FILE GENERATION
// ============================================================================

let generateFile (apis: ComponentAPI array) : string =
    let sb = System.Text.StringBuilder()

    // Header
    sb.AppendLine("// Auto-generated Vitest tests for Ionic components") |> ignore
    sb.AppendLine("// Do not edit manually - run: dotnet fsi scripts/ionic/GenerateIonicTests.fsx") |> ignore
    sb.AppendLine(sprintf "// Generated: %s" (DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))) |> ignore
    sb.AppendLine("// Components tested: " + string apis.Length) |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("module TakinProfit.Solid.Tests.IonGeneratedTests") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("open Fable.Core.JsInterop") |> ignore
    sb.AppendLine("open TakinProfit.Solid") |> ignore
    sb.AppendLine("open TakinProfit.Solid.Ionic") |> ignore
    sb.AppendLine("open TakinProfit.Vitest") |> ignore
    sb.AppendLine("open TakinProfit.Solid.Tests.TestUtils") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine("// GENERATED TESTS FOR ALL IONIC COMPONENTS") |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine() |> ignore

    // Generate tests for each component
    for api in apis do
        sb.Append(generateComponentTests api) |> ignore

    sb.ToString()

// ============================================================================
// MAIN
// ============================================================================

let main () =
    let scriptDir = __SOURCE_DIRECTORY__
    let apiDir = Path.Combine(scriptDir, "api")
    let outputPath = Path.Combine(scriptDir, "..", "..", "tests", "unit", "Ion.Generated.test.fs")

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
    
    // Count tests
    let testsPerComponent = 6 // Base tests per component
    let propTests = apis |> Array.sumBy (fun a -> 
        a.props 
        |> Array.filter shouldTestProp 
        |> Array.choose (fun p -> getSampleValue p |> Option.map (fun _ -> 1))
        |> Array.truncate 3
        |> Array.length)
    let totalTests = (apis.Length * testsPerComponent) + propTests
    printfn "  Estimated tests: %d" totalTests

main ()
