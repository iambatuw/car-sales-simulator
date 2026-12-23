using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Kiyi
{
    // Keep the draft separate from the transaction price. Partial input can fall
    // below the listing minimum, and must never silently turn into a different bid.
    [DefaultExecutionOrder(-100)] // Process deletion before EventSystem's submit.
    public sealed class PriceEntry : MonoBehaviour
    {
        Keyboard keyboard;
        Button field;
        string digits="";
        bool replace=true;
        public Action<long?> Changed;

        void OnEnable()
        {
            field=GetComponent<Button>();
            Watch(Keyboard.current);
        }

        void OnDisable()=>Watch(null);

        void Watch(Keyboard device)
        {
            if(keyboard==device) return;
            if(keyboard!=null) keyboard.onTextInput-=Type;
            keyboard=device;
            if(keyboard!=null) keyboard.onTextInput+=Type;
        }

        public void Set(int value)
        {
            digits=value.ToString();
            replace=true;
            Changed(value);
        }

        public void SelectAmount()=>replace=true;

        void Type(char key)
        {
            if(key<'0'||key>'9') return;
            if(replace || digits=="0") digits="";
            // An extra digit must invalidate even a valid ten-digit offer.
            if(digits.Length<11) Edit(digits+key);
        }

        void Edit(string value)
        {
            // The UI input module routes Enter to this harmless field button,
            // even if a transaction button had focus before typing started.
            field.Select();
            digits=value;
            replace=false;
            Changed(digits.Length==0?(long?)null:long.Parse(digits));
        }

        void Update()
        {
            Watch(Keyboard.current);
            if(keyboard==null) return;
            if(keyboard.deleteKey.wasPressedThisFrame) Edit("");
            else if(keyboard.backspaceKey.wasPressedThisFrame && digits.Length>0)
                Edit(digits.Substring(0,digits.Length-1));
            else if(keyboard.ctrlKey.isPressed && keyboard.aKey.wasPressedThisFrame)
            {
                field.Select();
                SelectAmount();
            }
        }
    }
}
