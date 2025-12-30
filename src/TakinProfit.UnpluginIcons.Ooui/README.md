# TakinProfit.UnpluginIcons.Ooui

Fable bindings for [Ooui](https://icon-sets.iconify.design/ooui/) icons (370 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.Ooui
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
open TakinProfit.UnpluginIcons.Ooui

// add
Ooui.add()
Ooui.add(width = "2em", color = "blue")

// alert
Ooui.alert()
Ooui.alert(width = "2em", color = "blue")

// align-center
Ooui.alignCenter()
Ooui.alignCenter(width = "2em", color = "blue")

```

## Available Icons

This package includes 370 icons. Browse all icons at:
https://icon-sets.iconify.design/ooui/
