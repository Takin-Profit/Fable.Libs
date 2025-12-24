<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Audio" alt="Solid Primitives Audio">
</p>

# @solid-primitives/audio

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/audio?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/audio)
[![size](https://img.shields.io/npm/v/@solid-primitives/audio?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/audio)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Primitive to manage audio playback in browser. The primitives are easily composable and extended. To create your own audio element, consider using `makeAudioPlayer` which allows you to supply a player instance that matches built-in standard Audio API.

Each primitive also exposes the audio instance for further custom extensions. Within an SSR context this audio primitive performs noops but never interrupts process. Time values and durations are zero'd and in LOADING state.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Audio
femto --resolve
```

## Types

### AudioState

```fsharp
[<RequireQualifiedAccess>]
type AudioState =
    | Loading
    | Playing
    | Paused
    | Complete
    | Stopped
    | Ready
    | Error
```

### AudioSource

```fsharp
type AudioSource =
    // Static methods to create AudioSource
    static member url (src: string) : AudioSource
    static member element (el: HTMLAudioElement) : AudioSource
    static member objectUrl (url: string) : AudioSource
    static member fromObj (src: obj) : AudioSource
```

### AudioEventHandlers

Event handlers for audio events. Create using the `AudioEventHandlers` helper module.

### AudioStore

Reactive audio store returned by `createAudio`:

```fsharp
type AudioStore =
    abstract state: AudioState
    abstract currentTime: float
    abstract duration: float
    abstract volume: float
    abstract player: HTMLAudioElement
```

### AudioPlayerControls

Controls returned by `makeAudioPlayer`:

```fsharp
type AudioPlayerControls =
    abstract play: unit -> JS.Promise<unit>
    abstract pause: unit -> unit
    abstract seek: float -> unit
    abstract setVolume: float -> unit
    abstract player: HTMLAudioElement
```

### AudioControls

Controls returned by `createAudio`:

```fsharp
type AudioControls =
    abstract seek: float -> unit
    abstract setVolume: float -> unit
    abstract play: unit -> JS.Promise<unit>
    abstract pause: unit -> unit
```

## Non-Reactive Primitives

### makeAudio

A foundational primitive with no player controls but exposes raw player object.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

// With event handlers
let handlers = AudioEventHandlers.create [
    "timeupdate", box (fun e -> printfn "Time: %f" e.target?currentTime)
    "ended", box (fun e -> printfn "Playback ended")
]

let player = makeAudio (AudioSource.url "example.mp3") handlers
player.play() |> ignore
```

Without event handlers:

```fsharp
let player = makeAudioSimple (AudioSource.url "example.mp3")
player.play() |> ignore
```

**Type signatures:**
```fsharp
let makeAudio (src: AudioSource) (handlers: AudioEventHandlers) : HTMLAudioElement
let makeAudioSimple (src: AudioSource) : HTMLAudioElement
```

### makeAudioPlayer

Provides a basic interface for controlling audio playback.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

let controls = makeAudioPlayerSimple (AudioSource.url "example.mp3")

controls.play() |> ignore
controls.pause()
controls.seek(30.0)  // Seek to 30 seconds
controls.setVolume(0.5)  // Set volume to 50%
```

With event handlers:

```fsharp
let handlers = AudioEventHandlers.onEnded (fun e -> printfn "Song finished!")
let controls = makeAudioPlayer (AudioSource.url "example.mp3") handlers

controls.play() |> ignore
```

**Type signatures:**
```fsharp
let makeAudioPlayer (src: AudioSource) (handlers: AudioEventHandlers) : AudioPlayerControls
let makeAudioPlayerSimple (src: AudioSource) : AudioPlayerControls
```

**Note:** The `seek` function falls back to `fastSeek` on supporting browsers.

## Reactive Primitives

### createAudio

Creates a reactive audio player with state tracking.

**Basic usage (no reactive controls):**

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

let store, controls = createAudioSimple (AudioSource.url "sample.mp3")

// Access reactive properties
printfn "State: %A" store.state
printfn "Current time: %f" store.currentTime
printfn "Duration: %f" store.duration

// Use controls
controls.play() |> ignore
controls.seek(10.0)
```

**With reactive play control:**

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

let playing, setPlaying = Solid.createSignal false

let store, controls = createAudio (AudioSource.url "sample.mp3") (Some playing) None

// Start playing by setting signal
setPlaying true

// Or use controls directly
controls.pause()
controls.play() |> ignore
```

**With reactive volume control:**

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

let volume, setVolume = Solid.createSignal 1.0

let store, controls = createAudio (AudioSource.url "sample.mp3") None (Some volume)

// Change volume reactively
setVolume 0.5  // 50%
setVolume 0.0  // Mute
```

**With both controls:**

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

let playing, setPlaying = Solid.createSignal false
let volume, setVolume = Solid.createSignal 1.0

let store, controls = createAudio (AudioSource.url "sample.mp3") (Some playing) (Some volume)

setPlaying true
setVolume 0.7
```

**Type signatures:**
```fsharp
let createAudio
    (src: AudioSource)
    (playing: Accessor<bool> option)
    (volume: Accessor<float> option)
    : AudioStore * AudioControls

let createAudioDynamic
    (src: Accessor<AudioSource>)
    (playing: Accessor<bool> option)
    (volume: Accessor<float> option)
    : AudioStore * AudioControls

let createAudioSimple (src: AudioSource) : AudioStore * AudioControls
```

### Dynamic Audio Source

The source property can be a signal for dynamic audio changes. Upon switching source via signal, it will continue playing from head.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

let src, setSrc = Solid.createSignal "sample.mp3"
let store, controls = createAudioDynamic src None None

// Switch audio source
setSrc "sample2.mp3"
```

## Helper Functions

### AudioEventHandlers Module

Helper functions for creating event handlers:

```fsharp
open TakinProfit.Solid.Primitives.Audio

// Empty handlers
let emptyHandlers = AudioEventHandlers.empty()

// On time update
let timeHandlers = AudioEventHandlers.onTimeUpdate (fun e ->
    printfn "Time: %f" e.target?currentTime
)

// On ended
let endedHandlers = AudioEventHandlers.onEnded (fun e ->
    printfn "Audio finished"
)

// On error
let errorHandlers = AudioEventHandlers.onError (fun e ->
    printfn "Error: %A" e
)

// Custom handlers
let customHandlers = AudioEventHandlers.create [
    "play", box (fun e -> printfn "Playing")
    "pause", box (fun e -> printfn "Paused")
    "timeupdate", box (fun e -> printfn "Time: %f" e.target?currentTime)
    "ended", box (fun e -> printfn "Ended")
]
```

### AudioHelpers Module

Convenience functions for common audio patterns:

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

// Audio with reactive play control
let playing, setPlaying = createSignal false
let store, controls = createPlayableAudio "sample.mp3" playing

// Audio with reactive volume control
let volume, setVolume = createSignal 1.0
let store, controls = createVolumeControlledAudio "sample.mp3" volume

// Fully reactive audio
let playing, setPlaying = createSignal false
let volume, setVolume = createSignal 1.0
let store, controls = createReactiveAudio "sample.mp3" playing volume

// Quick play - creates player and starts playing immediately
let controls = playAudio "sample.mp3"
```

**Type signatures:**
```fsharp
let createPlayableAudio (src: string) (playing: Accessor<bool>) : AudioStore * AudioControls
let createVolumeControlledAudio (src: string) (volume: Accessor<float>) : AudioStore * AudioControls
let createReactiveAudio (src: string) (playing: Accessor<bool>) (volume: Accessor<float>) : AudioStore * AudioControls
let playAudio (src: string) : AudioPlayerControls
```

## Real-World Examples

### Audio Player Component

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

type AudioPlayerProps = {
    src: string
}

let AudioPlayer (props: AudioPlayerProps) =
    let playing, setPlaying = createSignal false
    let volume, setVolume = createSignal 1.0

    let store, controls = createAudio (AudioSource.url props.src) (Some playing) (Some volume)

    // Auto-pause when component unmounts
    Solid.onCleanup (fun () ->
        controls.pause()
    )

    Html.div () {
        Html.div () {
            Html.button (
                onClick = fun _ ->
                    if playing() then controls.pause() else controls.play() |> ignore
            ) {
                Html.text (if playing() then "Pause" else "Play")
            }

            Html.button (
                onClick = fun _ -> controls.pause()
            ) {
                "Stop"
            }

            Html.button (
                onClick = fun _ -> setVolume 0.0
            ) {
                "Mute"
            }
        }

        Html.input (
            type' = "range",
            min = "0",
            max = "100",
            value = string (int (volume() * 100.0)),
            onInput = fun e ->
                setVolume (float e.target?value / 100.0)
        ) {}

        Html.div () {
            Html.span () {
                sprintf "%s - %s"
                    (match store.state with
                     | AudioState.Loading -> "Loading..."
                     | AudioState.Playing -> "Playing"
                     | AudioState.Paused -> "Paused"
                     | AudioState.Complete -> "Complete"
                     | AudioState.Error -> "Error"
                     | _ -> "")
                    (if store.duration > 0.0 then
                         sprintf "%s / %s"
                             (TimeSpan.FromSeconds(store.currentTime).ToString(@"mm\:ss")
                             TimeSpan.FromSeconds(store.duration).ToString(@"mm\:ss")
                     else "")
            }
        }

        Html.input (
            type' = "range",
            min = "0",
            max = string store.duration,
            value = string store.currentTime,
            onInput = fun e ->
                controls.seek (float e.target?value)
        ) {}
    }
```

### Multi-Track Audio Player

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

let MultiTrackPlayer () =
    let currentTrack, setCurrentTrack = createSignal 0
    let tracks = createSignal [|
        "track1.mp3"
        "track2.mp3"
        "track3.mp3"
    |]

    let playing, setPlaying = createSignal false
    let volume, setVolume = createSignal 1.0

    let src = Solid.createMemo (fun () ->
        AudioSource.url (tracks().[currentTrack()])
    )

    let store, controls = createAudio src (Some playing) (Some volume)

    Html.div () {
        Html.h2 () { "Audio Player" }

        Html.button (
            onClick = fun _ ->
                let prev = (currentTrack() - 1 + tracks().Length) % tracks().Length
                setCurrentTrack prev
        ) {
            "Previous"
        }

        Html.button (
            onClick = fun _ ->
                if playing() then controls.pause() else controls.play() |> ignore
        ) {
            Html.text (if playing() then "Pause" else "Play")
        }

        Html.button (
            onClick = fun _ ->
                let next = (currentTrack() + 1) % tracks().Length
                setCurrentTrack next
        ) {
            "Next"
        }

        Html.p () {
            sprintf "Track %d of %d: %s"
                (currentTrack() + 1)
                tracks().Length
                (tracks().[currentTrack()])
        }

        Html.input (
            type' = "range",
            min = "0",
            max = "100",
            value = string (int (volume() * 100.0)),
            onInput = fun e ->
                setVolume (float e.target?value / 100.0)
        ) {}

        Html.p () {
            sprintf "Time: %.1fs / %.1fs" store.currentTime store.duration
        }
    }
```

### Progress Bar Component

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

let AudioProgressBar (props: {| store: AudioStore; controls: AudioControls |}) =
    let progress = Solid.createMemo (fun () ->
        if props.store.duration > 0.0 then
            (props.store.currentTime / props.store.duration) * 100.0
        else
            0.0
    )

    Html.div () {
        Html.input (
            type' = "range",
            min = "0",
            max = "100",
            value = string progress(),
            onInput = fun e ->
                let time = (float e.target?value / 100.0) * props.store.duration
                props.controls.seek time
        ) {}
    }
```

### Auto-Playing Background Audio

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio

let BackgroundAudio (src: string) =
    let playing, setPlaying = createSignal false

    // Auto-play after user interaction
    let userInteracted, setUserInteracted = createSignal false

    let handlers = AudioEventHandlers.create [
        "ended", box (fun e ->
            // Loop playback
            setPlaying false
            setPlaying true
        )
    ]

    let store, controls = createAudio (AudioSource.url src) (Some playing) None handlers

    // Create a play button to trigger user interaction
    let showPlayButton = Solid.createMemo (fun () ->
        not userInteracted() && not playing()
    )

    Html.div () {
        Solid.Show (``when`` = showPlayButton) {
            Html.button (
                onClick = fun _ ->
                    setUserInteracted true
                    setPlaying true
                    controls.play() |> ignore
            ) {
                "Enable Audio"
            }
        }
    }
```

## Audio Source Types

`createAudio`, `makeAudio`, and `makeAudioPlayer` all accept various source types:

```fsharp
open TakinProfit.Solid.Primitives.Audio

// String URL
let urlSource = AudioSource.url "audio.mp3"
let audio = makeAudioSimple urlSource

// HTMLAudioElement
let existingElement = Browser.Dom.document.createElement_audio ()
let elementSource = AudioSource.element existingElement
let audio2 = makeAudioSimple elementSource

// Object URL from MediaSource/Blob
let objectUrlSource = AudioSource.objectUrl "blob:https://..."
let audio3 = makeAudioSimple objectUrlSource

// Any object
let objSource = AudioSource.fromObj someObj
let audio4 = makeAudioSimple objSource
```

## Demo

You may view a working example here: https://stackblitz.com/edit/vitejs-vite-zwfs6h?file=src%2Fmain.tsx

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
