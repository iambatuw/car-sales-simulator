"""From project root: blender -b --factory-startup --python-exit-code 1 -P Tools/Models/workshops.py"""
import bpy, bmesh, struct
from pathlib import Path
from math import sin, cos, pi
from mathutils import Matrix, Vector

base = Path(__file__).resolve().parents[2]
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.unit_settings.system = 'METRIC'
scene.unit_settings.length_unit = 'METERS'
bpy.context.preferences.filepaths.save_version = 0
ink, slate, steel, white = '102236','304C63','93AFC0','F1FAF9'
aqua, blue, coral, gold = '47E4CE','138BB1','FF7043','FFD264'
rubber = '15202D'
colors = []
groups = []


def group(name, offset):
    global collection, translation
    translation = Vector(offset)
    collection = bpy.data.collections.new(name)
    scene.collection.children.link(collection)
    groups.append(collection)


def start():
    global bm
    bm = bmesh.new()


def finish(name):
    bm.normal_update()
    assert all(e.is_manifold for e in bm.edges)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    for col in colors:
        mesh.materials.append(bpy.data.materials[col])
    obj = bpy.data.objects.new('SM_'+name, mesh)
    collection.objects.link(obj)
    obj.location = translation


def material(code):
    if code not in colors:
        colors.append(code)
        mat = bpy.data.materials.new(code)
        mat.diffuse_color = [((v/255+.055)/1.055)**2.4 for v in bytes.fromhex(code)] + [1.]
    return colors.index(code)


def paint(shape, col):
    idx = material(col)
    for v in shape['verts']:
        for f in v.link_faces:
            f.material_index = idx


def box(p, size, col, turn=0):
    matrix = Matrix.Translation(Vector(p)) @ Matrix.Rotation(turn,4,'Y') @ Matrix.Diagonal((*size,1))
    paint(bmesh.ops.create_cube(bm,size=1,matrix=matrix),col)


def tube(p, q, r, col, top=None, n=12):
    d = Vector(q)-Vector(p)
    m = Matrix.Translation(Vector(p)+d*.5) @ d.to_track_quat('Z','Y').to_matrix().to_4x4()
    paint(bmesh.ops.create_cone(bm,cap_ends=True,segments=n,radius1=r,
          radius2=r if top is None else top,depth=d.length,matrix=m),col)


def pipe(points, r, col):
    # Shared rings keep even the tight bends of a coil closed.
    rings = []
    points = list(map(Vector,points))
    for j,p in enumerate(points):
        d = (points[min(j+1,len(points)-1)]-points[max(0,j-1)]).normalized()
        tangent = d.orthogonal() if j==0 else tangent
        tangent = (tangent-d*tangent.dot(d)).normalized()
        normal = d.cross(tangent)
        rings.append([bm.verts.new(p+r*(tangent*cos(i*pi/3)+normal*sin(i*pi/3))) for i in range(6)])
    idx = material(col)
    bm.faces.new(rings[0][::-1]).material_index = idx
    bm.faces.new(rings[-1]).material_index = idx
    for a,b in zip(rings,rings[1:]):
        for i in range(6):
            bm.faces.new([a[i-1],a[i],b[i],b[i-1]]).material_index = idx


def disk(x,y,z,r,depth,col,n=24):
    tube((x,y,z),(x,y-depth,z),r,col,n=n)


def rim(x,y,z,style):
    paint_color = (white,gold,steel,coral)[style]
    disk(x,y,z,.56,.24,rubber)
    tube((x,y-.24,z),(x,y-.29,z),.56,rubber,.51,24)
    disk(x,y-.29,z,.427,.02,steel)
    disk(x,y-.31,z,.394,.012,ink)
    disk(x,y-.322,z,.29,.01,slate)
    count = (5,7,6,8)[style]
    for j in range(count):
        a = 2*pi*j/count
        box((x+.218*cos(a),y-.35,z+.218*sin(a)),(.37,.062,.105 if count<7 else .063),paint_color,-a+.125)
    disk(x,y-.373,z,.117,.025,paint_color,12)
    disk(x,y-.398,z,.075,.012,ink,12)
    disk(x,y-.41,z,.04,.016,white,8)


def damper(x,y,z,col):
    tube((x,y,z),(x,y,z+.89),.055,steel)
    tube((x,y,z+.05),(x,y,z+.41),.086,ink)
    for h in (0,.31,.81,.94):
        tube((x,y,z+h),(x,y,z+h+.047),.154 if h else .1,steel if h else col)
    pipe([(x+.123*cos(j*pi/5),y+.123*sin(j*pi/5),z+.357+.009*j) for j in range(51)],.031,col)


def tank(x,col):
    tube((x,1.62,.2),(x,1.62,2.96),.373,col,n=20)
    for z in (.23,.49,2.65,2.94):
        tube((x,1.62,z),(x,1.62,z+.073),.397,steel,n=20)
    tube((x,1.62,3),(x,1.62,3.22),.374,col,.17,20)
    tube((x,1.62,3.21),(x,1.62,3.4),.119,ink)
    pipe([(x,1.62,3.37),(x,1.62,3.57),(x,1.69,3.69),(x,1.82,3.75),(x,2.16,3.75)],.067,white)
    box((x,1.23,1.31),(.144,.04,1.37),ink)
    box((x,1.201,1.17),(.078,.023,1.01),aqua if col==blue else blue)
    for j in range(8):
        box((x+.107,1.24,.79+j*.15),(.068,.04,.023),white)
    disk(x,1.26,2.36,.253,.11,ink)
    disk(x,1.15,2.36,.215,.02,white)
    box((x+.043,1.117,2.404),(.042,.019,.204),coral,.78)
    disk(x,1.105,2.36,.038,.021,ink,10)


def reel(x,col):
    box((x,1.64,1.81),(.72,.95,3.41),slate)
    box((x,1.15,1.62),(.64,.064,2.84),col)
    box((x,1.10,1.43),(.55,.065,.51),ink)
    box((x,1.061,1.52),(.4,.018,.18),blue)
    for j,c in enumerate((aqua,gold,coral)):
        disk(x-.16+.16*j,1.063,1.3,.046,.025,c,10)
    disk(x,1.19,2.53,.545,.11,steel)
    disk(x,1.08,2.53,.485,.195,ink)
    disk(x,.885,2.53,.512,.067,col)
    disk(x,.818,2.53,.34,.024,slate)
    disk(x,.794,2.53,.172,.059,white)
    disk(x,.735,2.53,.091,.041,ink,10)
    pipe([(x-.472,.97,2.52),(x-.56,.952,1.11),(x-.53,.92,.66),(x-.41,.89,.47),
          (x-.21,.89,.39),(x+.16,.9,.36),(x+.42,.9,.45),(x+.57,.92,.67),(x+.55,.94,1.47)],.042,ink)
    tube((x+.55,.94,1.38),(x+.56,.94,1.79),.078,gold)
    tube((x+.56,.94,1.78),(x+.7,.94,2.33),.035,steel)
    tube((x+.69,.94,2.3),(x+.72,.94,2.43),.063,ink,.031)


def service(x,j,side):
    col = coral if side<0 else gold
    box((x,1.69,2.2),(.7,.81,3.88),slate)
    box((x,1.243,2.52),(.61,.11,2.58),ink)
    box((x,1.56,.77),(.795,1.14,1.22),col)
    for k in range(4):
        box((x,.971,.384+.257*k),(.721,.066,.235),ink)
        box((x,.923,.454+.257*k),(.572,.045,.043),steel)
    box((x,1.56,1.4),(.86,1.27,.1),steel)
    rim(x,1.23,3.15,(j+side+1)%4)
    if j%2:
        for i in (-1,1):
            damper(x+i*.207,1.09,1.47,gold if side<0 else coral)
    else:
        for i in range(3):
            tube((x,1.32,1.46+i*.332),(x,1.32,1.779+i*.332),.376,rubber,n=20)
            tube((x,1.32,1.55+i*.332),(x,1.32,1.576+i*.332),.38,steel,n=20)


for wash in (False,True):
    group('Köpük' if wash else 'Piston',(0,0 if wash else 12,0))
    for side in (-1,1):
        for j in range(4):
            start()
            x = side*(7+j*1.8)
            box((x,1.6,.138),(.82,1.24,.17),ink)
            box((x,2.155,2.3),(.61,.13,4.48),ink)
            if wash:
                col = blue if (j<2)==(side<0) else aqua
                if j%2:
                    tank(x,col)
                else:
                    reel(x,col)
            else:
                service(x,j,side)
            finish(('Pompa' if wash else 'Takım')+str(side*(j+1)))
        start()
        if wash:
            x = side*12
            tube((x,-5.16,5.63),(x,-5.16,6.27),.426,aqua,.016,24)
            disk(x,-5.12,5.62,.415,.123,aqua)
            disk(x-.134,-5.25,5.54,.099,.026,white,16)
            for dx,h,r in ((.54,5.99,.143),(.77,5.63,.087),(.87,6.19,.067)):
                disk(x+side*dx,-5.12,h,r,.095,white,16)
        else:
            rim(side*12,-5.03,5.69,1)
        finish('Arma'+str(side))

group('Döner fırça',(0,0,0))
start()
tube((0,0,.128),(0,0,4.19),.121,steel)
tube((0,0,3.34),(0,0,3.85),.254,slate)
tube((0,0,3.83),(0,0,4.28),.353,blue,.25,16)
for j in range(15):
    z = .143+j*.212
    rings = []
    for dz,r in ((0,.60),(.062,.675),(.193,.58)):
        ring = []
        for i in range(36):
            a = i*pi/18+j*.174+dz*.47
            radius = r if i%2 else r*.66
            ring.append(bm.verts.new((radius*cos(a),radius*sin(a),z+dz)))
        rings.append(ring)
    col = (blue,blue,aqua,aqua,white)[j%5]
    bm.faces.new(rings[0][::-1]).material_index = material(col)
    bm.faces.new(rings[-1]).material_index = material(col)
    for a,b in zip(rings,rings[1:]):
        for i in range(len(a)):
            bm.faces.new([a[i-1],a[i],b[i],b[i-1]]).material_index = material(col if i%4 else slate)
finish('Fırça')

# One triangle stream per collection. Axis swap also converts CCW to Unity winding.
with (base/'Assets/Kiyi/Resources/WorkshopProps.bytes').open('wb') as f:
    for collection in groups:
        data = bytearray()
        for obj in collection.objects:
            mesh = obj.data
            mesh.calc_loop_triangles()
            for tri in mesh.loop_triangles:
                assert tri.area > 1e-10
                for index in tri.vertices:
                    x,y,z = mesh.vertices[index].co
                    data.extend(struct.pack('<fff',x,z,y)+bytes.fromhex(colors[tri.material_index]))
        print(collection.name,len(data)//45,'triangles')
        f.write(struct.pack('<i',len(data)//15))
        f.write(data)
bpy.ops.wm.save_as_mainfile(filepath=str(base/'docs/modeller/Kiyi-Servis.blend'),compress=True)
