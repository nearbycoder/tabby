using System;
using System.Collections.Generic;
using UnityEngine;

namespace NightShift
{
    public sealed class Controls
    {
        struct Target
        {
            public string key;
            public Rect bounds;
        }
        readonly List<Target> targets=new List<Target>(40);
        int finger=-1;
        float repeat;
        V lastMove,mousePrev;
        bool pointerHeld,ignoreHold,mouseMoved;
        public int[] Map=Profile.DefaultButtons();
        public int Binding=-1;
        public string PounceHint => Map[0]==0?"A":"J"+Map[0];
        public bool joystick, TouchMode, PointerMode, Confirm, Back, Pause, Reroll, Jump, LeftPage, RightPage;
        public string Focus, Click;
        public V Mouse,Move,StickOrigin,Stick;
        public float DashX,DashY,PauseX,PauseY;
        public bool Dragging => finger!=-1;

        static bool Key(KeyCode key)=>Input.GetKeyDown(key);
        static bool Held(KeyCode key)=>Input.GetKey(key);
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        static extern int NightButtons();
#endif
        int buttons=-1,pressed=0;
        static KeyCode PadKey(int key)=>(KeyCode)((int)KeyCode.JoystickButton0+key);
        bool Pressed(int code)=>buttons<0?Key(PadKey(code)):(pressed & (1<<code))!=0;
        bool Pad(int action)=>Binding<0 && Pressed(Map[action]);
        bool Arrows(int code)=>Binding<0 && Array.IndexOf(Map,code)<0 &&
            (buttons<0?Held(PadKey(code)):(buttons & (1<<code))!=0);
        public bool CaptureButton()
        {
            if(Binding<0)return false;
            for(int i=0;i<20;i++)
            {
                if(!Pressed(i))continue;
                int used=Array.IndexOf(Map,i);
                if(used>=0)Map[used]=Map[Binding];
                Map[Binding]=i;Binding=-1;
                joystick=true;PointerMode=TouchMode=false;
                return true;
            }
            return false;
        }
        public void Reset(string focus)
        {
            Focus=focus;
            ignoreHold=true;finger=-1;pointerHeld=false;
            lastMove=new V(); repeat=0;
            targets.Clear();
        }
        public void Read(Ink d,bool hunting,V hero)
        {
            Click=null;
#if UNITY_WEBGL && !UNITY_EDITOR
            // Preserve the browser's standard button order. The legacy Unity
            // input layer reorders Start and the bumpers on some platforms.
            int previous=Math.Max(0,buttons);
            buttons=NightButtons();
            pressed=buttons&~previous;
#endif
            float scale=d.Scale;
            DashX=d.R-44; DashY=d.B-43;
            PauseX=d.R-24; PauseY=d.T+20;
            Mouse=new V(Input.mousePosition.x/scale,d.H-Input.mousePosition.y/scale);
            mouseMoved=(Mouse-mousePrev).Sq>1;
            mousePrev=Mouse;
            bool click=Input.GetMouseButtonDown(0), held=Input.GetMouseButton(0);
            bool padA=Pad(0),padB=Pad(1);
            Confirm=Key(KeyCode.Return)||Key(KeyCode.KeypadEnter)||Key(KeyCode.Space)||padA;
            Back=Key(KeyCode.Escape)||Key(KeyCode.Backspace)||padB;
            Pause=Key(KeyCode.P)||Key(KeyCode.Escape)||Pad(3);
#if !UNITY_WEBGL
            // Some desktop drivers report Start as 7 instead of the web standard 9.
            Pause|=Map[3]==9 && Array.IndexOf(Map,7)<0 && Binding<0 && Key(KeyCode.JoystickButton7);
#endif
            Reroll=Key(KeyCode.R)||Pad(2);
            LeftPage=Key(KeyCode.Q)||Pad(4);
            RightPage=Key(KeyCode.E)||Pad(5);
            Jump=Key(KeyCode.Space)||Key(KeyCode.LeftShift)||Key(KeyCode.RightShift)||padA||Input.GetMouseButtonDown(1);
            float horizontal=Input.GetAxisRaw("Horizontal"), vertical=-Input.GetAxisRaw("Vertical");
            if (Arrows(14))horizontal=-1;
            if (Arrows(15))horizontal=1;
            if (Arrows(12))vertical=-1;
            if (Arrows(13))vertical=1;
            var axes=new V(horizontal,vertical);
            if(axes.Sq<.035f)axes=new V();
            bool keys=Held(KeyCode.A)||Held(KeyCode.S)||Held(KeyCode.W)||Held(KeyCode.D)
                ||Held(KeyCode.LeftArrow)||Held(KeyCode.RightArrow)||Held(KeyCode.UpArrow)||Held(KeyCode.DownArrow);
            if (padA||padB||axes.Sq>.05f||Confirm||LeftPage||RightPage||Reroll)
            {
                joystick=padA||padB||(!keys && axes.Sq>.05f);
                PointerMode=false;TouchMode=false;
            }

            if(ignoreHold && !held && Input.touchCount==0)ignoreHold=false;
            if (click || mouseMoved && !TouchMode) { PointerMode=true; joystick=false; }
            Move=axes;
            bool touched=false;
            if(Input.touchCount>0)
            {
                TouchMode=true;PointerMode=true;joystick=false;click=false;held=false;
                for(int i=0;i<Input.touchCount;i++)
                {
                    Touch t=Input.GetTouch(i);
                    V p=new V(t.position.x/scale,d.H-t.position.y/scale);
                    if(t.phase==TouchPhase.Began)
                    {
                        touched=true; Mouse=p;
                        if(!hunting)click=true;
                        else if(p.Near(new V(PauseX,PauseY),23))Pause=true;
                        else if(p.Near(new V(DashX,DashY),38))Jump=true;
                        else if(finger<0)
                        {
                            finger=t.fingerId;StickOrigin=p;Stick=p;
                        }
                    }
                    if(finger!=t.fingerId)continue;
                    if(t.phase==TouchPhase.Canceled||t.phase==TouchPhase.Ended)
                    {
                        finger=-1;Move=new V();continue;
                    }
                    V delta=p-StickOrigin;
                    if(delta.Sq>36*36)StickOrigin=p-delta.Unit*36;
                    Move=(p-StickOrigin)*(1/26f);
                    if(Move.Sq<.04f)Move=new V();
                    Stick=StickOrigin+(Move.Sq>1?Move.Unit:Move)*25;
                }
            }
            else finger=-1;

            if(hunting)
            {
                if(click && !touched)
                {
                    TouchMode=false;ignoreHold=false;
                    if(Mouse.Near(new V(PauseX,PauseY),22))Pause=true;
                    else if(Mouse.Near(new V(DashX,DashY),33))Jump=true;
                    else pointerHeld=true;
                }
                if(!held)pointerHeld=false;
                if((pointerHeld || Input.GetMouseButtonDown(1)) && !ignoreHold)
                {
                    var offset=Mouse-hero;
                    Move=offset.Sq<36?new V():offset.Unit;
                }
            }
            else
            {
                if(axes.Sq>.35f)
                {
                    var dir=Math.Abs(axes.x)>Math.Abs(axes.y) ? new V(Math.Sign(axes.x),0) : new V(0,Math.Sign(axes.y));
                    repeat-=Time.unscaledDeltaTime;
                    if(!dir.Near(lastMove,.2f)||repeat<=0)
                    {
                        MoveFocus(dir);
                        repeat=dir.Near(lastMove,.2f)?.14f:.36f;
                    }
                    lastMove=dir;
                }
                else lastMove=new V();
                if (Key(KeyCode.Tab)) Cycle();
                if(Confirm)Click=Focus;
                if(PointerMode && (mouseMoved||click))
                {
                    for(int i=targets.Count-1;i>=0;i--)
                    {
                        Target t=targets[i];
                        if(!t.bounds.Contains(new Vector2(Mouse.x,Mouse.y)))continue;
                        Focus=t.key;
                        if(click)Click=t.key;
                        break;
                    }
                }
            }
            targets.Clear();
        }

        void Cycle()
        {
            PointerMode=false;
            if(targets.Count==0)return;
            int index=targets.FindIndex(t=>t.key==Focus);
            Focus=targets[(index+1)%targets.Count].key;
        }
        void MoveFocus(V dir)
        {
            PointerMode=false;
            if(targets.Count==0)return;
            int index=targets.FindIndex(t=>t.key==Focus);
            if(index<0){Focus=targets[0].key;return;}
            Vector2 origin=targets[index].bounds.center;
            float best=float.MaxValue;
            string chosen=null;
            for(int i=0;i<targets.Count;i++)
            {
                if(i==index)continue;
                Vector2 delta=targets[i].bounds.center-origin;
                float along=delta.x*dir.x+delta.y*dir.y;
                float cross=Math.Abs(delta.x*dir.y-delta.y*dir.x);
                if(along<3)continue;
                float weight=along+cross*2.1f+cross*cross/along*.6f;
                if(weight<best){chosen=targets[i].key;best=weight;}
            }
            if(chosen!=null)Focus=chosen;
        }
        public bool Hot(string key,Rect bounds)
        {
            targets.Add(new Target{key=key,bounds=bounds});
            if(PointerMode)return !TouchMode && bounds.Contains(new Vector2(Mouse.x,Mouse.y));
            return Focus==key;
        }
    }
}
