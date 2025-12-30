# TakinProfit.UnpluginIcons.CircleFlags

Fable bindings for [CircleFlags](https://icon-sets.iconify.design/circle-flags/) icons (634 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.CircleFlags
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
open TakinProfit.UnpluginIcons.CircleFlags

// ac
CircleFlags.ac()
CircleFlags.ac(width = "2em", color = "blue")

// ad
CircleFlags.ad()
CircleFlags.ad(width = "2em", color = "blue")

// ae
CircleFlags.ae()
CircleFlags.ae(width = "2em", color = "blue")

```

## Available Icons

This package includes 634 icons. Browse all icons at:
https://icon-sets.iconify.design/circle-flags/
