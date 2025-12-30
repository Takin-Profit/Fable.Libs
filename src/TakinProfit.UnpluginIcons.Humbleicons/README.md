# TakinProfit.UnpluginIcons.Humbleicons

Fable bindings for [Humbleicons](https://icon-sets.iconify.design/humbleicons/) icons (282 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.Humbleicons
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
open TakinProfit.UnpluginIcons.Humbleicons

// activity
Humbleicons.activity()
Humbleicons.activity(width = "2em", color = "blue")

// adjustments
Humbleicons.adjustments()
Humbleicons.adjustments(width = "2em", color = "blue")

// aid
Humbleicons.aid()
Humbleicons.aid(width = "2em", color = "blue")

```

## Available Icons

This package includes 282 icons. Browse all icons at:
https://icon-sets.iconify.design/humbleicons/
