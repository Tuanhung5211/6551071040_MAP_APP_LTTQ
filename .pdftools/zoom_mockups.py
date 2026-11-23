from PIL import Image
from pathlib import Path

base = Path(__file__).parent
out = base / "zooms"
out.mkdir(exist_ok=True)

# page -> (left, top, right, bottom) in displayed 884x1185 coords, scaled to 910x1287
regions = {
    "p003": (145, 300, 748, 445),
    "p011": (288, 105, 685, 475),
    "p019": (328, 108, 645, 405),
    "p026": (103, 723, 798, 881),
    "p033": (313, 604, 663, 853),
    "p038": (343, 137, 632, 350),
    "p042": (178, 752, 718, 915),
    "p050": (338, 226, 648, 542),
    "p057": (328, 620, 648, 935),
    "p065": (203, 448, 703, 578),
    "p073": (273, 113, 712, 348),
    "p082": (268, 668, 722, 915),
    "p093": (208, 578, 692, 943),
    "p100": (293, 108, 687, 428),
    "p106": (308, 103, 667, 438),
    "p115": (208, 608, 702, 863),
}

sx, sy = 910 / 884, 1287 / 1185
for page, (l, t, r, b) in regions.items():
    img = Image.open(base / "mockups" / f"lab2_{page}.png")
    box = tuple(int(v * (sx if i % 2 == 0 else sy)) for i, v in enumerate((l, t, r, b)))
    crop = img.crop(box)
    crop = crop.resize((crop.width * 3, crop.height * 3), Image.LANCZOS)
    crop.save(out / f"zoom_{page}.png")
    print(page, box, crop.size)
