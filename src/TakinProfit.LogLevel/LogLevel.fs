/// Fable bindings for loglevel - minimal lightweight logging for JavaScript
///
/// Bindings for loglevel npm package
/// See: https://github.com/pimterry/loglevel
namespace TakinProfit.LogLevel

open System
open Fable.Core
open Fable.Core.JsInterop

// =============================================================================
// LogLevel Enum
// =============================================================================

/// Log levels - matches loglevel's internal levels
[<RequireQualifiedAccess>]
type LogLevelNumber =
    | Trace = 0
    | Debug = 1
    | Info = 2
    | Warn = 3
    | Error = 4
    | Silent = 5

/// Log level descriptor - can be string or number
[<RequireQualifiedAccess; StringEnum(CaseRules.LowerFirst)>]
type LogLevelName =
    | Trace
    | Debug
    | Info
    | Warn
    | Error
    | Silent

// =============================================================================
// Logger Interface
// =============================================================================

/// Logger interface - the main logging object
[<AllowNullLiteral>]
type Logger =
    /// Output trace message to console (includes stack trace)
    abstract trace: [<ParamArray>] msg: obj array -> unit
    /// Output debug message to console
    abstract debug: [<ParamArray>] msg: obj array -> unit
    /// Output debug message (alias for debug)
    abstract log: [<ParamArray>] msg: obj array -> unit
    /// Output info message to console
    abstract info: [<ParamArray>] msg: obj array -> unit
    /// Output warn message to console
    abstract warn: [<ParamArray>] msg: obj array -> unit
    /// Output error message to console
    abstract error: [<ParamArray>] msg: obj array -> unit
    /// Set the logging level
    abstract setLevel: level: obj * ?persist: bool -> unit
    /// Get the current logging level
    abstract getLevel: unit -> int
    /// Set the default level (only if no level has been persisted)
    abstract setDefaultLevel: level: obj -> unit
    /// Reset the level to default and clear persisted level
    abstract resetLevel: unit -> unit
    /// Enable all log messages (equivalent to setLevel("trace"))
    abstract enableAll: ?persist: bool -> unit
    /// Disable all log messages (equivalent to setLevel("silent"))
    abstract disableAll: ?persist: bool -> unit
    /// Rebuild the logging methods
    abstract rebuild: unit -> unit
    /// Log levels object
    abstract levels: obj

/// Root logger interface - extends Logger with getLogger and noConflict
[<AllowNullLiteral>]
type RootLogger =
    inherit Logger
    /// Get a named logger
    abstract getLogger: name: string -> Logger
    /// Get all loggers
    abstract getLoggers: unit -> obj
    /// Reset the log global to avoid conflicts
    abstract noConflict: unit -> RootLogger

// =============================================================================
// Log Import
// =============================================================================

[<AutoOpen>]
module LogLevelImports =

    /// The root logger instance
    [<Import("default", "loglevel")>]
    let log: RootLogger = jsNative

// =============================================================================
// Logging Functions (functional API)
// =============================================================================

[<AutoOpen>]
module LoggingFunctions =

    /// Log a trace message (includes stack trace)
    let inline trace (msg: obj) : unit = log.trace [| msg |]

    /// Log a trace message with multiple arguments
    let inline traceMany (msgs: obj array) : unit = log.trace msgs

    /// Log a debug message
    let inline debug (msg: obj) : unit = log.debug [| msg |]

    /// Log a debug message with multiple arguments
    let inline debugMany (msgs: obj array) : unit = log.debug msgs

    /// Log an info message
    let inline info (msg: obj) : unit = log.info [| msg |]

    /// Log an info message with multiple arguments
    let inline infoMany (msgs: obj array) : unit = log.info msgs

    /// Log a warning message
    let inline warn (msg: obj) : unit = log.warn [| msg |]

    /// Log a warning message with multiple arguments
    let inline warnMany (msgs: obj array) : unit = log.warn msgs

    /// Log an error message
    let inline logError (msg: obj) : unit = log.error [| msg |]

    /// Log an error message with multiple arguments
    let inline logErrorMany (msgs: obj array) : unit = log.error msgs

// =============================================================================
// Level Management Functions
// =============================================================================

[<AutoOpen>]
module LevelFunctions =

    /// Set the log level using a LogLevelNumber
    let setLevel (level: LogLevelNumber) : unit =
        log.setLevel (int level)

    /// Set the log level using a string name
    let setLevelByName (name: string) : unit =
        log.setLevel name

    /// Set the log level with persistence option
    let setLevelPersist (level: LogLevelNumber) (persist: bool) : unit =
        log.setLevel (int level, persist)

    /// Get the current log level as LogLevelNumber
    let getLevel () : LogLevelNumber =
        log.getLevel() |> enum<LogLevelNumber>

    /// Set the default log level (only applies if no level persisted)
    let setDefaultLevel (level: LogLevelNumber) : unit =
        log.setDefaultLevel (int level)

    /// Set the default log level by name
    let setDefaultLevelByName (name: string) : unit =
        log.setDefaultLevel name

    /// Reset to default level and clear persisted level
    let resetLevel () : unit =
        log.resetLevel()

    /// Enable all log messages (set level to trace)
    let enableAll () : unit =
        log.enableAll()

    /// Enable all log messages with persistence option
    let enableAllPersist (persist: bool) : unit =
        log.enableAll persist

    /// Disable all log messages (set level to silent)
    let disableAll () : unit =
        log.disableAll()

    /// Disable all log messages with persistence option
    let disableAllPersist (persist: bool) : unit =
        log.disableAll persist

    /// Rebuild the logging methods
    let rebuild () : unit =
        log.rebuild()

// =============================================================================
// Named Logger Functions
// =============================================================================

[<AutoOpen>]
module NamedLoggerFunctions =

    /// Get a named logger
    let getLogger (name: string) : Logger =
        log.getLogger name

    /// Get all loggers as a dictionary
    let getLoggers () : obj =
        log.getLoggers()

// =============================================================================
// Logger Extensions
// =============================================================================

module Logger =

    /// Set the level on a specific logger
    let setLevel (level: LogLevelNumber) (logger: Logger) : unit =
        logger.setLevel (int level)

    /// Set the level by name on a specific logger
    let setLevelByName (name: string) (logger: Logger) : unit =
        logger.setLevel name

    /// Get the level from a specific logger
    let getLevel (logger: Logger) : LogLevelNumber =
        logger.getLevel() |> enum<LogLevelNumber>

    /// Set the default level on a specific logger
    let setDefaultLevel (level: LogLevelNumber) (logger: Logger) : unit =
        logger.setDefaultLevel (int level)

    /// Enable all on a specific logger
    let enableAll (logger: Logger) : unit =
        logger.enableAll()

    /// Disable all on a specific logger
    let disableAll (logger: Logger) : unit =
        logger.disableAll()

    /// Log trace on a specific logger
    let trace (msg: obj) (logger: Logger) : unit =
        logger.trace [| msg |]

    /// Log debug on a specific logger
    let debug (msg: obj) (logger: Logger) : unit =
        logger.debug [| msg |]

    /// Log info on a specific logger
    let info (msg: obj) (logger: Logger) : unit =
        logger.info [| msg |]

    /// Log warn on a specific logger
    let warn (msg: obj) (logger: Logger) : unit =
        logger.warn [| msg |]

    /// Log error on a specific logger
    let error (msg: obj) (logger: Logger) : unit =
        logger.error [| msg |]

// =============================================================================
// Convenience Presets
// =============================================================================

[<AutoOpen>]
module LogLevelPresets =

    /// Set logging to production mode (only errors)
    let setProductionMode () : unit =
        setLevel LogLevelNumber.Error

    /// Set logging to development mode (all messages)
    let setDevelopmentMode () : unit =
        setLevel LogLevelNumber.Trace

    /// Set logging to debug mode (debug and above)
    let setDebugMode () : unit =
        setLevel LogLevelNumber.Debug

    /// Check if debug logging is enabled
    let isDebugEnabled () : bool =
        getLevel() <= LogLevelNumber.Debug

    /// Check if trace logging is enabled
    let isTraceEnabled () : bool =
        getLevel() <= LogLevelNumber.Trace

    /// Check if info logging is enabled
    let isInfoEnabled () : bool =
        getLevel() <= LogLevelNumber.Info
