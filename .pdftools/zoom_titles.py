from PIL import Image
from pathlib import Path
base = Path(__file__).parent
out = base / "zooms"
out.mkdir(exist_ok=True)
# (page, left, top, right, bottom) in displayed coords for title bars
regions = {
    "p042title": (180, 754, 718, 780),
    "p065title": (205, 448, 700, 474),
    "p026title": (105, 723, 798, 752),
    "p003title": (145, 299, 748, 326),
    "p093title": (208, 578, 692, 606),
}
sx, sy = 910/884, 1287/1185
for name, (l,t,r,b) in regions.items():
    img = Image.open(base / "mockups" / f"lab2_{name[:4]}.png")
    box = tuple(int(v * (sx if i%2==0 else sy)) for i,v in enumerate((l,t,r,b)))
    crop = img.crop(box).resize(((box[2]-box[0])*4, (box[3]-box[1])*4), Image.LANCZOS)
    crop.save(out / f"zoom_{name}.png")
    print(name, crop.size)
