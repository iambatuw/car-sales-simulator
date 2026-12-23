"""Blender 5: generate isolated, editable Kıyı planting study and export colour meshes.
Set OUTPUT_PATH to Assets/Kiyi/Resources/Grove.bytes, then run in Blender.
"""
import bpy, random, struct
from math import pi, sin, cos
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
# A continuous fluted trunk, with shared rings through each change of direction.
wood=['574439','735A44','857059','6E5641','594637','89735C','6B5340']
sage=['28462F','395E36','53773C','638742','78994B','8EAA58','9CB36A','AFC683']
spruce=['0C342B','114734','145338','23643E','33744A','468953','629D59','83AC58']
bloom=['8C3051','AF385E','CC4672','DD5681','EC6896','F380A2','FE9CBA','FFBACA']
def stem(nodes,radii,n):
    previous=None
    for j,(center,radius) in enumerate(zip(nodes,radii)):
        axis=(nodes[min(j+1,len(nodes)-1)]-nodes[max(0,j-1)]).normalized()
        x=axis.orthogonal().normalized() if not j else axis.cross(x.cross(axis)).normalized()
        y=axis.cross(x)
        ring=[]
        for k in range(n):
            a=tau*k/n+.14*j
            ring.append(center+(x*cos(a)+y*sin(a))*radius*(1+.13*sin(k*4.4+j*.4)))
        if previous:
            for k in range(n):
                quad(previous[k-1],previous[k],ring[k],ring[k-1],wood[k%7])
        previous=ring

def foil(p,d,width,col,style):
    # Folded blade, midrib, curved margins and tapered tip.
    tangent=d.normalized()
    s=tangent.cross(Z).normalized()
    n=s.cross(tangent)
    roll=R(-1.08,1.08)
    side=(s*cos(roll)+n*sin(roll))*width
    up=(n*cos(roll)-s*sin(roll))*width
    a=p+d*.32+up*.38
    b=p+d*.69+up*.31
    end=p+d
    for sign in (1,-1):
        first=len(faces)
        edge=side*sign
        if style==2:
            l=a+edge*.78-d*.26
            m=a+edge+up*.16
            r=b+edge*.59
            tri(p,l,a,col)
            quad(a,l,m,b,col)
            tri(b,m,r,col)
        else:
            l=a+edge*.87
            r=b+edge*.78
            tri(p,l,a,col)
            quad(a,l,r,b,col)
        tri(b,r,end,col)
        if sign<0:
            faces[first:]=[(a,c,b,t) for a,b,c,t in faces[first:]]

def cluster(p,v,kind,lod,seed):
    rng.seed(seed)
    pink=kind==2
    conifer=kind==1
    pal=spruce if conifer else sage
    brightness=R(-.9,.8)+min(1,p.z/5-.4)
    count=(15,9,4)[lod]
    for k in range(count):
        t=(k+.25)/count
        base=p+v*t
        side=vec(k*2.4+seed)
        shade=max(0,min(7,int(2+t*3+brightness+R(-1.8,1.8))))
        col=pal[shade]
        if pink and seed%4!=0: col=bloom[shade]
        if conifer:
            d=(side*.42+Z*R(.74,1.25)+v*.44)*R(.19,.36)
            w=(.043,.095,.16)[lod]
        elif pink:
            d=(side+Z*R(-.68,.9)+v*.6)*R(.16,.29)
            w=(.09,.119,.208)[lod]
        else:
            d=(side+Z*R(-.59,.87)+v*.55)*R(.25,.405)
            w=(.047,.094,.18)[lod]
        if lod:
            s=d.normalized().cross(Z).normalized()*w
            s+=Z*R(-w,w)
            mid=base+d*.43
            quad(base,mid-s,base+d*1.26,mid+s,col)
        elif conifer:
            s=d.normalized().cross(Z).normalized()*w
            spine=base+d*.51
            quad(base,spine-s*.4,base+d,spine+s*.4,col)
            for j in (-1,1):
                for step in range(3):
                    q=base+d*(.065+step*.18)
                    tip=q+d*(.43-step*.04)+s*j*(1.35-step*.24)
                    tri(q,tip,q+d*.25,col if step<2 else spruce[min(7,shade+1)])
        elif pink and col in bloom:
            # Five cupped petals on short stalks.
            w*=.69
            center=base+d*.22
            u=d.normalized().cross(Z).normalized()
            y=d.normalized().cross(u)
            for j in range(5):
                a=j*tau/5
                e=(u*cos(a)+y*sin(a))*w
                r=(y*cos(a)-u*sin(a))*w*.56
                m=center+e*.78
                hue=bloom[min(7,shade+j%2)]
                tip=center+e+d*.115
                tri(base,m-r,m+r,hue)
                quad(m-r,tip-r*.64,tip+r*.64,m+r,hue)
                tri(base,base+e*.24+d*.085,base+r*.35+d*.08,'FFDC86')
        else: foil(base,d,w,col,kind)

def canopy(lod,kind):
    cyp=kind==1
    trunk=[O,Z*.34+vec(.8)*.06,Z*1.24+vec(.5)*.17,Z*1.99+vec(1.9)*.14,Z*2.49+vec(3)*.18]
    if cyp: trunk=[Z*z+vec(z)*.046 for z in (0,.34,1.3,3.6,6.6,9)]
    if kind==2:
        trunk=[O,Z*.32-vec(.3)*.05,Z*1.13-vec(.7)*.16,Z*1.74-vec(.3)*.08,Z*2.25+vec(.2)*.12]
    stem(trunk,[.34,.22,.164,.11,.065,.01] if cyp else [.46,.292,.238,.214,.175],(16,9,6)[lod])
    if not lod:
        for i in range(8):
            v=vec(i*2.4)
            stem([trunk[1]+Z*.22+v*.135,v*.29+Z*.114,v*R(.44,.74)-Z*.018],[.104,.112,.013],6)
    # Plan all scaffolds before the foliage pass so every LOD has the same crown.
    rng.seed(351+kind*70)
    sprays=[]
    for i in range(66 if cyp else 10):
        a=i*2.4+R(-.25,.25)
        f=vec(a)
        if cyp:
            t=i/66
            p=Z*(1.08+t*6.27)
            elbow=p+f*(1-t**2*.96)*R(.48,.68)+Z*.32
            tip=elbow+Z*R(.55,1.12)*(1-t*.53)+f*.094
            stem([p,elbow,tip],[.052,.024,.006],3)
        else:
            p=trunk[3 if i<4 else 4]
            tip=p+f*(2.04-i*.127)*R(.8,1.21)+Z*(.85+i*.338)
            if kind==2: tip=p+f*(1.94-i*.08)*R(.88,1.24)+Z*(1.03+i*.287)
            elbow=p.lerp(tip,.48)+vec(a+1.57)*R(-.38,.38)-Z*.18
            stem([p,p.lerp(elbow,.67),elbow.lerp(tip,.12),elbow.lerp(tip,.46),tip],[.117,.091,.074,.05,.02],(8,5,3)[lod])
        for j in range(5 if cyp else 8):
            v=vec(a+2.4*j)
            start=elbow.lerp(tip,j/8)
            if cyp:
                start=p.lerp(elbow,.58+j*.101)
                end=start+v*R(.13,.33)*(1-t**4)+Z*R(.26,.71)
            else:
                end=start+v*R(.43,.97)+Z*R(-.21,.82)
            if lod<2: beam(start,end,.022 if cyp else .043,.008,wood,3)
            for k in range(2 if cyp else 7):
                u=vec(k*2.4+j)
                root=start.lerp(end,.42+.58*k/(1 if cyp else 6))
                axis=u*R(.13,.29)*(1-t**4)+Z*R(.39,.76) if cyp else u*R(.34,.6)+Z*R(-.13,.6)
                sprays.append((root,axis))
    for seed,(root,axis) in enumerate(sprays):
        if lod==2 and seed%2: continue
        if lod==0: beam(root,root+axis,.009,.002,wood,3)
        cluster(root,axis,kind,lod,seed+kind*1300)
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
names=['Kiyi_Palm','Kiyi_Olive','Kiyi_Cypress','Kiyi_Judas','Kiyi_Rose','Kiyi_Amber','Kiyi_Agave']
positions=[(-8,0,0),(-1,0,0),(3.3,0,0),(8,0,0),(.3,-4,0),(1.36,-4,0),(2.4,-4,0)]
with open(OUTPUT_PATH,'wb') as out:
    for i,name in enumerate(names):
        for low in range(3 if 1<=i<=3 else 2):
            faces.clear()
            rng.seed(834+i)
            if i==0: palm(low)
            elif i<4: canopy(low,i-1)
            else: plant(low,i-4)
            faces[:]=[(a,b,c,t) for a,b,c,t in faces if (b-a).cross(c-a).length_squared>1e-12]
            print(name,low,len(faces))
            if not low: show(name,positions[i])
            vertices={}
            indices=[]
            for a,b,c,t in faces:
                for p in (a,c,b):
                    key=(p.x,p.z,p.y,t)
                    indices.append(vertices.setdefault(key,len(vertices)))
            out.write(struct.pack('<ii',len(vertices),len(indices)))
            for x,y,z,t in vertices:
                out.write(struct.pack('<fff',x,y,z)+bytes.fromhex(t))
            out.write(struct.pack('<%dI'%len(indices),*indices))
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        space=area.spaces.active
        space.shading.type='SOLID'
        space.shading.color_type='MATERIAL'
        space.shading.show_cavity=False
        space.shading.show_specular_highlight=False
        space.overlay.show_overlays=False
        space.region_3d.view_location=V((0,0,4))
        space.region_3d.view_rotation=V((0,1,-.22)).to_track_quat('-Z','Y')
        space.region_3d.view_distance=19
