#if NIGHTSHIFT_QA
using System;
using System.IO;
using UnityEngine;

namespace NightShift
{
    // Only compiled by Build.TestPlayer. Captures use the same state transitions,
    // damage, spawning, and movement as a player's run, with deterministic input.
    public sealed partial class NightGame
    {
        bool capturing, movie;
        RenderTexture surface;
        Texture2D pixels;
        StreamWriter cues;
        string path, frameName;
        int phase, hold;
        void SetupCapture()
        {
            var args=Environment.GetCommandLineArgs();
            movie=Array.IndexOf(args,"--night-movie")>=0;
            int offset=Array.IndexOf(args,movie?"--night-movie":"--night-capture");
            if(offset<0 || offset+1>=args.Length)return;
            capturing=true;path=args[offset+1];Directory.CreateDirectory(path);
            Application.runInBackground=true;
            if(Application.isBatchMode)
            {
                int w=Array.IndexOf(args,"-screen-width");
                int h=Array.IndexOf(args,"-screen-height");
                int width=w<0?1280:int.Parse(args[w+1]);
                int height=h<0?720:int.Parse(args[h+1]);
                surface=new RenderTexture(width,height,0,RenderTextureFormat.ARGB32);
                lens.aspect=(float)width/height;
                surface.Create();lens.enabled=false;lens.targetTexture=surface;
            }
            Application.targetFrameRate=movie?-1:60;
            AudioListener.volume=0;
            profile=new Profile();run=null;outfit=toy=spirit=0;
            hold=Application.platform==RuntimePlatform.LinuxPlayer?2:10;
        }

        void CaptureFrame()
        {
            pad.PointerMode=false;pad.Click=null;
            if(hold-->0)return;
            if(movie){MovieFrame();return;}
            switch(phase++)
            {
                case 0:Go(Page.Title);frameName="title";break;
                case 1:Go(Page.Wardrobe);frameName="wardrobe";break;
                case 2:Go(Page.Toys);frameName="toys";break;
                case 3:Go(Page.Guide);frameName="guide";break;
                case 4:parent=Page.Title;Go(Page.Help);frameName="help";break;
                case 5:Go(Page.Settings);frameName="settings";break;
                case 6:
                    run=new Shift(profile,catalog,38);
                    run.Present=React;
                    Go(Page.Play);SimulateTo(4,true);frameName="opening";break;
                case 7:SimulateTo(20,true,true);frameName="choose";break;
                case 8:SimulateTo(26,true);frameName="roof";break;
                case 9:Go(Page.Pause);frameName="pause";break;
                case 10:Go(Page.Play);SimulateTo(53,true);frameName="crowd";break;
                case 11:SimulateTo(71,true);frameName="boss";break;
                case 12:SimulateTo(135,false);frameName="market";break;
                case 13:SimulateTo(123,true);frameName="wharf";break;
                case 14:SimulateTo(218,true);frameName="canal";break;
                case 15:run.End();Go(Page.Results);frameName="results";break;
                case 16:Go(Page.Records);frameName="records";break;
                case 17:
                    run=new Shift(profile,catalog,2319);
                    run.Present=React;Go(Page.Title);frameName="continue";break;
                case 18:
                    spirit=119;Go(Page.Guide);frameName="boss-guide";break;
                case 19:
                    toy=34;Go(Page.Toys);frameName="more-toys";break;
                case 20:
                    outfit=9;Go(Page.Wardrobe);frameName="skin";break;
                case 21:cancel=Page.Title;Go(Page.Confirm);frameName="confirm";break;
                case 22:Go(Page.Controller);frameName="controller";break;
                default: Application.Quit();return;
            }
            hold=Application.platform==RuntimePlatform.LinuxPlayer?0:5;
        }
        void MovieFrame()
        {
            int frame=phase++;
            idle=frame/30f;
            if(frame==0)
            {
                run=new Shift(profile,catalog,38);
                cues=new StreamWriter(Path.Combine(path,"sound.tsv"));
                run.Present=evt=>{
                    React(evt);
                    int f=phase-1;
                    if(f==0||f==174||f==294||f==414||f==555||f==609||f==720)return;
                    cues.WriteLine(f+"\t"+evt.cue);
                };
                Go(Page.Play);
            }
            if(frame<120)SimulateTo(1.3f+frame/30f,true,true);
            else if(frame<174)
            {
                SimulateTo(15,true,true);
                pad.Focus=frame<145?"pick0":"pick1";
            }
            else if(frame<294)SimulateTo(22.5f+(frame-174)/30f,true);
            else if(frame<414)SimulateTo(50.6f+(frame-294)/30f,true);
            else if(frame<555)SimulateTo(68+(frame-414)/30f,true);
            else if(frame<609)
            {
                SimulateTo(130,false);
                pad.Focus=frame<584?"pick1":"next";
            }
            else if(frame<720)SimulateTo(94+(frame-609)/30f,true);
            else if(frame<822)SimulateTo(215+(frame-720)/30f,true);
            else {cues.Dispose();Application.Quit();return;}
            frameName=frame.ToString("0000");
        }
        void SimulateTo(float target,bool shop,bool stopAtChoice=false)
        {
            int limit=600*60;
            while(run.age<target && limit-->0 && !run.finished)
            {
                if(run.Mode==Play.Choose)
                {
                    if(stopAtChoice)break;
                    int best=0;
                    for(int i=0;i<3;i++)
                        if(run.offers[i].IsToy && (run.rank[run.offers[i].id]==0 || run.offers[i].amount>run.offers[best].amount))best=i;
                    run.Choose(best);
                }
                if(run.Mode==Play.Market)
                {
                    if(!shop)break;
                    for(int i=0;i<3;i++)run.Choose(i);
                    run.AdvanceWave();
                }
                var at=new V(352+172*Mathf.Sin(run.age*.51f),186+105*Mathf.Cos(run.age*.82f));
                run.Tick((at-run.cat)*.20f,(int)(run.age*60)%176==0);
                AnimateEffects(Shift.FixedDelta);
                toastTime-=Shift.FixedDelta;
            }
            Go(run.finished?Page.Results:Page.Play);
        }
        void OnPostRender()
        {
            if(!capturing || string.IsNullOrEmpty(frameName))return;
            int width=surface?surface.width:Screen.width,height=surface?surface.height:Screen.height;
            if(!pixels)pixels=new Texture2D(width,height,TextureFormat.RGB24,false);
            pixels.ReadPixels(new Rect(0,0,width,height),0,0);
            if(movie)File.WriteAllBytes(Path.Combine(path,frameName+".jpg"),pixels.EncodeToJPG(97));
            else File.WriteAllBytes(Path.Combine(path,frameName+".png"),pixels.EncodeToPNG());
            if(!movie || phase%30==0)Debug.Log("Captured "+frameName+" "+(run==null?"":run.Mode+" "+run.age+" W"+run.wave));
            frameName=null;
        }
    }
}
#endif
