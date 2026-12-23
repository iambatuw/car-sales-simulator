using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Kiyi
{
    // The catalogue renders the same model and paint as the world. Player photos instead use the exact current lens.
    public sealed class Album
    {
        readonly Camera view, studio;
        readonly GameStore store;
        readonly Dictionary<string,Texture2D> images=new();
        readonly Transform mount;
        readonly Material floor;
        public Album(Camera view,GameStore store,Transform root)
        {
            this.view=view;
            this.store=store;
            studio=new GameObject("İlan kamerası").AddComponent<Camera>();
            studio.transform.SetParent(root,false);
            studio.enabled=false;
            studio.GetUniversalAdditionalCameraData().renderPostProcessing=true;
            studio.nearClipPlane=.065f;
            studio.farClipPlane=900;
            mount=new GameObject("Fotoğraf platformu").transform;
            mount.SetParent(root,false);
            mount.position=new Vector3(0,1200,0);
            var plinth=GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(plinth.GetComponent<Collider>());
            plinth.transform.SetParent(mount,false);
            plinth.transform.localPosition=new Vector3(0,-.1f,0);
            plinth.transform.localScale=new Vector3(36,.2f,28);
            floor=new Material(Resources.Load<Shader>("KiyiColor"));
            floor.SetColor("_BaseColor",Palette.Hex("445E73"));
            plinth.GetComponent<MeshRenderer>().sharedMaterial=floor;
        }

        public void Trim() { if(images.Count>=60) Clear(); }

        public void Clear()
        {
            foreach(var v in images.Values) Object.Destroy(v);
            images.Clear();
        }

        Texture2D Render(int w,int h)
        {
            var tex=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32);
            var original=RenderTexture.active;
            studio.targetTexture=tex;
            studio.aspect=(float)w/h;
            try
            {
                studio.Render();
                RenderTexture.active=tex;
                var t=new Texture2D(w,h,TextureFormat.RGB24,false);
                t.ReadPixels(new Rect(0,0,w,h),0,0);
                t.Apply(false);
                return t;
            }
            finally
            {
                studio.targetTexture=null;
                RenderTexture.active=original;
                RenderTexture.ReleaseTemporary(tex);
            }
        }

        public Texture Picture(Car c)
        {
            if(c.photo>0)
            {
                string path=store.PhotoPath(c);
                if(images.TryGetValue(path,out var actual))return actual;
                if(File.Exists(path))
                {
                    var tex=new Texture2D(2,2,TextureFormat.RGB24,false);
                    try
                    {
                        if(tex.LoadImage(File.ReadAllBytes(path),true)) {images[path]=tex;return tex;}
                    }
                    catch(IOException) { }
                    Object.Destroy(tex);
                }
                c.photo=0;c.listed=false;
            }
            return Catalogue(c,c.color);
        }

        public Texture Catalogue(Car c,int tint)
        {
            string key=$"{c.id}-{c.model}-{tint}-{c.tune}-{c.dirt/20}";
            if(images.TryGetValue(key,out var found)) return found;
            var model=VehicleArt.Create(mount,c.model,Palette.Hex(Catalog.Colors[tint]),c.tune,c.id);
            model.SetDirt(c.dirt/100f);
            studio.clearFlags=CameraClearFlags.SolidColor;
            studio.backgroundColor=Palette.Hex("60778B");
            studio.fieldOfView=27;
            var target=mount.position+Vector3.up*(model.Height*.44f);
            studio.transform.position=target+new Vector3(1.12f,.48f,1.04f)*model.Length*.86f;
            studio.transform.LookAt(target);
            try
            {
                var t=Render(640,360);
                t.Apply(false,true);
                images.Add(key,t);
                return t;
            }
            finally
            {
                model.gameObject.SetActive(false);
                Object.Destroy(model.gameObject);
            }
        }

        public bool Capture(Car car)
        {
            studio.clearFlags=CameraClearFlags.Skybox;
            studio.transform.SetPositionAndRotation(view.transform.position,view.transform.rotation);
            studio.fieldOfView=view.fieldOfView;
            var image=Render(1280,720);
            try { return store.SetPhoto(car,image.EncodeToJPG(91)); }
            finally { Object.Destroy(image); }
        }
    }

    public sealed partial class KiyiGame
    {
        float orbit, elevation, zoom;
        DisplayCar photoSubject;
        Texture Picture(Car c)=>album.Picture(c);
        Texture RenderCar(Car c,int paintId)=>album.Catalogue(c,paintId);

        public void StartPhoto(int id)
        {
            if(race!=null||Game.Owned(id)==null)return;
            photoSubject=Actors.Vehicle(id);
            selected=photoSubject.car;
            orbit=photoSubject.Transform.eulerAngles.y+34;
            elevation=12;zoom=39;speed=0;
            PosePhoto();
            Show(Page.Photo);
        }
        void PosePhoto()
        {
            var t=photoSubject.Transform;
            var target=t.position+Vector3.up*(photoSubject.model.Height*.53f);
            var dir=Quaternion.Euler(-elevation,orbit,0)*Vector3.forward;
            float dist=photoSubject.model.Length*1.34f;
            if(Physics.SphereCast(target,.13f,dir,out var hit,dist,WorldMask,QueryTriggerInteraction.Ignore))
                dist=Mathf.Max(photoSubject.model.Length*.66f,hit.distance-.22f);
            View.transform.position=target+dir*dist;
            View.transform.LookAt(target);
            View.fieldOfView=zoom;
        }
        void PhotoControl(float dt)
        {
            var look=Look(dt);
            orbit+=look.x+keys.move.x*dt*65;
            elevation=Mathf.Clamp(elevation+look.y+keys.move.y*dt*35,1.2f,58);
            zoom=Mathf.Clamp(zoom-keys.wheel*3,21,65);
            if(keys.Hit(InputBindings.Button.Flip))orbit+=90;
            PosePhoto();
            if(ignoreLook<=0 && (keys.Hit(InputBindings.Button.Snap)||keys.Hit(InputBindings.Button.Dash)||keys.Hit(InputBindings.Button.Photo)))
            {
                bool ok=album.Capture(selected);
                if(ok)
                {
                    sound.Play("photo");
                    bool saved=Save();
                    Show(Page.Walk);
                    if(saved) Notify("Fotoğraf kaydedildi. Ofis bilgisayarında Stok bölümünü aç.");
                }
                else Notify("Fotoğraf kaydedilemedi. "+store.Error,true);
            }
        }
        void PhotoFrame()
        {
            float w=Mathf.Min(ui.W,ui.H*16/9),h=Mathf.Min(ui.H,ui.W*9/16);
            float x=(ui.W-w)*.5f,y=(ui.H-h)*.5f;
            ui.Fill(layer,0,0,x,ui.H,Palette.Night,.92f);
            ui.Fill(layer,ui.W-x,0,x,ui.H,Palette.Night,.92f);
            ui.Fill(layer,0,0,ui.W,y,Palette.Night,.92f);
            ui.Fill(layer,0,ui.H-y,ui.W,y,Palette.Night,.92f);
            for(int j=1;j<3;j++)
            {
                ui.Fill(layer,x+w*j/3,y,1,h,Palette.White,.25f);
                ui.Fill(layer,x,y+h*j/3,w,1,Palette.White,.25f);
            }
            ui.Fill(layer,x+32,y+28,320,52,Palette.Ink,.94f,7);
            ui.Icon(layer,Symbol.Lens,x+48,y+41,26,Palette.Aqua);
            ui.Txt(layer,"KADRAJ   /   "+selected.Name,x+86,y+28,245,52,20,Palette.White,TypeFace.Bold);
            var bar=ui.Fill(layer,ui.W*.5f-422,y+h-83,844,55,Palette.Ink,.94f,7).transform;
            ui.Txt(bar,"Fare / WASD   Döndür      •      Tekerlek   Yakınlaş      •      Sol tık   Çek      •      Esc   Geri",12,0,820,55,20,Palette.White,TypeFace.Bold,TextAnchor.MiddleCenter);
        }
    }
}
