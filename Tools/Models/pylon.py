"""blender -b -t 4 -P Tools/Models/pylon.py [-- preview.png]"""
import bpy,bmesh,sys,struct
from pathlib import Path
from math import pi,cos,sin,sqrt
from mathutils import Vector

root=Path(__file__).resolve().parents[2]
assets=root/'Assets/Kiyi/Resources'
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.world=bpy.data.worlds.new('Aegean')
scene.world.color=(.55,.69,.81)
ink='122940'
blue='24506B'
brass='CD894E'
cream='FFF1CB'
aqua='47E4CE'
sun='FF764F'
gold='FFC352'
groups=[[],[]]

def paint(obj,c):
    m=bpy.data.materials.get(c)
    if not m:
        m=bpy.data.materials.new(c)
        m.diffuse_color=tuple((v/255)**2.2 for v in bytes.fromhex(c))+(1,)
        m.use_nodes=True
        m.node_tree.nodes.get('Principled BSDF').inputs['Base Color'].default_value=m.diffuse_color
    obj.data.materials.append(m)

def part(name,pts,depth,c,bevel=0,y=0,light=False):
    n=len(pts)
    mesh=bpy.data.meshes.new(name)
    obj=bpy.data.objects.new('SM_'+name,mesh)
    scene.collection.objects.link(obj)
    mesh.from_pydata([(x,y+d*depth/2,z) for d in (-1,1) for x,z in pts],[],
        [list(range(n)),list(range(2*n-1,n-1,-1))]+[(i,i+n,(i+1)%n+n,(i+1)%n) for i in range(n)])
    bm=bmesh.new()
    bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
    bm.to_mesh(mesh)
    bm.free()
    if bevel:
        mod=obj.modifiers.new('Rolled edge','BEVEL')
        mod.width=min(bevel,min((mesh.vertices[i].co-mesh.vertices[j].co).length for i,j in (e.vertices for e in mesh.edges))*.35)
        mod.segments=1
        mod.angle_limit=.55
        mod.harden_normals=True
    paint(obj,c)
    groups[int(light)].append(obj)

def pill(x,z,w,h,r=None,N=4):
    r=min(w,h)*.498 if r==None else r
    return [(x+u*(w/2-r)+r*cos(t),z+v*(h/2-r)+r*sin(t))
        for k,(u,v) in enumerate([(1,1),(-1,1),(-1,-1),(1,-1)])
        for i in range(N+1) for t in [(k+i/N)*pi/2]]

def disc(x,z,r,N=40):
    return [(x+r*cos(i*2*pi/N),z+r*sin(i*2*pi/N)) for i in range(N)]

# Cast plinth and splayed enamel uprights
for z,w,h,d,c in [(.175,2.12,.29,1.06,ink),(.33,1.93,.07,.95,brass),(.48,1.7,.26,.79,blue),(.6,1.66,.052,.76,cream)]:
    part('Foot',pill(0,z,w,h,h*.28),d,c,.021)
for side in (-1,1):
    for half,d,c in [(.185,.42,ink),(.137,.44,blue),(.048,.46,aqua)]:
        part('Strut',[(side*(.295+.152*(z-.6)+i*half),z) for z,i in [(.6,-1),(.6,1),(5.51,1),(5.51,-1)]],d,c,.009,light=c==aqua)
    for z in [.77,.9,1.03]:
        part('Collar',pill(side*(.295+.152*(z-.6)),z,.42,.065,.02),.49,brass,.01)
# Independent lower capsule
for w,h,d,c in [(3.25,1.07,.52,ink),(3.17,.99,.56,brass),(3.1,.92,.58,aqua),(2.97,.79,.61,ink)]:
    part('Status',pill(0,4.4,w,h),d,c,.012,light=c==aqua)
# Swept upper marquee, narrow waist and flared shoulders
for e,d,c in [(0,.54,blue),(.046,.58,brass),(.091,.62,cream),(.168,.65,ink),(.21,.68,aqua),(.244,.71,ink)]:
    contour=[(x*(1+.114*z),5.99+z+.023*x*x) for x,z in pill(0,0,3.81-2*e,1.97-2*e,.56-e,9)]
    part('Marquee',contour,d,c,.012,light=c==aqua)
for side in (-1,1):
    for j in range(3):
        part('Speedline',pill(side*(.97-.075*j),6.835+j*.124,1.10-j*.144,.094),.39,[cream,brass,aqua][j],.012)
    for j in range(3):
        part('Lens',disc(side*(1.54+.034*j),5.78+.197*j,.043,12),.74,cream,.009,light=True)
# Sunset medallion and twin breaking waves
for r,d,c in [(.741,.746,ink),(.688,.78,brass),(.641,.806,cream),(.598,.83,blue)]:
    part('Crest',disc(0,7.028,r),d,c,.012)
for a,b,c in [(.23,.443,gold),(.114,.201,'FF9753'),(.005,.085,sun)]:
    part('Sun',[(s*sqrt(.445**2-z*z),7.028+z) for s in [1,-1] for j in range(13)
        for z in [a+(b-a)*(j if s==1 else 12-j)/12]],.85,c,light=True)
for j in range(2):
    part('Surf',[(x,6.894-j*.167+.05*sin(7*x)+u*.043) for u in [-1,1] for k in range(25)
        for x in [u*(1-k/12)*(.502-.101*j)]],.86,[cream,aqua][j],light=True)

deps=bpy.context.evaluated_depsgraph_get()
with (assets/'Pylon.bytes').open('wb') as out:
    for group in groups:
        verts,idx={},[]
        for obj in group:
            geo=obj.evaluated_get(deps).data
            bm=bmesh.new()
            bm.from_mesh(geo)
            assert all(e.is_manifold for e in bm.edges) and bm.calc_volume(signed=True)>0,obj.name
            bm.free()
            geo.calc_loop_triangles()
            rgb=bytes.fromhex(geo.materials[0].name)
            for tri in geo.loop_triangles:
                assert tri.area>1e-11,obj.name
                for i in reversed(tri.loops):
                    loop=geo.loops[i]
                    x,y,z=geo.vertices[loop.vertex_index].co
                    a,b,c=loop.normal
                    assert abs(x)<2.1 and 0<=z<7.8 and abs(y)<.54, obj.name
                    rec=struct.pack('<6f',x,z,y,a,c,b)+rgb
                    idx.append(verts.setdefault(rec,len(verts)))
        print('Pylon',len(verts),len(idx)//3)
        out.write(struct.pack('<ii',len(verts),len(idx)))
        out.writelines(verts)
        out.write(struct.pack(f'<{len(idx)}H',*idx))

# Exact in-game lettering preview, excluded from the dynamic mesh
glyphs={}
with (assets/'SignLetters.bytes').open('rb') as f:
    while hdr:=f.read(16):
        code,w,n,m=struct.unpack('<ifii',hdr)
        glyphs[chr(code)]=(w,list(struct.iter_unpack('<ff',f.read(8*n))),list(struct.iter_unpack('<iii',f.read(4*m))))
for text,z,y,h,w,c in [('KIYI',5.89,.365,.8,2.77,cream),('AÇIK',4.435,.317,.48,2.49,aqua)]:
    width=sum(glyphs[ch][0]+.033 for ch in text)
    h=min(h,w/width)
    for side in (1,-1):
        dx=-width/2
        pts,faces=[],[]
        for ch in text:
            adv,p,t=glyphs[ch]
            faces.extend(tuple(i+len(pts) for i in tri) for tri in t)
            pts.extend((side*(dx+x)*h,-side*y,z+(v-.5)*h) for x,v in p)
            dx+=adv+.033
        mesh=bpy.data.meshes.new(text)
        mesh.from_pydata(pts,[],faces)
        obj=bpy.data.objects.new('Preview_'+text,mesh)
        scene.collection.objects.link(obj)
        paint(obj,c)

scene.render.engine='CYCLES'
scene.cycles.samples=4
scene.render.resolution_percentage=100
scene.render.resolution_x,scene.render.resolution_y=490,850
scene.view_settings.view_transform='Standard'
bpy.ops.object.camera_add(location=(4,-16,2.87))
cam=scene.camera=bpy.context.object
cam.rotation_euler=(Vector((0,0,3.88))-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.type='ORTHO'
cam.data.ortho_scale=8.36
bpy.ops.object.light_add(type='AREA',location=(-3,-5,10))
bpy.context.object.data.energy=710
bpy.context.object.data.size=5
bpy.ops.object.select_all(action='DESELECT')
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        space=area.spaces.active
        space.shading.color_type='MATERIAL'
        space.overlay.show_overlays=False
        space.region_3d.view_location=Vector((0,0,3.88))
        space.region_3d.view_rotation=cam.rotation_euler.to_quaternion()
        space.region_3d.view_distance=11
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(root/'docs/modeller/Kiyi-Tabela.blend'),compress=True)
if '--' in sys.argv:
    bpy.ops.wm.open_mainfile(filepath=str(root/'docs/modeller/Kiyi-Tabela.blend'))
    bpy.context.scene.render.filepath=sys.argv[-1]
    bpy.ops.render.render(write_still=True)
