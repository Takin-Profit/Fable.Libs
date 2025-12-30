# TakinProfit.UnpluginIcons.Meteocons

Fable bindings for [Meteocons](https://icon-sets.iconify.design/meteocons/) icons (447 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.Meteocons
```

## Vite Configuration

Ensure unplugin-icons is configured in your `vite.config.ts`:

```typescript
import Icons from 'unplugin-icons/vite'

export default {
  plugins: [
    Icons({
      compiler: 'solid', // or 'react', 'vue3', etc.
      autoInstall: true
    })
  ]
}
```

## Usage

```fsharp
open TakinProfit.UnpluginIcons.Meteocons

// barometer
Meteocons.barometer()
Meteocons.barometer(width = "2em", color = "blue")

// barometer-fill
Meteocons.barometerFill()
Meteocons.barometerFill(width = "2em", color = "blue")

// beanie
Meteocons.beanie()
Meteocons.beanie(width = "2em", color = "blue")

```

## Available Icons

This package includes 447 icons. Browse all icons at:
https://icon-sets.iconify.design/meteocons/
