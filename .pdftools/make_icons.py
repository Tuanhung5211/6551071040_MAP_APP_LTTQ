import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "Lab2", "Resources")
os.makedirs(OUT, exist_ok=True)

S = 32
GREY = (90, 90, 90, 255)
BLUE = (30, 120, 190, 255)
GREEN = (40, 160, 80, 255)
RED = (200, 60, 55, 255)
ORANGE = (230, 140, 30, 255)
PURPLE = (120, 80, 180, 255)


def canvas():
    return Image.new("RGBA", (S, S), (0, 0, 0, 0))


def save(name, img):
    img.save(os.path.join(OUT, name + ".png"))


# search: kính lúp
im = canvas(); d = ImageDraw.Draw(im)
d.ellipse([5, 5, 22, 22], outline=GREY, width=3)
d.line([21, 21, 29, 29], fill=GREY, width=4)
save("search", im)

# edit: bút chì
im = canvas(); d = ImageDraw.Draw(im)
d.polygon([(7, 24), (20, 11), (25, 16), (12, 29), (6, 30)], fill=ORANGE, outline=GREY)
d.line([19, 12, 23, 8], fill=GREY, width=2)
save("edit", im)

# delete: thùng rác
im = canvas(); d = ImageDraw.Draw(im)
d.rectangle([8, 10, 24, 27], outline=RED, width=2)
d.line([6, 10, 26, 10], fill=RED, width=3)
d.line([13, 6, 19, 6], fill=RED, width=3)
for x in (13, 18):
    d.line([x, 14, x, 23], fill=RED, width=2)
save("delete", im)

# details: vòng tròn có chữ i
im = canvas(); d = ImageDraw.Draw(im)
d.ellipse([4, 4, 28, 28], outline=BLUE, width=3)
d.ellipse([14, 8, 18, 12], fill=BLUE)
d.rectangle([14, 14, 18, 24], fill=BLUE)
save("details", im)

# Giuong: cái giường
im = canvas(); d = ImageDraw.Draw(im)
d.rectangle([3, 19, 29, 27], outline=PURPLE, width=2)
d.rectangle([5, 14, 13, 21], fill=PURPLE)
d.rectangle([15, 14, 23, 21], fill=PURPLE)
d.line([3, 27, 3, 30], fill=PURPLE, width=2)
d.line([29, 27, 29, 30], fill=PURPLE, width=2)
save("Giuong", im)

# Add: dấu cộng xanh
im = canvas(); d = ImageDraw.Draw(im)
d.ellipse([4, 4, 28, 28], outline=GREEN, width=3)
d.line([16, 9, 16, 23], fill=GREEN, width=4)
d.line([9, 16, 23, 16], fill=GREEN, width=4)
save("Add", im)

# KhachHang / NhanVien: người
for name, color in (("KhachHang", BLUE), ("NhanVien", GREEN)):
    im = canvas(); d = ImageDraw.Draw(im)
    d.ellipse([11, 4, 21, 14], outline=color, width=2)
    d.arc([5, 13, 27, 31], 180, 360, fill=color, width=2)
    d.line([6, 22, 6, 30], fill=color, width=2)
    d.line([26, 22, 26, 30], fill=color, width=2)
    save(name, im)

# Phong: cánh cửa
im = canvas(); d = ImageDraw.Draw(im)
d.rectangle([8, 3, 24, 29], outline=BLUE, width=2)
d.line([11, 6, 21, 6], fill=BLUE, width=2)
d.ellipse([19, 17, 21, 19], fill=BLUE)
save("Phong", im)

# DichVu: ly/uống
im = canvas(); d = ImageDraw.Draw(im)
d.polygon([(7, 9), (25, 9), (22, 27), (10, 27)], outline=ORANGE)
d.line([6, 9, 26, 9], fill=ORANGE, width=2)
d.line([16, 9, 16, 27], fill=ORANGE, width=1)
save("DichVu", im)

# TienNghi: ngôi sao
im = canvas(); d = ImageDraw.Draw(im)
import math
pts = []
for i in range(10):
    a = math.pi / 2 + i * math.pi / 5
    r = 13 if i % 2 == 0 else 6
    pts.append((16 + r * math.cos(a), 16 - r * math.sin(a)))
d.polygon(pts, fill=(240, 190, 50, 255), outline=ORANGE)
save("TienNghi", im)

print("Icons regenerated in", OUT)
