import os

PROJ = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "Lab2")
count = 0
for root, _, files in os.walk(PROJ):
    if os.sep + "obj" in root or os.sep + "bin" in root:
        continue
    for name in files:
        if not name.endswith(".Designer.cs"):
            continue
        path = os.path.join(root, name)
        with open(path, "r", encoding="utf-8-sig") as f:
            text = f.read()
        if text.startswith("#nullable enable"):
            continue
        with open(path, "w", encoding="utf-8") as f:
            f.write("#nullable enable\n" + text)
        count += 1
print("Updated", count, "designer files")
