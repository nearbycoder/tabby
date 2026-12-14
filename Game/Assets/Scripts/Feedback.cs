using System.Collections.Generic;
using UnityEngine;
using static NightShift.Ink;

namespace NightShift
{
    public sealed partial class NightGame
    {
        struct Effect
        {
            public Pulse e;
            public float time, life;
            public V speed;
        }
        readonly List<Effect> effects=new List<Effect>(320);
        string banner,subtitle;
        float bannerTime,shake;
        void React(Pulse e)
        {
            score.CueSound(e.cue);
            switch(e.cue)
            {
                case Cue.Hurt:shake=3;break;
                case Cue.Dash:shake=1.1f;break;
                case Cue.Boss:
                    bannerTime=1.65f; banner=catalog.Spirits[e.value*12+11].Name.ToUpperInvariant();
                    subtitle="BOSS WAVE  /  "+run.wave;dirty=true;break;
                case Cue.NewWave:
                    bannerTime=1.55f;banner="WAVE "+run.wave;
                    subtitle=catalog.Spirits[run.district*12].District;dirty=true;break;
                case Cue.Clear:
                    bannerTime=1.2f;banner=run.BossRound?"BOSS DOWN!":"WAVE CLEAR";
                    subtitle=run.BossRound?"The night market is open":"+"+3+" tickets";dirty=true;break;
                case Cue.Purr:bannerTime=1.1f;banner="BELL RUSH!";subtitle="Faster toys and a magic magnet";break;
                case Cue.Evolve:Note(catalog.Toys[e.toy].Name+" evolved!",Gold);break;
            }
            if(effects.Count>=310)return;
            if(e.cue==Cue.Pop || e.cue==Cue.Crit || e.cue==Cue.Hurt || e.cue==Cue.Heart || e.cue==Cue.Bell)
            {
                if(profile.quietNumbers && (e.cue==Cue.Pop || e.cue==Cue.Crit))return;
                effects.Add(new Effect{e=e,life=e.cue==Cue.Pop?.42f:.65f,speed=new V(Mathf.Sin(e.p.x+run.age*35)*13,-46)});
            }
            if(e.cue==Cue.Electric || e.cue==Cue.Burst || e.cue==Cue.Swipe || e.cue==Cue.Dash)
                effects.Add(new Effect{e=e,life=e.cue==Cue.Electric?.115f:.22f});
            if(e.cue==Cue.Spark || e.cue==Cue.Purr || e.cue==Cue.Grow)
            {
                int n=profile.still?2:e.cue==Cue.Spark?5:22;
                for(int i=0;i<n;i++)
                {
                    float angle=i*Shift.Tau/n+run.age*5;
                    float speed=(42+((i*17)%49))*(n>5?1.6f:1);
                    effects.Add(new Effect{e=e,speed=V.Polar(angle)*speed,life=n>5?.61f:.29f});
                }
            }
        }
        void AnimateEffects(float dt)
        {
            shake=Mathf.Max(0,shake-dt*15);
            bannerTime-=dt;
            for(int i=effects.Count-1;i>=0;i--)
            {
                var p=effects[i];p.time+=dt;
                if(p.time>=p.life)
                {
                    int last=effects.Count-1;
                    effects[i]=effects[last];effects.RemoveAt(last);
                }
                else effects[i]=p;
            }
        }
        void DrawEffects()
        {
            foreach(var fx in effects)
            {
                var pulse=fx.e;
                V p=View(pulse.p+fx.speed*fx.time);
                float t=fx.time/fx.life,fade=Mathf.Min(1,(1-t)*2.4f);
                uint color=pulse.toy<0?pulse.toy==-2?Coral:Ice:Tones[pulse.toy%5];
                switch(pulse.cue)
                {
                    case Cue.Burst:
                        float r=pulse.size*2*(1-(1-t)*(1-t));
                        d.Icon("round",p.x,p.y,r,color,.16f*fade);
                        d.Icon("ring",p.x,p.y,r,color,.93f*fade);break;
                    case Cue.Dash:
                        d.Icon(d.cats[run.outfit,9],p.x,p.y-6,40,Ice,.54f*fade,0,run.facingLeft);break;
                    case Cue.Swipe:
                        float a=pulse.end.Angle;
                        V q=p;
                        for(int i=0;i<14;i++)
                        {
                            var pt=p+V.Polar(a-1.65f+i*.25f)*(pulse.size*(.82f+.18f*t));
                            if(i!=0)d.LineAt(q.x,q.y,pt.x,pt.y,1+Mathf.Sin(i*.223f)*4,color,.82f*fade);
                            q=pt;
                        }
                        var pos=p+V.Polar(a-1.4f+t*2.8f)*(pulse.size*.8f);
                        d.Icon(ToyImage(pulse.toy),pos.x,pos.y,25,White,fade,a);break;
                    case Cue.Electric:
                        V next=View(pulse.end);
                        V off=next-p, start=p;
                        for(int i=1;i<=6;i++)
                        {
                            var pt=p+off*(i/6f)+off.Unit.Perp*(i==6?0:Mathf.Sin(i*7.8f+p.x)*7);
                            d.LineAt(start.x,start.y,pt.x,pt.y,3,color,.65f*fade);
                            d.LineAt(start.x,start.y,pt.x,pt.y,1,White,fade);
                            start=pt;
                        }
                        break;
                    case Cue.Pop:case Cue.Crit:case Cue.Heart:case Cue.Bell:case Cue.Hurt:
                        bool plus=pulse.cue==Cue.Heart||pulse.cue==Cue.Bell;
                        string val=(plus?"+":pulse.cue==Cue.Hurt?"-":"")+pulse.value;
                        uint tone=pulse.cue==Cue.Heart?Mint:pulse.cue==Cue.Hurt?Coral:pulse.cue==Cue.Pop?Paper:Gold;
                        d.Text(val,p.x,p.y-12,Mathf.Lerp(pulse.cue==Cue.Pop?1.18f:1.75f,1,t),tone,0,true,0,fade,true);
                        break;
                    case Cue.Spark:case Cue.Grow:case Cue.Purr:
                        d.Icon("flash",p.x,p.y,9*(1-t)+1,pulse.cue==Cue.Spark?color:Gold,fade,t*1.3f);break;
                }
            }
        }

        void Hud()
        {
            float top=d.T+6,left=d.L+8,right=d.R-8;
            bool small=Narrow;
            float width=small?124:151;
            d.Cut(left,top,width,32,Deep,.89f,4);
            d.Icon(d.portraits[run.outfit],left+17,top+15,28);
            d.Icon("heart",left+39,top+9,13);
            d.Text(Mathf.CeilToInt(run.hp)+" / "+(int)run.MaxHP,left+49,top+9,1.17f,Paper,-1,true,width-51);
            d.Cut(left+34,top+18,width-40,8,0x432641);
            float hp=(width-42)*run.hp/run.MaxHP;
            if(hp>0)
            {
                d.Box(left+35,top+19,hp,6,0xef435e);
                d.Box(left+35,top+19,hp,2,0xff8490);
            }
            d.Cut(left,top+34,width,15,Deep,.91f,3);
            d.Text("LV "+run.level,left+5,top+41.5f,1.03f,Ice,-1,true,38);
            d.Box(left+44,top+39,width-50,5,Slate);
            d.Box(left+44,top+39,(width-50)*Mathf.Min(1,run.xp/run.Needed),5,Ice);

            float clockX=small?CX+8:CX;
            float clockWidth=small?81:103;
            d.Cut(clockX-clockWidth*.5f,top,clockWidth,38,Deep,.91f,4);
            d.Text("WAVE "+run.wave,clockX,top+9,1.25f,Gold,0,true,clockWidth-5);
            d.Text(run.BossRound?"BOSS":TimeText(Mathf.Max(0,Mathf.Ceil(run.WaveLength-run.waveTime))),clockX,top+25,1.95f,
                run.BossRound?Coral:Paper,0,true,clockWidth-7);
            if(run.BossRound)
            {
                Mob boss=null;
                foreach(var foe in run.foes)if(foe.Boss){boss=foe;break;}
                if(boss!=null)
                {
                    float wid=small?153:206;
                    float y=small?top+53:top+42;
                    d.Cut(CX-wid*.5f-14,y,wid+15,22,Deep,.95f);
                    d.Icon(d.illustrated[boss.id],CX-wid*.5f-6,y+10,26);
                    d.Text(catalog.Spirits[boss.id].Name,CX,y+7,1.1f,Paper,0,true,wid-22);
                    d.Box(CX-wid*.5f+4,y+14,wid-8,5,Slate);
                    d.Box(CX-wid*.5f+4,y+14,(wid-8)*Mathf.Clamp01(boss.hp/boss.maxHp),5,Coral);
                    d.Box(CX-wid*.5f+4+(wid-8)*.62f,y+13,1.5f,7,Paper,.84f);
                    d.Box(CX-wid*.5f+4+(wid-8)*.28f,y+13,1.5f,7,Paper,.84f);
                }
            }
            float panel=small?68:103;
            float start=right-36-panel;
            d.Cut(start,top,panel,35,Deep,.9f);
            d.Icon("item10",start+10,top+9,16);
            d.Icon("ticket",start+10,top+25,15);
            d.Text(run.bells.ToString(),start+22,top+9,1.22f,Gold,-1,true,panel-24);
            d.Text(run.tickets.ToString(),start+22,top+25,1.22f,Paper,-1,true,panel-24);
            if(!small)
            {
                d.Text("BELLS",start+panel-6,top+9,1f,Gold,1,true,34);
                d.Text("TIX",start+panel-6,top+25,1f,Gray,1,true,34);
            }
            d.Panel(pad.PauseX-13,pad.PauseY-13,26,26,Pool,Line,false);
            d.Icon("pause",pad.PauseX,pad.PauseY,14,Paper);
            float dx=pad.DashX,dy=pad.DashY;
            d.Icon("round",dx,dy,57,Deep,.87f);
            d.Icon("ring",dx,dy,53,run.cooldown>0?Faded:Gold);
            if(run.cooldown>0)
            {
                d.Icon("round",dx,dy,47*(1-run.cooldown/run.DashDelay),Gold,.29f);
                d.Text(run.cooldown.ToString("0.0"),dx,dy,1.65f,Paper,0,true);
            }
            else
            {
                d.Icon("round",dx,dy,45,0x994530,.75f);
                d.Icon("dash",dx,dy,26,Gold);
            }
            string label=pad.TouchMode?"POUNCE":pad.joystick?pad.PounceHint:pad.PointerMode?"RMB":"SPACE";
            d.Text(label,dx,dy+32,1.05f,Paper,0,true,61,1,true);
            float by=d.B-20;
            d.Cut(left,by-14,small?142:168,27,Deep,.87f);
            for(int i=0;i<6;i++)
            {
                float x=left+14+i*(small?23:28);
                if(i<run.count)
                {
                    int id=run.slots[i];
                    d.Icon(ToyImage(id),x,by-1,21);
                    d.Text(run.rank[id].ToString(),x+9,by+7,.98f,run.rank[id]>=4?Gold:Paper,1,true,15,1,true);
                }
                else d.Text("+",x,by-1,1.22f,Slate,0,true);
            }
            float luckX=left+2;
            d.Cut(luckX-2,by-30,112,14,Deep,.87f,2);
            d.Text("RUSH",luckX+3,by-23,.94f,Gold,-1,true);
            for(int i=0;i<9;i++)d.Box(luckX+31+i*8,by-26,6,6,run.rush>0||i<run.luck?Gold:Slate);
            if(run.combo>=8)
            {
                d.Text(run.combo+"x",left+3,top+64,1.8f,Gold,-1,true,65,1,true);
            }
            if(pad.Dragging)
            {
                d.Icon("round",pad.StickOrigin.x,pad.StickOrigin.y,68,Navy,.45f);
                d.Icon("ring",pad.StickOrigin.x,pad.StickOrigin.y,66,White,.65f);
                d.Icon("round",pad.Stick.x,pad.Stick.y,27,White,.72f);
            }
            if(bannerTime>0)
            {
                float y=CY-(small?99:77);
                float opacity=Mathf.Clamp01(bannerTime*3);
                d.Cut(CX-134,y-16,268,48,Deep,opacity*.76f,6);
                d.Text(banner,CX,y,2.48f,Gold,0,true,265,opacity,true);
                d.Text(subtitle,CX,y+20,1.29f,Paper,0,true,264,opacity,true);
            }
            if(run.age<6 && run.dashes==0)
            {
                float x=small?CX:CX+26,y=d.B-(small?72:22);
                var info=pad.TouchMode?"Drag to move  /  Tap >> to pounce":pad.joystick?"Left stick to move  /  A to pounce":
                    pad.PointerMode?"Hold to move  /  Right click to pounce":"WASD to move  /  Space to pounce";
                float w=Mathf.Min(231,d.W-(small?72:292));
                d.Cut(x-w*.5f,y-10,w,20,Deep,.9f);
                d.Text(info,x,y,1.1f,Paper,0,true,w-10);
            }
        }
    }
}
