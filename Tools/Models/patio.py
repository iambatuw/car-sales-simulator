"""Run in Blender's Python console or via Blender MCP. Writes a Unity vertex-colour triangle stream, without changing the open scene."""
import bmesh, math, struct, pathlib
from mathutils import Vector, Matrix
from math import pi, cos, sin
target = pathlib.Path(OUTPUT_PATH)
bm = bmesh.new()
colors = []
def ink(value):
    if value not in colors:
        colors.append(value)
    return colors.index(value)
def paint(verts, color):
    i = ink(color)
    for v in verts:
        for f in v.link_faces:
            f.material_index = i
def rod(a, b, r, color, top=None, n=12):
    delta = Vector(b)-Vector(a)
    m = Matrix.Translation((Vector(a)+Vector(b))*.5) @ delta.to_track_quat('Z','Y').to_matrix().to_4x4()
    geom = bmesh.ops.create_cone(bm,cap_ends=True,cap_tris=False,segments=n,radius1=r,radius2=top if top!=None else r,depth=delta.length,matrix=m)
    paint(geom['verts'], color)
def panel(points, color):
    f = bm.faces.new([bm.verts.new(p) for p in points])
    f.material_index = ink(color)
def block(center, size, color, tilt=0):
    m = Matrix.Translation(Vector(center)) @ Matrix.Rotation(tilt,4,'Y') @ Matrix.Diagonal((*size,1))
    paint(bmesh.ops.create_cube(bm,size=1,matrix=m)['verts'],color)
def point(a,r,z):
    return (r*cos(a),r*sin(a),z)
cream, red, teal, wood, frame = 'FFF4CF','FF523D','00BFA9','C26937','153348'
rod((0,0,0),(0,0,.10),.36,frame,.29,24)
rod((0,0,.08),(0,0,2.96),.042,wood)
rod((0,0,.70),(0,0,.79),.63,wood,n=40)
rod((0,0,.785),(0,0,.81),.62,cream,n=40)
rod((0,0,2.91),(0,0,3.02),.09,'FFC535',.04)
for k in range(12):
    col = red if k%2 else cream
    a = k*pi/6
    rod((0,0,2.16),point(a,1.38,2.30),.014,wood,n=6)
    rod(point(a,1.4,2.31),(0,0,2.93),.013,cream,n=6)
    for j in range(5):
        l,r=a+j*pi/30,a+(j+1)*pi/30
        def sample(angle,u,step):
            return point(angle,u,2.96-.44*u+.059*u*sin(step*pi/5))
        for low,high in ((.035,.74),(.74,1.43)):
            panel([sample(l,low,j),sample(l,high,j),sample(r,high,j+1),sample(r,low,j+1)],col)
        def rim(angle,step):
            return point(angle,1.43,2.26-.12*sin(step*pi/5))
        panel([sample(l,1.43,j),rim(l,j),rim(r,j+1),sample(r,1.43,j+1)],col)
for s in (-1,1):
    c = teal if s>0 else 'FFB62F'
    for y in (-.24,.24):
        for x in (-.21,.21):
            rod((s*(1.04+x*1.18),y*1.12,.01),(s*(1.04+x),y,.46),.027,frame,n=8)
        rod((s*1.24,y,.43),(s*1.35,y,1.01),.029,frame,n=8)
    for i in range(5):
        block((s*(.84+i*.10),0,.47),(.092,.59,.059),c)
    for i in range(3):
        block((s*(1.30+i*.024),0,.72+i*.12),(.054,.59,.105),c,s*.18)
    x,y=s*.37,s*.16
    rod((x,y,.81),(x,y,.97),.051,'FE8C25',.073)
    rod((x,y,.966),(x,y,.984),.077,cream)
    rod((x,y,.98),(x+s*.04,y,1.09),.008,red,n=6)
    rod((x-s*.08,y-.06,.813),(x-s*.08,y-.06,.817),.076,'FFBB23')
bmesh.ops.triangulate(bm, faces=list(bm.faces))
bm.normal_update()
with target.open('wb') as stream:
    for face in bm.faces:
        for vert in face.verts:
            x,y,z=vert.co
            stream.write(struct.pack('<fff',x,z,y)+bytes.fromhex(colors[face.material_index]))
print('Kiyi patio',len(bm.faces),'triangles',target.stat().st_size,'bytes')
bm.free()
