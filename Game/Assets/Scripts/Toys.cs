using System;

namespace NightShift
{
    public sealed partial class Shift
    {
        bool Evolved(int id,Charm kind) => id==(int)kind && rank[id]>=4;
        void Gather(V point,float radius,Loot? kind=null)
        {
            for(int i=0;i<drops.Count;i++)
            {
                Drop drop=drops[i];
                if(drop.pulled || (kind.HasValue && drop.kind!=kind.Value) || !point.Near(drop.p,radius))continue;
                drop.pulled=true;
                drops[i]=drop;
            }
        }

        public float Power(int id)
        {
            int n=rank[id];
            float scale=1+.36f*Math.Max(0,n-1);
            return Book.Toys[id].Damage*scale*DamageScale*(n>=4?1.12f:1);
        }
        public float Period(int id)
        {
            float rate=Zoom+.055f*Math.Max(0,rank[id]-1);
            if(running && Evolved(id,Charm.SnowFinch))rate*=1.25f;
            return Math.Max(.105f,Book.Toys[id].Delay/rate);
        }
        public int Satellites(int id) => 2+Math.Min(3,rank[id]/2)+(rank[id]>=4?1:0)+(Evolved(id,Charm.YarnBall)?1:0);
        public V Orbit(int slot,int i)
        {
            int id=slots[slot];
            bool far=rank[id]>=4 && (i&1)==1;
            float angle=clocks[slot]*(far?-1:1)+i*Tau/Satellites(id);
            return cat+V.Polar(angle)*((far?60:36)*Range);
        }
        public V Buddy(int slot,int i)
        {
            return (cat+V.Polar(age*1.7f+slot*2.1f+Pi*i)*36).OnRoof(4);
        }

        Mob Closest(V p, float range, int skip=0, int skip2=0)
        {
            Mob target=null;
            float best=range*range;
            for(int i=0;i<foes.Count;i++)
            {
                var m=foes[i];
                if (!m.Ready || m.serial==skip || m.serial==skip2)continue;
                float sq=(p-m.p).Sq;
                if(sq<best){ target=m; best=sq; }
            }
            return target;
        }

        void Hit(Mob m,float power,int id,V direction,bool canArc=true)
        {
            if(!m.Ready) return;
            int effect=id<0?-1:id%5;
            bool crit=Roll(100)<Math.Min(80,6+rank[56]*5);
            if(crit) power*=1.8f+rank[56]*.12f;
            if(Evolved(id,Charm.PlasmaTV) && (m.Boss || m.elite!=0))power*=1.5f;
            if(Evolved(id,Charm.LuckyPot) && ++potHits%8==0)tickets++;
            if(m.Boss && m.windup>0)power*=.25f;
            m.hp-=power;
            m.flash=.065f;
            if(Evolved(id,Charm.BassDrum))direction=direction*2;
            if(!m.Boss)m.push+=direction*(effect==0?102:id<0?184:25);
            if(effect==1)m.cold=Math.Max(m.cold,Evolved(id,Charm.GlacierRing)?3:1.35f);
            if(effect==2 || outfit==10)
            {
                float heat=power*(effect==2?.125f:.065f);
                if(Evolved(id,Charm.SizzleWand))heat*=2;
                // Hitting with a weaker toy should not cancel a stronger burn.
                m.power=m.burn<=0?heat:Math.Max(heat,m.power);
                m.burn=Math.Max(m.burn,Evolved(id,Charm.Sunflower)?2.96f:1.48f);
            }
            if(effect==3 && canArc)
            {
                var side=Closest(m.p,(Evolved(id,Charm.StarCandy)?160:80)*Range,m.serial);
                if(side!=null)
                {
                    Signal(Cue.Electric,m.p,0,id,2,side.p);
                    Hit(side,power*(Evolved(id,Charm.DiscoBall)?.675f:.45f),id,(side.p-m.p).Unit,false);
                    if(Evolved(id,Charm.NeonRibbon))
                    {
                        var extra=Closest(side.p,80*Range,m.serial,side.serial);
                        if(extra!=null)
                        {
                            Signal(Cue.Electric,side.p,0,id,2,extra.p);
                            Hit(extra,power*.45f,id,(extra.p-side.p).Unit,false);
                        }
                    }
                }
            }
            if(effect==4 && lifeSteal<=0 && hp<MaxHP)
            {
                lifeSteal=Evolved(id,Charm.MoonPearl) && hp<MaxHP*.5f?.4f:.85f;
                Heal(Evolved(id,Charm.LuckyBamboo)?2:1);
            }
            Signal(crit?Cue.Crit:Cue.Pop,m.p,Math.Max(1,(int)Math.Round(power)),id);
        }

        void ToyTick()
        {
            const float dt=FixedDelta;
            for(int slot=0;slot<count;slot++)
            {
                int id=slots[slot],n=rank[id],family=id/5;
                bool evolved=n>=4;
                float damage=Power(id);
                timers[slot]-=dt;
                if(family==1)
                {
                    clocks[slot]=(clocks[slot]+dt*(2.75f+1.5f*Zoom))%Tau;
                    for(int i=0;i<Satellites(id);i++)
                    {
                        var at=Orbit(slot,i);
                        foreach(var m in foes)
                        {
                            if(!m.Ready || m.orbitUntil[slot]>age || !m.p.Near(at,m.size+11*Range))continue;
                            m.orbitUntil[slot]=age+Period(id);
                            Hit(m,damage,id,(m.p-cat).Unit);
                        }
                    }
                    continue;
                }
                if(family==9)
                {
                    clocks[slot]-=dt;
                    if(clocks[slot]<=0 || !posts[slot].Near(cat,180))
                    {
                        clocks[slot]=3.8f;
                        posts[slot]=(cat+heading*43+heading.Perp*21).OnRoof(12);
                        twins[slot]=(cat-heading*42-heading.Perp*21).OnRoof(12);
                        Signal(Cue.Burst,posts[slot],0,id,19);
                    }
                    if(Evolved(id,Charm.IceCastle))
                        foreach(var m in foes)
                            if(m.Ready && (m.p.Near(posts[slot],55*Range) || m.p.Near(twins[slot],55*Range)))
                                m.cold=Math.Max(.45f,m.cold);
                }
                if(timers[slot]>0)continue;
                var first=Closest(cat,286*Range);
                if(first==null)continue;
                V direction=(first.p-cat).Unit;
                int multi=Math.Min(4,(n-1)/5);
                switch(family)
                {
                    case 0:
                        LaunchVolley(cat,direction,id,damage,1+multi+(evolved?2:0),305);
                        break;
                    case 2:
                        var next=first;
                        V prev=cat;
                        int last=0,previous=0;
                        int leaps=(evolved?5:3)+multi+(Evolved(id,Charm.CloudNine)?2:0);
                        float reach=104*Range*(Evolved(id,Charm.PolarPlug)?1.5f:1);
                        for(int k=0;k<leaps && next!=null;k++)
                        {
                            Signal(Cue.Electric,prev,k,id,2,next.p);
                            float bolt=damage*(k==0?1:.76f);
                            if(Evolved(id,Charm.LavaLamp))bolt*=1+.1f*k;
                            float shove=Evolved(id,Charm.JingleBell)?1+k*.48f:1;
                            Hit(next,bolt,id,(next.p-prev).Unit*shove);
                            prev=next.p; previous=last; last=next.serial;
                            next=Closest(prev,reach,last,previous);
                        }
                        break;
                    case 3:
                        float splash=Range*(Evolved(id,Charm.PuddingCup)?1.25f:1);
                        Fire(first.p,new V(),id,damage,Pattern.Falling,0,.34f,45*splash);
                        if(evolved)
                        {
                            var second=Closest(cat,300*Range,first.serial);
                            Fire(second==null?first.p:second.p,new V(),id,damage,Pattern.Falling,0,.52f,52*splash);
                            if(Evolved(id,Charm.SnowGlobe))Fire(first.p,new V(),id,damage*.7f,Pattern.Falling,0,.9f,62*Range);
                            if(Evolved(id,Charm.SodaPop))Fire(cat,new V(),id,damage*.6f,Pattern.Falling,0,.25f,42*Range);
                        }
                        break;
                    case 4:
                        float pulseRange=Range*(Evolved(id,Charm.MintBubble)?1.3f:1);
                        if(!first.p.Near(cat,83*pulseRange))continue;
                        Blast(cat,87*pulseRange,id,damage);
                        if(evolved)Fire(cat,new V(),id,damage*.72f,Pattern.Pulse,0,.36f,108*pulseRange);
                        if(Evolved(id,Charm.BoomBox))Fire(cat,new V(),id,damage*.52f,Pattern.Pulse,0,.6f,93*Range);
                        if(Evolved(id,Charm.TempleGong))
                            foreach(var m in foes)
                                if(m.Ready && m.Boss && m.p.Near(cat,108*Range)){Heal(2);break;}
                        break;
                    case 5:
                    case 9:
                        for(int j=0;j<(evolved?2:1);j++)
                        {
                            V from=family==5?Buddy(slot,j):(j==0?posts[slot]:twins[slot]);
                            var mark=Closest(from,320*Range);
                            if(mark==null)continue;
                            var aim=(mark.p-from).Unit;
                            LaunchVolley(from,aim,id,damage,1+multi,260);
                            if(Evolved(id,Charm.Pinwheel))LaunchVolley(from,aim*(-1),id,damage,1,260);
                            if(Evolved(id,Charm.PocketDrake))for(int side=-1;side<=1;side+=2)
                                Fire(from,aim.Turn(.52f*side)*204,id,damage*.5f,Pattern.Bolt,2,.7f,6);
                        }
                        break;
                    case 6:
                        if(!first.p.Near(cat,(Evolved(id,Charm.FrostFan)?97.5f:78)*Range))continue;
                        Swipe(direction,id,damage);
                        if(evolved)Swipe(direction*(-1),id,damage);
                        break;
                    case 7:
                        // When stationary, place a trap toward the nearest target.
                        V place=running ? cat-heading*18 : cat+direction*30;
                        float delay=Evolved(id,Charm.IceTray)?9:5;
                        Fire(place.OnRoof(8),new V(),id,damage,Pattern.Trap,0,delay,49*Range);
                        if(evolved)Fire((cat+direction*56).OnRoof(8),new V(),id,damage,Pattern.Trap,0,delay,46*Range);
                        break;
                    case 8:
                        bool wide=Evolved(id,Charm.ArcticDisc);
                        Fire(cat,direction*(wide?345:274),id,damage,Pattern.Return,12,2.5f,wide?15:11);
                        break;
                }
                timers[slot]=Period(id);
            }
        }

        void LaunchVolley(V from,V direction,int id,float damage,int n,float speed)
        {
            int hits=1+Math.Min(3,rank[id]/3);
            if(Evolved(id,Charm.HoneyBee))hits+=3;
            if(Evolved(id,Charm.SnowPea))hits+=2;
            bool heavy=Evolved(id,Charm.JadeTurtle);
            for(int k=0;k<n;k++)
            {
                float angle=k==0?0:(k%2==1?-1:1)*((k+1)/2)*.23f;
                var v=direction.Turn(angle)*speed;
                Fire(from,v,id,heavy?damage*1.25f:damage,Pattern.Bolt,hits,1.45f,heavy?10:6);
            }
            Signal(Cue.Shot,from,0,id);
        }
        void Fire(V from,V velocity,int id,float power,Pattern type,int hits,float life,float radius,int phase=0)
        {
            if(shots.Count>=520)return;
            shots.Add(new Shot{p=from,origin=from,velocity=velocity,toy=id,power=power,type=type,
                life=life,hits=hits,radius=radius,phase=phase});
        }
        void Blast(V at,float radius,int id,float damage)
        {
            bool comet=Evolved(id,Charm.FireComet);
            if(Evolved(id,Charm.MatchaMug))Gather(at,radius+28);
            foreach(var m in foes)
                if(m.Ready && at.Near(m.p,radius+m.size))
                    Hit(m,comet && m.p.Near(at,radius*.45f)?damage*1.6f:damage,id,(m.p-at).Unit);
            Signal(Cue.Burst,at,0,id,radius);
        }
        void Swipe(V to,int id,float damage)
        {
            float radius=(Evolved(id,Charm.FrostFan)?100:80)*Range;
            if(Evolved(id,Charm.PalmFrond))Gather(cat,radius+76,Loot.Bell);
            if(Evolved(id,Charm.PawMitt))
            {
                int cleared=0;
                for(int i=shots.Count-1;i>=0 && cleared<2;i--)
                {
                    var orb=shots[i];
                    if(orb.type!=Pattern.Enemy || !cat.Near(orb.p,radius) || V.Dot(to,(orb.p-cat).Unit)<=-.16f)continue;
                    Signal(Cue.Spark,orb.p,0,id,6);
                    shots.RemoveAt(i);cleared++;
                }
            }
            foreach(var m in foes)
            {
                var diff=m.p-cat;
                if(m.Ready && diff.Sq<(radius+m.size)*(radius+m.size) && V.Dot(to,diff.Unit)>-.16f)
                    Hit(m,damage,id,diff.Unit);
            }
            Signal(Cue.Swipe,cat,0,id,radius,to);
        }

        void ShotTick()
        {
            const float dt=FixedDelta;
            for(int i=shots.Count-1;i>=0;i--)
            {
                var b=shots[i];
                b.age+=dt;
                bool done=b.age>=b.life;
                switch (b.type)
                {
                    case Pattern.Enemy:
                        if (b.age>b.delay)
                        {
                            b.p+=b.velocity*dt;
                            if(cat.Near(b.p,b.radius+7)) { Hurt(b.power,b.phase==1);done=true; }
                            done|=b.p.x<0 || b.p.y<0 || b.p.x>Width || b.p.y>Height;
                        }
                        break;
                    case Pattern.Hazard:
                        if(b.age>=b.delay && b.phase==0)
                        {
                            b.phase=1;
                            if(cat.Near(b.p,b.radius+5))Hurt(b.power);
                            Signal(Cue.Burst,b.p,0,-2,b.radius);
                        }
                        break;
                    case Pattern.Pulse:
                        if(done)
                        {
                            Blast(cat,b.radius,b.toy,b.power);
                            if(Evolved(b.toy,Charm.Volcano))for(int k=0;k<3;k++)
                                Fire(cat,V.Polar(k*Tau/3+age)*208,b.toy,b.power*.75f,Pattern.Bolt,3,.94f,7);
                        }
                        break;
                    case Pattern.Falling:
                        if(done)Blast(b.p,b.radius,b.toy,b.power);
                        break;
                    case Pattern.Trap:
                        if(Evolved(b.toy,Charm.CatnipBag))
                            foreach(var m in foes)
                                if(m.Ready && !m.Boss && m.p.Near(b.p,b.radius*2))
                                    m.p+=(b.p-m.p).Unit*(dt*32);
                        float trigger=b.radius*(Evolved(b.toy,Charm.PopRocks)?1:.8f);
                        if(b.age>.11f && (done || Closest(b.p,trigger)!=null))
                        {
                            Blast(b.p,b.radius,b.toy,b.power);
                            if(Evolved(b.toy,Charm.Jackbox))for(int k=0;k<4;k++)
                                Fire(b.p,V.Polar(k*Tau/4)*225,b.toy,b.power*.45f,Pattern.Bolt,2,.6f,5);
                            if(Evolved(b.toy,Charm.ChiliOil))
                                Fire(b.p,new V(),b.toy,b.power*.8f,Pattern.Falling,0,.73f,b.radius*1.16f);
                            done=true;
                        }
                        break;
                    case Pattern.Bolt:
                    case Pattern.Return:
                        bool returning=b.type==Pattern.Return;
                        if(returning)
                        {
                            if(b.age>=.57f && b.phase==0)
                            {
                                b.phase=1;
                                b.lastTarget=0;
                                if(rank[b.toy]>=4)
                                {
                                    var target=Closest(b.p,400);
                                    V aim=target!=null?(target.p-b.p).Unit:(cat-b.p).Unit;
                                    Fire(b.p,aim*280,b.toy,b.power,Pattern.Bolt,4,1.3f,10);
                                    if(Evolved(b.toy,Charm.PaperPlane))
                                        Fire(b.p,aim.Turn(.37f)*263,b.toy,b.power,Pattern.Bolt,4,1.3f,10);
                                    if(Evolved(b.toy,Charm.FireKite))Blast(b.p,45*Range,b.toy,b.power*.85f);
                                }
                            }
                            if(b.phase==1)
                            {
                                b.velocity=(cat-b.p).Unit*370;
                                if(cat.Near(b.p,13))
                                {
                                    if(Evolved(b.toy,Charm.DuckFloat))Heal(1);
                                    done=true;
                                }
                            }
                        }
                        if(Evolved(b.toy,Charm.CloverCoin))Gather(b.p,29,Loot.Gem);
                        if(Evolved(b.toy,Charm.RoboMouse) && (int)(b.age*60)%6==1)
                        {
                            var mark=Closest(b.p,145,b.lastTarget);
                            if(mark!=null)b.velocity=(b.velocity.Unit+(mark.p-b.p).Unit*.48f).Unit*b.velocity.Length;
                        }
                        b.p+=b.velocity*dt;
                        if (!returning && (b.p.x<0 || b.p.x>Width || b.p.y<0 || b.p.y>Height))
                        {
                            if(b.toy==(int)Charm.LuckyFish && b.phase<(rank[b.toy]>=4?3:1) && b.radius<16)
                            {
                                if(b.p.x<0 || b.p.x>Width)b.velocity.x*=-1;
                                if(b.p.y<0 || b.p.y>Height)b.velocity.y*=-1;
                                b.p=b.p.OnRoof(0);
                                b.phase++;
                            }
                            else done=true;
                        }
                        foreach(var m in foes)
                        {
                            if(!m.Ready || m.serial==b.lastTarget || !m.p.Near(b.p,b.radius+m.size))continue;
                            float power=b.power;
                            if(returning && b.phase==1 && Evolved(b.toy,Charm.YoYo))power*=2;
                            if(Evolved(b.toy,Charm.FestivalLamp) && b.p.Near(b.origin,98))power*=1.45f;
                            Hit(m,power,b.toy,b.velocity.Unit);
                            b.lastTarget=m.serial;
                            if(--b.hits<=0)
                            {
                                if(Evolved(b.toy,Charm.HotSauce))Blast(b.p,36*Range,b.toy,b.power*.57f);
                                done=true;
                            }
                            break;
                        }
                        break;
                }
                if (done)
                {
                    int last=shots.Count-1;
                    shots[i]=shots[last];shots.RemoveAt(last);
                }
                else shots[i]=b;
            }
        }
    }
}
