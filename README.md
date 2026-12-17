# klub_trippy_mmv-shaders

By **frank_hw**, made for the klub_trippy stream. Custom ISF shaders for [Magic Music Visuals](https://magicmusicvisuals.com), plus performance fixes that swap laggy module chains for single, efficient ISF modules.

> ⚠️ **Experimental.** This project is a Claude/Codex collab exploring new ways to use MMV. Everything here is tested on my own streaming rig and may not work well on all machines. Use at your own risk, and expect things to change.

![preview](docs/preview_sheet.png)
*Left: idle. Right: audio params pushed.*

## Setup on the Magic machine
1. Clone this repo (or use GitHub Desktop).
2. In Magic: **Help → Add Module Folder** → add `shaders/` and `fixes/`.
3. After new work lands: `git pull`, then reopen Magic (or reload modules).

> Windows: make sure files end in `.fs`, not `.fs.txt`. Turn off "hide extensions" in Explorer.

## Layout
| Folder | What |
|---|---|
| `shaders/` | Creative ISF modules (generators + filters) |
| `fixes/` | Drop-in replacements for heavy module chains from `scenes/` |
| `scenes/` | **Drop your `.magic` project files here** (see `scenes/README.md`) |
| `tools/` | `isfcheck.py` validator, `render.js` preview renderer |

## Shaders
| File | Type | Audio hooks |
|---|---|---|
| NebulaPulse | generator | `bass` (warp + brightness), `high` (stars) |
| TunnelDrive | generator | `kick` (ring punch + core flash), `level` |
| SpectrumHalo | generator | `spectrum` image ← AudioToImage (Spectrum). `demo` toggle previews without audio |
| FeedbackBloom | filter, 2-pass persistent | `push` (zoom/rotate burst). `clear` resets trails |
| GlitchSlicer | filter | `hit` (0 = clean, 1 = smashed) |

## Wiring audio
- Link the 0–1 params (`bass`, `kick`, `hit`, `push`…) to Magic's audio features (volume / band levels). Add a smoothing or peak modifier if it flickers.
- Changing `speed` live makes the picture jump (`TIME*speed`). For audio-driven speed, keep `speed` low and drive `phase` with an accumulating modifier fed by audio.
- Spectrum: AudioToImage (Spectrum) → SpectrumHalo `spectrum` input.

## Validate
```bash
python3 tools/isfcheck.py shaders/*.fs fixes/*.fs
```
This needs `glslangValidator` (`apt install glslang-tools` / `brew install glslang`). CI runs it on every push.

## ISF conventions (paste into Magic's AI prompt too)
- `"ISFVSN": "2"`, write to `gl_FragColor`, no `#version`, never declare uniforms yourself.
- Read images only via `IMG_NORM_PIXEL` / `IMG_PIXEL`. Filters name their input `inputImage`.
- Aspect-correct coords: `(gl_FragCoord.xy - 0.5*RENDERSIZE) / RENDERSIZE.y`.
- No GLSL reserved words as names (`active`, `input`, `output`, `sample`, `filter`, `common`…).
- Audio as plain 0–1 float inputs (link in Magic) rather than `audioFFT`.
- Always output alpha 1.0 for generators.

## License
[CC BY 4.0](LICENSE). Use it, remix it, perform with it, free of charge. Just credit **frank_hw** with a link back to this repo, and keep the `CREDIT` line in the `.fs` files.
