using UnityEngine;

namespace Kiyi
{
    public sealed partial class KiyiGame
    {
        bool settled;
        public void Launch(bool stake)
        {
            if(race!=null||selected==null||Game.Owned(selected.id)!=selected) return;
            var waiting=selected.buyers.ToArray();
            if(!Game.StartRace(selected.id,stake)) {Notify(Game.message,true);return;}
            if(!Save())
            {
                selected.buyers.AddRange(waiting);
                Game.nextId--;
                Game.raceCar=0;Game.rival=null;Game.wager=false;
                return;
            }
            driving=Actors.Vehicle(selected.id);
            driving.box.enabled=false;
            Actors.Queue(false,selected.id);
            race=new Circuit();
            route=-1;
            speed=steer=0;
            reversingCam=false;
            drivePitch=16;driveYaw=90;
            driving.Transform.SetPositionAndRotation(Circuit.Start+Vector3.up*.009f,Quaternion.Euler(0,90,0));
            var rival=Game.rival;
            rivalView=VehicleArt.Create(city,rival.model,Palette.Hex(Catalog.Colors[rival.color]),rival.tune,rival.id);
            rivalView.SetDirt(rival.dirt*.01f);
            rivalView.transform.SetPositionAndRotation(race.opponent+Vector3.up*.007f,race.rotation);
            pace=Mathf.Clamp(.89f+(8-rival.Sprint)*.035f+(stake?.08f:0),.71f,1.16f);
            effects.SetGates(Circuit.Gates,0);
            prompt=nearbyKeys="";
            countdown=3;
            sound.Play("count");
            Show(Page.Walk);
        }

        void ResetRaceCar()
        {
            if(countdown>0)return;
            var p=race.gate==0?Circuit.Start:Circuit.Gates[race.gate-1];
            var next=Circuit.Gates[race.gate];
            driving.Transform.SetPositionAndRotation(p+Vector3.up*.007f,Quaternion.LookRotation(next-p));
            driveYaw=driving.Transform.eulerAngles.y;
            speed=steer=0;
            reversingCam=false;
        }

        void RaceTick(float dt)
        {
            if(countdown>0)
            {
                int n=Mathf.CeilToInt(countdown);
                countdown=Mathf.Max(0,countdown-dt);
                if(Mathf.CeilToInt(countdown)!=n) sound.Play(countdown==0?"start":"count");
                return;
            }
            int prev=race.gate;
            race.Step(Position,dt,pace);
            if(race.Finished) { FinishRace(race.Won); return; }
            rivalView.transform.SetPositionAndRotation(race.opponent+Vector3.up*.007f,race.rotation);
            rivalView.Drive(race.speed,0,false,Sun.IsNight,dt);
            if(prev!=race.gate)
            {
                effects.SetGates(Circuit.Gates,race.gate);
                sound.Play("click");
            }
        }

        public void FinishRace(bool win)
        {
            if(race==null) return;
            var spot=Position;
            if(!Game.EndRace(win)) return;
            lastResult=Game.message;
            didWin=win;
            if(win){effects.Celebrate(spot);sound.Play("win");}
            else sound.Play("deny");
            effects.SetGates(null,-1);
            Destroy(rivalView.gameObject);
            rivalView=null;
            driving=null;
            race=null;
            speed=steer=0;
            countdown=0;
            foot=TownMap.TravelPoint(TownMap.Race);yaw=0;pitch=1;
            RefreshStock(true);
            settled=Save();
            Show(Page.Result);
        }
    }
}
