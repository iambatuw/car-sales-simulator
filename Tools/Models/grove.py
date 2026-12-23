"""Blender 5: generate isolated, editable Kıyı planting study and export colour meshes.
Set OUTPUT_PATH to Assets/Kiyi/Resources/Grove.bytes, then run in Blender.
"""
import bpy, math, random, struct, pathlib
from math import pi, sin, cos, sqrt
from mathutils import Vector as V
scene=bpy.data.scenes.new("Kıyı • Fidanlık")
bpy.context.window.scene=scene
scene.world=bpy.data.worlds.new("Stüdyo")
scene.world.color=(.15,.21,.30)
scene.display.shading.color_type='MATERIAL'
scene.display.shading.light='STUDIO'
scene.display.shading.show_cavity=False
scene.display.shading.cavity_type='BOTH'
scene.display.shading.show_specular_highlight=False
scene.render.engine='BLENDER_WORKBENCH'
Z=V((0,0,1))
O=V((0,0,0))
tau=pi*2
rng=random.Random()
R=rng.uniform
pick=rng.choice
mats={}
faces=[]
def material(c):
    if c not in mats:
        m=bpy.data.materials.new("Kıyı #"+c)
        m.diffuse_color=tuple((i/255)**2.2 for i in bytes.fromhex(c))+(1,)
        mats[c]=m
    return mats[c]
def vec(a):
    return V((cos(a),sin(a),0))
def tri(a,b,c,t):
    faces.append((a,b,c,t))
def quad(a,b,c,d,t):
    tri(a,b,c,t)
    tri(a,c,d,t)
def beam(a,b,r,s,pal,n=6):
    z=(b-a).normalized()
    x=z.orthogonal().normalized()
    y=z.cross(x)
    def ring(i): return x*cos(i*tau/n)+y*sin(i*tau/n)
    for i in range(n):
        p,q=ring(i),ring(i+1)
        quad(a+p*r,a+q*r,b+q*s,b+p*s,pal[i%len(pal)])
def mass(p,r,h,pal,n=6):
    phase=R(0,6)
    u=[];v=[]
    for i in range(n):
        a=phase+tau*i/n
        u.append(p+vec(a)*r*R(.78,1.02)+Z*h*R(.25,.55))
        v.append(p+vec(a+.38)*r*R(.78,1.02)-Z*h*R(.24,.49))
    for i in range(n):
        tri(u[i-1],u[i],p+Z*h,pick(pal[2:]))
        quad(u[i-1],v[i-1],v[i],u[i],pick(pal[1:]))
        tri(v[i],v[i-1],p-Z*h,pick(pal[:2]))
bark=['593A2B','805335','9A6744','75472B','976346','604330']
green=['14533F','207044','388348','64A743','8DBB53']
olive=['294C35','396E45','53844A','83A843','AFC765']
pink=['73364B','AD3C59','DC4973','F4778D','FFABB2']
def palm(low):
    def stem(t):
        return V((.49*t*t-.10*t,.21*sin(t*4),6*t))
    steps=5 if low else 24
    for j in range(steps):
        t=j/steps
        r=.145+.115*(1-t)**3+.09*t**9
        a,b=stem(t),stem((j+1)/steps)
        beam(a,b,r,r*.96,bark,5 if low else 9)
        if not low: beam(a,a+(b-a)*.24,r*1.10,r*1.02,['C49968','A68257','8E6F4D'],9)
    p=stem(1)
    mass(p-Z*.10,.40,.48,bark)
    if not low:
        for k in range(10):
            a=k*2.4
            mass(p+vec(a)*.36-Z*R(.16,.47),.117,.17,['603920','93571B','B9802D','E79824'],5)
    for k in range(12 if low else 20):
        a=k*2.4
        f=vec(a);side=vec(a+pi/2)
        high=(k%4)/3
        length=R(2.85,3.55)-high*.8
        lift=R(.9,1.25)+high*1.7
        drop=R(2.05,2.78)-high*1.58
        leaf=pick(['0C6940','178752','1E935B','348B43','499942']) if high<.6 else pick(['33994D','57AA48','70B736'])
        def mid(t): return p+f*length*t+Z*(lift*(2*t-t*t)-drop*t*t)+side*.19*sin(t*4)
        for j in range(4 if low else 8):
            l=j/(4 if low else 8); r=(j+1)/(4 if low else 8)
            w=.075 if not low else .39
            quad(mid(l)-side*w*(1-l),mid(r)-side*w*(1-r),mid(r)+side*w*(1-r),mid(l)+side*w*(1-l),'86A435' if not low else leaf)
        n=5 if low else 17
        for j in range(n):
            t=.065+j*.89/n
            reach=(.25+.40*sin(t*pi))*(1-.38*t)
            for sign in (-1,1):
                base=mid(t)
                tip=mid(min(1.04,t+.11))+side*sign*reach*R(.84,1.2)-Z*reach*R(.42,.9)
                end=mid(t+1/n*.91)
                if low: tri(base,tip,end,leaf)
                else:
                    hinge=(base+tip)*.5+Z*.108
                    quad(base,hinge,tip,end,leaf if j%4 else pick(green[1:4]))
def canopy(low,kind):
    cyp=kind==1
    pal=[ '103F38','145438','1F6642','337E46','51934B'] if cyp else olive if kind==0 else pink
    fork=V((.13,.08,2.45))
    beam(O,fork,.28,.164,bark,7)
    if not low:
        for j in range(6):
            beam(O+Z*.69,vec(j*1.05)*.63,.13,.045,bark,5)
    beam(fork,fork+Z*3,.17,.045,bark,5)
    for i in range(10 if cyp else 8):
        a=i*2.4
        v=vec(a)
        if cyp:
            p=Z*(1.75+i*.69)+v*.14
            radius=1.08*(1-i*.062)
        else:
            p=fork+v*R(1.15,1.97)*(1-i*.065)+Z*(1.02+i*.38)
            radius=R(1.12,1.51)
            start=fork+Z*(i*.18)
            elbow=start*.32+p*.68-Z*.32
            beam(start,elbow,.132,.078,bark,5)
            beam(elbow,p,.079,.025,bark,4)
        mass(p,radius,1.45 if cyp else 1.18,pal,4 if low else 8)
        if low: continue
        for k in range(8):
            d=vec(k*2.4+i)
            q=p+d*radius*.79+Z*R(-.67,.85)
            mass(q,radius*R(.32,.56),.69 if not cyp else .88,pal,5)
            for l in range(13):
                vx=vec(l*2.4)
                edge=q+vx*radius*R(.25,.47)+Z*R(-.35,.5)
                for j in range(2):
                    u=vec(l*2.4+j*1.9-.7)
                    tri(edge-u*.12,edge+u*R(.21,.38)+Z*R(-.13,.23),edge+Z*.19,pick(pal[1:]))
def blade(p,v,h,w,pal):
    s=V((-v.y,v.x,0)).normalized()*w
    m=p+v*.47+Z*h*.79
    tip=p+v+Z*h
    tri(p,m-s,tip,pal[1]);tri(p,tip,m+s,pal[2])
    tri(m-s,m+Z*w*.4,tip,pal[0]);tri(m+Z*w*.4,m+s,tip,pal[1])
def plant(low,kind):
    if kind==2:
        for j in range(12 if low else 31):
            a=j*2.4
            blade(O,vec(a)*R(.32,.69),R(.28,1.24),R(.072,.132),pick([green,olive]))
        return
    pal=['F22962','FF5471','EE347A','FFF0D6'] if kind==0 else ['FF8318','FFBA16','F8CE37','FFF1CB']
    for j in range(4 if low else 9):
        p=vec(j*2.4)*R(.05,.27)
        mass(p+Z*.21,.275,.23,green,4 if low else 6)
        if not low:
            for k in range(7):
                blade(p+Z*.18,vec(k*2.4+j)*R(.16,.38),R(.07,.31),.068,green)
    for j in range(8 if low else 27):
        v=vec(j*2.4)
        p=v*R(.06,.42)+Z*R(.32,.62)
        c=pick(pal)
        if low: mass(p,.105,.078,[c]*4,3);continue
        beam(p-Z*.26,p,.009,.006,green,3)
        n=(Z+v*R(.35,2)).normalized()
        u=n.orthogonal().normalized();w=n.cross(u)
        for k in range(6):
            a=k*tau/6
            d=u*cos(a)+w*sin(a)
            s=w*cos(a)-u*sin(a)
            q=p+d*.065+n*.03
            quad(p,q-s*.036,q+d*.042+n*.014,q+s*.036,c)
        mass(p+n*.02,.031,.028,['CF5411','FC8E13','FFBD19','FFDA45'],4)

def show(name,offset):
    mesh=bpy.data.meshes.new(name)
    xyz=[];index={};polys=[]
    for a,b,c,color in faces:
        ids=[]
        for pos in (a,b,c):
            key=tuple(pos)
            if key not in index:
                index[key]=len(xyz);xyz.append(key)
            ids.append(index[key])
        polys.append(ids)
    mesh.from_pydata(xyz,[],polys)
    lookup={}
    for poly,(_,_,_,code) in zip(mesh.polygons,faces):
        if code not in lookup:
            lookup[code]=len(lookup)
            mesh.materials.append(material(code))
        poly.material_index=lookup[code]
        poly.use_smooth=True
    mesh.update()
    obj=bpy.data.objects.new(name,mesh)
    scene.collection.objects.link(obj)
    obj.location=offset
names=['KIYI_Palm','KIYI_Olive','KIYI_Cypress','KIYI_Judas','KIYI_Rose','KIYI_Amber','KIYI_Agave']
positions=[(-7,0,0),(-1,0,0),(3.3,0,0),(8,0,0),(-1,-4,0),(.2,-4,0),(1.6,-4,0)]
with open(OUTPUT_PATH,'wb') as out:
    for i,name in enumerate(names):
        for low in (False,True):
            faces.clear()
            rng.seed(834+i)
            if i==0: palm(low)
            elif i<4: canopy(low,i-1)
            else: plant(low,i-4)
            faces[:]=[(a,b,c,t) for a,b,c,t in faces if (b-a).cross(c-a).length_squared>1e-12]
            print(name,low,len(faces))
            if not low: show(name,positions[i])
            out.write(struct.pack('<i',len(faces)*3))
            for a,b,c,t in faces:
                for p in (a,c,b):
                    out.write(struct.pack('<fff',p.x,p.z,p.y)+bytes.fromhex(t))
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        space=area.spaces.active
        space.shading.type='SOLID'
        space.shading.color_type='MATERIAL'
        space.shading.show_cavity=False
        space.region_3d.view_location=V((0,0,4))
        space.region_3d.view_rotation=V((0,1,-.22)).to_track_quat('-Z','Y')
        space.region_3d.view_distance=19
