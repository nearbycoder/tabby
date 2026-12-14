using System;
using System.Collections.Generic;

namespace NightShift
{
    // Only plain serializable values cross the save boundary. The renderer and
    // sound bank can be rebuilt without altering the random stream or timers.
    [Serializable]
    public struct V
    {
        public float x,y;
        public V(float x, float y) { this.x=x; this.y=y; }
        public float Sq => x*x+y*y;
        public float Length => (float)Math.Sqrt(Sq);
        public V Unit { get { float len=Length; return len<.0001f ? new V(1,0) : this*(1/len); } }
        public V Perp => new V(-y,x);
        public float Angle => (float)Math.Atan2(y,x);
        public V Turn(float angle)
        {
            var t=Polar(angle);
            return new V(x*t.x-y*t.y, x*t.y+y*t.x);
        }
        public static V Polar(float angle) => new V((float)Math.Cos(angle),(float)Math.Sin(angle));
        public static V operator+(V a,V b) => new V(a.x+b.x,a.y+b.y);
        public static V operator-(V a,V b) => new V(a.x-b.x,a.y-b.y);
        public static V operator*(V a,float k) => new V(a.x*k,a.y*k);
        public static float Dot(V a,V b) => a.x*b.x+a.y*b.y;
        public static float Clamp(float n,float lo,float hi) => Math.Min(hi,Math.Max(lo,n));
        public V OnRoof(float rim) => new V(Clamp(x,rim,Shift.Width-rim),Clamp(y,rim,Shift.Height-rim));
        public bool Near(V other,float d) => (this-other).Sq<=d*d;
        public static readonly V Right = new V(1,0);
    }

    [Serializable]
    public sealed class Mob
    {
        public int id, serial, cycle, dashHit, elite, phase;
        public V p, push, aim, point;
        public float age, hp, maxHp, size, speed, cold, burn, power, burnTick, flash, attack, action, warning, windup;
        public bool mini, charging;
        public float[] orbitUntil = new float[Shift.Capacity];
        public bool Boss => id%12==11;
        public bool Ready => age>=0 && hp>0;
    }

    public enum Pattern { Bolt, Return, Falling, Mine, Pulse, Mirror, Trap, Enemy, Hazard, Orb }
    [Serializable]
    public struct Shot
    {
        public V p, velocity, origin;
        public int toy, hits, lastTarget, phase, omen;
        public Pattern type;
        public float age, life, radius, power, delay;
        public bool Hostile => type==Pattern.Enemy || type==Pattern.Hazard || type==Pattern.Orb;
    }

    public enum Loot { Gem, Bell, Heart, Magnet }
    [Serializable]
    public struct Drop
    {
        public V p;
        public int amount;
        public Loot kind;
        public float age;
        public bool pulled;
    }

    public enum Play { Hunt, Choose, Market, Over }
    public enum Cue { Shot, Pop, Crit, Pickup, Hurt, Heart, Bell, Dash, Burst, Electric, Swipe,
        Purr, Grow, Boss, Clear, NewWave, Finish, Rank, Evolve, Danger, Spark, Tap, Reroll, Unlock, Pause, Deny }
    public struct Pulse
    {
        public Cue cue;
        public V p, end;
        public float size;
        public int value, toy;
    }

    [Serializable]
    public struct Offer
    {
        public int id, amount, cost;
        public bool sold;
        public bool IsToy => id < Catalog.ToyCount;
        public string Name(Catalog book) => IsToy ? book.Toys[id].Name : Catalog.Boosts[id-Catalog.ToyCount].Name;
        public string Icon => IsToy ? "item"+id : Catalog.Boosts[id-Catalog.ToyCount].Art;
    }

    [Serializable]
    public sealed partial class Shift
    {
        public const int Width=704, Height=368, Capacity=6;
        public const float Pi=3.14159265f, Tau=Pi*2, FixedDelta=1f/60;
        [NonSerialized] public Profile Player;
        [NonSerialized] public Catalog Book;
        [NonSerialized] public Action<Pulse> Present;
        public Play Mode;
        public int seed, outfit, district, wave=1, level=1, kills, bosses, bells, tickets, rerolls, count, serial, combo, bestCombo;
        public int dashes, luck, cycle, originDistrict, lives, offerCount, potHits;
        public float hp, xp, age, waveTime, spawn, rollTime, grace, hurt, pounce, cooldown, step, chain, rush, regen, breakTime, lifeSteal, chill;
        public bool facingLeft, running, bossDone, newRecord, shopPending, finished;
        public V cat = new V(Width/2f,Height*.42f), heading = V.Right, dashDir;
        public int[] slots = new int[Capacity], rank = new int[Catalog.ToyCount+12];
        public float[] timers = new float[Capacity], clocks = new float[Capacity];
        public V[] posts = new V[Capacity], twins = new V[Capacity];
        public Offer[] offers = new Offer[3];
        public List<Mob> foes = new List<Mob>(180);
        public List<Shot> shots = new List<Shot>(256);
        public List<Drop> drops = new List<Drop>(256);

        public float MaxHP => 75 + (outfit==5 ? 15:0) + rank[52]*12 + rank[55]*4;
        public float DamageScale => (1+.18f*rank[50]) * (1+.025f*(level-1)) * (rush>0 ? 1.4f+.05f*rank[61] : 1);
        public float Speed => 107 + 77*(1-1/(1+.18f*rank[53]+.075f*rank[59])) + (rush>0 ? 20:0);
        public float Range => 1 + 1.5f*(1-1/(1+.08f*rank[58]));
        public float Attraction => 52 + rank[54]*18 + (outfit==8?33:0);
        public float DashDelay => .40f+2.05f/(1+.19f*rank[59]+(outfit==6?.33f:0));
        public int Needed => 6 + (int)(12.8f*Math.Sqrt(Math.Max(0,level-1)) + 4.7f*(level-1));
        public float WaveLength => 28 + Math.Min(wave*2,16);
        public bool BossRound => wave%3==0;
        public int Score => kills*10 + bosses*500 + (wave-1)*100 + (int)age + bestCombo*3;
        public float Zoom => 1 + .12f*rank[51]+(outfit==9?.15f:0)+(rush>0?.7f:0);
        public int RerollPrice => Mode==Play.Market ? 7+wave/3 : (rerolls>0?0:4);
        public bool CanReroll => tickets>=RerollPrice;

        public Shift() {}
        public Shift(Profile profile,Catalog book,int random)
        {
            Bind(profile,book);
            seed=random==0 ? 1 : random;
            outfit=Player.outfit;
            originDistrict=district=Player.district;
            hp=MaxHP;
            rerolls=outfit<4?3:2;
            lives=outfit==11?1:0;
            AddRank(Player.starter,1);
            BeginWave();
            Player.runs++;
        }
        public void Bind(Profile profile,Catalog book) { Player=profile; Book=book; }
        public void Signal(Cue cue,V at,int value=0,int toy=-1,float size=0,V end=default(V))
        {
            Present?.Invoke(new Pulse{cue=cue,p=at,value=value,toy=toy,size=size,end=end});
        }

        // xorshift32 is saved with the shift. A resumed run keeps its next roll.
        public int Roll(int max)
        {
            uint x=(uint)seed;
            x^=x<<13; x^=x>>17; x^=x<<5; seed=(int)x;
            return (int)(x%(uint)max);
        }
        public float Random01() => Roll(65536)/65536f;

        public void Tick(V input,bool dash)
        {
            if(Mode!=Play.Hunt) return;
            const float dt=FixedDelta;
            age+=dt;
            chain-=dt;
            if (chain<=0) combo=0;
            grace-=dt; hurt-=dt; cooldown-=dt; rush-=dt; lifeSteal-=dt; chill-=dt;
            regen+=dt*(rank[57]/5f+(outfit==4?1f/6:0));
            if (regen>=1) { Heal((int)regen); regen-=(int)regen; }
            running=input.Sq>.01f;
            if (input.Sq>1) input=input.Unit;
            if (running)
            {
                heading=input.Unit;
                if (Math.Abs(input.x)>.15f) facingLeft=input.x<0;
            }
            if (dash && cooldown<=0)
            {
                pounce=.166f; cooldown=DashDelay; grace=Math.Max(grace,.32f);
                dashDir=heading; dashes++; Player.dashCount++;
                Signal(Cue.Dash,cat);
            }
            if (pounce>0)
            {
                cat=(cat+dashDir*(520*dt)).OnRoof(10);
                pounce-=dt;
                foreach (var m in foes)
                {
                    if(!m.Ready || m.dashHit==dashes || !cat.Near(m.p,22+m.size)) continue;
                    m.dashHit=dashes;
                    Hit(m,(20+rank[53]*5)*DamageScale,-1,dashDir);
                }
                if(pounce<=0)Signal(Cue.Burst,cat,0,-1,25);
            }
            else
            {
                cat=(cat+input*(dt*Speed*(chill>0?.64f:1))).OnRoof(10);
                if (running)step+=dt*12;
            }
            if (breakTime<=0)
            {
                waveTime+=dt;
                SpawnTick();
                EnemyTick();
                if (Mode==Play.Over)return;
                ToyTick();
            }
            ShotTick();
            if (Mode==Play.Over)return;
            Reap();
            Collect();
            if (xp>=Needed)
            {
                xp-=Needed; level++;
                Mode=Play.Choose;
                RollOffers(); Signal(Cue.Grow,cat,level);
                return;
            }
            if (breakTime>0)
            {
                breakTime-=dt;
                if (breakTime<=0)
                {
                    if (shopPending) { Mode=Play.Market; RollOffers(); }
                    else AdvanceWave();
                }
            }
            else if (BossRound ? bossDone : waveTime>=WaveLength) ClearWave();
        }
    }
}
