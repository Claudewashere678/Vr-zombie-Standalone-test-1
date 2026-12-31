"""Generates Quiet County's original, seamless textures. Run: python3 textures.py <out_dir>"""
import sys, numpy as np
from PIL import Image

N = 512
rng = np.random.default_rng(1993)
y, x = np.mgrid[0:N, 0:N]

def noise(falloff, sx=1.0, sy=1.0):
    """Periodic (therefore seamless) noise in 0..1. sx/sy > 1 stretches along that axis."""
    fx = np.fft.fftfreq(N) * N * sx
    fy = np.fft.fftfreq(N) * N * sy
    f = np.sqrt(fx[None, :] ** 2 + fy[:, None] ** 2); f[0, 0] = 1
    a = np.real(np.fft.ifft2(np.fft.fft2(rng.standard_normal((N, N))) / f ** falloff))
    lo, hi = np.percentile(a, (1, 99))
    return np.clip((a - lo) / (hi - lo), 0, 1)

def fill(rgb, amount=0.25, falloff=1.2):
    base = np.ones((N, N, 3)) * np.array(rgb, float)
    return base * (1 + (noise(falloff) - .5)[..., None] * amount + (noise(0.3) - .5)[..., None] * amount * .7)

def blend(img, rgb, mask):
    m = np.clip(mask, 0, 1)[..., None]
    return img * (1 - m) + np.array(rgb, float) * m

def stains(img, rgb, cover=0.3, strength=0.6):
    strength *= .65  # soft enough that tiling does not read as a repeating blot
    return blend(img, rgb, np.clip((noise(1.8) - (1 - cover)) * 4, 0, 1) * strength * (0.5 + noise(0.8)))

def cracks(img, width=0.012, strength=0.7):
    line = np.clip(1 - np.abs(noise(1.7) - .5) / width, 0, 1)
    return blend(img, (28, 26, 23), line * strength * np.clip((noise(1.5) - .45) * 4, 0, 1))

def speckle(img, rgb, share, strength=0.8):
    return blend(img, rgb, (noise(0.15) > np.quantile(noise(0.15), 1 - share)) * strength)

def seams(img, period_y, period_x=None, stagger=0, width=3, rgb=(30, 26, 22), tone=0.18):
    """Courses, planks, bricks: per-piece shade plus dark joints."""
    row = y // period_y
    px = period_x or N
    shifted = (x + (row % 2) * stagger) % N
    col = shifted // px
    shades = rng.uniform(1 - tone, 1 + tone, (N // period_y + 1, N // px + 1))
    img = img * shades[row, col][..., None]
    joint = (y % period_y < width) | ((period_x is not None) & (shifted % px < width))
    return blend(img, rgb, joint * 0.85)

def asphalt():
    img = speckle(fill((66, 66, 64), .2), (128, 124, 114), .05, .6)
    return cracks(stains(img, (34, 33, 31), .3, .7), .014, .9)

def concrete():
    img = speckle(fill((132, 128, 116), .2), (80, 76, 68), .03, .6)
    img = seams(img, 256, 256, 0, 4, (58, 55, 48), .06)
    return cracks(stains(img, (82, 72, 52), .35, .6))

def grass():
    img = fill((73, 80, 44), .45, 1.4)
    for rgb, share in (((112, 112, 60), .10), ((45, 52, 28), .14), ((132, 116, 72), .05)):
        img = blend(img, rgb, (noise(0.4, 3.5, 1) > 1 - share * 2) * .7)
    return stains(img, (92, 74, 46), .28, .85)

def dirt():
    img = speckle(fill((94, 72, 49), .4, 1.5), (142, 126, 100), .025)
    return stains(img, (52, 38, 26), .35, .8)

def siding():
    img = fill((152, 148, 128), .12)
    img = seams(img, 64, None, 0, 5, (66, 62, 50), .07)
    img *= (1 - (y % 64) / 64 * .12)[..., None]
    img = blend(img, (88, 74, 52), np.clip((noise(1.2, 1, 6) - .66) * 3, 0, .7))  # peeling streaks
    return stains(img, (80, 82, 58), .25, .55)

def brick():
    img = fill((122, 70, 52), .3)
    img = seams(img, 32, 64, 32, 5, (126, 116, 100), .22)
    return stains(img, (48, 40, 32), .3, .65)

def shingles():
    img = speckle(fill((74, 64, 58), .2), (120, 108, 96), .06, .5)
    img = seams(img, 64, 64, 32, 4, (28, 24, 22), .2)
    img *= (.78 + (y % 64) / 64 * .3)[..., None]
    return stains(img, (70, 78, 48), .28, .7)

def floorboards():
    img = fill((112, 80, 52), .18)
    img *= (1 + (noise(1.1, 8, 1) - .5) * .4)[..., None]  # grain
    img = seams(img, 64, 256, 128, 2, (36, 25, 16), .17)
    return stains(img, (48, 34, 24), .3, .7)

def crate_wood():
    img = fill((126, 94, 58), .2)
    img *= (1 + (noise(1.1, 8, 1) - .5) * .5)[..., None]
    img = seams(img, 128, None, 0, 5, (34, 24, 14), .14)
    return stains(img, (56, 42, 28), .35, .6)

out = sys.argv[1]
made = {}
for fn in (asphalt, concrete, grass, dirt, siding, brick, shingles, floorboards, crate_wood):
    made[fn.__name__] = Image.fromarray(np.clip(fn(), 0, 255).astype(np.uint8))
    made[fn.__name__].save(f"{out}/{fn.__name__}.png", optimize=True)
if len(sys.argv) > 2:  # preview sheet, each tile repeated 2x2 to expose seams
    from PIL import ImageDraw
    sheet = Image.new("RGB", (1200, 1290), (20, 20, 20)); d = ImageDraw.Draw(sheet)
    for i, (name, im) in enumerate(made.items()):
        tile = Image.new("RGB", (N * 2, N * 2))
        for a in (0, N):
            for b in (0, N): tile.paste(im, (a, b))
        cx, cy = i % 3 * 400 + 5, i // 3 * 430 + 5
        sheet.paste(tile.resize((390, 390), Image.LANCZOS), (cx, cy))
        d.text((cx + 4, cy + 398), name.replace("_", " "), fill=(230, 230, 230), font_size=24)
    sheet.save(sys.argv[2], quality=90)
