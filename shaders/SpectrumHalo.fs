/*{
  "ISFVSN": "2",
  "VSN": "1.0",
  "DESCRIPTION": "Radial spectrum ring. Feed 'spectrum' from an AudioToImage module (Spectrum mode). Bars read the top row of the image left-to-right as low-to-high frequencies.",
  "CREDIT": "frank_hw (klub_trippy stream), github.com/frank-h-w/klub_trippy_mmv-shaders (CC BY 4.0)",
  "CATEGORIES": ["Generator", "Audio Reactive"],
  "INPUTS": [
    { "NAME": "spectrum",  "LABEL": "Spectrum (AudioToImage)", "TYPE": "image" },
    { "NAME": "radius",    "LABEL": "Radius",       "TYPE": "float", "DEFAULT": 0.22, "MIN": 0.05, "MAX": 0.5 },
    { "NAME": "height",    "LABEL": "Bar Height",   "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "bars",      "LABEL": "Bars",         "TYPE": "float", "DEFAULT": 64.0, "MIN": 8.0, "MAX": 256.0 },
    { "NAME": "gain",      "LABEL": "Gain",         "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 6.0 },
    { "NAME": "mirror",    "LABEL": "Mirror",       "TYPE": "bool",  "DEFAULT": true },
    { "NAME": "spin",      "LABEL": "Spin",         "TYPE": "float", "DEFAULT": 0.05, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "lowColor",  "LABEL": "Low Color",    "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.1, 1.0] },
    { "NAME": "highColor", "LABEL": "High Color",   "TYPE": "color", "DEFAULT": [0.3, 0.5, 1.0, 1.0] },
    { "NAME": "demo",      "LABEL": "Demo (no audio)", "TYPE": "bool", "DEFAULT": false }
  ]
}*/

#define PI 3.14159265

float specAt(float x) {
  if (demo) {
    // synthetic spectrum so the shape is visible without audio wired in
    return (0.55 + 0.45 * sin(x * 23.0 + TIME * 3.0)) * (1.0 - 0.7 * x) * (0.6 + 0.4 * sin(TIME * 2.0 + x * 5.0));
  }
  return IMG_NORM_PIXEL(spectrum, vec2(clamp(x, 0.0, 1.0), 0.5)).r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / RENDERSIZE.y;
  float r = length(uv);
  float a = fract(atan(uv.y, uv.x) / (2.0 * PI) + 0.25 + TIME * spin);

  float x = mirror ? abs(a * 2.0 - 1.0) : a;      // 0..1 around the ring
  float nb = floor(bars);
  float bin = floor(x * nb);
  float binC = (bin + 0.5) / nb;
  float v = clamp(specAt(binC) * gain, 0.0, 1.0);

  // bar shape: gap between bars, extends outward from radius
  float local = fract(x * nb);
  float gapMask = smoothstep(0.08, 0.2, local) * smoothstep(0.92, 0.8, local);
  float barLen = height * v;
  float inBar = step(radius, r) * step(r, radius + barLen + 0.002);

  vec3 c = mix(lowColor.rgb, highColor.rgb, binC);
  vec3 col = c * inBar * gapMask;

  // glow + inner ring
  float edge = abs(r - radius);
  col += c * 0.012 / (edge + 0.01) * (0.3 + v);
  col += c * gapMask * 0.15 * v * exp(-max(r - radius - barLen, 0.0) * 25.0) * step(radius, r);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
