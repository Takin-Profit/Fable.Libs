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

let tripleQuote = "\"\"\""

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
    
    let jsxTemplate = 
        "(() => {\n" +
        "        return <ion-icon\n" +
        "            {...{\"prop:name\": \"" + iconName + "\"}}\n" +
        "            {...($0 !== undefined ? {\"prop:color\": $0} : {})}\n" +
        "            {...($1 !== undefined ? {\"prop:size\": $1} : {})}\n" +
        "            {...($2 !== undefined ? {\"slot\": $2} : {})}\n" +
        "            {...($3 !== undefined ? {\"class\": $3} : {})}\n" +
        "            {...($4 !== undefined ? {\"style\": $4} : {})}\n" +
        "            {...($5 !== undefined ? {\"id\": $5} : {})}\n" +
        "            {...($6 !== undefined ? {\"aria-label\": $6} : {})}\n" +
        "            {...($7 !== undefined ? {\"aria-hidden\": $7} : {})}\n" +
        "            {...($8 !== undefined ? {\"on:click\": $8} : {})}\n" +
        "            {...($9 !== undefined ? {\"ref\": $9} : {})}\n" +
        "            {...$11}\n" +
        "            {...$12}\n" +
        "            {...$13}\n" +
        "            classList={$14}\n" +
        "        >{$10}</ion-icon>\n" +
        "    })()"

    "    /// <summary>Ionicon: " + iconName + "</summary>\n" +
    "    static member " + methodName + " (\n" +
    "            ?color: IonColor,\n" +
    "            ?size: string,\n" +
    "            ?slot: string,\n" +
    "            ?class': string,\n" +
    "            ?style: string,\n" +
    "            ?id: string,\n" +
    "            ?ariaLabel: string,\n" +
    "            ?ariaHidden: bool,\n" +
    "            ?onClick: Browser.Types.MouseEvent -> unit,\n" +
    "            ?ref': Browser.Types.Element -> unit\n" +
    "        ) =\n" +
    "        ElementBuilder(fun state ->\n" +
    "            let c = frag state.Children\n" +
    "            let directivesObj = directivesToObj state.Directives\n" +
    "            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs\n" +
    "            let boolAttrsObj = boolAttrsToObj state.BoolAttrs\n" +
    "            let classListObj = state.ClassList\n" +
    "            emitJsExpr (color, size, slot, class', style, id, ariaLabel, ariaHidden, onClick, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) " + tripleQuote + jsxTemplate + tripleQuote + "\n" +
    "        )\n"

/// Generate the general-purpose icon method (for custom icons or src)
let generateGeneralIconMethod () =
    let jsxTemplate = 
        "(() => {\n" +
        "        return <ion-icon\n" +
        "            {...($0 !== undefined ? {\"prop:name\": $0} : {})}\n" +
        "            {...($1 !== undefined ? {\"prop:src\": $1} : {})}\n" +
        "            {...($2 !== undefined ? {\"prop:color\": $2} : {})}\n" +
        "            {...($3 !== undefined ? {\"prop:size\": $3} : {})}\n" +
        "            {...($4 !== undefined ? {\"slot\": $4} : {})}\n" +
        "            {...($5 !== undefined ? {\"class\": $5} : {})}\n" +
        "            {...($6 !== undefined ? {\"style\": $6} : {})}\n" +
        "            {...($7 !== undefined ? {\"id\": $7} : {})}\n" +
        "            {...($8 !== undefined ? {\"aria-label\": $8} : {})}\n" +
        "            {...($9 !== undefined ? {\"aria-hidden\": $9} : {})}\n" +
        "            {...($10 !== undefined ? {\"on:click\": $10} : {})}\n" +
        "            {...($11 !== undefined ? {\"ref\": $11} : {})}\n" +
        "            {...$13}\n" +
        "            {...$14}\n" +
        "            {...$15}\n" +
        "            classList={$16}\n" +
        "        >{$12}</ion-icon>\n" +
        "    })()"

    "    /// <summary>General-purpose icon component. Use for custom icons or when you need to specify the name dynamically.</summary>\n" +
    "    static member custom (\n" +
    "            ?name: string,\n" +
    "            ?src: string,\n" +
    "            ?color: IonColor,\n" +
    "            ?size: string,\n" +
    "            ?slot: string,\n" +
    "            ?class': string,\n" +
    "            ?style: string,\n" +
    "            ?id: string,\n" +
    "            ?ariaLabel: string,\n" +
    "            ?ariaHidden: bool,\n" +
    "            ?onClick: Browser.Types.MouseEvent -> unit,\n" +
    "            ?ref': Browser.Types.Element -> unit\n" +
    "        ) =\n" +
    "        ElementBuilder(fun state ->\n" +
    "            let c = frag state.Children\n" +
    "            let directivesObj = directivesToObj state.Directives\n" +
    "            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs\n" +
    "            let boolAttrsObj = boolAttrsToObj state.BoolAttrs\n" +
    "            let classListObj = state.ClassList\n" +
    "            emitJsExpr (name, src, color, size, slot, class', style, id, ariaLabel, ariaHidden, onClick, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) " + tripleQuote + jsxTemplate + tripleQuote + "\n" +
    "        )\n"

let generateIonicons () =
    let json = File.ReadAllText(".ionic_docs/api/icons.json")
    let icons = JsonSerializer.Deserialize<IconsFile>(json)

    let sb = System.Text.StringBuilder()
    
    // File header
    sb.AppendLine("// Auto-generated Ionicon component builders") |> ignore
    sb.AppendLine("// Do not edit manually - run: dotnet fsi scripts/ionic/GenerateIonicons.fsx") |> ignore
    sb.AppendLine("// Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")) |> ignore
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
    sb.AppendLine("/// Icon name constants for use with Icon.custom component") |> ignore
    sb.AppendLine("[<RequireQualifiedAccess>]") |> ignore
    sb.AppendLine("module IconName =") |> ignore
    
    // Generate name constants
    for icon in icons.icons do
        let fsharpName = toPascalCase icon.name
        sb.AppendLine("    [<Literal>]") |> ignore
        sb.AppendLine("    let " + fsharpName + " = \"" + icon.name + "\"") |> ignore
    
    sb.AppendLine("") |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine("// IONICON COMPONENT BUILDERS") |> ignore
    sb.AppendLine("// ============================================================================") |> ignore
    sb.AppendLine("") |> ignore
    sb.AppendLine("/// Ionicon components - each method renders an ion-icon with the specified name.") |> ignore
    sb.AppendLine("/// Usage: Icon.home(), Icon.add(), Icon.custom(name = \"my-icon\")") |> ignore
    sb.AppendLine("/// Props: color, size, slot, class', style, id, ariaLabel, ariaHidden, onClick, ref'") |> ignore
    sb.AppendLine("type Icon =") |> ignore
    
    // Generate general icon method first
    sb.Append(generateGeneralIconMethod()) |> ignore
    sb.AppendLine("") |> ignore
    
    // Generate individual icon methods
    for icon in icons.icons do
        sb.Append(generateIconMethod icon.name) |> ignore
        sb.AppendLine("") |> ignore

    File.WriteAllText("src/TakinProfit.Solid.Ionic/Ionicons.g.fs", sb.ToString())
    printfn "Generated Icon type with %d icon components + custom method" icons.icons.Length
    printfn "Also generated IconName module with %d name constants" icons.icons.Length

generateIonicons ()
