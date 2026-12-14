using System;
using System.IO;
using System.Collections.Generic;
using NightShift;

public static class Simulation
{
    const string Root = "Game/Assets/Resources/";
    static readonly Catalog Book = new Catalog(File.ReadAllText(Root+"Toys.txt"),File.ReadAllText(Root+"Spirits.txt"));
    static int checks;
    static void Check(bool value,string label)
    {
        checks++;
        if(!value)throw new Exception(label);
    }
    static Shift New(int toy=0,int area=0,int seed=12)
    {
        var p=new Profile {starter=toy,district=area};
        return new Shift(p,Book,seed);
    }

    static void Assets()
    {
        var sheet=new HashSet<string>();
        foreach(var f in new[]{"AtlasMap","IllustratedMap"})
        foreach(var line in File.ReadAllLines(Root+f+".txt"))
        {
            var fields=line.Split(' ');
            Check(sheet.Add(fields[0]),"Duplicate sprite "+line);
            Check(int.Parse(fields[1])+int.Parse(fields[3])<=(f=="AtlasMap"?4096:2048) &&
                int.Parse(fields[2])+int.Parse(fields[4])<=2048,"Out of sheet "+line);
        }
        var names=new HashSet<string>();var actions=new HashSet<int>();
        for(int district=0;district<10;district++)
        {
            var s=New(0,district);
            foreach(var m in s.foes)Check(m.id/12==district,"Wrong starting district");
            Check(sheet.Contains("omen"+district),"Missing boss motif");
            for(int variation=0;variation<4;variation++)Check(sheet.Contains("deck"+district+"_"+variation),"Missing deck");
        }
        for(int i=0;i<120;i++)
        {
            Spirit spec=Book.Spirits[i];
            Check(names.Add(spec.Name) && actions.Add(spec.Move*10+spec.Talent),"Duplicate spirit "+i);
            Check(sheet.Contains("enemy"+i),"Missing illustrated spirit "+i);
            for(int k=0;k<4;k++)Check(sheet.Contains("mob"+i+"_"+k),"Missing frame "+i);
        }
        for(int i=0;i<50;i++)
            Check(names.Add(Book.Toys[i].Name) && sheet.Contains("toy"+i) && sheet.Contains("item"+i),"Missing toy "+i);
        for(int i=0;i<12;i++)
        {
            Check(sheet.Contains("portrait"+i),"Missing portrait "+i);
            Check(sheet.Contains(Catalog.Boosts[i].Art),"Missing perk "+i);
            for(int k=0;k<12;k++)Check(sheet.Contains("cat"+i+"_"+k),"Missing cat frame "+i);
        }
    }

    static void Toys()
    {
        for(int id=0;id<50;id++)
        {
            var s=New(id);
            int hits=0;
            s.Present=e=>{if(e.cue==Cue.Pop || e.cue==Cue.Crit) hits++;};
            for(int rank=1;rank<=7;rank+=3)
            {
                if(rank>1)s.AddRank(id,3);
                Check(s.rank[id]==rank && s.count==1,"Rank failed "+id);
                s.grace=60; s.foes.Clear();s.shots.Clear();s.drops.Clear();s.spawn=60;
                float basePower=s.Power(id);
                var m=s.Spawn(0,s.cat+new V(36,0),0);m.speed=0;m.hp=100000;
                hits=0;
                for(int j=0;j<240;j++)s.Tick(new V(),false);
                Check(hits>0 && m.hp<100000,Book.Toys[id].Name+" failed to hit in isolation, rank "+rank);
                Check(rank==1 || basePower>Book.Toys[id].Damage,"Power growth "+id);
                Check(s.Player.evolutions==(rank<4?0:1),"Evolution count "+id);
            }
        }
        Console.WriteLine("50/50 toys hit before evolution, on evolution and at rank 7");
    }

    static void Spirits()
    {
        for(int id=0;id<120;id++)
        {
            var s=New();s.foes.Clear();s.shots.Clear();
            s.spawn=100; s.grace=60; s.timers[0]=60;
            var enemy=s.Spawn(id,s.cat+new V(160,0),0);var start=enemy.p;
            for(int i=0;i<720;i++)s.Tick(new V(),false);
            Check((enemy.p-start).Sq>9,"Spirit does not move "+id);
            Check(enemy.p.x>=0 && enemy.p.y>=0 && enemy.p.x<Shift.Width && enemy.p.y<Shift.Height,"Coordinates "+id);
            Check(s.Player.encountered[id]>=1,"Encounter missing "+id);
            if(id%12==11)Check(enemy.cycle>0,"No boss attack "+id);
        }
        Console.WriteLine("120/120 spirits simulated, including 10 boss patterns");
    }

    static void ProfileAndMarket()
    {
        var p=new Profile();
        Check(p.outfit==0 && Catalog.Wardrobe[0].Name=="Gizmo" && Catalog.Coats[0]=="Orange","Starter");
        Check(!p.Wear(4) && p.bells==0,"No overdraft");
        for (int i=0;i<12;i++)
        {
            p.bells+=Catalog.Wardrobe[i].Cost;
            Check(p.Wear(i) && p.bells==0 && p.Owns(i) && p.Wear(i),"Outfit "+i);
        }
        var s=New();
        var before=s.cat;
        s.Tick(V.Right,true);
        for(int t=0;t<10;t++)s.Tick(V.Right,true);
        Check(s.dashes==1 && s.cat.x-before.x>75,"Pounce movement and cooldown");
        s.grace=500;
        for(int i=0;i<90;i++)
        {
            s.xp=s.Needed;
            s.Tick(V.Right,false);
            Check(s.Mode==Play.Choose,"No forced draft");
            var picked=new HashSet<int>();
            foreach(var o in s.offers) {
                Check(picked.Add(o.id),"Repeated card");
                Check(!o.IsToy||s.count<6||s.rank[o.id]>0,"Full inventory offering a seventh toy");
            }
            Check(s.Choose(i%3),"Draft could not be taken");
            Check(!s.Choose(0),"Double pick");
        }
        Check(s.count==6 && s.level==91,"Long progression");
        var b=New();
        b.grace=999;
        for(int i=0;i<2;i++){b.waveTime=b.WaveLength;b.Tick(new V(),false);for(int j=0;j<90;j++)b.Tick(new V(),false);}
        Check(b.wave==3 && b.BossRound,"Boss progression");
        b.foes[0].hp=0;
        for(int i=0;i<120;i++)
        {
            if(b.Mode==Play.Choose)b.Choose(0);
            b.Tick(new V(),false);
        }
        Check(b.Mode==Play.Market && b.bosses==1 && b.Player.bells==b.bells,"Market reached");
        b.tickets=100;
        Check(b.Choose(0)&&!b.Choose(0),"No repeated buy");
        int price=b.RerollPrice, wallet=b.tickets;
        Check(b.Reroll() && b.tickets==wallet-price,"Reroll price");
        b.AdvanceWave();
        Check(b.district==1 && b.wave==4,"Next district");
        b.End();b.End();Check(b.Player.bestWave==4 && b.newRecord,"Records are idempotent");
        Console.WriteLine("Wardrobe, currency, pounce, drafting, market and continuing passed");
    }

    static int Pick(Shift s)
    {
        float best=-1;int choice=0;
        for(int i=0;i<3;i++)
        {
            Offer o=s.offers[i];
            if(o.sold || o.cost>s.tickets) continue;
            float value=o.IsToy?(s.rank[o.id]==0?10:6):o.id==50 || o.id==51?6:4;
            if(s.hp<s.MaxHP*.65f && o.id==52)value+=10;
            if(o.IsToy && s.rank[o.id]<4 && s.rank[o.id]+o.amount>=4)value+=3;
            if (value*o.amount>best){best=value*o.amount;choice=i;}
        }
        return best<0?-1:choice;
    }

    static void LongRun(int toy,int maxSeconds,bool assisted)
    {
        var s=New(toy,0,toy+552);
        int level=0,kills=0;
        for(int tick=0; tick<maxSeconds*60 && s.Mode!=Play.Over; tick++)
        {
            if(s.Mode==Play.Choose)s.Choose(Pick(s));
            if(s.Mode==Play.Market){
                int p;
                while((p=Pick(s))>=0)s.Choose(p);
                s.AdvanceWave();
            }
            if(assisted)s.grace=10;
            var target=new V(352+(float)Math.Sin(s.age*.49)*173,180+(float)Math.Sin(s.age*.85)*102);
            var steer=(target-s.cat)*.3f;
            s.Tick(steer,tick%173==0);
            Check(s.foes.Count<150 && s.shots.Count<=520 && s.drops.Count<290,"Unbounded population");
            if(tick%1200==0)
            {
                Check(s.level>=level && s.kills>=kills && !float.IsNaN(s.hp),"Invalid growth");
                level=s.level;kills=s.kills;
            }
        }
        Console.WriteLine("{0,-15} {1,5:0}s  wave {2,2}  level {3,3}  defeats {4,5}  bosses {5}  bells {6}  {7}",
             Book.Toys[toy].Name,s.age,s.wave,s.level,s.kills,s.bosses,s.bells,assisted?"invulnerable":"standard");
        if(assisted)Check(s.wave>30 && s.cycle>=1 && s.level>50 && s.bosses>=10,"Did not wrap the districts");
    }
    public static void Main()
    {
        Assets();Toys();Shift.CheckTricks(Book,Check);Spirits();ProfileAndMarket();
        for(int i=0;i<50;i+=5)LongRun(i,420,false);
        LongRun(0,1550,true);
        Console.WriteLine(checks+" assertions passed");
    }
}
