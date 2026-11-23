import glob
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import pymupdf

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, ".pdftools", "pages")
os.makedirs(OUT, exist_ok=True)

pdfs = glob.glob(os.path.join(ROOT, "*.pdf"))
lab1 = [p for p in pdfs if "lab 1" in os.path.basename(p).lower()][0]
doc = pymupdf.open(lab1)

# 1-based page numbers to render (Lab 1: form dang nhap mockup around 12-14, main around 29-33)
for page_no in (12, 13, 14, 29, 30, 31, 32, 33):
    if page_no > len(doc):
        continue
    page = doc[page_no - 1]
    pix = page.get_pixmap(dpi=150)
    path = os.path.join(OUT, "lab1_p%03d.png" % page_no)
    pix.save(path)
    print(path)
