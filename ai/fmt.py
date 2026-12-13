import sys

IND = "    "

def fmt(s):
    out, depth, i, n = [], 0, 0, len(s)
    def nl():
        out.append("\n" + IND * depth)
    while i < n:
        c = s[i]
        if c in "'\"":
            j = i + 1
            while j < n and s[j] != c:
                j += 2 if s[j] == "\\" else 1
            out.append(s[i:j + 1]); i = j + 1; continue
        if c in "{[(":
            # find matching close; keep empty brackets inline
            k = i + 1
            while k < n and s[k] == " ":
                k += 1
            if k < n and s[k] in "}])":
                out.append(c + s[k]); i = k + 1; continue
            depth += 1; out.append(c); nl()
        elif c in "}])":
            depth -= 1; nl(); out.append(c)
        elif c == ",":
            out.append(",")
            while i + 1 < n and s[i + 1] == " ":
                i += 1
            if i + 1 < n and s[i + 1] in "}])":
                pass
            else:
                nl()
        else:
            out.append(c)
        i += 1
    return "".join(out)

src, dst = sys.argv[1], sys.argv[2]
blocks = []
for line in open(src, encoding="utf-8"):
    line = line.rstrip("\n")
    if not line.strip():
        continue
    tag, _, body = line.partition(" ")
    blocks.append(tag + "\n" + fmt(body))
open(dst, "w", encoding="utf-8").write(("\n\n" + "=" * 80 + "\n\n").join(blocks) + "\n")
