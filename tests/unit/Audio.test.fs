/// Tests for Solid.js audio primitives
module TakinProfit.Solid.Primitives.Audio.Tests

open Browser.Dom
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Audio
open TakinProfit.Vitest

// =============================================================================
// AudioState Tests
// =============================================================================

describe "AudioState" (fun () ->

    it "has Loading state" (fun () ->
        let state = AudioState.Loading
        expect(state).toBeDefined()
    )

    it "has Playing state" (fun () ->
        let state = AudioState.Playing
        expect(state).toBeDefined()
    )

    it "has Paused state" (fun () ->
        let state = AudioState.Paused
        expect(state).toBeDefined()
    )

    it "has Complete state" (fun () ->
        let state = AudioState.Complete
        expect(state).toBeDefined()
    )

    it "has Ready state" (fun () ->
        let state = AudioState.Ready
        expect(state).toBeDefined()
    )

    it "has Error state" (fun () ->
        let state = AudioState.Error
        expect(state).toBeDefined()
    )
)

// =============================================================================
// AudioSource Tests
// =============================================================================

describe "AudioSource" (fun () ->

    it "url creates string source" (fun () ->
        let src = AudioSource.url "test.mp3"
        expect(src).toBeDefined()
    )

    it "objectUrl creates source from URL" (fun () ->
        let src = AudioSource.objectUrl "blob:http://example.com/uuid"
        expect(src).toBeDefined()
    )

    it "fromObj creates source from any object" (fun () ->
        let src = AudioSource.fromObj {| test = true |}
        expect(src).toBeDefined()
    )
)

// =============================================================================
// AudioEventHandlers Tests
// =============================================================================

describe "AudioEventHandlers" (fun () ->

    it "empty creates empty handlers" (fun () ->
        let handlers = AudioEventHandlers.empty()
        expect(handlers).toBeDefined()
    )

    it "create builds handlers from list" (fun () ->
        let handlers = AudioEventHandlers.create [
            "timeupdate", fun _ -> ()
            "ended", fun _ -> ()
        ]
        expect(handlers).toBeDefined()
    )

    it "onTimeUpdate creates single handler" (fun () ->
        let handlers = AudioEventHandlers.onTimeUpdate (fun _ -> ())
        expect(handlers).toBeDefined()
    )

    it "onEnded creates single handler" (fun () ->
        let handlers = AudioEventHandlers.onEnded (fun _ -> ())
        expect(handlers).toBeDefined()
    )

    it "onError creates single handler" (fun () ->
        let handlers = AudioEventHandlers.onError (fun _ -> ())
        expect(handlers).toBeDefined()
    )
)

// =============================================================================
// makeAudio Tests
// =============================================================================

describe "makeAudio" (fun () ->

    it "returns HTMLAudioElement" (fun () ->
        Solid.createRoot (fun _ ->
            let player = makeAudio (AudioSource.url "test.mp3") (AudioEventHandlers.empty())
            expect(player).toBeDefined()
        )
    )
)

describe "makeAudioSimple" (fun () ->

    it "works without handlers" (fun () ->
        Solid.createRoot (fun _ ->
            let player = makeAudioSimple (AudioSource.url "test.mp3")
            expect(player).toBeDefined()
        )
    )
)

// =============================================================================
// makeAudioPlayer Tests
// =============================================================================

describe "makeAudioPlayer" (fun () ->

    it "returns controls object" (fun () ->
        Solid.createRoot (fun _ ->
            let controls = makeAudioPlayer (AudioSource.url "test.mp3") (AudioEventHandlers.empty())
            expect(controls).toBeDefined()
            expect(controls.play).toBeDefined()
            expect(controls.pause).toBeDefined()
            expect(controls.seek).toBeDefined()
            expect(controls.setVolume).toBeDefined()
            expect(controls.player).toBeDefined()
        )
    )
)

describe "makeAudioPlayerSimple" (fun () ->

    it "works without handlers" (fun () ->
        Solid.createRoot (fun _ ->
            let controls = makeAudioPlayerSimple (AudioSource.url "test.mp3")
            expect(controls).toBeDefined()
        )
    )
)

// =============================================================================
// createAudio Tests
// =============================================================================

describe "createAudio" (fun () ->

    it "returns store and controls" (fun () ->
        Solid.createRoot (fun _ ->
            let store, controls = createAudio (AudioSource.url "test.mp3") None None
            expect(store).toBeDefined()
            expect(controls).toBeDefined()
        )
    )

    it "store has state property" (fun () ->
        Solid.createRoot (fun _ ->
            let store, _ = createAudio (AudioSource.url "test.mp3") None None
            expect(store.state).toBeDefined()
        )
    )

    it "store has currentTime property" (fun () ->
        Solid.createRoot (fun _ ->
            let store, _ = createAudio (AudioSource.url "test.mp3") None None
            // currentTime starts at 0
            expect(store.currentTime).toBeGreaterThanOrEqual 0.0
        )
    )

    it "store has duration property" (fun () ->
        Solid.createRoot (fun _ ->
            let store, _ = createAudio (AudioSource.url "test.mp3") None None
            expect(store.duration).toBeGreaterThanOrEqual 0.0
        )
    )

    it "controls has seek function" (fun () ->
        Solid.createRoot (fun _ ->
            let _, controls = createAudio (AudioSource.url "test.mp3") None None
            expect(controls.seek).toBeDefined()
        )
    )

    it "controls has play function" (fun () ->
        Solid.createRoot (fun _ ->
            let _, controls = createAudio (AudioSource.url "test.mp3") None None
            expect(controls.play).toBeDefined()
        )
    )

    it "controls has pause function" (fun () ->
        Solid.createRoot (fun _ ->
            let _, controls = createAudio (AudioSource.url "test.mp3") None None
            expect(controls.pause).toBeDefined()
        )
    )

    it "controls has setVolume function" (fun () ->
        Solid.createRoot (fun _ ->
            let _, controls = createAudio (AudioSource.url "test.mp3") None None
            expect(controls.setVolume).toBeDefined()
        )
    )
)

describe "createAudioSimple" (fun () ->

    it "works with just source" (fun () ->
        Solid.createRoot (fun _ ->
            let store, controls = createAudioSimple (AudioSource.url "test.mp3")
            expect(store).toBeDefined()
            expect(controls).toBeDefined()
        )
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "AudioHelpers" (fun () ->

    it "createPlayableAudio returns store and controls" (fun () ->
        Solid.createRoot (fun _ ->
            let playing, _ = Solid.createSignal false
            let store, controls = createPlayableAudio "test.mp3" playing
            expect(store).toBeDefined()
            expect(controls).toBeDefined()
        )
    )

    it "createVolumeControlledAudio returns store and controls" (fun () ->
        Solid.createRoot (fun _ ->
            let volume, _ = Solid.createSignal 1.0
            let store, controls = createVolumeControlledAudio "test.mp3" volume
            expect(store).toBeDefined()
            expect(controls).toBeDefined()
        )
    )

    it "createReactiveAudio returns store and controls" (fun () ->
        Solid.createRoot (fun _ ->
            let playing, _ = Solid.createSignal false
            let volume, _ = Solid.createSignal 1.0
            let store, controls = createReactiveAudio "test.mp3" playing volume
            expect(store).toBeDefined()
            expect(controls).toBeDefined()
        )
    )
)
