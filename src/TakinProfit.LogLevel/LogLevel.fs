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

// =============================================================================
// Prefix Plugin (loglevel-plugin-prefix)
// =============================================================================

/// Options for configuring the prefix plugin
type PrefixOptions =
    { /// Template string with placeholders: %t (timestamp), %l (level), %n (name)
      template: string option
      /// Function to format the level string
      levelFormatter: (string -> string) option
      /// Function to format the logger name
      nameFormatter: (string option -> string) option
      /// Function to format the timestamp
      timestampFormatter: (System.DateTime -> string) option
      /// Custom format function (overrides template)
      format: (string -> string option -> System.DateTime -> string) option }

module PrefixOptions =
    /// Default/empty options
    let empty: PrefixOptions =
        { template = None
          levelFormatter = None
          nameFormatter = None
          timestampFormatter = None
          format = None }

    /// Default template: "[%t] %l:"
    let defaults: PrefixOptions =
        { empty with template = Some "[%t] %l:" }

    /// Template with logger name: "[%t] %l (%n):"
    let withName: PrefixOptions =
        { empty with template = Some "[%t] %l (%n):" }

    /// Create options with a custom template
    let withTemplate (template: string) : PrefixOptions =
        { empty with template = Some template }

    /// Create options with a custom format function
    let withFormat (format: string -> string option -> System.DateTime -> string) : PrefixOptions =
        { empty with format = Some format }

    /// Convert to JS object
    let toJsObj (opts: PrefixOptions) : obj =
        createObj [
            if opts.template.IsSome then "template" ==> opts.template.Value
            if opts.levelFormatter.IsSome then "levelFormatter" ==> opts.levelFormatter.Value
            if opts.nameFormatter.IsSome then "nameFormatter" ==> opts.nameFormatter.Value
            if opts.timestampFormatter.IsSome then "timestampFormatter" ==> opts.timestampFormatter.Value
            if opts.format.IsSome then
                "format" ==> (fun level name timestamp -> opts.format.Value level name timestamp)
        ]

/// Prefix plugin module
module Prefix =

    [<Import("default", "loglevel-plugin-prefix")>]
    let private prefixPlugin: obj = jsNative

    /// Register the prefix plugin with loglevel (must be called once before apply)
    let reg () : unit =
        emitJsExpr (prefixPlugin, log) "$0.reg($1)"

    /// Apply prefix formatting to the root logger with default options
    let apply () : Logger =
        emitJsExpr (prefixPlugin, log) "$0.apply($1)"

    /// Apply prefix formatting to the root logger with options
    let applyWithOptions (options: PrefixOptions) : Logger =
        let jsOpts = PrefixOptions.toJsObj options
        emitJsExpr (prefixPlugin, log, jsOpts) "$0.apply($1, $2)"

    /// Apply prefix formatting to a specific logger
    let applyToLogger (logger: Logger) : Logger =
        emitJsExpr (prefixPlugin, logger) "$0.apply($1)"

    /// Apply prefix formatting to a specific logger with options
    let applyToLoggerWithOptions (logger: Logger) (options: PrefixOptions) : Logger =
        let jsOpts = PrefixOptions.toJsObj options
        emitJsExpr (prefixPlugin, logger, jsOpts) "$0.apply($1, $2)"

    /// Quick setup: register and apply with default prefix
    let setup () : unit =
        reg()
        apply() |> ignore

    /// Quick setup with custom template
    let setupWithTemplate (template: string) : unit =
        reg()
        applyWithOptions (PrefixOptions.withTemplate template) |> ignore

    /// Quick setup with custom format function
    let setupWithFormat (format: string -> string option -> System.DateTime -> string) : unit =
        reg()
        applyWithOptions (PrefixOptions.withFormat format) |> ignore

