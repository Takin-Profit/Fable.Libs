#!/usr/bin/env dotnet fsi

// ============================================================================
// Icon Collection Project Generator for unplugin-icons
// Generates one NuGet package per icon collection
// ============================================================================

#r "nuget: FSharp.Data"

open System
open System.IO
open System.Text
open FSharp.Data

// ============================================================================
// CONFIGURATION
// ============================================================================

let collections = [
    "circle-flags"
    "cryptocurrency-color"
    "fa-brands"
    // "fluent" - too large (18k icons)
    "tabler"
    "icon-park"
    "icon-park-twotone"
    // "mdi" - too large (7k icons), causes Fable stack overflow
    "uil"
    "devicon"
    "logos"
    "simple-icons"
    "token-branded"
    "meteocons"
    "icon-park-outline"
    "ooui"
    // "material-symbols" - too large (15k icons)
    // "hugeicons" - too large (4.5k icons)
    "line-md"
    "pajamas"
    "humbleicons"
    "mage"
]

let baseOutputDir = "src"

// ============================================================================
// HELPERS
// ============================================================================

let toPascalCase (s: string) =
    s.Split([| '-'; '_'; ' ' |], StringSplitOptions.RemoveEmptyEntries)
    |> Array.map (fun part ->
        if part.Length > 0 then
            Char.ToUpperInvariant(part.[0]).ToString() + part.Substring(1).ToLowerInvariant()
        else part)
    |> String.concat ""

let toCamelCase (s: string) =
    let pascal = toPascalCase s
    if pascal.Length > 0 then
        Char.ToLowerInvariant(pascal.[0]).ToString() + pascal.Substring(1)
    else pascal

// F# reserved words
let reservedWords = Set.ofList [
    "abstract"; "and"; "as"; "assert"; "base"; "begin"; "class"; "default"
    "delegate"; "do"; "done"; "downcast"; "downto"; "elif"; "else"; "end"
    "exception"; "extern"; "false"; "finally"; "fixed"; "for"; "fun"; "function"
    "global"; "if"; "in"; "inherit"; "inline"; "interface"; "internal"; "lazy"
    "let"; "match"; "member"; "module"; "mutable"; "namespace"; "new"; "not"
    "null"; "of"; "open"; "or"; "override"; "private"; "public"; "rec"; "return"
    "select"; "static"; "struct"; "then"; "to"; "true"; "try"; "type"; "upcast"
    "use"; "val"; "void"; "when"; "while"; "with"; "yield"
    // ML compatibility
    "asr"; "land"; "lor"; "lsl"; "lsr"; "lxor"; "mod"; "sig"
    // Additional
    "atomic"; "break"; "checked"; "component"; "const"; "constraint"
    "constructor"; "continue"; "eager"; "event"; "external"; "functor"
    "include"; "method"; "mixin"; "object"; "parallel"; "process"
    "protected"; "pure"; "sealed"; "tailcall"; "trait"; "virtual"; "volatile"
    // Common icon names that clash
    "list"; "map"; "set"; "option"; "result"; "async"; "task"; "string"; "int"
    "float"; "bool"; "unit"; "array"; "seq"; "raise"
]

let toValidIdentifier (iconName: string) =
    // First, clean up the name - replace non-alphanumeric with underscores
    let cleaned =
        iconName
        |> String.collect (fun c ->
            if Char.IsLetterOrDigit(c) || c = '_' then string c
            else "_")

    // Convert to camelCase
    let camelCased = toCamelCase cleaned

    // Add underscore prefix if starts with digit
    let withPrefix =
        if camelCased.Length > 0 && Char.IsDigit(camelCased.[0]) then "_" + camelCased
        else camelCased

    // Handle reserved words
    if reservedWords.Contains(withPrefix.ToLowerInvariant()) then
        withPrefix + "'"
    else
        withPrefix

// ============================================================================
// CODE GENERATION
// ============================================================================

let generateFsproj (collectionName: string) (collectionPascal: string) (iconCount: int) =
    let sb = StringBuilder()
    sb.AppendLine("<Project Sdk=\"Microsoft.NET.Sdk\">") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("  <PropertyGroup>") |> ignore
    sb.AppendLine($"    <PackageId>TakinProfit.UnpluginIcons.{collectionPascal}</PackageId>") |> ignore
    sb.AppendLine("    <Version>0.1.0</Version>") |> ignore
    sb.AppendLine($"    <Description>Fable bindings for {collectionPascal} icons ({iconCount} icons) via unplugin-icons</Description>") |> ignore
    sb.AppendLine("    <PackageTags>fable-javascript;fsharp;fable;icons;iconify;unplugin</PackageTags>") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("    <!-- NuGet metadata -->") |> ignore
    sb.AppendLine("    <Authors>TakinProfit</Authors>") |> ignore
    sb.AppendLine("    <PackageLicenseExpression>MIT</PackageLicenseExpression>") |> ignore
    sb.AppendLine("    <RepositoryUrl>https://github.com/ArdalisRating/Fable.Solid.Ionic</RepositoryUrl>") |> ignore
    sb.AppendLine("    <RepositoryType>git</RepositoryType>") |> ignore
    sb.AppendLine("    <PackageProjectUrl>https://github.com/ArdalisRating/Fable.Solid.Ionic</PackageProjectUrl>") |> ignore
    sb.AppendLine("    <PackageReadmeFile>README.md</PackageReadmeFile>") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("    <!-- Femto: Native dependency (dev-only, used by unplugin-icons at build time) -->") |> ignore
    sb.AppendLine("    <NpmDependencies>") |> ignore
    sb.AppendLine($"      <NpmPackage Name=\"@iconify-json/{collectionName}\" Version=\"gte 1.0.0\" ResolutionStrategy=\"Max\" DevDependency=\"true\" />") |> ignore
    sb.AppendLine("    </NpmDependencies>") |> ignore
    sb.AppendLine("  </PropertyGroup>") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("  <ItemGroup>") |> ignore
    sb.AppendLine($"    <Compile Include=\"{collectionPascal}.g.fs\" />") |> ignore
    sb.AppendLine("  </ItemGroup>") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("  <ItemGroup>") |> ignore
    sb.AppendLine("    <PackageReference Include=\"Fable.Core\" Version=\"4.*\" />") |> ignore
    sb.AppendLine("    <PackageReference Include=\"Fable.Package.SDK\" Version=\"1.*\">") |> ignore
    sb.AppendLine("      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>") |> ignore
    sb.AppendLine("      <PrivateAssets>all</PrivateAssets>") |> ignore
    sb.AppendLine("    </PackageReference>") |> ignore
    sb.AppendLine("  </ItemGroup>") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("  <ItemGroup>") |> ignore
    sb.AppendLine("    <None Include=\"README.md\" Pack=\"true\" PackagePath=\"\\\" />") |> ignore
    sb.AppendLine("  </ItemGroup>") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("</Project>") |> ignore
    sb.ToString()

let generateReadme (collectionName: string) (collectionPascal: string) (iconCount: int) (sampleIcons: string array) =
    let sb = StringBuilder()
    sb.AppendLine($"# TakinProfit.UnpluginIcons.{collectionPascal}") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine($"Fable bindings for [{collectionPascal}](https://icon-sets.iconify.design/{collectionName}/) icons ({iconCount} icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("## Installation") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("```bash") |> ignore
    sb.AppendLine($"dotnet add package TakinProfit.UnpluginIcons.{collectionPascal}") |> ignore
    sb.AppendLine("```") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("## Vite Configuration") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("Ensure unplugin-icons is configured in your `vite.config.ts`:") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("```typescript") |> ignore
    sb.AppendLine("import Icons from 'unplugin-icons/vite'") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("export default {") |> ignore
    sb.AppendLine("  plugins: [") |> ignore
    sb.AppendLine("    Icons({") |> ignore
    sb.AppendLine("      compiler: 'solid', // or 'react', 'vue3', etc.") |> ignore
    sb.AppendLine("      autoInstall: true") |> ignore
    sb.AppendLine("    })") |> ignore
    sb.AppendLine("  ]") |> ignore
    sb.AppendLine("}") |> ignore
    sb.AppendLine("```") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("## Usage") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("```fsharp") |> ignore
    sb.AppendLine($"open TakinProfit.UnpluginIcons.{collectionPascal}") |> ignore
    sb.AppendLine() |> ignore
    // Show 2-3 sample icons
    let samples = sampleIcons |> Array.truncate 3
    for icon in samples do
        let identifier = toValidIdentifier icon
        sb.AppendLine($"// {icon}") |> ignore
        sb.AppendLine($"{collectionPascal}.{identifier}()") |> ignore
        sb.AppendLine($"{collectionPascal}.{identifier}(width = \"2em\", color = \"blue\")") |> ignore
        sb.AppendLine() |> ignore
    sb.AppendLine("```") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("## Available Icons") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine($"This package includes {iconCount} icons. Browse all icons at:") |> ignore
    sb.AppendLine($"https://icon-sets.iconify.design/{collectionName}/") |> ignore
    sb.ToString()

let generateIconFile (collectionName: string) (collectionPascal: string) (icons: string array) =
    let sb = StringBuilder()

    // Header
    sb.AppendLine("// Auto-generated by GenerateIconCollections.fsx") |> ignore
    sb.AppendLine($"// Collection: {collectionName}") |> ignore
    sb.AppendLine($"// Icons: {icons.Length}") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine($"namespace TakinProfit.UnpluginIcons.{collectionPascal}") |> ignore
    sb.AppendLine() |> ignore
    sb.AppendLine("open Fable.Core") |> ignore
    sb.AppendLine("open Fable.Core.JsInterop") |> ignore
    sb.AppendLine() |> ignore

    // Private module with imports
    sb.AppendLine("[<AutoOpen>]") |> ignore
    sb.AppendLine($"module private {collectionPascal}Imports =") |> ignore
    sb.AppendLine() |> ignore

    // Track used identifiers to avoid duplicates
    let usedIdentifiers = System.Collections.Generic.Dictionary<string, int>()
    let iconBindings = ResizeArray<string * string * string>() // (originalName, identifier, importBinding)

    for icon in icons do
        let baseIdentifier = toValidIdentifier icon
        let mutable identifier = baseIdentifier

        // Handle duplicates
        if usedIdentifiers.ContainsKey(baseIdentifier) then
            let count = usedIdentifiers.[baseIdentifier] + 1
            usedIdentifiers.[baseIdentifier] <- count
            identifier <- baseIdentifier + string count
        else
            usedIdentifiers.[baseIdentifier] <- 1

        let importBinding = identifier + "Icon"
        iconBindings.Add((icon, identifier, importBinding))

        sb.AppendLine($"    [<ImportDefault(\"~icons/{collectionName}/{icon}\")>]") |> ignore
        sb.AppendLine($"    let {importBinding}: obj -> JSX.Element = jsNative") |> ignore
        sb.AppendLine() |> ignore

    // Type with static members
    sb.AppendLine($"/// {collectionPascal} icon collection ({icons.Length} icons)") |> ignore
    sb.AppendLine($"/// Collection: {collectionName}") |> ignore
    sb.AppendLine($"type {collectionPascal} =") |> ignore
    sb.AppendLine() |> ignore

    for (originalName, identifier, importBinding) in iconBindings do
        sb.AppendLine($"    /// <summary>Icon: {originalName}</summary>") |> ignore
        sb.AppendLine($"    static member {identifier} (") |> ignore
        sb.AppendLine("            ?width: string,") |> ignore
        sb.AppendLine("            ?height: string,") |> ignore
        sb.AppendLine("            ?color: string,") |> ignore
        sb.AppendLine("            ?class': string,") |> ignore
        sb.AppendLine("            ?style: string,") |> ignore
        sb.AppendLine("            ?id: string") |> ignore
        sb.AppendLine("        ) : JSX.Element =") |> ignore
        sb.AppendLine("        let props = createObj [") |> ignore
        sb.AppendLine("            if width.IsSome then \"width\" ==> width.Value") |> ignore
        sb.AppendLine("            if height.IsSome then \"height\" ==> height.Value") |> ignore
        sb.AppendLine("            if color.IsSome then \"color\" ==> color.Value") |> ignore
        sb.AppendLine("            if class'.IsSome then \"class\" ==> class'.Value") |> ignore
        sb.AppendLine("            if style.IsSome then \"style\" ==> style.Value") |> ignore
        sb.AppendLine("            if id.IsSome then \"id\" ==> id.Value") |> ignore
        sb.AppendLine("        ]") |> ignore
        sb.AppendLine($"        {importBinding} props") |> ignore
        sb.AppendLine() |> ignore

    sb.ToString()

// ============================================================================
// MAIN
// ============================================================================

printfn "Generating Icon Collection Projects..."
printfn "Collections: %d" collections.Length
printfn "Output: %s/TakinProfit.UnpluginIcons.{Collection}/" baseOutputDir
printfn ""

let mutable totalIcons = 0
let mutable generatedProjects = 0

for collection in collections do
    let pascalName = toPascalCase collection
    let projectDir = Path.Combine(baseOutputDir, $"TakinProfit.UnpluginIcons.{pascalName}")

    printfn "Fetching icons for %s..." collection

    try
        let url = $"https://api.iconify.design/collection?prefix={collection}"
        let json = Http.RequestString(url)
        let data = JsonValue.Parse(json)

        // Get icon list - collect from both uncategorized AND categories
        let uncategorizedIcons =
            match data.TryGetProperty("uncategorized") with
            | Some arr -> arr.AsArray() |> Array.map (fun v -> v.AsString())
            | None -> [||]

        let categoryIcons =
            match data.TryGetProperty("categories") with
            | Some cats ->
                cats.Properties()
                |> Array.collect (fun (_, v) -> v.AsArray() |> Array.map (fun i -> i.AsString()))
            | None -> [||]

        let icons = Array.append uncategorizedIcons categoryIcons |> Array.distinct

        if icons.Length > 0 then
            // Create project directory
            Directory.CreateDirectory(projectDir) |> ignore

            // Generate fsproj
            let fsprojContent = generateFsproj collection pascalName icons.Length
            File.WriteAllText(Path.Combine(projectDir, $"TakinProfit.UnpluginIcons.{pascalName}.fsproj"), fsprojContent)

            // Generate icon file
            let iconContent = generateIconFile collection pascalName icons
            File.WriteAllText(Path.Combine(projectDir, $"{pascalName}.g.fs"), iconContent)

            // Generate README
            let readmeContent = generateReadme collection pascalName icons.Length icons
            File.WriteAllText(Path.Combine(projectDir, "README.md"), readmeContent)

            printfn "  Found %d icons" icons.Length
            printfn "  Created TakinProfit.UnpluginIcons.%s/" pascalName

            totalIcons <- totalIcons + icons.Length
            generatedProjects <- generatedProjects + 1
        else
            printfn "  Warning: No icons found"
    with ex ->
        printfn "  Error: %s" ex.Message

printfn ""
printfn "Successfully generated %d projects with %d total icons" generatedProjects totalIcons
printfn ""
printfn "Done!"
