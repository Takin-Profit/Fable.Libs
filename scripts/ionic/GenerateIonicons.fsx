#!/usr/bin/env dotnet fsi
// GenerateIonicons.fsx - Generate Ionicon component builders
// Produces: src/TakinProfit.Solid.Ionic/Ionicons.g.fs
// Run with: dotnet fsi scripts/ionic/GenerateIonicons.fsx

#r "nuget: System.Text.Json"

open System
open System.IO
open System.Text.Json

type IconEntry = { name: string; tags: string array }
type IconsFile = { icons: IconEntry array }

let nl = Environment.NewLine

/// Convert kebab-case to PascalCase
let toPascalCase (name: string) =
    name.Split('-')
    |> Array.map (fun s ->
        if s.Length > 0 then
            Char.ToUpper(s.[0]).ToString() + s.Substring(1)
        else
            s)
    |> String.concat ""

/// F# reserved words that need escaping
let fsharpKeywords =
    Set.ofList
        [ "type"; "class"; "module"; "open"; "let"; "in"; "for"; "while"; "do"; "done"
          "if"; "then"; "else"; "elif"; "match"; "with"; "function"; "fun"; "try"
          "finally"; "raise"; "exception"; "val"; "mutable"; "override"; "abstract"
          "virtual"; "default"; "static"; "member"; "interface"; "inherit"; "base"
          "as"; "when"; "true"; "false"; "null"; "and"; "or"; "not"; "of"; "rec"
          "use"; "yield"; "return"; "to"; "downto"; "begin"; "end"; "new"; "lazy"
          "assert"; "upcast"; "downcast"; "namespace"; "extern"; "void"; "public"
          "private"; "internal"; "global"; "fixed"; "component"; "checked" ]

/// Escape F# reserved words with double backticks
let escapeName (name: string) =
    if fsharpKeywords.Contains name then
        sprintf "``%s``" name
    else
        name

/// Generate a single icon component method
let generateIconMethod (iconName: string) =
    let pascalName = toPascalCase iconName
    let methodName = escapeName (Char.ToLower(pascalName.[0]).ToString() + pascalName.Substring(1))
    
    $"""    /// <summary>Ionicon: {iconName}</summary>
    static member {methodName} (
            ?color: IonColor,
            ?size: string,
            ?slot: string,
            ?class': string,
            ?style: string,
            ?id: string,
            ?ariaLabel: string,
            ?ariaHidden: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, size, slot, class', style, id, ariaLabel, ariaHidden, onClick, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) \"\"\"(() => {{
        return <ion-icon
            {{"prop:name": "{iconName}"}}
            {{...($0 !== undefined ? {{"prop:color": $0}} : {{}})}}
            {{...($1 !== undefined ? {{"prop:size": $1}} : {{}})}}
            {{...($2 !== undefined ? {{"slot": $2}} : {{}})}}
            {{...($3 !== undefined ? {{"class": $3}} : {{}})}}
            {{...($4 !== undefined ? {{"style": $4}} : {{}})}}
            {{...($5 !== undefined ? {{"id": $5}} : {{}})}}
            {{...($6 !== undefined ? {{"aria-label": $6}} : {{}})}}
            {{...($7 !== undefined ? {{"aria-hidden": $7}} : {{}})}}
            {{...($8 !== undefined ? {{"on:click": $8}} : {{}})}}
            {{...($9 !== undefined ? {{"ref": $9}} : {{}})}}
            {{...$11}}
            {{...$12}}
            {{...$13}}
            classList={{$14}}
        >{{$10}}</ion-icon>
    }})()\"\"\"
        )
"""

/// Generate the Ion.icon general-purpose method (for custom icons or src)
let generateGeneralIconMethod () =
    """    /// <summary>General-purpose icon component. Use for custom icons or when you need to specify the name dynamically.</summary>
    static member icon (
            ?name: string,
            ?src: string,
            ?color: IonColor,
            ?size: string,
            ?slot: string,
            ?class': string,
            ?style: string,
            ?id: string,
            ?ariaLabel: string,
            ?ariaHidden: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?ref': Browser.Types.Element -> unit
        ) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (name, src, color, size, slot, class', style, id, ariaLabel, ariaHidden, onClick, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) \"\"\"(() => {
        return <ion-icon
            {...($0 !== undefined ? {"prop:name": $0} : {})}
            {...($1 !== undefined ? {"prop:src": $1} : {})}
            {...($2 !== undefined ? {"prop:color": $2} : {})}
            {...($3 !== undefined ? {"prop:size": $3} : {})}
            {...($4 !== undefined ? {"slot": $4} : {})}
            {...($5 !== undefined ? {"class": $5} : {})}
            {...($6 !== undefined ? {"style": $6} : {})}
            {...($7 !== undefined ? {"id": $7} : {})}
            {...($8 !== undefined ? {"aria-label": $8} : {})}
            {...($9 !== undefined ? {"aria-hidden": $9} : {})}
            {...($10 !== undefined ? {"on:click": $10} : {})}
            {...($11 !== undefined ? {"ref": $11} : {})}
            {...$13}
            {...$14}
            {...$15}
            classList={$16}
        >{$12}</ion-icon>
    })()\"\"\"
        )
"""

let generateIonicons () =
    let json = File.ReadAllText(".ionic_docs/api/icons.json")
    let icons = JsonSerializer.Deserialize<IconsFile>(json)

    let sb = System.Text.StringBuilder()
    
    // File header
    sb.AppendLine("// Auto-generated Ionicon component builders") |> ignore
    sb.AppendLine("// Do not edit manually - run: dotnet fsi scripts/ionic/GenerateIonicons.fsx") |> ignore
    sb.AppendLine(sprintf "// Generated: %s" (DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))) |> ignore
    sb.AppendLine("") |> ignore
    sb.AppendLine("namespace TakinProfit.Solid.Ionic") |> ignore
    sb.AppendLine("") |> ignore
    sb.AppendLine("open Fable.Core") |> ignore
    sb.AppendLine("open Fable.Core.JsInterop") |> ignore
    sb.AppendLine("open Browser.Types") |> ignore
    sb.AppendLine("open TakinProfit.Solid") |> ignore
    sb.AppendLine("") |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine("// IONICON NAME CONSTANTS") |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine("") |> ignore
    sb.AppendLine("/// Icon name constants for use with Ion.icon component") |> ignore
    sb.AppendLine("[<RequireQualifiedAccess>]") |> ignore
    sb.AppendLine("module IconName =") |> ignore
    
    // Generate name constants
    for icon in icons.icons do
        let fsharpName = toPascalCase icon.name
        sb.AppendLine($"    [<Literal>]") |> ignore
        sb.AppendLine($"    let {fsharpName} = \"{icon.name}\"") |> ignore
    
    sb.AppendLine("") |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine("// IONICON COMPONENT BUILDERS") |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine("") |> ignore
    sb.AppendLine("/// Ionicon components - each method renders an ion-icon with the specified name.") |> ignore
    sb.AppendLine("/// Props: color, size, slot, class', style, id, ariaLabel, ariaHidden, onClick, ref'") |> ignore
    sb.AppendLine("type Ionicon =") |> ignore
    
    // Generate general icon method first
    sb.Append(generateGeneralIconMethod()) |> ignore
    sb.AppendLine("") |> ignore
    
    // Generate individual icon methods
    for icon in icons.icons do
        sb.Append(generateIconMethod icon.name) |> ignore
        sb.AppendLine("") |> ignore

    File.WriteAllText("src/TakinProfit.Solid.Ionic/Ionicons.g.fs", sb.ToString())
    printfn $"Generated Ionicon type with {icons.icons.Length} icon components + general icon method"
    printfn $"Also generated IconName module with {icons.icons.Length} name constants"

generateIonicons ()
