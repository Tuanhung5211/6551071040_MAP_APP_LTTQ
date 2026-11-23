import os
import re

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
PD = os.path.join(ROOT, ".pdftools")

for name in ("Tài_liệu_lab_1.txt", "Tài_liệu__lab_2.txt"):
    path = os.path.join(PD, name)
    with open(path, "r", encoding="utf-8") as f:
        text = f.read()
    parts = re.split(r"=+ PAGE (\d+) =+", text)
    pages = {}
    for i in range(1, len(parts), 2):
        page_no = int(parts[i])
        body = parts[i + 1]
        if ("Thiết kế giao diện" in body
                or "giao diện" in body.lower() and "mẫu" in body.lower()
                or "Mã nguồn tham khảo" in body):
            pages[page_no] = True
    print(name, "->", sorted(pages))
