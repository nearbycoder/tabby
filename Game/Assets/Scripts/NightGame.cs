using System;
using UnityEngine;
using static NightShift.Ink;

namespace NightShift
{
    public sealed partial class NightGame : MonoBehaviour
    {
        enum Page { Title, Wardrobe, Toys, Guide, Settings, Help, Records, Play, Pause, Results, Confirm, Controller }
        const string Key="gizmo.nightshift.1";
        [Serializable] sealed class Save
        {
            public Profile profile;
            public bool active;
            public Shift run;
        }
        Profile profile;
        Catalog catalog;
        Shift run;
        Score score;
        Ink d;
        Controls pad;
        Camera lens;
        Page page, parent, cancel;
        int outfit, toy, spirit, confirmAction;
        float idle, pageTime, clock, autosave, toastTime;
        string toast, preferred;
        uint toastColor;
        bool dirty;
        bool InPlay => page==Page.Play && run!=null && run.Mode==NightShift.Play.Hunt;
        bool Active => run!=null && !run.finished;
        bool Narrow=>d.R-d.L<486;
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        static extern void NightPage(string name);
#endif
        float CX=0,CY=0;
        string Name => Catalog.Wardrobe[profile.outfit].Name;
        public static string TimeText(float seconds) => ((int)seconds/60).ToString("00")+":"+((int)seconds%60).ToString("00");

        void Awake()
        {
            Application.targetFrameRate=60;
            QualitySettings.vSyncCount=0;
            Screen.sleepTimeout=SleepTimeout.NeverSleep;
            lens=gameObject.AddComponent<Camera>();
            lens.orthographic=true;lens.nearClipPlane=.1f;lens.farClipPlane=50;
            lens.clearFlags=CameraClearFlags.SolidColor;
            lens.backgroundColor=C(Deep);lens.allowHDR=false;lens.allowMSAA=false;
            gameObject.AddComponent<AudioListener>();
            var root=new GameObject("Rooftop & interface");
            d=new Ink(root,lens);
            catalog=new Catalog(Resources.Load<TextAsset>("Toys").text,Resources.Load<TextAsset>("Spirits").text);
            Restore();
            pad=new Controls{Map=profile.buttons};
            score=new Score(gameObject,profile);
            outfit=profile.outfit;toy=profile.starter;spirit=profile.district*12;
            Go(Page.Title);
#if NIGHTSHIFT_QA
            SetupCapture();
#endif
        }
        void Restore()
        {
            profile=new Profile();
            if(!PlayerPrefs.HasKey(Key))return;
            try
            {
                var saved=JsonUtility.FromJson<Save>(PlayerPrefs.GetString(Key));
                if(saved==null || saved.profile==null || saved.profile.version!=1)return;
                profile=saved.profile;profile.Validate();
                var r=saved.run;
                if(!saved.active || r==null || r.finished || r.count<1 || r.count>Shift.Capacity ||
                    r.rank==null || r.rank.Length!=62 || r.slots==null || r.slots.Length!=Shift.Capacity ||
                    r.district<0 || r.district>=10 || r.outfit<0 || r.outfit>=12 || r.wave<1)return;
                run=r;run.Bind(profile,catalog);run.Present=React;
            }
            catch(Exception e){ Debug.LogWarning("Save unreadable: "+e.Message); }
        }
        void Store()
        {
            if (profile==null)return;
#if NIGHTSHIFT_QA
            if (capturing) return;
#endif
            try
            {
                var data=new Save {profile=profile,active=Active,run=Active?run:null};
                PlayerPrefs.SetString(Key,JsonUtility.ToJson(data));
                PlayerPrefs.Save();
                autosave=0;dirty=false;
            }
            catch(Exception e)
            {
                Debug.LogWarning("Could not save: "+e.Message);
                Note("Storage full. Keep this session open.",Coral);dirty=false;autosave=0;
            }
        }

        void Go(Page next,string focus=null)
        {
            page=next;
#if UNITY_WEBGL && !UNITY_EDITOR
            NightPage(next==Page.Play && run!=null?run.Mode.ToString():next.ToString());
#endif
            pageTime=0;
            preferred=focus??DefaultFocus();
            pad.Reset(preferred);
            clock=0;
        }
        string DefaultFocus()
        {
            switch(page)
            {
                case Page.Wardrobe:return "skin"+outfit;
                case Page.Toys:return "toy"+toy;
                case Page.Guide:return "spirit"+spirit;
                case Page.Settings:return "music+";
                case Page.Controller:return "bind0";
                case Page.Help:case Page.Records:return "back";
                case Page.Pause:return "resume";
                case Page.Results:return "again";
                case Page.Confirm:return "cancel";
                case Page.Play:return run!=null && run.Mode==NightShift.Play.Market?"next":"pick0";
                default:return "start";
            }
        }
        void Note(string text,uint color=Gold)
        {
            toast=text;toastColor=color;toastTime=2.2f;
        }
        void StartRun()
        {
            toastTime=0;
            run=new Shift(profile,catalog,unchecked(Environment.TickCount^profile.runs*581811));
            run.Present=React;
            effects.Clear();
            score.CueSound(Cue.NewWave);
            bannerTime=1.7f;banner="WAVE 1";subtitle=catalog.Spirits[run.district*12].District;
            Go(Page.Play);Store();
        }
        void Back()
        {
            score.CueSound(Cue.Pause);
            switch(page)
            {
                case Page.Play: Go(Page.Pause); Store();break;
                case Page.Pause:Go(Page.Play);break;
                case Page.Confirm:Go(cancel);break;
                case Page.Controller:
                    if(pad.Binding>=0){pad.Binding=-1;break;}
                    Go(Page.Settings,"gamepad");Store();break;
                case Page.Settings:case Page.Help:Go(parent);Store();break;
                case Page.Results:run=null;Go(Page.Title);break;
                case Page.Title:break;
                default:Go(Page.Title);Store();break;
            }
        }
        void Update()
        {
            d.Begin();
            CX=(d.L+d.R)*.5f; CY=(d.T+d.B)*.5f;
            float dt=Mathf.Min(Time.unscaledDeltaTime,.1f);
#if NIGHTSHIFT_QA
            if(capturing)dt=0;
#endif
            idle+=dt;pageTime+=dt;toastTime-=dt;
            var center=Active?CameraCenter():new V();
            V hero=Active?run.cat-center+new V(d.W/2,d.H/2):new V();
            pad.Read(d,InPlay,hero);
            if (pad.Back || pad.Pause && (page==Page.Play||page==Page.Pause))
            {
                Back();pad.Click=null;
            }
#if NIGHTSHIFT_QA
            if(capturing)CaptureFrame();
#endif
            if(InPlay)
            {
                clock+=dt;autosave+=dt;
                queuedDash|=pad.Jump;
                while(clock>=Shift.FixedDelta && InPlay)
                {
                    clock-=Shift.FixedDelta;
                    run.Tick(pad.Move,queuedDash); queuedDash=false;
                }
                if(run.Mode==NightShift.Play.Over) {Go(Page.Results);Store();}
                else if(!InPlay){Go(Page.Play);Store();}
                else if(dirty || autosave>12)Store();
                AnimateEffects(dt);
            }
            else queuedDash=false;
            bool stage=page==Page.Pause || page==Page.Play || page==Page.Results ||
                (page==Page.Settings||page==Page.Help||page==Page.Controller)&&parent==Page.Pause ||
                page==Page.Confirm && cancel==Page.Pause;
            if(stage && run!=null)
            {
                DrawWorld();
                if(InPlay)Hud();
                else d.Box(0,0,d.W,d.H,Deep,page==Page.Play?.69f:.78f);
            }
            else Backdrop();
            if(!InPlay)Menus();
            if(toastTime>0)
            {
                float w=Mathf.Min(d.R-d.L-14,d.Measure(toast,1.18f,true)+32);
                float y=page==Page.Play&&!InPlay ? d.T+13 : InPlay?d.B-57:d.B-21;
                d.Panel(CX-w/2,y-10,w,21,Navy,toastColor,false);
                d.Text(toast,CX,y,1.18f,toastColor,0,true,w-12);
            }
            d.End();
#if NIGHTSHIFT_QA
            if(capturing && surface!=null && frameName!=null)lens.Render();
#endif
            if(!InPlay)HandleMenus();
            bool inStage=stage && run!=null && !run.finished;
            string theme=!inStage?"Window":run.Mode==NightShift.Play.Market?"Tea":run.BossRound?"Oni":run.district%2==0?"Roof":"Canal";
            score.Track(theme,page==Page.Results?.25f:inStage && !InPlay?.58f:1);
        }
        bool queuedDash;
        void OnApplicationFocus(bool focus)
        {
            if(!focus && InPlay) {Go(Page.Pause);Store();}
        }
        void OnApplicationPause(bool paused)
        {
            if(!paused || profile==null)return;
            if(InPlay)Go(Page.Pause);
            Store();
        }
        void OnApplicationQuit()=>Store();
        void OnDestroy(){d?.Dispose();}
    }
}
