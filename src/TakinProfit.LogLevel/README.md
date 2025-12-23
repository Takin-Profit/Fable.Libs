# TakinProfit.LogLevel

Fable bindings for [loglevel](https://github.com/pimterry/loglevel) and [loglevel-plugin-prefix](https://github.com/kutuluk/loglevel-plugin-prefix).

## Installation

```bash
dotnet add package TakinProfit.LogLevel
npm install loglevel loglevel-plugin-prefix
```

## Basic Usage

```fsharp
open TakinProfit.LogLevel

// Log messages at different levels
LogLevel.trace "Detailed trace info"
LogLevel.debug "Debug information"
LogLevel.info "Information message"
LogLevel.warn "Warning message"
LogLevel.logError "Error message"

// Log multiple values
LogLevel.debugMany [| "User:"; box user; "Action:"; box action |]
```

## Log Levels

```fsharp
// Set log level by enum
LogLevel.setLevel LogLevelNumber.Debug

// Set log level by name
LogLevel.setLevelByName LogLevelName.Warn

// Set level with persistence (survives page reload)
LogLevel.setLevelPersist LogLevelNumber.Info

// Get current level
let level = LogLevel.getLevel()

// Enable/disable all logging
LogLevel.enableAll()
LogLevel.disableAll()

// Reset to default level
LogLevel.resetLevel()
```

## Named Loggers

```fsharp
// Get or create a named logger
let moduleLogger = LogLevel.getLogger "MyModule"

// Use logger-specific methods
Logger.debug moduleLogger "Module-specific debug"
Logger.setLevel moduleLogger LogLevelNumber.Warn

// Get all loggers
let allLoggers = LogLevel.getLoggers()
```

## Prefix Plugin

```fsharp
// Quick setup with default prefix
Prefix.setup()

// Setup with custom template
Prefix.setupWithTemplate "[%t] %l (%n):"

// Full options
let options =
    PrefixOptions.empty
    |> PrefixOptions.withTemplate "[%t] %l:"

Prefix.applyWithOptions options

// Template placeholders:
// %t - timestamp
// %l - log level
// %n - logger name
```

## Convenience Presets

```fsharp
// Quick mode switches
LogLevel.setDevelopmentMode()  // Enable debug + info
LogLevel.setProductionMode()   // Warn + error only
LogLevel.setDebugMode()        // Enable all

// Check if level is enabled
if LogLevel.isDebugEnabled() then
    LogLevel.debug "Expensive debug calculation"
```

## API Reference

| Function | Description |
|----------|-------------|
| `trace`, `debug`, `info`, `warn`, `logError` | Log at specific level |
| `setLevel level` | Set minimum log level |
| `getLevel()` | Get current log level |
| `getLogger name` | Get/create named logger |
| `Prefix.setup()` | Initialize prefix plugin |
