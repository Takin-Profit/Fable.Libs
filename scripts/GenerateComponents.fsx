#!/usr/bin/env dotnet fsi
// GenerateComponents.fsx - Generate type-safe F# component builders from TypeScript API JSON
// Run with: dotnet fsi scripts/GenerateComponents.fsx

#r "nuget: System.Text.Json"

open System
open System.IO
open System.Text.Json

let nl = Environment.NewLine

// Type definitions for JSON parsing
type ComponentProperty =
    { name: string
      type_: string
      description: string
      defaultValue: string option }

type ComponentApi =
    { componentName: string
      tag: string
      properties: ComponentProperty array }

// F# name conversions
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

// Reserved F# keywords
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
          "global" ]

let escapeName (name: string) =
    if fsharpKeywords.Contains name then name + "'" else name

// Type mapping from TypeScript to F#
let mapTypeToFSharp (tsType: string) (propName: string) : string * string option =
    let trimmed = tsType.Trim()

    // Event handlers
    if propName.StartsWith("on") then
        ("(Browser.Types.Event -> unit)", None)
    // Color type
    elif propName = "color" then
        ("IonColor", Some "IonColor")
    // Mode type
    elif propName = "mode" then
        ("IonMode", Some "IonMode")
    // Boolean - check if type contains "boolean"
    elif trimmed.Contains("boolean") then
        ("bool", None)
    // Number types
    elif trimmed.Contains("number") && not (trimmed.Contains("string")) then
        ("float", None)
    // String literal unions for specific properties
    elif propName = "expand" then
        ("ButtonExpand", Some "ButtonExpand")
    elif propName = "fill" then
        ("IonFill", Some "IonFill")
    elif propName = "size" && trimmed.Contains("'small'") then
        ("IonSize", Some "IonSize")
    elif propName = "shape" then
        ("ButtonShape", Some "ButtonShape")
    elif propName = "routerDirection" then
        ("RouterDirection", Some "RouterDirection")
    elif propName = "labelPlacement" then
        ("LabelPlacement", Some "LabelPlacement")
    elif propName = "position" && trimmed.Contains("'top'") then
        ("ToastPosition", Some "ToastPosition")
    elif propName = "type" || propName = "buttonType" then
        ("string", None) // Keep as string for flexibility
    // Arrays
    elif trimmed.Contains("[]") || trimmed.StartsWith("Array<") then
        ("obj array", None)
    // Function types
    elif trimmed.Contains("=>") || trimmed.Contains("Promise") then
        ("obj", None)
    // Undefined/null handling
    elif trimmed = "undefined" || trimmed = "null" then
        ("obj", None)
    // Default to string for string literals and unknown types
    else
        ("string", None)

// Generate a single property operation
let generatePropertyOp (prop: ComponentProperty) : string list =
    let safeName = escapeName (toCamelCase prop.name)
    let (fsharpType, _enumType) = mapTypeToFSharp prop.type_ prop.name
    let attrName = prop.name

    let lines =
        [ sprintf "    [<CustomOperation(\"%s\")>]" safeName
          sprintf "    member _.%s(state: BuilderState, value: %s) =" (toPascalCase prop.name) fsharpType
          sprintf "        state.Attrs.Add(\"%s\", box value)" attrName
          "        state"
          "" ]

    // Add reactive variant for bool and color properties
    if fsharpType = "bool" || fsharpType = "IonColor" then
        let reactiveLines =
            [ sprintf "    [<CustomOperation(\"%s'\")>]" safeName
              sprintf
                  "    member _.%sReactive(state: BuilderState, accessor: unit -> %s) ="
                  (toPascalCase prop.name)
                  fsharpType
              sprintf "        state.Attrs.Add(\"%s\", box accessor)" attrName
              "        state"
              "" ]

        lines @ reactiveLines
    else
        lines

// Generate a complete component builder
let generateComponentBuilder (api: ComponentApi) : string =
    let builderName = api.componentName + "Builder"
    let tagName = api.tag

    let header =
        [ sprintf "/// Builder for <%s>" tagName
          sprintf "type %s() =" builderName
          sprintf "    inherit IonBuilderBase(\"%s\")" tagName
          "" ]

    let properties =
        api.properties
        |> Array.filter (fun p -> not (p.name.StartsWith("aria"))) // Skip aria for now
        |> Array.toList
        |> List.collect generatePropertyOp

    String.concat nl (header @ properties)

// Generate the complete module file
let generateModuleFile (apis: ComponentApi array) (moduleName: string) : string =
    let header =
        [ "// Auto-generated from TypeScript API definitions"
          "// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx"
          ""
          "namespace TakinProfit.Fable.Solid.Ionic.Components"
          ""
          "open Browser.Types"
          "open TakinProfit.Fable.Solid.Ionic"
          "" ]

    let builders = apis |> Array.map generateComponentBuilder |> Array.toList

    String.concat nl (header @ builders)

// Helper to safely get optional JSON property
let tryGetJsonString (element: JsonElement) (propName: string) : string option =
    let mutable result = Unchecked.defaultof<JsonElement>

    if element.TryGetProperty(propName, &result) then
        try
            Some(result.GetString())
        with _ ->
            None
    else
        None

let tryGetJsonArray (element: JsonElement) (propName: string) : JsonElement option =
    let mutable result = Unchecked.defaultof<JsonElement>

    if
        element.TryGetProperty(propName, &result)
        && result.ValueKind = JsonValueKind.Array
    then
        Some result
    else
        None

// Parse JSON file
let parseComponentJson (filePath: string) : ComponentApi option =
    try
        let json = File.ReadAllText(filePath)
        use doc = JsonDocument.Parse(json)
        let root = doc.RootElement

        // JSON uses "name" field (e.g. "IonButton")
        let componentName = root.GetProperty("name").GetString()

        // Derive tag name from component name (IonButton -> ion-button)
        let tag =
            componentName
            |> Seq.mapi (fun i c ->
                if i > 0 && Char.IsUpper(c) then
                    "-" + string (Char.ToLower(c))
                else
                    string (Char.ToLower(c)))
            |> String.concat ""

        let properties =
            match tryGetJsonArray root "properties" with
            | Some propsElement ->
                [| for prop in propsElement.EnumerateArray() do
                       let name = prop.GetProperty("name").GetString()
                       let typeStr = tryGetJsonString prop "type" |> Option.defaultValue "string"
                       let desc = tryGetJsonString prop "description" |> Option.defaultValue ""
                       let defaultVal = tryGetJsonString prop "default"

                       yield
                           { name = name
                             type_ = typeStr
                             description = desc
                             defaultValue = defaultVal } |]
            | None -> [||]

        Some
            { componentName = componentName
              tag = tag
              properties = properties }
    with ex ->
        printfn "Error parsing %s: %s" filePath ex.Message
        None

// Main entry point
let main () =
    let scriptDir = __SOURCE_DIRECTORY__
    let apiRefDir = Path.Combine(scriptDir, "api-reference")
    let outputDir = Path.Combine(scriptDir, "..", "src", "Components", "Generated")

    // Create output directory
    Directory.CreateDirectory(outputDir) |> ignore

    // Get all JSON files
    let jsonFiles = Directory.GetFiles(apiRefDir, "*.json")
    printfn "Found %d component API files" jsonFiles.Length

    // Parse all APIs
    let apis = jsonFiles |> Array.choose parseComponentJson

    printfn "Successfully parsed %d components" apis.Length

    // Generate individual files per component
    for api in apis do
        let fileName = sprintf "%s.g.fs" api.componentName
        let filePath = Path.Combine(outputDir, fileName)
        let content = generateModuleFile [| api |] api.componentName
        File.WriteAllText(filePath, content)
        printfn "Generated: %s" fileName

    printfn "Done! Generated %d component builder files" apis.Length

main ()
