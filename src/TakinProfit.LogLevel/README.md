# loglevel [![NPM version][npm-image]][npm-url] [![NPM downloads](https://img.shields.io/npm/dw/loglevel.svg)](https://www.npmjs.com/package/loglevel) [![Build Status](https://github.com/pimterry/loglevel/actions/workflows/ci.yml/badge.svg)](https://github.com/pimterry/loglevel/actions/workflows/ci.yml)

[npm-image]: https://img.shields.io/npm/v/loglevel.svg?style=flat
[npm-url]: https://npmjs.org/package/loglevel

> _Don't debug with logs alone - check out [HTTP Toolkit](https://httptoolkit.tech/javascript): beautiful, powerful & open-source tools for building, testing & debugging HTTP(S)_

Minimal lightweight simple logging for JavaScript (browsers, node.js or elsewhere). loglevel extends `console.log()` & friends with level-based logging and filtering, with none of console's downsides.

## Features

### Simple

* Log things at a given level (trace/debug/info/warn/error) to `console` object (as seen in all modern browsers & node.js)
* Filter logging by level (all above or 'silent'), so you can disable all but error logging in production
* Single file, no dependencies, weighs in at 1.4 KB minified and gzipped

### Effective

* Log methods gracefully fall back to simpler console logging methods if more specific ones aren't available
* Logging calls still succeed even if there's no `console` object at all
* Consistent reliable API that works in every JavaScript environment with a console available

### Convenient

* Log output keeps line numbers (no wrapper functions)
* Works with all standard JavaScript loading systems
* Logging is filtered to "warn" level by default
* Handles situations where console logging is not initially available (IE8/9)
* Extensible with plugins for formatting and redirection

## Installation

```bash
dotnet add package TakinProfit.LogLevel
femto --resolve
```

## Basic Usage

All logging functions are available directly (auto-opened modules):

```fsharp
// Import the module
open TakinProfit.LogLevel

// Log at different levels
trace "Detailed trace message"
debug "Debug information"
info "General information"
warn "Warning message"
logError "Error message"
```

### Multiple Arguments

Pass multiple arguments and they'll be concatenated automatically:

```fsharp
open TakinProfit.LogLevel

// Prints 'User john logged in at 10:30 AM'
info "User" "john" "logged in at" "10:30 AM"
```

### Check Log Level Before Expensive Operations

Optimize by checking if logging is enabled before generating expensive data:

```fsharp
open TakinProfit.LogLevel

if isDebugEnabled() then
    let expensiveData = generateExpensiveData()
    debug expensiveData
```

## Setting Log Level

### Set Level by Enum

```fsharp
open TakinProfit.LogLevel

// Only show errors and above (production mode)
setLevel LogLevelNumber.Error

// Show all messages (development mode)
setLevel LogLevelNumber.Trace

// Show debug and above
setLevel LogLevelNumber.Debug

// Disable all logging
setLevel LogLevelNumber.Silent
```

### Set Level by String

```fsharp
open TakinProfit.LogLevel

// Case-insensitive string names
setLevelByName "error"
setLevelByName "warn"
setLevelByName "info"
setLevelByName "debug"
setLevelByName "trace"
setLevelByName "silent"
```

### Convenience Presets

Quick preset functions for common scenarios:

```fsharp
open TakinProfit.LogLevel

// Production mode: errors only
setProductionMode()

// Development mode: all messages
setDevelopmentMode()

// Debug mode: debug and above
setDebugMode()
```

### Get Current Level

```fsharp
open TakinProfit.LogLevel

let currentLevel = getLevel()
printfn "Current log level: %A" currentLevel
```

### Check if Level is Enabled

```fsharp
open TakinProfit.LogLevel

if isDebugEnabled() then
    debug "Debug logging is enabled"

if isTraceEnabled() then
    trace "Trace logging is enabled"

if isInfoEnabled() then
    info "Info logging is enabled"
```

## Level Persistence

Log level is persisted by default using LocalStorage (or cookies as fallback):

```fsharp
open TakinProfit.LogLevel

// Set level with persistence (default behavior)
setLevel LogLevelNumber.Info

// Set level without persistence
setLevelPersist LogLevelNumber.Debug false

// Set default level (only if no persisted level exists)
setDefaultLevel LogLevelNumber.Error
```

## Reset Level

Reset to default level and clear persisted level:

```fsharp
open TakinProfit.LogLevel

// Reset to default (WARN if no explicit default set)
resetLevel()
```

## Enable/Disable All

Quick functions to enable or disable all logging:

```fsharp
open TakinProfit.LogLevel

// Enable all messages (equivalent to trace level)
enableAll()

// Enable all with persistence option
enableAllPersist true

// Disable all messages (equivalent to silent)
disableAll()

// Disable all with persistence option
disableAllPersist true
```

## Named Loggers

Create separate loggers for different parts of your application:

```fsharp
open TakinProfit.LogLevel

// Get a named logger
let moduleLogger = getLogger "my-module"

// Use it just like the root logger
moduleLogger.trace "Module trace"
moduleLogger.debug "Module debug"
moduleLogger.info "Module info"
moduleLogger.warn "Module warning"
moduleLogger.error "Module error"

// Set level on specific logger
Logger.setLevel LogLevelNumber.Debug moduleLogger

// Get level from specific logger
let loggerLevel = Logger.getLevel moduleLogger
```

### Get All Loggers

```fsharp
open TakinProfit.LogLevel

let allLoggers = getLoggers()
// Returns a dictionary of all loggers
```

## Using Logger Module

The `Logger` module provides functions that work on any logger:

```fsharp
open TakinProfit.LogLevel

let myLogger = getLogger "app"

// Set level on specific logger
Logger.setLevel LogLevelNumber.Info myLogger

// Get level from specific logger
let level = Logger.getLevel myLogger

// Log on specific logger
Logger.info "Info message" myLogger
Logger.warn "Warning message" myLogger
Logger.debug "Debug message" myLogger

// Enable/disable on specific logger
Logger.enableAll myLogger
Logger.disableAll myLogger
```

## Log Levels

### LogLevelNumber Enum

```fsharp
type LogLevelNumber =
    | Trace = 0   // Most verbose
    | Debug = 1
    | Info = 2
    | Warn = 3
    | Error = 4
    | Silent = 5  // Disable all
```

### LogLevelName String Enum

```fsharp
type LogLevelName =
    | Trace
    | Debug
    | Info
    | Warn
    | Error
    | Silent
```

## Prefix Plugin

Add prefixes to log messages using the prefix plugin:

### Basic Setup

```fsharp
open TakinProfit.LogLevel

// Register and apply prefix with default template
Prefix.setup()

// Logs now show as: "[timestamp] level: message"
info "Hello, world!"
// Output: "[2025-12-23T10:30:00.000Z] INFO: Hello, world!"
```

### Setup with Custom Template

```fsharp
open TakinProfit.LogLevel

// Custom template
// %t - timestamp
// %l - level (TRACE, DEBUG, INFO, WARN, ERROR)
// %n - logger name
Prefix.setupWithTemplate "[%t] %n: %l"

info "Message"
// Output: "[2025-12-23T10:30:00.000Z] my-app: INFO: Message"
```

### Setup with Custom Format Function

```fsharp
open TakinProfit.LogLevel
open System

// Custom format function
let customFormat (level: string) (name: string option) (timestamp: DateTime) =
    sprintf "[%s] %s %O" timestamp.ToShortTimeString() level name

Prefix.setupWithFormat customFormat

info "Message"
// Output: "[10:30 AM] INFO Some "my-app" Message"
```

### Advanced Configuration

```fsharp
open TakinProfit.LogLevel

let options = {
    template = Some "[%t] %l (%n):"
    timestampFormatter = Some (fun dt -> dt.ToString("HH:mm:ss"))
    levelFormatter = Some (fun lvl -> lvl.ToUpper())
    nameFormatter = Some (fun name -> match name with Some n -> n | None -> "root")
}

Prefix.reg() |> ignore
Prefix.applyWithOptions options |> ignore
```

### Prefix on Named Logger

```fsharp
open TakinProfit.LogLevel

let moduleLogger = getLogger "my-module"

// Apply prefix to specific logger
Prefix.applyToLogger moduleLogger

// Apply with options
Prefix.applyToLoggerWithOptions moduleLogger PrefixOptions.withName
```

## Types

### LogLevelNumber

```fsharp
[<RequireQualifiedAccess>]
type LogLevelNumber =
    | Trace = 0
    | Debug = 1
    | Info = 2
    | Warn = 3
    | Error = 4
    | Silent = 5
```

### LogLevelName

```fsharp
[<RequireQualifiedAccess; StringEnum(CaseRules.LowerFirst)>]
type LogLevelName =
    | Trace
    | Debug
    | Info
    | Warn
    | Error
    | Silent
```

### Logger

```fsharp
type Logger =
    abstract trace: [<ParamArray>] msg: obj array -> unit
    abstract debug: [<ParamArray>] msg: obj array -> unit
    abstract log: [<ParamArray>] msg: obj array -> unit  // alias for debug
    abstract info: [<ParamArray>] msg: obj array -> unit
    abstract warn: [<ParamArray>] msg: obj array -> unit
    abstract error: [<ParamArray>] msg: obj array -> unit
    abstract setLevel: level: obj * ?persist: bool -> unit
    abstract getLevel: unit -> int
    abstract setDefaultLevel: level: obj -> unit
    abstract resetLevel: unit -> unit
    abstract enableAll: ?persist: bool -> unit
    abstract disableAll: ?persist: bool -> unit
    abstract rebuild: unit -> unit
    abstract levels: obj
```

### PrefixOptions

```fsharp
type PrefixOptions = {
    template: string option
    levelFormatter: (string -> string) option
    nameFormatter: (string option -> string) option
    timestampFormatter: (System.DateTime -> string) option
    format: (string -> string option -> System.DateTime -> string) option
}
```

## Real-world Example

```fsharp
open TakinProfit.LogLevel

module App =

    // Set production mode by default
    let init() =
        setProductionMode()
        info "Application initialized"

    // Get a logger for this module
    let log = getLogger "App.Main"

    let performAction() =
        try
            log.debug "Performing action..."
            // Do work here
            log.info "Action completed successfully"
        with ex ->
            log.warn ex.Message
            logError "Action failed with error"

// In development, enable all logging
if System.Environment.GetEnvironmentVariable "NODE_ENV" = "development" then
    setDevelopmentMode()
```

## License

Copyright (c) 2013 Tim Perry

Licensed under MIT license. See [loglevel LICENSE](https://github.com/pimterry/loglevel/blob/master/LICENSE-MIT) for full license text.
