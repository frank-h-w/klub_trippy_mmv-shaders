/*{
  "ISFVSN": "2",
  "VSN": "1.0",
  "DESCRIPTION": "Neon polar tunnel. 'kick' punches the rings outward; drive 'phase' with an accumulator for audio-driven speed without jumps.",
  "CREDIT": "frank_hw (klub_trippy stream), github.com/frank-h-w/klub_trippy_mmv-shaders (CC BY 4.0)",
  "CATEGORIES": ["Generator", "Audio Reactive"],
  "INPUTS": [
    { "NAME": "speed",    "LABEL": "Speed",         "TYPE": "float", "DEFAULT": 0.6, "MIN": -3.0, "MAX": 3.0 },
    { "NAME": "phase",    "LABEL": "Phase (accum)", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1000.0 },
    { "NAME": "twist",    "LABEL": "Twist",         "TYPE": "float", "DEFAULT": 0.4, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "segments", "LABEL": "Segments",      "TYPE": "float", "DEFAULT": 8.0, "MIN": 1.0, "MAX": 24.0 },
    { "NAME": "rings",    "LABEL": "Ring Density",  "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 20.0 },
    { "NAME": "kick",     "LABEL": "Kick (0-1)",    "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "level",    "LABEL": "Level (0-1)",   "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "center",   "LABEL": "Center",        "TYPE": "point2D", "DEFAULT": [0.5, 0.5], "MIN": [0.0, 0.0], "MAX": [1.0, 1.0] },
    { "NAME": "tint",     "LABEL": "Tint",          "TYPE": "color", "DEFAULT": [0.2, 0.9, 1.0, 1.0] },
    { "NAME": "tint2",    "LABEL": "Tint 2",        "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.7, 1.0] }
  ]
}*/

#define PI 3.14159265

void main() {
  // point2D center is normalized here (0-1) for host-independence
  vec2 c = center * RENDERSIZE;
  vec2 uv = (gl_FragCoord.xy - c) / RENDERSIZE.y;
  float t = TIME * speed + phase;

  float r = length(uv) + 1e-4;
  float a = atan(uv.y, uv.x);
  float depth = 0.25 / r;                         // pseudo-depth
  float ang = a / (2.0 * PI) + twist * depth * 0.1 + 0.05 * t;

  float z = depth + t;
  float ringPulse = 0.5 + 0.5 * cos((z * rings) * 2.0 * PI);
  ringPulse = pow(ringPulse, mix(18.0, 4.0, kick));

  float seg = abs(fract(ang * floor(segments)) - 0.5) * 2.0;
  float spokes = smoothstep(0.92, 1.0, seg) * 0.6;

  float glow = (ringPulse + spokes) * smoothstep(0.0, 0.35, r);
  vec3 col = mix(tint.rgb, tint2.rgb, 0.5 + 0.5 * sin(z * 0.7 + a));
  col *= glow * (0.7 + 1.3 * level);

  // fog toward the core + a center flash on kicks
  col *= smoothstep(0.0, 0.6, r) + 0.15;
  col += tint2.rgb * kick * 0.6 * exp(-r * 8.0);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
