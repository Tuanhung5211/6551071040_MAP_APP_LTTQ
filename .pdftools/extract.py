import glob
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pypdf import PdfReader

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
matches = glob.glob(os.path.join(root, "*.pdf"))
if not matches:
    raise SystemExit("No PDF found in " + root)

path = matches[0]
print("Reading:", path)
reader = PdfReader(path)
print("Pages:", len(reader.pages))

out = []
for i, page in enumerate(reader.pages, 1):
    out.append("\n" + "=" * 30 + " PAGE %d " % i + "=" * 30 + "\n")
    out.append(page.extract_text(extraction_mode="layout") or "")

target = os.path.join(root, ".pdftools", "document.txt")
with open(target, "w", encoding="utf-8") as f:
    f.write("".join(out))
print("Written:", target)
