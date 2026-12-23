using UnityEngine;
using static Kiyi.Palette;

namespace Kiyi
{
    public sealed partial class KiyiGame
    {
        DisplayCar delivery;
        float deliveryTime;
        RectTransform deliveryCard;
        void FirstDelivery(Car car)
        {
            delivery=Actors.Vehicle(car.id);
            if(delivery==null)return;
            deliveryTime=0;
            delivery.box.enabled=false;
            Show(Page.Delivery);
            sound.Play("start");
            Deliver(0);
        }

        void DeliveryPanel(RectTransform p)
        {
            ui.Fade(layer,0,ui.H-272,ui.W,272,Night,0,Night,.95f,true).transform.SetAsFirstSibling();
            deliveryCard=ui.Group(p,65,616,680,152,"İlk teslimat");
            ui.Fill(deliveryCard,-21,-7,440,166,Night,.88f,14);
            ui.Brand(deliveryCard,0,10,24);
            ui.Txt(deliveryCard,"İLK TESLİMAT",44,6,434,32,19,Aqua,TypeFace.Bold);
            ui.Txt(deliveryCard,delivery.car.Name,0,34,404,77,64,White,TypeFace.Sport);
            ui.Txt(deliveryCard,delivery.car.year+"    /    "+delivery.car.Spec.type+"    /    "+Business.Money(delivery.car.cost),0,111,404,33,22,White,TypeFace.Bold);
            ui.Btn(p,"Atla  •  Esc",1180,690,190,53,FinishDelivery,Ink,White,Symbol.Arrow);
        }

        void Deliver(float dt)
        {
            deliveryTime+=dt;
            if(deliveryTime>=3.9f || keys.Hit(InputBindings.Button.Dash)) { FinishDelivery(); return; }
            float u=Mathf.Clamp01(deliveryTime/2.7f);
            float t=Mathf.SmoothStep(0,1,deliveryTime/3.9f);
            var v=delivery;
            v.Transform.position=v.bay+v.Transform.forward*(4.6f*(1-u)*(1-u));
            v.model.Drive(-3.41f*(1-u),0,u>.7f,Sun.IsNight||u<.28f,dt);
            var aim=v.Transform.position+Vector3.up*v.model.Height*.52f;
            float a=Mathf.Lerp(-.82f,.05f,t);
            var offset=new Vector3(Mathf.Sin(a),.22f+t*.13f,-Mathf.Cos(a));
            View.transform.position=aim+offset*(v.model.Length*1.45f);
            View.transform.LookAt(aim+Vector3.up*.06f);
            View.fieldOfView=40-5*t;
            Kit.Move(deliveryCard,65,616+238*(1-Mathf.SmoothStep(0,1,deliveryTime/.45f)));
        }

        void FinishDelivery()
        {
            if(delivery==null)return;
            delivery.Park();
            delivery=null;
            Physics.SyncTransforms();
            Show(Page.Walk);
            Notify("İlk aracın galeride. Yanına gidip P ile bir fotoğraf çek.");
        }
    }
}
