using System;

namespace NightShift
{
    public sealed partial class Shift
    {
        void BeginWave()
        {
            bossDone=false;
            waveTime=0; spawn=.85f; grace=1; cooldown=0; breakTime=0;
            if (BossRound)
            {
                Spawn(district*12+11,Venue(164,207),1);
                Signal(Cue.Boss,cat,district);
            }
            else
            {
                int total=wave==1?13:Math.Min(34,18+wave);
                for (int i=0;i<total;i++)
                {
                    var pos=Venue(i<3 ? 68 : 130,i<3 ? 103 : 220);
                    int index=wave==1 && i<4 ? district*12 : NativeId(i);
                    Spawn(index,pos,wave==1?i*.08f:.42f+.04f*i);
                }
                Signal(Cue.NewWave,cat,wave);
            }
        }

        int NativeId(int i)
        {
            int first=wave%3==2?5:0;
            int total=BossRound?11:wave%3==2?6:5;
            return district*12 + first + (i%total);
        }

        V Venue(float lo,float hi)
        {
            for(int k=0;k<18;k++)
            {
                var tip=cat+V.Polar(Random01()*Tau)*(lo+(hi-lo)*Random01());
                if(tip.x>=17 && tip.x<=Width-17 && tip.y>=17 && tip.y<=Height-17)return tip;
            }
            return new V(cat.x<Width/2 ? cat.x+lo : cat.x-lo, cat.y).OnRoof(18);
        }

        void SpawnTick()
        {
            spawn-=FixedDelta;
            if (spawn>0)return;
            float ramp=Math.Min(1,waveTime/WaveLength);
            float cadence=(BossRound?1.23f:.79f)/(1+.058f*(wave-1)+.36f*ramp);
            spawn+=Math.Max(.22f,cadence*(.84f+.32f*Random01()));
            int limit=Math.Min(116,36+5*wave);
            int pack=(BossRound?2:wave==1?2:3)+(Roll(100)<Math.Min(72,27+wave*3)?1:0);
            // A district alternates loose arrivals and a line of spirits
            // entering together. A strong build still gets a crowd to break.
            if(!BossRound && ramp>.76f)pack+=2;
            if(foes.Count<(wave<4?9:15) && waveTime>3)pack+=BossRound?2:wave<4?4:5;
            bool march=Roll(4)==0;
            V front=Venue(142,214);
            V tangent=(cat-front).Unit.Perp;
            if(march && !BossRound)pack+=3;
            for(int n=0;n<pack && foes.Count<limit;n++)
            {
                int id=NativeId(Roll(66));
                if (wave>3 && Roll(5)==0)id=Roll(Catalog.DistrictCount)*12+Roll(11);
                if (wave==1 && waveTime<7)id=district*12+Roll(3);
                V point=march?(front+tangent*(25*(n-(pack-1)*.5f))).OnRoof(16):Venue(129,246);
                if(point.Near(cat,96))point=Venue(135,213);
                Spawn(id,point,.53f+n*(march?.075f:.021f));
            }
        }

        static readonly float[] Pace={31,42,30,28,30,18,32,40,47,22,25,24};
        static readonly float[] Strength={1,.8f,1,.95f,.9f,2,1.2f,1.1f,.8f,1.55f,1.2f,1};
        internal Mob Spawn(int id,V p,float delay,bool mini=false)
        {
            var info=Book.Spirits[id];
            bool boss=info.IsBoss;
            bool elite=!boss && !mini && wave>3 && Roll(100)<Math.Min(18,wave);
            float baseHp=8.4f+4.2f*(wave-1)+.55f*wave*wave;
            float health=boss ? (640+130*wave+75f*wave*wave)*(1+.55f*cycle) : baseHp*Strength[info.Move];
            health*=(elite?2.2f:mini?.35f:1)*(1+.42f*cycle);
            var e=new Mob{
                id=id,serial=++serial,p=p, hp=health,maxHp=health,age=-delay,mini=mini,elite=elite?1:0,
                size=boss?28:(elite?13:mini?6:info.Move==5?12:9),
                speed=Pace[info.Move]*(.90f+.20f*Random01())*(1+Math.Min(1.35f,.034f*wave))*(mini?1.4f:1),
                attack=1.7f+Random01()*2.8f,action=1.5f+Random01()*1.5f,
                point=p,aim=(cat-p).Unit
            };
            if (boss) e.attack=1.1f;
            foes.Add(e);
            Player.encountered[id]++;
            return e;
        }

        public V Satellite(Mob m) => m.p+V.Polar(m.age*2.3f+m.serial)*26;
        void EnemyTick()
        {
            const float dt=FixedDelta;
            for (int i=0;i<foes.Count;i++)
            {
                var e=foes[i]; e.age+=dt;
                if(!e.Ready)continue;
                var spec=Book.Spirits[e.id];
                e.flash-=dt;e.cold-=dt;e.burn-=dt;e.burnTick-=dt;
                if (e.burn>0 && e.burnTick<=0)
                {
                    e.burnTick=.35f; e.hp-=e.power;
                    Signal(Cue.Pop,e.p,(int)Math.Ceiling(e.power),2);
                    if(e.hp<=0) continue;
                }
                var offset=cat-e.p;
                float distance=offset.Length;
                V to=offset.Unit;
                float pace=e.speed*(e.cold>0?.48f:1);
                var move=to;
                float side=(e.serial%2==1?1:-1);
                float wobble=(float)Math.Sin(e.age*3.4f+e.serial);
                e.action-=dt; e.attack-=dt;
                switch(spec.Move)
                {
                    case 1: move=(to+to.Perp*(wobble*1.45f)).Unit; break;
                    case 2: // leap, pause on landing
                        move=to*((e.age%1.48f)<.61f?2.55f:.13f);break;
                    case 3: // ranged spirits still close in between volleys
                        if(distance<147 && e.age%5<3.7f) move=to.Perp*side*.75f+to*(distance<115?-.55f:.25f);
                        break;
                    case 4:
                    case 8:
                        if(e.action<=0 && e.warning<=0 && !e.charging)
                        {
                            e.aim=to;
                            e.warning=spec.Move==4?.66f:.46f;
                            e.action=spec.Move==4?3.65f:3.1f;
                        }
                        if(e.warning>0)
                        {
                            move=new V();e.warning-=dt;
                            if (e.warning<=0) {e.charging=true;e.windup=.43f;}
                        }
                        else if(e.charging)
                        {
                            move=e.aim*(spec.Move==4?6.7f:4.3f);e.windup-=dt;
                            if(e.windup<=0)e.charging=false;
                        }
                        break;
                    case 6:
                        move=(to*(distance>125?1.25f:.28f)+to.Perp*side*1.2f).Unit;break;
                    case 7:
                        move=(cat+heading*Math.Min(72,distance*.6f)-e.p).Unit;break;
                    case 9:
                        if(e.age%4<1.5f)move=to*.18f;
                        else move=to*1.4f;break;
                    case 10:
                        if(e.action<=0 && e.warning<=0)
                        {
                            e.point=Venue(72,109);
                            e.warning=.85f; e.action=5;
                        }
                        if(e.warning>0)
                        {
                            e.warning-=dt; move=new V();
                            if(e.warning<=0)e.p=e.point;
                        }
                        break;
                    case 11:
                        move=(to*(distance>125?1.3f:.75f)+to.Perp*wobble*.92f).Unit;
                        if(e.phase==0 && e.hp<=e.maxHp*.62f || e.phase==1 && e.hp<=e.maxHp*.28f)
                        {
                            e.phase++;
                            e.windup=.68f;
                            e.attack=e.windup;
                            Signal(Cue.Danger,e.p);
                            int count=4+e.phase*2;
                            for(int k=0;k<count && foes.Count<108;k++)
                            {
                                V at=e.p+V.Polar(k*Tau/count+e.phase)*88;
                                if(at.Near(cat,80))at=Venue(100,160);
                                Spawn(district*12+Roll(11),at.OnRoof(12),.67f+k*.045f);
                            }
                        }
                        e.windup-=dt;
                        if(e.windup>0)move=new V();
                        pace*=1+.29f*e.phase;
                        break;
                }
                e.p=(e.p+(move*pace+e.push)*dt).OnRoof(e.size);
                e.push=e.push*.85f;
                // Local separation makes rings around the cat passable.
                for(int j=0;j<i;j++)
                {
                    var m=foes[j];
                    if(!m.Ready)continue;
                    V diff=e.p-m.p;
                    float min=(m.size+e.size)*.92f;
                    if(diff.Sq>=min*min)continue;
                    V correction=diff.Unit*((min-diff.Length)*.26f);
                    e.p=(e.p+correction).OnRoof(e.size);
                    m.p=(m.p-correction).OnRoof(m.size);
                }
                if(e.attack<=0 && !e.mini)
                {
                    if (e.Boss) BossPattern(e,to,spec.Talent);
                    else Attack(e,to,spec.Talent);
                }
                float pain=7+wave*.94f+cycle*5;
                if(cat.Near(e.p,e.size+7)) Hurt(pain*(e.Boss?1.5f:e.mini?.65f:1));
                if(spec.Talent==8 && !e.Boss && cat.Near(Satellite(e),11))Hurt(pain*.7f);
                if(Mode==Play.Over)return;
            }
        }

        void Attack(Mob e,V to,int talent)
        {
            e.attack=3.6f+Random01()*1.6f;
            switch (talent)
            {
                case 1: Bolt(e,to); break;
                case 2: Fan(e,to,3,.35f); break;
                case 3: Bolt(e,to,85,6,1); break;
                case 4: Hazard(e.p,23,1.05f); e.attack=2.25f; break;
                case 5: Hazard(e.p,58,.94f);break;
                case 7: Fan(e,V.Polar(e.age),6,Tau/6,75);break;
                case 9: Hazard(cat+heading*15,31,1.2f);break;
            }
            if(e.elite!=0)Bolt(e,to,118,6);
        }

        void BossPattern(Mob e,V to,int kind)
        {
            int beat=e.cycle++;
            bool fast=e.phase>0;
            e.attack=(fast?1.32f:1.87f)/(1+Math.Min(.45f,.06f*cycle));
            if(e.phase==2)
            {
                e.attack*=.84f;
                if(beat%2==0)Hazard(cat+heading*48,32,1.08f);
            }
            int n=fast?10:8;
            switch(kind)
            {
                case 0: // alternating noodles and boiling broth
                    if(beat%2==0)Fan(e,to,5,.29f,98);
                    else for(int k=-1;k<=1;k++)Hazard(cat+new V(k*52,k*12),27,1.2f);
                    break;
                case 1:
                    Fan(e,to,n,Tau/n,72,1);
                    if(beat%2==0)Hazard(cat,46,1.2f);break;
                case 2:
                    for(int k=-3;k<=3;k++)Bolt(e,to.Turn(k*.22f),92+10*Math.Abs(k),5);
                    if(beat%2!=0)Fan(e,to,3,.5f,60,1);
                    break;
                case 3:
                    for(int k=0;k<n;k++)Hazard(cat+V.Polar(k*Tau/n)*75,25,1.2f);
                    Fan(e,to,3,.35f);break;
                case 4:
                    for(int k=-3;k<=3;k++)
                        Hazard((cat+new V(k*45,k%2==0?0:30)).OnRoof(8),23,.91f);
                    Bolt(e,to,145); break;
                case 5:
                    if(foes.Count<80)for(int i=0;i<3;i++)Spawn(district*12+Roll(10),Venue(115,170),.8f,true);
                    Fan(e,to,4,.54f,125);break;
                case 6:
                    Fan(e,V.Polar(beat*.27f),n+2,Tau/(n+2),72);
                    Fan(e,V.Polar(beat*.27f+.2f),n+2,Tau/(n+2),110);break;
                case 7:
                    Hazard(e.p,105,1.1f);
                    Hazard(cat+heading*24,40,1.1f);
                    Fan(e,to,3,.6f,80);break;
                case 8:
                    for(int k=-2;k<=2;k++)Bolt(e,to.Turn(.37f*k),100,5,k==0?1:0);
                    if(beat%3==0)for(int k=0;k<4;k++)Hazard(cat+V.Polar(k*Pi*.5f)*43,27,.95f);
                    break;
                case 9:
                    for(int k=0;k<8;k++)Hazard(cat+V.Polar(beat+k*Tau/8)*(26+9*k),21,1+k*.09f);
                    Fan(e,to,n+4,Tau/(n+4),86,1);break;
            }
            Signal(Cue.Danger,e.p);
        }

        void Fan(Mob m,V to,int n,float step,float speed=95,int frost=0)
        {
            for(int k=0;k<n;k++) Bolt(m,to.Turn((k-(n-1)*.5f)*step),speed,4,frost);
        }
        void Bolt(Mob e,V dir,float speed=95,float radius=4,int frost=0)
        {
            if(shots.Count>=480)return;
            shots.Add(new Shot{p=e.p,origin=e.p,velocity=dir*speed,radius=radius,type=Pattern.Enemy,
                life=4,power=6+.78f*wave,delay=.2f,phase=frost,toy=-1,omen=e.Boss?1+e.id/12:0});
        }
        void Hazard(V at,float radius,float timer)
        {
            if(shots.Count>=480)return;
            shots.Add(new Shot{p=at,type=Pattern.Hazard,radius=radius,delay=timer,
                power=9+wave,life=timer+.24f,toy=-1});
        }
    }
}
