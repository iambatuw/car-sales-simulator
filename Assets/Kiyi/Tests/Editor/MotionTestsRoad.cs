using NUnit.Framework;
using UnityEngine;

namespace Kiyi.Tests
{
    public class MotionTests
    {
        [Test] public void OuterLaneAllowsTurnsButStopsAtTheVisibleQuay()
        {
            var half=new Vector3(1,0,2.5f);
            for(int a=0;a<360;a+=15)
                Assert.IsTrue(CarMotion.InsideTown(new Vector3(-214,0,214),half,Quaternion.Euler(0,a,0)));
            Assert.IsFalse(CarMotion.InsideTown(new Vector3(0,0,-217),half,Quaternion.identity));
            Assert.IsTrue(CarMotion.InsideTown(new Vector3(0,0,-217),half,Quaternion.Euler(0,90,0)));
            Assert.IsFalse(CarMotion.InsideTown(new Vector3(219,0,0),half,Quaternion.Euler(0,90,0)));
        }

        [Test] public void SteeringNeedsMotionAndReversesWithDirection()
        {
            Assert.That(CarMotion.Turn(0,1,false,1),Is.Zero);
            Assert.That(CarMotion.Turn(7,1,false,.2f),Is.GreaterThan(0));
            Assert.That(CarMotion.Turn(-7,1,false,.2f),Is.LessThan(0));
        }

        [Test] public void DriveCanStopAndReverseWithoutSpeedSpikes()
        {
            var car=Business.Showcase().cars[0];
            float v=0;
            for(int i=0;i<120;i++) v=CarMotion.Accelerate(car,v,1,false,1/60f);
            Assert.That(v,Is.InRange(4f,14f));
            for(int i=0;i<120;i++) v=CarMotion.Accelerate(car,v,-1,false,1/60f);
            Assert.That(v,Is.LessThan(0));
            for(int i=0;i<60;i++) v=CarMotion.Accelerate(car,v,1,true,1/60f);
            Assert.That(v,Is.EqualTo(0));
        }

        [Test] public void ExitSearchChecksBothSidesOfCarAndKeepsInsideTown()
        {
            var wall=new GameObject("Geçiş engeli");
            try
            {
                wall.transform.position=new Vector3(-1.6f,1,0);
                wall.AddComponent<BoxCollider>().size=new Vector3(1,2,8);
                Physics.SyncTransforms();
                var exit=CarMotion.SafeExit(Vector3.zero,Quaternion.identity,2,4);
                Assert.That(exit.x,Is.GreaterThan(1f));
                var edge=CarMotion.SafeExit(new Vector3(213,0,0),Quaternion.identity,2,4);
                Assert.That(Mathf.Abs(edge.x),Is.LessThan(215f));
            }
            finally { Object.DestroyImmediate(wall); }
        }

        [Test] public void RaceOnlyCountsOrderedGatesAndOnlyOneLap()
        {
            var run=new Circuit();
            Assert.That(run.Finished,Is.False);
            run.Step(Circuit.Gates[3],.05f,1);
            Assert.That(run.gate,Is.Zero);
            foreach(var p in Circuit.Gates) run.Step(p,.1f,1);
            Assert.That(run.Finished,Is.True);
            Assert.That(run.Won,Is.True);
            int end=run.gate;
            run.Step(Circuit.Gates[0],100,1);
            Assert.That(run.gate,Is.EqualTo(end));
            Assert.That(run.Won,Is.True);
        }

        [Test] public void OpponentEventuallyWinsAgainstStationaryCar()
        {
            var run=new Circuit();
            for(int i=0;i<1800;i++)run.Step(Circuit.Start,.1f,1);
            Assert.That(run.Finished,Is.True);
            Assert.That(run.Won,Is.False);
        }
    }
}
