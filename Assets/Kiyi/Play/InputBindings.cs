using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Kiyi
{
    public sealed class InputBindings : IDisposable
    {
        public Vector2 move, look, gamepadLook;
        public bool sprint, brake;
        public int wheel;
        public enum Button { Use, Car, Photo, Map, Help, Reset, Back, Horn, Snap, Tab, Next, Prev, Flip, Torch, Dash }
        readonly bool[] presses = new bool[Enum.GetValues(typeof(Button)).Length];
        readonly List<Action> unbind=new List<Action>();
        readonly InputActionMap extra;
        public InputBindings()
        {
            var map=InputSystem.actions.FindActionMap("Player",true);
            extra=new InputActionMap("Kıyı");
            void Watch(InputAction action,Action<InputAction.CallbackContext> handler)
            {
                action.performed+=handler;
                action.canceled+=handler;
                unbind.Add(()=>{action.performed-=handler;action.canceled-=handler;});
            }

            Watch(map["Move"],c=>move=c.ReadValue<Vector2>());
            Watch(map["Look"],c=>
            {
                if(c.control.device is Gamepad) gamepadLook=c.ReadValue<Vector2>();
                else look=c.ReadValue<Vector2>();
            });
            Watch(map["Sprint"],c=>sprint=c.ReadValueAsButton());
            Watch(map["Jump"],c=>brake=c.ReadValueAsButton());
            void Press(Button id,string key,string pad=null)
            {
                var a=extra.AddAction(id.ToString(),InputActionType.Button,binding:key);
                if(id==Button.Back) a.AddBinding("<Mouse>/rightButton");
                if(pad!=null) a.AddBinding("<Gamepad>/"+pad);
                a.performed+=_=>presses[(int)id]=true;
            }
            Press(Button.Use,"<Keyboard>/e","buttonNorth");
            Press(Button.Car,"<Keyboard>/f","buttonWest");
            Press(Button.Photo,"<Keyboard>/p","dpad/up");
            Press(Button.Map,"<Keyboard>/m","select");
            Press(Button.Help,"<Keyboard>/h","dpad/down");
            Press(Button.Reset,"<Keyboard>/r","rightStickPress");
            Press(Button.Back,"<Keyboard>/escape","start");
            Press(Button.Horn,"<Keyboard>/b","leftStickPress");
            Press(Button.Snap,"<Mouse>/leftButton","buttonSouth");
            Press(Button.Tab,"<Keyboard>/tab","leftShoulder");
            Press(Button.Prev,"<Keyboard>/q","dpad/left");
            Press(Button.Next,"<Keyboard>/t","dpad/right");
            Press(Button.Flip,"<Keyboard>/c","rightShoulder");
            Press(Button.Torch,"<Keyboard>/l");
            Press(Button.Dash,"<Keyboard>/enter","buttonSouth");
            var zoom=extra.AddAction("Zoom",InputActionType.Value,binding:"<Mouse>/scroll/y");
            zoom.performed+=c=>wheel=Math.Sign(c.ReadValue<float>());
            map.Enable();
            extra.Enable();
        }
        public bool Hit(Button b) => presses[(int)b];
        public void FrameEnd()
        {
            Array.Clear(presses,0,presses.Length);
            look=Vector2.zero;
            wheel=0;
        }
        public void Dispose()
        {
            foreach(var remove in unbind) remove();
            extra.Disable();
            extra.Dispose();
        }
    }
}
