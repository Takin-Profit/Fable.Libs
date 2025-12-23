# TakinProfit.SolidDevtools

Fable bindings for [solid-devtools](https://github.com/thetarnav/solid-devtools) - the main devtools entry point for SolidJS.

## Installation

```bash
dotnet add package TakinProfit.SolidDevtools
npm install solid-devtools
```

## Usage

Import in your application entry point to initialize the devtools:

```fsharp
open TakinProfit.SolidDevtools

// Initialize devtools
SolidDevtools.setup()

// Check if devtools is available
if SolidDevtools.isAvailable() then
    printfn "Devtools ready!"
```

## Vite Plugin Setup

Add to your `vite.config.ts`:

```typescript
import devtools from 'solid-devtools/vite'

export default defineConfig({
  plugins: [
    devtools({
      autoname: true,
      locator: {
        targetIDE: 'vscode',
        componentLocation: true,
        jsxLocation: true,
      },
    }),
    solid(),
  ],
})
```

## Related Packages

- **TakinProfit.SolidDevtools.Debugger** - Core debugger utilities
- **TakinProfit.SolidDevtools.Logger** - Console debugging functions
- **TakinProfit.SolidDevtools.Overlay** - In-page devtools overlay
