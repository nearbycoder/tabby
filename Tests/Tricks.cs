using System;
using System.Collections.Generic;

namespace NightShift
{
    // This file is compiled into the standalone test executable only. Using the
    // partial type lets these checks run individual attack ticks with a known
    // target, without exposing any test command or unearned ranks in the game.
    public sealed partial class Shift
    {
        public static void CheckTricks(Catalog book,Action<bool,string> check)
        {
            var hints=new HashSet<string>();
            for(int id=0;id<Catalog.ToyCount;id++)
            {
                var name=book.Toys[id].Name;
                string code=name.Replace("-","").Replace(" ","");
                check(code.Equals(((Charm)id).ToString(),StringComparison.OrdinalIgnoreCase),"Charm index "+name);
                check(hints.Add(book.Toys[id].Trick),"Missing individual description "+name);
                var s=new Shift(new Profile{starter=id},book,42);
                s.AddRank(id,3);
                s.foes.Clear();s.shots.Clear();s.spawn=100;s.hp=20;
                check(s.Probe(id),"Rank four trick failed for "+name+" / "+book.Toys[id].Trick);
            }
            Console.WriteLine("50/50 individual rank four tricks verified");
        }

        Mob Dummy(float x)
        {
            var mob=Spawn(0,cat+new V(x,0),0);
            mob.hp=mob.maxHp=10000;mob.speed=0;seed=1;
            return mob;
        }
        void Timed(int id,Pattern kind,V point,float remaining,int phase=0)
        {
            Fire(point,new V(),id,10,kind,5,.6f+remaining,48,phase);
            var b=shots[0];b.age=.6f;shots[0]=b;
        }
        bool Probe(int id)
        {
            var m=Dummy(36);
            Mob a,b;
            int bursts=0,leap=0;
            Present=e=>{
                if(e.cue==Cue.Burst)bursts++;
                if(e.cue==Cue.Electric)leap=Math.Max(leap,e.value);
            };
            switch((Charm)id)
            {
                case Charm.LuckyFish:
                    Fire(new V(1,100),new V(-200,0),id,10,Pattern.Bolt,1,2,6,2);
                    ShotTick();return shots.Count==1 && shots[0].phase==3 && shots[0].velocity.x>0;
                case Charm.SnowPea:
                    ToyTick();return shots[0].hits==4;
                case Charm.HotSauce:
                    Fire(m.p,new V(),id,10,Pattern.Bolt,1,1,6);
                    ShotTick();return bursts==1 && m.hp<9988;
                case Charm.StarCandy:
                    a=Dummy(165);Hit(m,20,id,V.Right);return a.hp<10000;
                case Charm.CloverCoin:
                    DropAt(cat,Loot.Gem,1);DropAt(cat,Loot.Heart,1);
                    ToyTick();ShotTick();return drops[0].pulled && !drops[1].pulled;
                case Charm.YarnBall:
                    return Satellites(id)==6;
                case Charm.GlacierRing:
                    Hit(m,20,id,V.Right);return m.cold==3;
                case Charm.Sunflower:
                    Hit(m,20,id,V.Right);return m.burn>2.9f;
                case Charm.DiscoBall:
                    a=Dummy(84);Hit(m,20,id,V.Right);return a.hp<9987;
                case Charm.MoonPearl:
                    Hit(m,20,id,V.Right);return hp==21 && lifeSteal<.5f;
                case Charm.JingleBell:
                    a=Dummy(95);ToyTick();return a.push.x>m.push.x;
                case Charm.PolarPlug:
                    a=Dummy(175);ToyTick();return a.hp<10000;
                case Charm.LavaLamp:
                    a=Dummy(85);ToyTick();return 10000-a.hp>Power(id)*.83f;
                case Charm.CloudNine:
                    for(int i=1;i<8;i++)Dummy(36+35*i);
                    ToyTick();return leap==6;
                case Charm.LuckyBamboo:
                    Hit(m,20,id,V.Right);return hp==22;
                case Charm.PuddingCup:
                    ToyTick();return shots[0].radius>56 && shots[1].radius==65;
                case Charm.SnowGlobe:
                    ToyTick();return shots.Count==3 && shots[2].life>.85f;
                case Charm.FireComet:
                    a=Dummy(76);Blast(m.p,45,id,20);return m.hp<9970 && a.hp>9970;
                case Charm.SodaPop:
                    ToyTick();return shots.Count==3 && shots[2].p.Near(cat,1);
                case Charm.MatchaMug:
                    DropAt(m.p,Loot.Bell,1);Blast(m.p,45,id,20);return drops[0].pulled;
                case Charm.BassDrum:
                    Blast(cat,65,id,20);return m.push.x>200;
                case Charm.MintBubble:
                    m.p=cat+V.Right*104;ToyTick();return m.hp<10000;
                case Charm.Volcano:
                    Timed(id,Pattern.Pulse,cat,0);ShotTick();return shots.Count==3 && shots[0].type==Pattern.Bolt;
                case Charm.BoomBox:
                    ToyTick();return shots.Count==2 && shots[1].life>.5f;
                case Charm.TempleGong:
                    m.id=11;ToyTick();return hp==23;
                case Charm.HoneyBee:
                    ToyTick();return shots[0].hits==5;
                case Charm.SnowFinch:
                    float wait=Period(id);running=true;return Math.Abs(wait*.8f-Period(id))<.0001f;
                case Charm.PocketDrake:
                    ToyTick();return shots.Count==6;
                case Charm.RoboMouse:
                    Fire(cat,new V(0,-96),id,10,Pattern.Bolt,2,1,5);
                    ShotTick();return shots[0].velocity.x>10;
                case Charm.JadeTurtle:
                    ToyTick();return shots[0].radius==10 && shots[0].power>Power(id)*1.24f;
                case Charm.PawMitt:
                    for(int i=0;i<3;i++)Bolt(m,V.Right);
                    Swipe(V.Right,id,10);return shots.Count==1;
                case Charm.FrostFan:
                    m.p=cat+V.Right*95;ToyTick();return m.hp<10000;
                case Charm.SizzleWand:
                    Hit(m,20,id,V.Right);return m.power==5;
                case Charm.NeonRibbon:
                    a=Dummy(92);b=Dummy(149);
                    Hit(m,20,id,V.Right);return a.hp<10000 && b.hp<10000;
                case Charm.PalmFrond:
                    DropAt(cat+V.Right*110,Loot.Bell,1);ToyTick();return drops[0].pulled;
                case Charm.Jackbox:
                    Timed(id,Pattern.Trap,m.p,3);ShotTick();return shots.Count==4 && shots[0].type==Pattern.Bolt;
                case Charm.IceTray:
                    ToyTick();return shots[0].life==9;
                case Charm.ChiliOil:
                    Timed(id,Pattern.Trap,m.p,3);ShotTick();return shots.Count==1 && shots[0].type==Pattern.Falling;
                case Charm.PopRocks:
                    Timed(id,Pattern.Trap,m.p+V.Right*45,3);ShotTick();return bursts==1;
                case Charm.CatnipBag:
                    Timed(id,Pattern.Trap,m.p+V.Right*70,3);ShotTick();return m.p.x>cat.x+36;
                case Charm.YoYo:
                    Timed(id,Pattern.Return,m.p,1,1);ShotTick();return m.hp==9980;
                case Charm.ArcticDisc:
                    ToyTick();return shots[0].radius==15 && shots[0].velocity.Length>330;
                case Charm.FireKite:
                    Timed(id,Pattern.Return,m.p,1);ShotTick();return bursts==1;
                case Charm.PaperPlane:
                    Timed(id,Pattern.Return,m.p,1);ShotTick();return shots.Count==3;
                case Charm.DuckFloat:
                    foes.Clear();Timed(id,Pattern.Return,cat,1,1);ShotTick();return hp==21;
                case Charm.Pinwheel:
                    ToyTick();return shots.Count==4 && V.Dot(shots[0].velocity,shots[1].velocity)<0;
                case Charm.IceCastle:
                    ToyTick();return m.cold>0;
                case Charm.FestivalLamp:
                    Fire(m.p,new V(),id,10,Pattern.Bolt,1,1,6);
                    ShotTick();return 10000-m.hp>14;
                case Charm.PlasmaTV:
                    m.elite=1;Hit(m,20,id,V.Right);return m.hp==9970;
                case Charm.LuckyPot:
                    for(int n=0;n<8;n++)Hit(m,10,id,V.Right);
                    return tickets==1;
                default:return false;
            }
        }
    }
}
