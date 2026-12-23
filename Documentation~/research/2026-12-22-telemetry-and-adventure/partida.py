"""Lee partidas de NoiseLab (.jsonl) y saca un resumen y una gráfica.

    python partida.py <archivo o carpeta> [...]            resumen de cada una y <nombre>.svg al lado
    python partida.py --igual <carpeta A> <carpeta B>      ¿dos pasadas de la misma batería dan los mismos sucesos?

Solo biblioteca estándar. Formato: NoiseLab.Trace.cs.
"""
import collections, html, json, os, sys

PARTS = ["air", "sun", "snow", "fire", "wind", "water", "wet", "work", "clothes"]
CASUAL = {"t", "when", "battery"}  # lo que cambia de una pasada a otra


def read(path):
    rows, broken = [], 0
    with open(path, encoding="utf-8") as f:
        for line in f:
            if not line.strip():
                continue
            try:
                rows.append(json.loads(line))
            except json.JSONDecodeError:
                broken += 1  # la última línea, si la app se cerró a medias
    return rows, broken


def files(args):
    for a in args:
        if os.path.isdir(a):
            for root, _, names in os.walk(a):
                for n in sorted(names):
                    if n.endswith(".jsonl"):
                        yield os.path.join(root, n)
        else:
            yield a


def clock(seconds):
    s = int(seconds)
    return f"{s // 86400} d {s // 3600 % 24} h {s // 60 % 60} min" if s >= 86400 else f"{s // 3600} h {s // 60 % 60} min {s % 60} s"


def heat(row):
    h = row.get("heat")
    if not h:
        return "(sin datos)"
    parts = " ".join(f"{p} {h[p]:+.1f}" for p in PARTS if abs(h.get(p, 0)) >= 0.05)
    return f"{h['feels']:.1f} °C = {parts}"


def where(row):
    text = f"{row.get('how', '?')} en {row.get('ground', '?')}"
    if "depth" in row:
        text += f", {row['depth']:.2f} m de agua a {row['waterC']:.0f} °C"
    return text


def summary(path):
    rows, broken = read(path)
    print(f"\n== {os.path.basename(path)}")
    if not rows:
        print("  vacía")
        return
    first, last = rows[0], rows[-1]
    ends = {r["e"]: r for r in rows if r["e"] in ("end", "death", "goal")}
    steps = [r for r in rows if r["e"] == "step"]
    print(f"  {first.get('app')} · {first.get('device')} · {first.get('when')}" + (f" · aventura {first['adventure']}, comienzo: {first.get('place', 'cualquiera')}" if "adventure" in first else ""))
    print(f"  {len(rows)} líneas; {last['t']:.0f} s reales, {clock(last['w'])} del mundo; {len(steps)} pasos" + (f"; {ends['end']['metres']:.0f} m" if "end" in ends else ""))
    if "end" not in ends:
        print("  SIN LÍNEA FINAL: la app se cerró de golpe o la partida sigue")
    if broken:
        print(f"  {broken} línea(s) a medias")
    count = collections.Counter(r["e"] for r in rows)
    print("  sucesos: " + ", ".join(f"{k} {v}" for k, v in count.most_common()))
    if "end" in ends:
        print(f"  sin poder moverse: {ends['end']['spentFor'] / 60:.1f} min del cuerpo")
    bodies = [r["body"] for r in rows]
    print(f"  cuerpo: {min(bodies):.1f} a {max(bodies):.1f} °C; energía mínima {min(r['strength'] for r in rows):.2f}")
    jumps = 0
    for i, r in enumerate(rows):
        e, at = r["e"], f"  [{r['n']:>4}] {r['t']:7.1f} s, {r['hour']:05.2f} h"
        if e == "mark":
            print(f"{at}  MARCA {r['mark']}: {where(r)}; cuerpo {r['body']:.1f}; {heat(r)}")
            for q in rows[max(0, i - 5):i]:
                print(f"           antes: {q['e']} {where(q)}, energía {q['strength']:.2f}")
        elif e in ("spent", "recovered"):
            print(f"{at}  {'AGOTADO' if e == 'spent' else 'recuperado'}: {where(r)}; cuerpo {r['body']:.1f}")
        elif e in ("rest", "rest ends", "sleep", "sleep ends", "goal dropped", "blocked", "source", "put out", "woken", "moved", "left"):
            print(f"{at}  {e}: {r.get('why') or r.get('by') or r.get('what') or ''} ({heat(r)})")
        elif e == "control":
            print(f"{at}  mando {r['name']}: {r['from']} → {r['to']}")
        elif e == "state":
            jumps += 1
            if jumps <= 40:
                print(f"{at}  {r['from']} → {r['to']}: {heat(r)}")
        elif e == "next goal":
            g = r.get("goal")
            print(f"{at}  SIGUIENTE DESTINO: " + (f"{g['straight']:.0f} m en línea recta, {g['climb']:.0f} m de subida, {g['wade']:.0f} m de vado" if g else "ninguno alcanzable"))
        elif e == "goal":
            print(f"{at}  LLEGÓ: vivió {clock(r['lived'])}, {r['metres']:.0f} m (en línea recta {first.get('goal', {}).get('straight', 0):.0f})")
        elif e == "death":
            print(f"{at}  MUERTE: {r['cause']} (sobre todo: {r['most of it']}); vivió {clock(r['lived'])}, {r['metres']:.0f} m; {where(r)}; {heat(r)}")
    if jumps > 40:
        print(f"  … y {jumps - 40} cambios de estado más")
    draw(path, rows)


def draw(path, rows):
    w, h, left, gap = 960, 130, 56, 34
    start, span = rows[0]["w"], max(1e-9, rows[-1]["w"] - rows[0]["w"])
    x = lambda r: left + (w - left - 12) * (r["w"] - start) / span
    out = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {3 * (h + gap) + 10}" font-family="sans-serif" font-size="12"><rect width="100%" height="100%" fill="#fff"/>']

    def chart(at, title, low, high, lines, marks=()):
        y = lambda v: at + h - h * (min(max(v, low), high) - low) / (high - low)
        out.append(f'<text x="{left}" y="{at - 6}" font-weight="bold">{html.escape(title)}</text>')
        for v in (low, (low + high) / 2, high):
            out.append(f'<line x1="{left}" x2="{w - 12}" y1="{y(v):.1f}" y2="{y(v):.1f}" stroke="#ddd"/><text x="{left - 6}" y="{y(v) + 4:.1f}" text-anchor="end">{v:g}</text>')
        for get, colour in lines:
            points = " ".join(f"{x(r):.1f},{y(get(r)):.1f}" for r in rows if get(r) is not None)
            out.append(f'<polyline fill="none" stroke="{colour}" stroke-width="1.6" points="{points}"/>')
        for r, colour in marks:
            out.append(f'<line x1="{x(r):.1f}" x2="{x(r):.1f}" y1="{at}" y2="{at + h}" stroke="{colour}" stroke-dasharray="3 2"/>')

    marks = [(r, {"spent": "#d33", "recovered": "#393", "mark": "#60c", "death": "#000"}[r["e"]]) for r in rows if r["e"] in ("spent", "recovered", "mark", "death")]
    chart(24, "Energía (verde) y lo más que cabe (gris) · rojo: agotado, verde: recuperado, morado: marca, negro: muerte", 0, 1, [(lambda r: r["most"], "#aaa"), (lambda r: r["strength"], "#2a2")], marks)
    chart(24 + h + gap, "Cuerpo, °C", 28, 42, [(lambda r: r["body"], "#c30")], marks)
    felt = lambda r: r["heat"]["feels"] if "heat" in r else None
    chart(24 + 2 * (h + gap), "Lo que siente, °C (naranja) y el aire (azul)", -20, 60, [(lambda r: r["heat"]["air"] if "heat" in r else None, "#38c"), (felt, "#e80")], marks)
    out.append("</svg>")
    svg = os.path.splitext(path)[0] + ".svg"
    with open(svg, "w", encoding="utf-8") as f:
        f.write("\n".join(out))
    print(f"  gráfica: {svg}")


def same(a, b):
    left = {os.path.basename(p): p for p in files([a])}
    right = {os.path.basename(p): p for p in files([b])}
    bad = 0
    for name in sorted(set(left) | set(right)):
        if name not in left or name not in right:
            print(f"{name}: solo en una de las dos")
            bad += 1
            continue
        clean = lambda p: [{k: v for k, v in r.items() if k not in CASUAL} for r in read(p)[0]]
        x, y = clean(left[name]), clean(right[name])
        differ = next((i for i, (p, q) in enumerate(zip(x, y)) if p != q), None)
        if differ is None and len(x) == len(y):
            print(f"{name}: iguales, {len(x)} líneas")
        else:
            bad += 1
            print(f"{name}: DISTINTAS desde la línea {differ}; {len(x)} y {len(y)} líneas")
            if differ is not None:
                print("   ", {k: (v, y[differ].get(k)) for k, v in x[differ].items() if y[differ].get(k) != v})
    return bad


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    if len(sys.argv) == 4 and sys.argv[1] == "--igual":
        sys.exit(1 if same(sys.argv[2], sys.argv[3]) else 0)
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    for p in files(sys.argv[1:]):
        summary(p)
