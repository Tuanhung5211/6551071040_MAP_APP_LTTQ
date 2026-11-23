"""Tạo các icon trang trí cho FormMain (HotelLogo, Avatar) bằng Pillow."""
from pathlib import Path

from PIL import Image, ImageDraw

OUT = Path(__file__).resolve().parent.parent / "Lab2" / "Resources"
OUT.mkdir(parents=True, exist_ok=True)

# Biểu tượng nhỏ góc trái thanh tiêu đề: ba ô màu xanh/lá/cam/đỏ theo mẫu PDF.
logo = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
d = ImageDraw.Draw(logo)
d.rounded_rectangle((6, 6, 22, 22), radius=3, fill=(46, 139, 87, 255))
d.rounded_rectangle((25, 11, 41, 27), radius=3, fill=(232, 120, 23, 255))
d.rounded_rectangle((15, 32, 31, 48), radius=3, fill=(192, 57, 43, 255))
d.rounded_rectangle((34, 37, 50, 53), radius=3, fill=(255, 255, 255, 210))
logo.save(OUT / "HotelLogo.png")

# Avatar người dùng: vòng tròn xanh nhạt, đầu và vai áo xanh dương.
avatar = Image.new("RGBA", (96, 96), (0, 0, 0, 0))
d = ImageDraw.Draw(avatar)
d.ellipse((2, 2, 94, 94), fill=(220, 235, 248, 255), outline=(255, 255, 255, 255), width=2)
d.ellipse((36, 18, 60, 44), fill=(242, 198, 162, 255))
d.pieslice((18, 44, 78, 104), start=180, end=360, fill=(44, 111, 166, 255))
d.polygon([(44, 58), (48, 72), (52, 58)], fill=(255, 255, 255, 255))
d.arc((36, 16, 60, 46), start=190, end=350, fill=(70, 60, 55, 255), width=2)
avatar.save(OUT / "Avatar.png")

print("Wrote", OUT / "HotelLogo.png", "and", OUT / "Avatar.png")
