"""Build and check the complete, original offline audio set.

Python 3.12. Tested with numpy 2.3.5, scipy 1.16.3 and soundfile 0.13.1.
Regenerate from the project root with python Tools/Audio/generate.py
or give --out PATH to audition a render outside the Unity project.
No sample files, network calls or Unity installation are needed to render.
"""
from argparse import ArgumentParser
from pathlib import Path

import coastal
import effects
import harbour
import motor


def main():
    parser = ArgumentParser(description=__doc__)
    parser.add_argument("--out", type=Path,
                        default=Path(__file__).resolve().parents[2] / "Assets/Kiyi/Audio/Resources/KiyiSound")
    out = parser.parse_args().out
    for module in (motor, effects, harbour, coastal):
        module.render(out)
    files = sorted(p for p in out.iterdir() if p.suffix in (".ogg", ".wav"))
    size = sum(path.stat().st_size for path in files)
    if len(files) != 24:
        raise ValueError("Expected 24 audio files")
    if size >= 8000000:
        raise ValueError("Exceeded 8 MB audio budget")
    print(f"{len(files)} verified files, {size:,} bytes total.")


if __name__ == "__main__":
    main()
