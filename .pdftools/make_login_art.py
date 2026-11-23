import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "Lab2", "Resources")
os.makedirs(OUT, exist_ok=True)

W, H = 458, 524
img = Image.new("RGB", (W, H), (222, 240, 206))
d = ImageDraw.Draw(img)

# Vòng tròn trang trí kiểu ảnh mẫu
for r, color in [(215, (206, 231, 185)), (170, (193, 222, 170)),
                 (125, (226, 242, 212))]:
    d.ellipse([W // 2 - r, 300 - r, W // 2 + r, 300 + r], fill=color)

# Mặt đất
d.ellipse([60, 430, 398, 520], fill=(150, 190, 140))
d.ellipse([80, 438, 378, 510], fill=(168, 203, 154))

# Tòa nhà chính (giữa)
d.rectangle([188, 150, 270, 452], fill=(28, 105, 130))
d.polygon([(188, 150), (229, 120), (270, 150)], fill=(22, 88, 112))
for y in range(168, 445, 22):
    d.rectangle([196, y, 262, y + 10], fill=(120, 190, 205))

# Tòa nhà trái
d.rectangle([112, 250, 186, 452], fill=(245, 248, 245), outline=(90, 140, 150))
for y in range(262, 445, 18):
    d.rectangle([120, y, 178, y + 7], fill=(70, 150, 165))
# Tòa nhà phải
d.rectangle([274, 235, 350, 452], fill=(245, 248, 245), outline=(90, 140, 150))
for y in range(248, 445, 18):
    d.rectangle([282, y, 342, y + 7], fill=(70, 150, 165))

# Biển HOTEL + sao
d.rectangle([196, 128, 262, 146], fill=(235, 110, 30))
d.text((207, 131), "HOTEL", fill=(255, 255, 255))
for i in range(3):
    d.text((203 + i * 12, 452), "*", fill=(240, 190, 40))

# Cây xanh
for cx in (96, 150, 315, 372):
    d.rectangle([cx - 3, 420, cx + 3, 455], fill=(120, 85, 50))
    d.ellipse([cx - 24, 385, cx + 24, 432], fill=(96, 165, 80))
    d.ellipse([cx - 14, 375, cx + 14, 412], fill=(120, 190, 95))

# Xe nhỏ
for x in (170, 285):
    d.rectangle([x, 458, x + 30, 470], fill=(70, 110, 150))
    d.rectangle([x + 6, 451, x + 22, 460], fill=(120, 170, 200))
    d.ellipse([x + 3, 467, x + 10, 474], fill=(40, 40, 40))
    d.ellipse([x + 21, 467, x + 28, 474], fill=(40, 40, 40))

path = os.path.join(OUT, "pictureIcon.png")
img.save(path)
print("Saved", path)
