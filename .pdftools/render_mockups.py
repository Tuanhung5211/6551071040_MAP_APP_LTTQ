import glob
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import pymupdf

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
PD = os.path.join(ROOT, ".pdftools")
OUT = os.path.join(PD, "mockups")
os.makedirs(OUT, exist_ok=True)

PAGES = {
    "lab1": [11, 37, 38, 50, 51, 58, 65, 76, 77, 84, 91],
    "lab2": [3, 10, 11, 18, 19, 26, 33, 38, 42, 50, 57, 65, 72, 73,
             82, 93, 99, 100, 105, 106, 115],
}

pdfs = glob.glob(os.path.join(ROOT, "*.pdf"))
for key in PAGES:
    match = [p for p in pdfs if ("lab " + key[-1]) in os.path.basename(p).lower()]
    # lab1 -> "lab 1", lab2 -> "lab 2" but filename has double space; normalize
    if not match:
        match = [p for p in pdfs if key in os.path.basename(p).lower().replace("  ", " ")]
    if not match:
        print("No pdf for", key)
        continue
    doc = pymupdf.open(match[0])
    for page_no in PAGES[key]:
        if page_no > len(doc):
            continue
        pix = doc[page_no - 1].get_pixmap(dpi=110)
        path = os.path.join(OUT, "%s_p%03d.png" % (key, page_no))
        pix.save(path)
        print(path)
