/*{
  "ISFVSN": "2",
  "VSN": "1.0",
  "DESCRIPTION": "Feedback trails filter: each frame zooms/rotates the previous output and blends the input on top. Put after any generator or video. 'push' (0-1) is meant for an audio link.",
  "CREDIT": "frank_hw (klub_trippy stream), github.com/frank-h-w/klub_trippy_mmv-shaders (CC BY 4.0)",
  "CATEGORIES": ["Filter", "Feedback", "Audio Reactive"],
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "feedback", "LABEL": "Feedback",   "TYPE": "float", "DEFAULT": 0.9,   "MIN": 0.0,  "MAX": 0.99 },
    { "NAME": "zoom",     "LABEL": "Zoom",       "TYPE": "float", "DEFAULT": 0.012, "MIN": -0.1, "MAX": 0.1 },
    { "NAME": "rotate",   "LABEL": "Rotate",     "TYPE": "float", "DEFAULT": 0.01,  "MIN": -0.2, "MAX": 0.2 },
    { "NAME": "hueShift", "LABEL": "Hue Drift",  "TYPE": "float", "DEFAULT": 0.01,  "MIN": 0.0,  "MAX": 0.2 },
    { "NAME": "push",     "LABEL": "Push (0-1)", "TYPE": "float", "DEFAULT": 0.0,   "MIN": 0.0,  "MAX": 1.0 },
    { "NAME": "mixIn",    "LABEL": "Input Mix",  "TYPE": "float", "DEFAULT": 1.0,   "MIN": 0.0,  "MAX": 1.0 },
    { "NAME": "clear",    "LABEL": "Clear",      "TYPE": "event" }
  ],
  "PASSES": [
    { "TARGET": "trail", "PERSISTENT": true, "FLOAT": true },
    {}
  ]
}*/

vec3 hueRotate(vec3 c, float h) {
  const vec3 k = vec3(0.57735);
  float ca = cos(h * 6.2831853);
  return c * ca + cross(k, c) * sin(h * 6.2831853) + k * dot(k, c) * (1.0 - ca);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE;

  if (PASSINDEX == 0) {
    float aspect = RENDERSIZE.x / RENDERSIZE.y;
    vec2 p = uv - 0.5;
    p.x *= aspect;
    float z = 1.0 - (zoom + 0.04 * push);
    float a = rotate + 0.05 * push;
    p = mat2(cos(a), -sin(a), sin(a), cos(a)) * p * z;
    p.x /= aspect;
    vec2 suv = p + 0.5;

    vec4 prev = IMG_NORM_PIXEL(trail, clamp(suv, 0.0, 1.0));
    prev.rgb = hueRotate(prev.rgb, hueShift);
    float inBounds = step(0.0, suv.x) * step(suv.x, 1.0) * step(0.0, suv.y) * step(suv.y, 1.0);
    prev *= feedback * inBounds;

    vec4 src = IMG_NORM_PIXEL(inputImage, uv) * mixIn;
    vec4 outc = max(prev, src);                    // lighten blend keeps trails bright
    if (clear || FRAMEINDEX < 1) outc = src;
    gl_FragColor = vec4(outc.rgb, 1.0);
  } else {
    gl_FragColor = vec4(IMG_NORM_PIXEL(trail, uv).rgb, 1.0);
  }
}
