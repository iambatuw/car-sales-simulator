"""Run from the project folder with Python UTF-8 mode.
uv run --no-project --with graphifyy==0.9.132 python -X utf8 Tools/Graph/build.py
"""
import json
from pathlib import Path
from importlib.metadata import version
from graphify.detect import detect
from graphify.extract import extract

HERE = Path(__file__).resolve().parent
PROJECT = HERE.parents[1]
ROOT = PROJECT / "Assets/Kiyi"
CACHE = PROJECT / ".superpowers/graph"
DEST = PROJECT / "docs/kod-haritasi.html"


def collect():
    discovered = detect(ROOT, cache_root=CACHE)
    files = sorted(Path(x) for x in discovered["files"]["code"] if x.endswith(".cs"))
    if not files or set(files) != set(ROOT.rglob("*.cs")):
        raise RuntimeError("Eksik tarama. Graphify filtrelerini kontrol edin.")
    CACHE.mkdir(parents=True, exist_ok=True)
    result = extract(files, root=ROOT, cache_root=CACHE, parallel=False)
    (CACHE / "ast.json").write_text(json.dumps(result, ensure_ascii=False), encoding="utf-8")
    paths = [p.relative_to(ROOT).as_posix() for p in files]
    return result, paths


def compact(graph, paths):
    files = {p: i for i, p in enumerate(paths)}
    nodes = {n["id"]: n for n in graph["nodes"] if n["source_file"] in files and n.get("type") != "namespace"}
    seen_files = {n["source_file"] for n in nodes.values() if n["label"].endswith(".cs")}
    if seen_files != set(paths):
        raise RuntimeError(f"AST bulunamadı: {set(paths) - seen_files}")
    symbols, ids = [], {}

    # Partial types share one Graphify ID. Map each declaration to its own file.
    def register(key, path, location):
        if (key, path) in ids:
            return
        node = nodes[key]
        label = node["label"].lstrip(".")
        meta = node.get("metadata", {})
        if label.endswith("()") and "signature" in meta:
            label = label[:-2] + "(" + meta["signature"] + ")"
        ids[key, path] = len(symbols)
        symbols.append([files[path], int(location.lstrip("L") or 1), label])

    for key, node in sorted(nodes.items()):
        if not node["label"].endswith(".cs"):
            register(key, node["source_file"], node["source_location"])
    for e in graph["edges"]:
        if e["relation"] == "contains" and e["target"] in nodes:
            register(e["target"], e["source_file"], e["source_location"])

    links = []
    for e in graph["edges"]:
        if e["relation"] not in ("calls", "references"):
            continue
        a, b = e["source"], e["target"]
        if a not in nodes or b not in nodes:
            continue  # Unity, .NET and package symbols are outside the scan.
        path = e["source_file"]
        start = ids[a, path] if (a, path) in ids else ids[a, nodes[a]["source_file"]]
        end = ids[b, path] if (b, path) in ids else ids[b, nodes[b]["source_file"]]
        assert symbols[start][0] == files[path], e
        links.append([start, end, int(e["relation"] == "calls"), int(e["confidence"] != "EXTRACTED"),
                      int(e["source_location"].lstrip("L") or 1)])
    if not links or len(set(x[0] for x in symbols)) != len(paths):
        raise ValueError("Eksik grafik")
    return dict(files=paths, nodes=symbols, links=sorted(links), version=version("graphifyy"))


def main():
    graph, paths = collect()
    data = compact(graph, paths)
    payload = json.dumps(data, ensure_ascii=False, separators=(",", ":")).replace("<", r"\u003c")
    html = (HERE / "view.html").read_text(encoding="utf-8").replace("/*DATA*/", payload)
    result = html.replace("\r\n", "\n").encode("utf-8")
    assert len(result) < 2_000_000
    DEST.parent.mkdir(exist_ok=True)
    DEST.write_bytes(result)
    print(f"{len(paths)} dosya, {len(data['nodes'])} sembol, {len(data['links'])} bağlantı "
          f"({sum(e[3] for e in data['links'])} tahmini), {len(result)} bayt")


if __name__ == "__main__":
    main()
