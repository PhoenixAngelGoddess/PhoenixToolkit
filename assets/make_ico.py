import sys
from PIL import Image

src, out = sys.argv[1], sys.argv[2]
im = Image.open(src).convert("RGBA")

# 裁掉透明边距，再按正方形补边，保证小尺寸下主体够大
bbox = im.getbbox()
if bbox:
    im = im.crop(bbox)
w, h = im.size
side = max(w, h)
pad = int(side * 0.04)  # 留一点边距，避免贴死边缘
canvas_side = side + pad * 2
canvas = Image.new("RGBA", (canvas_side, canvas_side), (0, 0, 0, 0))
canvas.paste(im, ((canvas_side - w) // 2, (canvas_side - h) // 2), im)
canvas = canvas.resize((1024, 1024), Image.LANCZOS)

sizes = [(16, 16), (20, 20), (24, 24), (32, 32), (40, 40), (48, 48), (64, 64), (128, 128), (256, 256)]
canvas.save(out, format="ICO", sizes=sizes)
print("ok", out, canvas.size, sizes)
