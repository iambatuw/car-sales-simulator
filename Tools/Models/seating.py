"""blender -b --factory-startup -P Tools/Models/seating.py [-- preview.png]"""
from pathlib import Path
from math import sin, cos, tau, copysign, exp
import sys, struct
import bpy, bmesh
from mathutils import Vector as V, Euler

root = Path(__file__).resolve().parents[2]
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
palette = {}
objects = []

def build(name, offset):
    global bm, location, label
    bm = bmesh.new()
    location, label = offset, name

def finish():
    bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
    assert all(e.is_manifold for e in bm.edges)
    mesh = bpy.data.meshes.new(label)
    for mat in palette.values():
        mesh.materials.append(mat)
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(label, mesh)
    scene.collection.objects.link(obj)
    obj.location = location
    objects.append(obj)

def dye(f, color, smooth=True):
    if color not in palette:
        m = bpy.data.materials.new(color)
        m.diffuse_color = (*(pow(c/255,2.2) for c in bytes.fromhex(color)),1)
        m.use_nodes = True
        m.node_tree.nodes.get("Principled BSDF").inputs["Base Color"].default_value=m.diffuse_color
        palette[color] = m
    f.material_index = list(palette).index(color)
    f.smooth = smooth

def rod(a,b,r,color,end=None,n=12):
    a,b = V(a), V(b)
    rot = (b-a).to_track_quat('Z','Y').to_matrix()
    rings = [[bm.verts.new(p+rot@V((d*cos(i*tau/n),d*sin(i*tau/n),0))) for i in range(n)]
             for p,d in ((a,r),(b,end or r))]
    for ring in rings:
        dye(bm.faces.new(ring),color,False)
    join(*rings,color)

def join(a,b,color):
    for i in range(len(a)):
        dye(bm.faces.new([a[i-1],a[i],b[i],b[i-1]]),color(i) if callable(color) else color)

def power(v,p):
    return copysign(abs(v)**p,v) if abs(v)>1e-8 else 0

# Soft perimeter sections, tighter at the welt and domed across the cushion.
def pad(pos,size,color,angle=(0,0,0),p=.32,welt=None,shape=None,n=24,m=10):
    R = Euler(angle).to_matrix()
    def point(a,h):
        x,y,z = power(cos(a),p)*power(cos(h),p), power(sin(a),p)*power(cos(h),p), power(sin(h),p)
        if shape:
            x,y,z = shape(x,y,z)
        return V(pos)+R@V((x*size[0]*.5,y*size[1]*.5,z*size[2]*.5))
    first = bm.verts.new(point(0,-tau/4))
    last = bm.verts.new(point(0,tau/4))
    for j in range(1,m):
        ring = [bm.verts.new(point(i*tau/n,(j/m-.5)*tau/2)) for i in range(n)]
        if j==1 or j==m-1:
            for i in range(n):
                dye(bm.faces.new([ring[i-1],ring[i],first if j==1 else last]),color)
        if j>1:
            join(prev,ring,color)
        prev=ring
    if welt:
        tint,r = welt
        line = [point(i*tau/n,0) for i in range(n)]
        loops = []
        for i,c in enumerate(line):
            side = (line[(i+1)%n]-line[i-1]).normalized().cross(R.col[2])
            loops.append([bm.verts.new(c+r*(side*cos(t*tau/6)+R.col[2]*sin(t*tau/6))) for t in range(6)])
        for i,loop in enumerate(loops):
            join(loops[i-1],loop,tint)

black,navy,blue,brass,metal = '111A24','1B3040','304D5C','DAA766','7895A3'
build('Kıyı • Müdür',(-2.2,-.05,0))
for k in range(5):
    a = tau*k/5
    def foot(x,y,z):
        return V((x*cos(a)-y*sin(a),x*sin(a)+y*cos(a),z))
    rod(foot(.02,0,.21),foot(.45,0,.14),.05,metal,.028,8)
    rod(foot(.45,0,.067),foot(.45,0,.15),.03,black)
    for side in (-1,1):
        rod(foot(.45,side*.009,.056),foot(.45,side*.046,.056),.056,black)
        rod(foot(.45,side*.046,.056),foot(.45,side*.05,.056),.029,metal)
for z,h,r,c in ((.135,.22,.088,navy),(.22,.245,.078,brass),(.245,.38,.049,metal),(.38,.45,.11,black)):
    rod((0,0,z),(0,0,h),r,c,n=16)
pad((0,0,.45),(.76,.7,.107),black)
pad((0,-.05,.523),(.79,.759,.172),blue,welt=(brass,.006))
def contour(x,y,z):
    return x*(1-.14*(1-y*y)),y,z+.95*x*x
pad((0,.377,1.005),(.831,1.108,.166),navy,(1.40,0,0),.4,(metal,.008),contour)
for i in range(5):
    z=.745+.143*i
    pad((0,.263+.024*i,z),(.712-.08*sin(i*tau/7),.16,.153),blue,(1.4,0,0),.55,
        shape=lambda x,y,z:(x,y,z+.63*x*x))
pad((0,.367,1.429),(.759,.244,.225),blue,(1.4,0,0),.49,(brass,.006))
for k in (-1,1):
    rod((k*.26,.06,.422),(k*.415,.09,.445),.036,metal)
    rod((k*.415,.09,.445),(k*.44,-.026,.79),.037,metal)
    pad((k*.44,-.036,.804),(.129,.517,.085),navy,welt=(brass,.005),n=16,m=6)
finish()

build('Kıyı • Konuk',(.49,0,0))
wood,leather,honey,piping='623726','9D4E30','D58451','FFC080'
for k in (-1,1):
    for j in (-1,1):
        pt = (k*1.55,j*.46,0)
        rod(pt,(k*1.488,j*.405,.223),.041,wood,.072)
        rod(pt,(k*1.539,j*.45,.038),.044,brass,.049)
pad((0,0,.224),(3.422,1.105,.12),wood,p=.16,welt=(brass,.017))
pad((0,.016,.348),(3.52,1.167,.29),leather,p=.22)
pad((0,.471,.841),(3.484,1.007,.347),leather,(1.451,0,0),.24)
for k in (-1,1):
    pad((k*1.617,-.023,.729),(.309,1.16,.695),'B45F39',p=.36)
    pad((k*1.617,-.025,1.013),(.318,1.161,.183),honey,p=.35,welt=(piping,.009))
for k in (-1,0,1):
    x=k*.983
    pad((x,-.16,.563),(.99,.932,.277),honey,p=.35,welt=(piping,.009))
    pad((x,.226,1.001),(.988,.793,.368),'CA7145',(1.346,0,0),.375,(piping,.009))
    for s in (-1,1):
        rod((x+s*.204,.061,1.05),(x+s*.204,.04,1.055),.03,leather)
    if k:
        col,trim=('007A79','FFE5AE') if k<0 else ('FFE2AE','B7512A')
        pos=V((k*1.081,-.195,.96))
        angle=(1.23,k*.205,k*-.25)
        def pillow(x,y,z):
            return x*(1-.105*(1-y*y)),y*(1-.091*(1-x*x)),z*(1-.65*(x*y)**2)
        pad(pos,(.597,.576,.335),col,angle,.55,(trim,.01),pillow,32,16)
        # Contrasting woven diamond bands conform to the convex throw pillow.
        R=Euler(angle).to_matrix()
        for row,(left,right,tint) in enumerate(((.015,.043,brass),(.079,.109,trim),(.125,.137,trim))):
            def motif(i,d):
                u,v = cos(i*tau/4),sin(i*tau/4)
                u,v = u*d/.2985,v*d/.288
                w = (1-abs(u)**(2/.55)-abs(v)**(2/.55))**(.55/2)
                u,v,w = pillow(u,v,w)
                return pos+R@V((u*.2985,v*.288,w*.1675+.003))
            outer=[bm.verts.new(motif(i,right)) for i in range(4)]
            inner=[bm.verts.new(motif(i,left)) for i in range(4)]
            under=[[bm.verts.new(v.co-.009*R.col[2]) for v in ring] for ring in (inner,outer)]
            join(outer,inner,tint)
            join(inner,under[0],tint)
            join(*under,tint)
            join(outer,under[1],tint)
finish()

with (root/'Assets/Kiyi/Resources/Seating.bytes').open('wb') as out:
    for obj in objects:
        mesh=obj.data
        mesh.calc_loop_triangles()
        verts, indices = {}, []
        for tri in mesh.loop_triangles:
            assert tri.area>1e-10
            rgb=bytes.fromhex(mesh.materials[tri.material_index].name)
            for i in reversed(tri.loops):
                loop=mesh.loops[i]
                x,y,z=mesh.vertices[loop.vertex_index].co
                a,b,c=loop.normal
                record=struct.pack('<6f',x,z,y,a,c,b)+rgb
                indices.append(verts.setdefault(record,len(verts)))
        print(obj.name,len(verts),len(indices)//3)
        out.write(struct.pack('<ii',len(verts),len(indices)))
        out.writelines(verts)
        out.write(struct.pack(f'<{len(indices)}H',*indices))

scene.world=bpy.data.worlds.new('Studio')
scene.world.color=(.54,.59,.69)
scene.render.engine='CYCLES'
scene.cycles.samples=6
scene.render.resolution_percentage=100
scene.render.resolution_x,scene.render.resolution_y=1050,496
scene.view_settings.view_transform='Standard'
bpy.ops.object.camera_add(location=(2.62,-8.5,3.845))
cam=scene.camera=bpy.context.object
cam.rotation_euler=(V((-.12,0,.715))-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.type='ORTHO'
cam.data.ortho_scale=5.77
bpy.ops.object.light_add(type='AREA',location=(-2,-3,5))
bpy.context.object.data.energy=380
bpy.context.object.data.shape='DISK'
bpy.context.object.data.size=5
bpy.ops.object.select_all(action='DESELECT')
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        space=area.spaces.active
        space.shading.color_type='MATERIAL'
        space.overlay.show_overlays=False
        space.region_3d.view_location=V((-.16,0,.68))
        space.region_3d.view_rotation=cam.rotation_euler.to_quaternion()
        space.region_3d.view_distance=5
bpy.context.preferences.filepaths.save_version=0
target=str(root/'docs/modeller/Kiyi-Koltuk.blend')
bpy.ops.wm.save_as_mainfile(filepath=target,compress=True)
if '--' in sys.argv:
    bpy.ops.wm.open_mainfile(filepath=target)
    bpy.context.scene.render.filepath=sys.argv[-1]
    bpy.ops.render.render(write_still=True)
