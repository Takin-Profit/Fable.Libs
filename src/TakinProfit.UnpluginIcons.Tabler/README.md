# TakinProfit.UnpluginIcons.Tabler

Fable bindings for [Tabler](https://icon-sets.iconify.design/tabler/) icons (5985 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.Tabler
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
open TakinProfit.UnpluginIcons.Tabler

// a-b
Tabler.aB()
Tabler.aB(width = "2em", color = "blue")

// a-b-2
Tabler.aB2()
Tabler.aB2(width = "2em", color = "blue")

// a-b-off
Tabler.aBOff()
Tabler.aBOff(width = "2em", color = "blue")

```

## Available Icons

This package includes 5985 icons. Browse all icons at:
https://icon-sets.iconify.design/tabler/
