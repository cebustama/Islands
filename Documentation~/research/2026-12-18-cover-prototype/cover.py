# Prototype of step 4 (cover and objects) over pictures dumped from NoiseLab. Not the app's code.
import sys, re, numpy as np
from PIL import Image
from scipy import ndimage
P = sys.argv[1]; N = 512
DEEP,SHALLOW,SAND,GRAVEL,MUD,MARSH,BARE,GRASS,SCRUB,FOREST,ROCK,SNOW = range(12)
def meta(name):
    out = open(f"{P}/out.txt").read().split("## ")
    for b in out:
        if b.startswith(name + " tdump"):
            m = re.search(r"closeX (-?\d+) closeY (-?\d+) pixel (\d+)", b); return int(m[1]), int(m[2]), int(m[3])
def h32(a, b, salt):
    a = np.asarray(a, np.int64); b = np.asarray(b, np.int64)
    k = ((a & 0xFFFFFFFF) * 0x9E3779B1 ^ (b & 0xFFFFFFFF) * 0x85EBCA77 ^ salt * 0xC2B2AE3D) & 0xFFFFFFFF
    k ^= k >> 15; k = (k * 0x2C1B3C6D) & 0xFFFFFFFF; k ^= k >> 12; k = (k * 0x297A2D39) & 0xFFFFFFFF; k ^= k >> 15
    return k
def u(a, b, salt): return h32(a, b, salt) / 4294967296.0
def noise(x, y, wave, salt):   # value noise fixed to the world, 0..1; wave in units
    gx, gy = np.floor(x / wave).astype(np.int64), np.floor(y / wave).astype(np.int64)
    fx, fy = x / wave - gx, y / wave - gy; fx = fx*fx*(3-2*fx); fy = fy*fy*(3-2*fy)
    a, b, c, d = u(gx,gy,salt), u(gx+1,gy,salt), u(gx,gy+1,salt), u(gx+1,gy+1,salt)
    return a + (b-a)*fx + (c + (d-c)*fx - a - (b-a)*fx)*fy
# level: cell in units (1 unit = 0.596 m); rank threshold by type; radius that keeps smaller things away, in units
LEVELS = [dict(cell=32, salt=11, keep=9), dict(cell=16, salt=12, keep=5), dict(cell=8, salt=13, keep=0)]
DENS = {  # per level: how many of the candidates exist where the cover is full
 FOREST:(0.55,0.85,0.45), SCRUB:(0.03,0.15,0.60), GRASS:(0.012,0.03,0.07), MARSH:(0.0,0.05,0.65), MUD:(0,0,0.15),
 GRAVEL:(0.06,0.10,0.30), ROCK:(0.10,0.15,0.30), SAND:(0,0,0.015), BARE:(0,0.01,0.05), SNOW:(0.02,0,0.03)}
def points(types, X, Y, pix, level, mode):
    L = LEVELS[level]; c = L["cell"]; span = N * pix
    cx, cy = np.meshgrid(np.arange(X // c - 1, (X + span) // c + 2), np.arange(Y // c - 1, (Y + span) // c + 2))
    cx, cy = cx.ravel(), cy.ravel(); s = L["salt"]
    if mode == "white": jx, jy = np.full(cx.shape, 0.5), np.full(cx.shape, 0.5)
    else: jx, jy = 0.1 + 0.8 * u(cx, cy, s), 0.1 + 0.8 * u(cx, cy, s + 100)
    px, py = (cx + jx) * c, (cy + jy) * c
    ix, iy = ((px - X) // pix).astype(int), ((py - Y) // pix).astype(int)
    ok = (ix >= 0) & (ix < N) & (iy >= 0) & (iy < N)
    px, py, ix, iy, cx, cy = px[ok], py[ok], ix[ok], iy[ok], cx[ok], cy[ok]
    t = types[iy, ix]; rank = u(cx, cy, s + 200)
    d = np.array([DENS.get(k, (0,0,0))[level] for k in range(12)])[t]
    patch = 0.35 + 1.3 * noise(px, py, 256, 77 + level)        # clumps and clearings some 150 m across
    live = rank < d * patch
    return dict(x=px[live], y=py[live], ix=ix[live], iy=iy[live], t=t[live], v=u(cx, cy, s + 300)[live], lvl=np.full(live.sum(), level))
def suppress(small, bigs, keep_of):
    if len(small["x"]) == 0: return small
    gone = np.zeros(len(small["x"]), bool)
    for b, keep in zip(bigs, keep_of):
        if len(b["x"]) == 0 or keep == 0: continue
        from scipy.spatial import cKDTree
        d, _ = cKDTree(np.c_[b["x"], b["y"]]).query(np.c_[small["x"], small["y"]]); gone |= d < keep
    return {k: v[~gone] for k, v in small.items()}
def species(p, near_m, X, Y):
    # kind of thing: 0 broadleaf, 1 conifer, 2 riverside tree, 3 shrub, 4 reeds, 5 boulder, 6 stone, 7 driftwood
    t, lvl = p["t"], p["lvl"]; k = np.zeros(len(t), int)
    stand = noise(p["x"], p["y"], 1024, 5) > 0.62             # stands of conifers 600 m across
    close = near_m[p["iy"], p["ix"]] < 35
    k[:] = np.where(lvl == 2, 3, 0); k[(t == FOREST) & stand & (lvl < 2)] = 1; k[(t == FOREST) & close & (lvl < 2)] = 2
    k[(t == SCRUB) & (lvl > 0)] = 3; k[((t == MARSH) | (t == MUD)) & (lvl == 2)] = 4; k[(t == MARSH) & (lvl == 1)] = 2
    rocky = (t == GRAVEL) | (t == ROCK) | (t == SNOW) | (t == BARE); k[rocky] = np.where(lvl[rocky] == 2, 6, 5); k[t == SAND] = 7
    return k
COL = {0:(38,88,44), 1:(24,62,52), 2:(98,146,62), 3:(92,118,58), 4:(176,172,92), 5:(128,124,120), 6:(150,146,140), 7:(118,94,70)}
def draw(img, pts, kinds, X, Y, pix, levels):
    a = np.array(img).astype(float); m_px = pix * 0.596
    for li, (p, k) in enumerate(zip(pts, kinds)):
        if li not in levels: continue
        for x, y, kk, v, lvl in zip(p["x"], p["y"], k, p["v"], p["lvl"]):
            size_m = [(9 + 5*v), (5 + 3*v), 2.2][lvl] * (0.6 if kk in (5,) else 1)   # crown or stone across, m
            r = max(0.5, size_m / m_px / 2); fx, fy = (x - X) / pix, N - (y - Y) / pix
            x0, x1, y0, y1 = int(fx - r - 1), int(fx + r + 2), int(fy - r - 1), int(fy + r + 2)
            c = np.array(COL[kk], float)
            for yy in range(max(0, y0), min(N, y1)):
                for xx in range(max(0, x0), min(N, x1)):
                    d = ((xx + 0.5 - fx)**2 + (yy + 0.5 - fy)**2) ** 0.5
                    if d <= r or (r <= 0.75 and int(fx) == xx and int(fy) == yy):
                        lit = 1.18 if (xx - fx) + (yy - fy) < -0.3 * r else 0.9 if (xx - fx) + (yy - fy) > 0.5 * r else 1.0
                        al = 0.9 if r > 0.75 else 0.55
                        a[yy, xx] = a[yy, xx] * (1 - al) + np.clip(c * lit, 0, 255) * al
    return Image.fromarray(a.astype(np.uint8))
def make(name, mode="grid", levels=(0,1,2), keep=True):
    X, Y, pix = meta(name); types = np.frombuffer(open(f"{P}/{name}_types.bin","rb").read(), np.uint8).reshape(N, N)
    img = Image.open(f"{P}/{name}.png").convert("RGB")
    near = ndimage.distance_transform_edt(types > SHALLOW) * pix * 0.596
    pts = [points(types, X, Y, pix, l, mode) for l in range(3)]
    if keep and mode == "grid":
        pts[1] = suppress(pts[1], [pts[0]], [LEVELS[0]["keep"]]); pts[2] = suppress(pts[2], [pts[0], pts[1]], [LEVELS[0]["keep"], LEVELS[1]["keep"]])
    kinds = [species(p, near, X, Y) for p in pts]
    area_ha = (types > SHALLOW).sum() * (pix * 0.596) ** 2 / 1e4
    print(name, mode, "per ha of land:", [round(len(p["x"]) / max(area_ha, 1e-9), 1) for p in pts])
    return draw(img, pts, kinds, X, Y, pix, levels), img
def row(ims, scale=1):
    w = sum(i.width for i in ims) + 6 * (len(ims) - 1); out = Image.new("RGB", (w, ims[0].height), "white"); x = 0
    for i in ims: out.paste(i, (x, 0)); x += i.width + 6
    return out.resize((out.width * scale, out.height * scale), Image.NEAREST) if scale > 1 else out
if __name__ == "__main__":
    O = sys.argv[2]
    for n in ("river12", "plain12", "steep12", "test12"):
        g, base = make(n); w, _ = make(n, "white", keep=False)
        row([base, g]).save(f"{O}/{n}_before_after.png")
        c = (140, 140, 396, 396); row([base.crop(c), w.crop(c), g.crop(c)], 2).save(f"{O}/{n}_methods.png")
    far, fb = make("river49", levels=(0,)); near, _ = make("river12")
    X49, Y49, p49 = meta("river49"); X12, Y12, p12 = meta("river12")
    ox, oy = (X12 - X49) // p49, (Y12 - Y49) // p49; box = (ox, N - oy - 128, ox + 128, N - oy)
    row([far, far.crop(box).resize((512, 512), Image.NEAREST), near]).save(f"{O}/river_zoom.png")
