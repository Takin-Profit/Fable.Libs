// scripts/GenerateIcons.fsx
// Run with: dotnet fsi scripts/GenerateIcons.fsx

open System
open System.IO
open System.Text.Json

type IconEntry = { name: string; tags: string[] }
type IconsFile = { icons: IconEntry[] }

let toFSharpName (name: string) =
    name.Split('-')
    |> Array.map (fun s ->
        if s.Length > 0 then
            Char.ToUpper(s.[0]).ToString() + s.Substring(1)
        else
            s)
    |> String.concat ""

let generateIcons () =
    let json = File.ReadAllText(".ionic_docs/api/icons.json")
    let icons = JsonSerializer.Deserialize<IconsFile>(json)

    let sb = System.Text.StringBuilder()
    sb.AppendLine("// Auto-generated from docs/api/icons.json") |> ignore

    sb.AppendLine("// Do not edit manually - run: dotnet fsi scripts/GenerateIcons.fsx")
    |> ignore

    sb.AppendLine("") |> ignore
    sb.AppendLine("namespace TakinProfit.Solid.Ionic") |> ignore
    sb.AppendLine("") |> ignore
    sb.AppendLine("[<RequireQualifiedAccess>]") |> ignore
    sb.AppendLine("module Ionicon =") |> ignore

    for icon in icons.icons do
        let fsharpName = toFSharpName icon.name
        sb.AppendLine($"    [<Literal>]") |> ignore
        sb.AppendLine($"    let {fsharpName} = \"{icon.name}\"") |> ignore

    File.WriteAllText("src/TakinProfit.Solid.Ionic/Ionicons.g.fs", sb.ToString())
    printfn $"Generated {icons.icons.Length} icon constants"

generateIcons ()
