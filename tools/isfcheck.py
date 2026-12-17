"""Minimal ISF v2 validator: parse JSON header, build host-style preamble, compile with glslangValidator
as GLSL ES 1.00 (strict, like WebGL) and desktop GLSL 1.20 (like an OpenGL 2.1 host)."""
import json, re, subprocess, sys, pathlib, tempfile

TYPES = {"float": "float", "bool": "bool", "event": "bool", "long": "int",
         "point2D": "vec2", "color": "vec4", "image": "sampler2D",
         "audio": "sampler2D", "audioFFT": "sampler2D"}

def check(path):
    src = pathlib.Path(path).read_text()
    m = re.match(r"\s*/\*(.*?)\*/", src, re.S)
    if not m:
        return ["no leading JSON comment"]
    errs = []
    try:
        meta = json.loads(m.group(1))
    except Exception as e:
        return [f"JSON: {e}"]
    if meta.get("ISFVSN") != "2":
        errs.append("ISFVSN missing/not 2")
    names = set()
    for i in meta.get("INPUTS", []):
        n, t = i.get("NAME"), i.get("TYPE")
        if not n or " " in n: errs.append(f"bad NAME {n}")
        if n in names: errs.append(f"dup {n}")
        names.add(n)
        if t not in TYPES: errs.append(f"bad TYPE {t}")
        if t in ("float", "long") and "DEFAULT" in i and not (i.get("MIN", -1e9) <= i["DEFAULT"] <= i.get("MAX", 1e9)):
            errs.append(f"{n} default out of range")
    body = src[m.end():]
    if re.search(r"\buniform\b", body): errs.append("declares its own uniform (ISF auto-declares)")
    if re.search(r"\btexture2D\b|\btexture\(", body): errs.append("uses texture2D/texture directly; use IMG_NORM_PIXEL")
    decl = [f"uniform {TYPES[i['TYPE']]} {i['NAME']};" for i in meta.get("INPUTS", [])]
    for p in meta.get("PASSES", []):
        if p.get("TARGET"): decl.append(f"uniform sampler2D {p['TARGET']};")
    for k in meta.get("IMPORTED", {}): decl.append(f"uniform sampler2D {k};")
    common = "\n".join(decl + [
        "uniform float TIME; uniform float TIMEDELTA; uniform vec2 RENDERSIZE; uniform int PASSINDEX;",
        "uniform int FRAMEINDEX; uniform vec4 DATE; varying vec2 isf_FragNormCoord;",
        "#define IMG_NORM_PIXEL(i,c) texture2D(i,c)",
        "#define IMG_PIXEL(i,c) texture2D(i,(c)/RENDERSIZE)",
        "#define IMG_SIZE(i) RENDERSIZE", ""])
    for label, head in (("ES100", "#version 100\nprecision highp float;\nprecision highp int;\n"),
                        ("GLSL120", "#version 120\n")):
        nl = body.count("\n", 0, 0)
        with tempfile.NamedTemporaryFile("w", suffix=".frag", delete=False) as f:
            f.write(head + common + body)
        r = subprocess.run(["glslangValidator", f.name], capture_output=True, text=True)
        if r.returncode:
            errs.append(f"[{label}] " + " | ".join(l for l in r.stdout.splitlines() if "ERROR" in l))
    return errs

bad = 0
for p in sys.argv[1:]:
    e = check(p)
    bad += bool(e)
    print(("OK   " if not e else "FAIL ") + pathlib.Path(p).name + ("" if not e else "\n   " + "\n   ".join(e)))
sys.exit(1 if bad else 0)
