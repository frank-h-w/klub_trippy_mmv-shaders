/*{
  "ISFVSN": "2",
  "VSN": "1.0",
  "DESCRIPTION": "Slice-displace + RGB split glitch filter. 'hit' (0-1) is the audio link: at 0 the image is clean, transients smash it.",
  "CREDIT": "frank_hw (klub_trippy stream), github.com/frank-h-w/klub_trippy_mmv-shaders (CC BY 4.0)",
  "CATEGORIES": ["Filter", "Glitch", "Audio Reactive"],
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "hit",      "LABEL": "Hit (0-1)",   "TYPE": "float", "DEFAULT": 0.0,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "amount",   "LABEL": "Max Shift",   "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "slices",   "LABEL": "Slices",      "TYPE": "float", "DEFAULT": 24.0, "MIN": 2.0, "MAX": 120.0 },
    { "NAME": "rgbSplit", "LABEL": "RGB Split",   "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "rate",     "LABEL": "Reshuffle Rate", "TYPE": "float", "DEFAULT": 12.0, "MIN": 0.0, "MAX": 60.0 },
    { "NAME": "baseline", "LABEL": "Idle Glitch", "TYPE": "float", "DEFAULT": 0.0,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vertical", "LABEL": "Vertical Slices", "TYPE": "bool", "DEFAULT": false },
    { "NAME": "crush",    "LABEL": "Color Crush", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash11(float n) { return fract(sin(n * 91.3458) * 47453.5453); }

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE;
  float k = clamp(max(hit, baseline), 0.0, 1.0);
  float tick = floor(TIME * rate);

  float axis = vertical ? uv.x : uv.y;
  float row = floor(axis * floor(slices));
  float rnd = hash11(row * 7.13 + tick * 1.37);
  float moving = step(1.0 - k * 0.8, hash11(row + tick * 3.1));  // more slices move on bigger hits
  float shift = (rnd - 0.5) * 2.0 * amount * k * moving;

  vec2 suv = uv;
  if (vertical) suv.y = fract(suv.y + shift); else suv.x = fract(suv.x + shift);

  vec2 dir = vertical ? vec2(0.0, 1.0) : vec2(1.0, 0.0);
  float split = rgbSplit * (0.25 + k);
  float rC = IMG_NORM_PIXEL(inputImage, fract(suv + dir * split)).r;
  vec4  gC = IMG_NORM_PIXEL(inputImage, suv);
  float bC = IMG_NORM_PIXEL(inputImage, fract(suv - dir * split)).b;
  vec3 col = vec3(rC, gC.g, bC);

  float levels = mix(256.0, 4.0, crush * k);
  col = floor(col * levels) / levels;

  gl_FragColor = vec4(col, gC.a);
}
