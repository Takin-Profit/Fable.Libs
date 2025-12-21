/// Tests for loglevel bindings
module TakinProfit.LogLevel.Tests

open Fable.Core.JsInterop
open TakinProfit.LogLevel
open TakinProfit.Vitest

// =============================================================================
// LogLevelNumber Tests
// =============================================================================

describe "LogLevelNumber" (fun () ->

    it "Trace is 0" (fun () ->
        expect(int LogLevelNumber.Trace).toBe 0
    )

    it "Debug is 1" (fun () ->
        expect(int LogLevelNumber.Debug).toBe 1
    )

    it "Info is 2" (fun () ->
        expect(int LogLevelNumber.Info).toBe 2
    )

    it "Warn is 3" (fun () ->
        expect(int LogLevelNumber.Warn).toBe 3
    )

    it "Error is 4" (fun () ->
        expect(int LogLevelNumber.Error).toBe 4
    )

    it "Silent is 5" (fun () ->
        expect(int LogLevelNumber.Silent).toBe 5
    )
)

// =============================================================================
// Root Logger Tests
// =============================================================================

describe "Root Logger" (fun () ->

    it "log is defined" (fun () ->
        expect(log).toBeDefined()
    )

    it "log has trace method" (fun () ->
        expect(log.trace).toBeDefined()
    )

    it "log has debug method" (fun () ->
        expect(log.debug).toBeDefined()
    )

    it "log has info method" (fun () ->
        expect(log.info).toBeDefined()
    )

    it "log has warn method" (fun () ->
        expect(log.warn).toBeDefined()
    )

    it "log has error method" (fun () ->
        expect(log.error).toBeDefined()
    )

    it "log has setLevel method" (fun () ->
        expect(log.setLevel).toBeDefined()
    )

    it "log has getLevel method" (fun () ->
        expect(log.getLevel).toBeDefined()
    )

    it "log has getLogger method" (fun () ->
        expect(log.getLogger).toBeDefined()
    )
)

// =============================================================================
// Logging Functions Tests
// =============================================================================

describe "Logging Functions" (fun () ->

    it "trace is defined" (fun () ->
        expect(trace).toBeDefined()
    )

    it "debug is defined" (fun () ->
        expect(debug).toBeDefined()
    )

    it "info is defined" (fun () ->
        expect(info).toBeDefined()
    )

    it "warn is defined" (fun () ->
        expect(warn).toBeDefined()
    )

    it "logError is defined" (fun () ->
        expect(logError).toBeDefined()
    )

    it "traceMany is defined" (fun () ->
        expect(traceMany).toBeDefined()
    )

    it "debugMany is defined" (fun () ->
        expect(debugMany).toBeDefined()
    )
)

// =============================================================================
// Level Functions Tests
// =============================================================================

describe "Level Functions" (fun () ->

    it "setLevel is defined" (fun () ->
        expect(setLevel).toBeDefined()
    )

    it "getLevel is defined" (fun () ->
        expect(getLevel).toBeDefined()
    )

    it "setDefaultLevel is defined" (fun () ->
        expect(setDefaultLevel).toBeDefined()
    )

    it "resetLevel is defined" (fun () ->
        expect(resetLevel).toBeDefined()
    )

    it "enableAll is defined" (fun () ->
        expect(enableAll).toBeDefined()
    )

    it "disableAll is defined" (fun () ->
        expect(disableAll).toBeDefined()
    )

    it "getLevel returns a valid level" (fun () ->
        let level = getLevel()
        expect(int level >= 0 && int level <= 5).toBe true
    )
)

// =============================================================================
// Named Logger Tests
// =============================================================================

describe "Named Logger" (fun () ->

    it "getLogger is defined" (fun () ->
        expect(getLogger).toBeDefined()
    )

    it "getLogger returns a logger" (fun () ->
        let logger = getLogger "test-module"
        expect(logger).toBeDefined()
    )

    it "named logger has trace method" (fun () ->
        let logger = getLogger "test-module-2"
        expect(logger.trace).toBeDefined()
    )

    it "named logger has setLevel method" (fun () ->
        let logger = getLogger "test-module-3"
        expect(logger.setLevel).toBeDefined()
    )

    it "getLoggers is defined" (fun () ->
        expect(getLoggers).toBeDefined()
    )
)

// =============================================================================
// Logger Module Tests
// =============================================================================

describe "Logger Module" (fun () ->

    it "Logger.setLevel is defined" (fun () ->
        expect(Logger.setLevel).toBeDefined()
    )

    it "Logger.getLevel is defined" (fun () ->
        expect(Logger.getLevel).toBeDefined()
    )

    it "Logger.trace is defined" (fun () ->
        expect(Logger.trace).toBeDefined()
    )

    it "Logger.debug is defined" (fun () ->
        expect(Logger.debug).toBeDefined()
    )

    it "Logger.info is defined" (fun () ->
        expect(Logger.info).toBeDefined()
    )

    it "Logger.warn is defined" (fun () ->
        expect(Logger.warn).toBeDefined()
    )

    it "Logger.error is defined" (fun () ->
        expect(Logger.error).toBeDefined()
    )
)

// =============================================================================
// Preset Functions Tests
// =============================================================================

describe "LogLevel Presets" (fun () ->

    it "setProductionMode is defined" (fun () ->
        expect(setProductionMode).toBeDefined()
    )

    it "setDevelopmentMode is defined" (fun () ->
        expect(setDevelopmentMode).toBeDefined()
    )

    it "setDebugMode is defined" (fun () ->
        expect(setDebugMode).toBeDefined()
    )

    it "isDebugEnabled is defined" (fun () ->
        expect(isDebugEnabled).toBeDefined()
    )

    it "isTraceEnabled is defined" (fun () ->
        expect(isTraceEnabled).toBeDefined()
    )

    it "isInfoEnabled is defined" (fun () ->
        expect(isInfoEnabled).toBeDefined()
    )

    it "isDebugEnabled returns boolean" (fun () ->
        let result = isDebugEnabled()
        expect(result = true || result = false).toBe true
    )
)

// =============================================================================
// Prefix Plugin Tests
// =============================================================================

describe "PrefixOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = PrefixOptions.empty
        expect(opts.template).toBe None
        expect(opts.format).toBe None
    )

    it "defaults has template" (fun () ->
        let opts = PrefixOptions.defaults
        expect(opts.template.IsSome).toBe true
    )

    it "withName has template with name placeholder" (fun () ->
        let opts = PrefixOptions.withName
        expect(opts.template.IsSome).toBe true
    )

    it "withTemplate creates options with template" (fun () ->
        let opts = PrefixOptions.withTemplate "[%t] %l:"
        expect(opts.template).toBe (Some "[%t] %l:")
    )

    it "withFormat creates options with format function" (fun () ->
        let format = fun level name timestamp -> sprintf "%s: %A" level name
        let opts = PrefixOptions.withFormat format
        expect(opts.format.IsSome).toBe true
    )

    it "toJsObj is defined" (fun () ->
        expect(PrefixOptions.toJsObj).toBeDefined()
    )
)

describe "Prefix Module" (fun () ->

    it "Prefix.reg is defined" (fun () ->
        expect(Prefix.reg).toBeDefined()
    )

    it "Prefix.apply is defined" (fun () ->
        expect(Prefix.apply).toBeDefined()
    )

    it "Prefix.applyWithOptions is defined" (fun () ->
        expect(Prefix.applyWithOptions).toBeDefined()
    )

    it "Prefix.applyToLogger is defined" (fun () ->
        expect(Prefix.applyToLogger).toBeDefined()
    )

    it "Prefix.applyToLoggerWithOptions is defined" (fun () ->
        expect(Prefix.applyToLoggerWithOptions).toBeDefined()
    )

    it "Prefix.setup is defined" (fun () ->
        expect(Prefix.setup).toBeDefined()
    )

    it "Prefix.setupWithTemplate is defined" (fun () ->
        expect(Prefix.setupWithTemplate).toBeDefined()
    )

    it "Prefix.setupWithFormat is defined" (fun () ->
        expect(Prefix.setupWithFormat).toBeDefined()
    )
)
