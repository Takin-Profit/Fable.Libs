# TakinProfit.Solid.Primitives.Audio

Fable bindings for [@solid-primitives/audio](https://github.com/solidjs-community/solid-primitives/tree/main/packages/audio) - reactive audio playback for SolidJS.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Audio
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

let store, controls = createAudioSimple (AudioSource.url "song.mp3")

Html.div () {
    Html.span () { $"State: {store.state}" }
    Html.button [ Ev.onClick (fun _ -> controls.play() |> ignore) ] { "Play" }
    Html.button [ Ev.onClick (fun _ -> controls.pause()) ] { "Pause" }
}
```

## API

### createAudio

Full reactive audio player:

```fsharp
// Basic usage
let store, controls = createAudioSimple (AudioSource.url "audio.mp3")

// With reactive play/volume controls
let playing, setPlaying = Solid.createSignal false
let volume, setVolume = Solid.createSignal 1.0
let store, controls = createAudio (AudioSource.url "audio.mp3") (Some playing) (Some volume)

setPlaying true   // starts playback
setVolume 0.5     // sets volume to 50%
```

### AudioStore Properties

```fsharp
store.state        // AudioState: Loading | Playing | Paused | Complete | Stopped | Ready | Error
store.currentTime  // float - current position in seconds
store.duration     // float - total duration in seconds
store.volume       // float - 0.0 to 1.0
store.player       // HTMLAudioElement - raw element
```

### AudioControls

```fsharp
controls.play()         // Promise<unit> - start playback
controls.pause()        // unit - pause playback
controls.seek(30.0)     // unit - seek to 30 seconds
controls.setVolume(0.5) // unit - set volume to 50%
```

### makeAudioPlayer

Lower-level player without reactive store:

```fsharp
let player = makeAudioPlayerSimple (AudioSource.url "audio.mp3")
player.play() |> ignore
player.seek(10.0)
```

## License

MIT
