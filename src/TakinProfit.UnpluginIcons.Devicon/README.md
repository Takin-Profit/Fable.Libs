# TakinProfit.UnpluginIcons.Devicon

Fable bindings for [Devicon](https://icon-sets.iconify.design/devicon/) icons (1020 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.Devicon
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
open TakinProfit.UnpluginIcons.Devicon

// aarch64
Devicon.aarch64()
Devicon.aarch64(width = "2em", color = "blue")

// adonisjs
Devicon.adonisjs()
Devicon.adonisjs(width = "2em", color = "blue")

// adonisjs-wordmark
Devicon.adonisjsWordmark()
Devicon.adonisjsWordmark(width = "2em", color = "blue")

```

## Available Icons

This package includes 1020 icons. Browse all icons at:
https://icon-sets.iconify.design/devicon/
