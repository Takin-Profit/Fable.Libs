# TakinProfit.UnpluginIcons.Mage

Fable bindings for [Mage](https://icon-sets.iconify.design/mage/) icons (1042 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.Mage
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
open TakinProfit.UnpluginIcons.Mage

// adobe
Mage.adobe()
Mage.adobe(width = "2em", color = "blue")

// aeroplane
Mage.aeroplane()
Mage.aeroplane(width = "2em", color = "blue")

// aeroplane-fill
Mage.aeroplaneFill()
Mage.aeroplaneFill(width = "2em", color = "blue")

```

## Available Icons

This package includes 1042 icons. Browse all icons at:
https://icon-sets.iconify.design/mage/
