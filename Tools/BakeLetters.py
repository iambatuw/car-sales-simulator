"""Bake the dealership signs as glyph triangles, independent of font atlas changes.
Run from the project root with uv run --with fonttools --with mapbox-earcut Tools/BakeLetters.py.
"""
from pathlib import Path
import struct

import mapbox_earcut as earcut
import numpy as np
from fontTools.pens.basePen import BasePen
from fontTools.ttLib import TTFont

assets = Path("Assets/Kiyi/Resources")
letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZÇĞİÖŞÜ0123456789- .+&:/×"
font = TTFont(assets / "KiyiBold.ttf")
glyphs = font.getGlyphSet()
unit = font["OS/2"].sCapHeight

class Outline(BasePen):
    def __init__(self):
        super().__init__(glyphs)
        self.loops = []

    def _moveTo(self, p):
        self.loops.append([p])

    def _lineTo(self, p):
        self.loops[-1].append(p)

    def _qCurveToOne(self, control, end):
        start = self._getCurrentPoint()
        for i in range(1, 6):
            t = i / 5
            self._lineTo(tuple(a*(1-t)**2 + 2*b*(1-t)*t + c*t*t for a,b,c in zip(start,control,end)))

def area(poly):
    return sum(a[0]*b[1]-a[1]*b[0] for a,b in zip(poly,poly[1:]+poly[:1]))

def contains(poly, p):
    found = False
    for (x,y),(a,b) in zip(poly,poly[1:]+poly[:1]):
        if (y > p[1]) != (b > p[1]) and p[0] < x+(a-x)*(p[1]-y)/(b-y):
            found = not found
    return found

with (assets / "SignLetters.bytes").open("wb") as out:
    for letter in letters:
        glyph = glyphs[font.getBestCmap()[ord(letter)]]
        pen = Outline()
        glyph.draw(pen)
        outlines = sorted(pen.loops,key=lambda p: -abs(area(p)))
        vertices, triangles = [], []
        if outlines:
            groups = []
            for loop in outlines:
                if area(loop)*area(outlines[0]) > 0:
                    groups.append([loop])
                else:
                    group = next(g for g in reversed(groups) if contains(g[0],loop[0]))
                    group.append(loop)
            for group in groups:
                data = np.array(sum(group,[]), dtype=np.float32) / unit
                indices = earcut.triangulate_float32(data,np.cumsum([len(p) for p in group],dtype=np.uint32))
                triangles.extend(int(i)+len(vertices) for i in indices)
                vertices.extend(data)
        out.write(struct.pack("<ifii",ord(letter),glyph.width/unit,len(vertices),len(triangles)))
        out.write(np.array(vertices,dtype="<f4").tobytes())
        out.write(np.array(triangles,dtype="<i4").tobytes())
print(len(letters),"sign glyphs baked")

