# TakinProfit.UnpluginIcons.Uil

Fable bindings for [Uil](https://icon-sets.iconify.design/uil/) icons (1215 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.Uil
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
open TakinProfit.UnpluginIcons.Uil

// arrow-growth
Uil.arrowGrowth()
Uil.arrowGrowth(width = "2em", color = "blue")

// baby-carriage
Uil.babyCarriage()
Uil.babyCarriage(width = "2em", color = "blue")

// bed
Uil.bed()
Uil.bed(width = "2em", color = "blue")

```

## Available Icons

This package includes 1215 icons. Browse all icons at:
https://icon-sets.iconify.design/uil/
