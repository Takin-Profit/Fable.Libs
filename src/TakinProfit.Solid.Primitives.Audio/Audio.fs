/// Solid.js audio primitives for reactive audio playback
///
/// Bindings for @solid-primitives/audio
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/audio
namespace TakinProfit.Solid.Primitives.Audio

open Browser.Types
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Type Definitions
// =============================================================================

/// Audio player state enumeration
[<RequireQualifiedAccess; StringEnum>]
type AudioState =
    | [<CompiledName("loading")>] Loading
    | [<CompiledName("playing")>] Playing
    | [<CompiledName("paused")>] Paused
    | [<CompiledName("complete")>] Complete
    | [<CompiledName("stopped")>] Stopped
    | [<CompiledName("ready")>] Ready
    | [<CompiledName("error")>] Error

/// Audio source can be a string URL, HTMLAudioElement, or MediaSource
[<Erase>]
type AudioSource =
    /// String URL to audio file
    static member inline url (src: string) : AudioSource = unbox src
    /// Existing HTMLAudioElement
    static member inline element (el: HTMLAudioElement) : AudioSource = unbox el
    /// Object URL from MediaSource (use URL.createObjectURL)
    static member inline objectUrl (url: string) : AudioSource = unbox url
    /// Any object (for MediaSource or other)
    static member inline fromObj (src: obj) : AudioSource = unbox src

/// Event handlers for audio events
/// Keys are event names (loadeddata, timeupdate, play, pause, error, ended, etc.)
type AudioEventHandlers = obj

/// Helper to create AudioEventHandlers
module AudioEventHandlers =
    /// Create empty handlers
    let empty () : AudioEventHandlers = createObj []

    /// Create handlers from a list of event name/handler pairs
    let create (handlers: (string * (Event -> unit)) list) : AudioEventHandlers =
        handlers |> List.map (fun (k, v) -> k, box v) |> createObj

    /// Create handlers with just timeupdate
    let onTimeUpdate (handler: Event -> unit) : AudioEventHandlers =
        createObj [ "timeupdate", box handler ]

    /// Create handlers with just ended
    let onEnded (handler: Event -> unit) : AudioEventHandlers =
        createObj [ "ended", box handler ]

    /// Create handlers with just error
    let onError (handler: Event -> unit) : AudioEventHandlers =
        createObj [ "error", box handler ]

/// Audio player controls returned by makeAudioPlayer
[<AllowNullLiteral>]
type AudioPlayerControls =
    /// Start playback (returns Promise)
    abstract play: unit -> JS.Promise<unit>
    /// Pause playback
    abstract pause: unit -> unit
    /// Seek to time in seconds
    abstract seek: float -> unit
    /// Set volume (0.0 to 1.0)
    abstract setVolume: float -> unit
    /// Raw HTMLAudioElement instance
    abstract player: HTMLAudioElement with get

/// Reactive audio store returned by createAudio
[<AllowNullLiteral>]
type AudioStore =
    /// Current state of the player
    abstract state: AudioState with get
    /// Current playback position in seconds
    abstract currentTime: float with get
    /// Total duration in seconds
    abstract duration: float with get
    /// Current volume (0.0 to 1.0)
    abstract volume: float with get
    /// Raw HTMLAudioElement instance
    abstract player: HTMLAudioElement with get

/// Controls returned by createAudio
[<AllowNullLiteral>]
type AudioControls =
    /// Seek to time in seconds
    abstract seek: float -> unit
    /// Set volume (0.0 to 1.0)
    abstract setVolume: float -> unit
    /// Start playback (returns Promise)
    abstract play: unit -> JS.Promise<unit>
    /// Pause playback
    abstract pause: unit -> unit

// =============================================================================
// makeAudio
// =============================================================================

[<AutoOpen>]
module Audio =

    /// Generates a basic audio instance with limited functionality.
    /// Attaches event handlers and handles cleanup automatically.
    ///
    /// @param src - Audio file path, URL, or MediaSource
    /// @param handlers - Event handlers to bind to the player
    /// @returns Raw HTMLAudioElement instance
    ///
    /// Usage:
    ///   let player = makeAudio (AudioSource.url "example.mp3") (AudioEventHandlers.empty())
    ///   player.play() |> ignore
    [<Import("makeAudio", "@solid-primitives/audio")>]
    let makeAudio (src: AudioSource) (handlers: AudioEventHandlers) : HTMLAudioElement = jsNative

    /// makeAudio with no event handlers
    [<Import("makeAudio", "@solid-primitives/audio")>]
    let makeAudioSimple (src: AudioSource) : HTMLAudioElement = jsNative

// =============================================================================
// makeAudioPlayer
// =============================================================================

[<AutoOpen>]
module AudioPlayer =

    /// Provides a basic interface for controlling audio playback.
    /// Returns controls for play, pause, seek, and volume.
    ///
    /// @param src - Audio file path, URL, or MediaSource
    /// @param handlers - Event handlers to bind to the player
    /// @returns Audio player controls object
    ///
    /// Usage:
    ///   let controls = makeAudioPlayer (AudioSource.url "example.mp3") (AudioEventHandlers.empty())
    ///   controls.play() |> ignore
    ///   controls.seek(30.0)
    ///   controls.setVolume(0.5)
    [<Import("makeAudioPlayer", "@solid-primitives/audio")>]
    let makeAudioPlayer (src: AudioSource) (handlers: AudioEventHandlers) : AudioPlayerControls = jsNative

    /// makeAudioPlayer with no event handlers
    [<Import("makeAudioPlayer", "@solid-primitives/audio")>]
    let makeAudioPlayerSimple (src: AudioSource) : AudioPlayerControls = jsNative

// =============================================================================
// createAudio
// =============================================================================

[<AutoOpen>]
module ReactiveAudio =

    /// Creates a reactive audio player with state tracking.
    /// Returns a reactive store and control functions.
    ///
    /// @param src - Audio source (can be static or accessor for dynamic changes)
    /// @param playing - Optional accessor to control play/pause reactively
    /// @param volume - Optional accessor to control volume reactively
    /// @returns Tuple of (AudioStore, AudioControls)
    ///
    /// Usage with static source:
    ///   let store, controls = createAudio (AudioSource.url "sample.mp3") None None
    ///   console.log(store.state, store.duration)
    ///   controls.play() |> ignore
    ///
    /// Usage with reactive controls:
    ///   let playing, setPlaying = Solid.createSignal false
    ///   let volume, setVolume = Solid.createSignal 1.0
    ///   let store, controls = createAudio (AudioSource.url "sample.mp3") (Some playing) (Some volume)
    ///   setPlaying true  // starts playback
    ///   setVolume 0.5    // sets volume to 50%
    [<Import("createAudio", "@solid-primitives/audio")>]
    let createAudio
        (src: AudioSource)
        (playing: Accessor<bool> option)
        (volume: Accessor<float> option)
        : AudioStore * AudioControls = jsNative

    /// createAudio with accessor source for dynamic audio changes
    [<Import("createAudio", "@solid-primitives/audio")>]
    let createAudioDynamic
        (src: Accessor<AudioSource>)
        (playing: Accessor<bool> option)
        (volume: Accessor<float> option)
        : AudioStore * AudioControls = jsNative

    /// createAudio with just the source (no reactive controls)
    [<Import("createAudio", "@solid-primitives/audio")>]
    let createAudioSimple (src: AudioSource) : AudioStore * AudioControls = jsNative

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module AudioHelpers =

    /// Create audio with reactive play control
    let inline createPlayableAudio (src: string) (playing: Accessor<bool>) : AudioStore * AudioControls =
        createAudio (AudioSource.url src) (Some playing) None

    /// Create audio with reactive volume control
    let inline createVolumeControlledAudio (src: string) (volume: Accessor<float>) : AudioStore * AudioControls =
        createAudio (AudioSource.url src) None (Some volume)

    /// Create fully reactive audio with both play and volume controls
    let inline createReactiveAudio
        (src: string)
        (playing: Accessor<bool>)
        (volume: Accessor<float>)
        : AudioStore * AudioControls =
        createAudio (AudioSource.url src) (Some playing) (Some volume)

    /// Quick play helper - creates player and starts playing
    let inline playAudio (src: string) : AudioPlayerControls =
        let controls = makeAudioPlayerSimple (AudioSource.url src)
        controls.play() |> ignore
        controls
