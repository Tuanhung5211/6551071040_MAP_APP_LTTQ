import glob
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import fitz

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
matches = glob.glob(os.path.join(root, "*.pdf"))
if not matches:
    raise SystemExit("No PDF found")
path = matches[0]

doc = fitz.open(path)
print("Pages:", len(doc))

out = []
for i, page in enumerate(doc, 1):
    out.append("\n" + "=" * 30 + " PAGE %d " % i + "=" * 30 + "\n")
    out.append(page.get_text("text", sort=True))

target = os.path.join(root, ".pdftools", "document_fitz.txt")
with open(target, "w", encoding="utf-8") as f:
    f.write("".join(out))
print("Written:", target)
