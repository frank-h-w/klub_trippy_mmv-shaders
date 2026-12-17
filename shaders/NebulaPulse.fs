/*{
  "ISFVSN": "2",
  "VSN": "1.0",
  "DESCRIPTION": "Domain-warped nebula. Link 'bass' to a low-band audio feature and 'high' to a treble feature for reactivity.",
  "CREDIT": "frank_hw (klub_trippy stream), github.com/frank-h-w/klub_trippy_mmv-shaders (CC BY 4.0)",
  "CATEGORIES": ["Generator", "Audio Reactive"],
  "INPUTS": [
    { "NAME": "speed",   "LABEL": "Speed",        "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "phase",   "LABEL": "Phase (accum)", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1000.0 },
    { "NAME": "scale",   "LABEL": "Scale",        "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "warp",    "LABEL": "Warp",         "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "bass",    "LABEL": "Bass (0-1)",   "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "high",    "LABEL": "Highs (0-1)",  "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorA",  "LABEL": "Deep",         "TYPE": "color", "DEFAULT": [0.05, 0.02, 0.15, 1.0] },
    { "NAME": "colorB",  "LABEL": "Mid",          "TYPE": "color", "DEFAULT": [0.85, 0.15, 0.45, 1.0] },
    { "NAME": "colorC",  "LABEL": "Glow",         "TYPE": "color", "DEFAULT": [0.30, 0.85, 1.00, 1.0] },
    { "NAME": "stars",   "LABEL": "Stars",        "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  float a = hash(i);
  float b = hash(i + vec2(1.0, 0.0));
  float c = hash(i + vec2(0.0, 1.0));
  float d = hash(i + vec2(1.0, 1.0));
  return mix(mix(a, b, u.x), mix(c, d, u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  mat2 r = mat2(0.8, -0.6, 0.6, 0.8);
  for (int i = 0; i < 6; i++) {
    v += a * noise(p);
    p = r * p * 2.02 + 3.1;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / RENDERSIZE.y;
  float t = TIME * speed + phase;
  vec2 p = uv * scale;

  float w = warp * (1.0 + 1.5 * bass);
  vec2 q = vec2(fbm(p + vec2(0.0, t)), fbm(p + vec2(5.2, 1.3 - t)));
  vec2 r = vec2(fbm(p + w * q + vec2(1.7, 9.2) + 0.15 * t),
                fbm(p + w * q + vec2(8.3, 2.8) - 0.12 * t));
  float f = fbm(p + w * r);

  vec3 col = mix(colorA.rgb, colorB.rgb, clamp(f * f * 2.2, 0.0, 1.0));
  col = mix(col, colorC.rgb, clamp(length(q) * 0.6 * (0.6 + bass), 0.0, 1.0) * smoothstep(0.3, 0.9, r.x));
  col *= 0.6 + 0.9 * f + 0.6 * bass;

  // twinkling stars, brightened by highs
  vec2 g = gl_FragCoord.xy / 3.0;
  float s = hash(floor(g));
  float tw = 0.5 + 0.5 * sin(TIME * 6.0 + s * 60.0);
  float star = step(0.996, s) * tw * (0.4 + 1.6 * high);
  col += stars * star * (1.0 - f);

  // soft vignette
  col *= 1.0 - 0.35 * dot(uv, uv);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
