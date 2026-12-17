# Context for Claude sessions

Goal: ISF shaders for Magic Music Visuals (MMV). Two tracks:
1. Creative shaders in `shaders/`.
2. Performance fixes in `fixes/`: the user's scenes (`scenes/*.magic`) lag, so replace chains of MMV modules with fewer, fused ISF modules.

## About Magic
- Modular VJ app. Each module in a chain is roughly one full-res render pass, so fusing chains saves GPU fill-rate.
- Loads ISF v1/v2 `.fs` files as modules (Help → Add Module Folder). Ships 200+ ISF effects. Has a built-in pay-as-you-go AI prompt that writes and edits ISF (Claude/GPT/Gemini).
- Audio reaches shaders by linking float params to Magic's audio features, or via the AudioToImage module (Spectrum/waveform as an image input). Support for ISF `audio`/`audioFFT` input types is unverified, so prefer floats.
- Known gotchas: `.fs.txt` extensions on Windows; some hosts disagree on coord conventions; Shadertoy multipass ≠ ISF multipass.
- magicmusicvisuals.com is NOT reachable from the cloud sandbox.

## Workflow
- Validate every shader: `python3 tools/isfcheck.py shaders/*.fs fixes/*.fs` (needs glslang-tools). Compiles as GLSL ES 1.00 and desktop 1.20.
- Visual check: `node tools/render.js <dir> <out>` (own minimal WebGL runner, Playwright). Does not flip Y for input textures, so test images appear upside down. That's harness only.
- Push straight to `main` (user's request, no PRs).
- Each fix in `fixes/` should say in its DESCRIPTION, or a matching `.md`, which modules it replaces and how to rewire.

## Performance playbook
- Fuse color/levels/contrast/tint chains into one pass.
- Blurs/glows: separable or mip-style downsampled passes (PASSES with WIDTH/HEIGHT `$WIDTH/2`), not big single-pass kernels.
- Feedback/trails: one persistent buffer, possibly at reduced res.
- Blend multiple layers inside one shader instead of stacked Mix modules.
- Non-shader lag (video decode, 3D models, huge images): recommend Hap codec, pre-render, downscale media.

## Magic knowledge base
Before helping build scenes, read `docs/magic/README.md` (index + status legend) and the relevant topic file. Keep notes in our own words, never paste the official guide. Mark claims ✅/⚠️/❓.
