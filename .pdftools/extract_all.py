import glob
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import pymupdf

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
outdir = os.path.join(root, ".pdftools")

for path in glob.glob(os.path.join(root, "*.pdf")):
    name = os.path.splitext(os.path.basename(path))[0].strip().replace(" ", "_")
    doc = pymupdf.open(path)
    print(name, "pages:", len(doc))
    out = []
    for i, page in enumerate(doc, 1):
        out.append("\n" + "=" * 30 + " PAGE %d " % i + "=" * 30 + "\n")
        out.append(page.get_text("text", sort=True))
    target = os.path.join(outdir, name + ".txt")
    with open(target, "w", encoding="utf-8") as f:
        f.write("".join(out))
    print(" ->", target)
