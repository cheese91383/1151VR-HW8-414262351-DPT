# 用 Kenney Pixel Platformer（CC0）組出 HW8 要用的素材，像素放大 4~5 倍（最近鄰，保持像素風）。
# python3 build_kenney_set.py <解壓後的 kenney_pixel-platformer 資料夾> <Kenney Pixel.ttf> <輸出資料夾> [角色編號1 角色編號2]
import sys, os
from PIL import Image, ImageDraw, ImageFont

SRC, FONT, OUT = sys.argv[1], sys.argv[2], sys.argv[3]
A, B = (int(sys.argv[4]), int(sys.argv[5])) if len(sys.argv) > 5 else (4, 5)
os.makedirs(OUT, exist_ok=True)
T = lambda n: Image.open(f"{SRC}/Tiles/tile_{n:04d}.png").convert("RGBA")
C = lambda n: Image.open(f"{SRC}/Tiles/Characters/tile_{n:04d}.png").convert("RGBA")
G = lambda n: Image.open(f"{SRC}/Tiles/Backgrounds/tile_{n:04d}.png").convert("RGBA")
up = lambda im, k: im.resize((im.width * k, im.height * k), Image.NEAREST)

# 角色走路 3 格：A, B, A（Kenney 的角色每隻只有 2 格走路圖）
for i, n in enumerate([A, B, A]):
    up(C(n), 5).save(f"{OUT}/cat_walk{i + 1}.png")
up(C(A), 5).save(f"{OUT}/cat.png")

# 雲朵平台：左 + 中 + 中 + 右
cloud = Image.new("RGBA", (18 * 4, 18))
for i, n in enumerate([153, 154, 154, 155]):
    cloud.alpha_composite(T(n), (i * 18, 0))
up(cloud, 4).save(f"{OUT}/cloud.png")

# 終點旗：旗子（上）+ 旗桿（下），兩格做成可以飄動的 2 張
for i, top in enumerate([111, 112]):
    f = Image.new("RGBA", (18, 36)); f.alpha_composite(T(top), (0, 0)); f.alpha_composite(T(131), (0, 18))
    up(f, 5).save(f"{OUT}/flag{'' if i == 0 else '_2'}.png")

# 背景：直長天空，下面一排雲朵地平線，越往上越藍，零星飄著淡淡的雲
W, H = 7, 36
bg = Image.new("RGBA", (W * 24, H * 24))
for y in range(H):
    for x in range(W):
        n = 0 if y < H - 2 else (8 if x % 2 == 0 else 10) if y == H - 2 else 16
        bg.alpha_composite(G(n), (x * 24, y * 24))
top = (120, 190, 235)
px = bg.load()
for y in range(bg.height - 48):
    t = max(0.0, 1 - y / (bg.height * 0.8))   # 0 在下面，1 在最上面
    for x in range(bg.width):
        r, g, b, a = px[x, y]
        px[x, y] = (int(r + (top[0] - r) * t), int(g + (top[1] - g) * t), int(b + (top[2] - b) * t), a)
deco = up(T(156), 2)
for i, (x, y) in enumerate([(10, 60), (110, 150), (30, 260), (120, 370), (5, 480), (90, 590), (20, 700), (115, 790)]):
    d = Image.new("RGBA", deco.size, (255, 255, 255, 0))
    d.putalpha(deco.getchannel("A").point(lambda v: v * 120 // 255))  # 只留形狀、白色半透明，不會被當成平台
    bg.alpha_composite(d, (x, y))
up(bg, 4).convert("RGB").save(f"{OUT}/background.png")

# 過關文字（Kenney Pixel 字型）
font_big = ImageFont.truetype(FONT, 64); font_small = ImageFont.truetype(FONT, 16)
txt = Image.new("RGBA", (250, 90)); d = ImageDraw.Draw(txt)
def center(s, f, y, fill):
    w = d.textlength(s, font=f)
    d.text(((250 - w) / 2, y), s, font=f, fill=fill, stroke_width=2, stroke_fill=(38, 43, 68))
center("CLEAR!", font_big, 4, (255, 205, 64)); center("CLICK TO PLAY AGAIN", font_small, 66, (255, 255, 255))
up(txt, 4).save(f"{OUT}/clear_text.png")
print("done")
