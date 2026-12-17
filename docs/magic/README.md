# Magic Music Visuals: knowledge base

Our own notes on how Magic works, so a Claude session can actually help build scenes.
Notes and summaries in our own words, **not** a copy of the official User's Guide (that's Magic's copyright, and this repo is public).

Status legend: ✅ verified from the guide or on frank_hw's rig · ⚠️ from forums/search, unverified · ❓ open question

## Index
| File | Covers | Status |
|---|---|---|
| `concepts.md` | Projects, scenes, modules, ports, chains, globals, rendering model | ⏳ waiting on guide |
| `modules.md` | Built-in modules: what each does, params, GPU cost | ⏳ |
| `audio.md` | Audio inputs, features (volume, bands…), linking params, modifiers | ⏳ |
| `isf-in-magic.md` | How Magic loads ISF, what's supported, AI prompt window | ⚠️ partial (below) |
| `performance.md` | What's expensive, profiling, resolution, Hap, etc. | ⚠️ partial (below) |
| `project-format.md` | Structure of `.magic` files (from real scene files) | ⏳ waiting on scenes |
| `recipes.md` | Proven scene patterns + replacement ISF for common chains | ⏳ |

## Known so far (pre-guide)
- ⚠️ Magic loads ISF v1 and v2 `.fs` files as modules (Help → Add Module Folder). It ships 200+ ISF effects.
- ⚠️ Built-in "ISF AI Prompt Window", pay-as-you-go: generates new ISF modules or modifies existing ones (Claude / GPT / Gemini).
- ⚠️ GLSLShader module runs Shadertoy-style code. ISF is more capable (named params, imported images, multipass).
- ⚠️ Audio → shader: link float params to audio features, or AudioToImage (Spectrum) → image input.
- ⚠️ Windows gotcha: `.fs.txt` extensions.
- ⚠️ Hap codec recommended for GPU-friendly video playback.
- ⚠️ Export: .mp4/.mov with audio, lossless PNG sequences; multi-monitor fullscreen; Preview Window/Mode.

## How to feed this
- **User's Guide:** the site blocks automated fetching (Cloudflare). Save the page as PDF or HTML and attach it in a Claude chat. Don't commit the guide itself to this public repo.
- **Scenes:** `.magic` files in `scenes/` teach us the project format and your real module usage.
- **Rig findings:** "X lags at 1080p on my GPU" notes → `performance.md` as ✅.
