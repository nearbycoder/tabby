using System;
using System.IO;
using NightShift;

// Run the same seeds through a stationary player, a predictable moving player
// and a player who also pounces. Don't assume any of them should win forever.
public static class Balance
{
    const string Root="Game/Assets/Resources/";
    static readonly Catalog Guide=new Catalog(File.ReadAllText(Root+"Toys.txt"),File.ReadAllText(Root+"Spirits.txt"));
    static int Pick(Shift s)
    {
        float priority=0;int choice=-1;
        for(int i=0;i<3;i++)
        {
            var c=s.offers[i];
            if(c.cost>s.tickets||c.sold)continue;
            float value=(c.IsToy?(s.rank[c.id]==0?9:6):c.id==50||c.id==51?7:4)*c.amount;
            if(c.id==52 && s.hp<s.MaxHP*.63f)value+=13;
            if(value>priority){choice=i;priority=value;}
        }
        return choice;
    }
    static void Run(int toy,int mode,int seed,int seconds)
    {
        var p=new Profile {starter=toy};
        var s=new Shift(p,Guide,seed);
        int[] moments=new int[6], ready=new int[6], empty=new int[6], peak=new int[6];
        float first=0,firstHit=0;
        int dmg=0;
        s.Present=evt=>{if(evt.cue==Cue.Hurt){dmg+=evt.value;if(firstHit==0)firstHit=s.age;}};
        for(int t=0;t<seconds*60 && !s.finished;t++)
        {
            if(s.Mode==Play.Choose)
            {
                if(first==0)first=s.age;
                s.Choose(Pick(s));
            }
            if(s.Mode==Play.Market)
            {
                int c;
                while((c=Pick(s))!=-1)s.Choose(c);
                s.AdvanceWave();
            }
            V v=mode==0?new V():(new V(352+172*(float)Math.Sin(s.age*.51),186+105*(float)Math.Cos(s.age*.82))-s.cat)*.2f;
            s.Tick(v,mode>1 && t%176==0);
            if(s.breakTime>0 || s.wave>6 || t%15!=0)continue;
            int r=0;
            foreach(var e in s.foes)if(e.Ready)r++;
            int i=s.wave-1;moments[i]++;ready[i]+=r;if(r==0)empty[i]++;peak[i]=Math.Max(r,peak[i]);
        }
        Console.Write("{0,-13} {1,4} {2,3} {3,3} {4,4} {5,4} {6,4:0} {7,4:0} {8,4} {9,4}",Guide.Toys[toy].Name,(int)s.age,s.wave,s.level,s.kills,s.bells,first,firstHit,dmg,(int)s.hp);
        for(int i=0;i<moments.Length;i++)
            if(moments[i]>0)Console.Write(" | {0,2:0}/{1,2:0}/{2,2:0}",(double)ready[i]/moments[i],peak[i],100.0*empty[i]/moments[i]);
        Console.WriteLine();
    }
    public static void Main(string[] args)
    {
        int seconds=args.Length>0?Int32.Parse(args[0]):210;
        int stride=args.Length>1?Int32.Parse(args[1]):5;
        for(int mode=0;mode<3;mode++)
        {
            Console.WriteLine("\n"+new[]{"Idle","Moving","Pouncing"}[mode]);
            Console.WriteLine("Toy              s   W  Lv    K Bell   Up  Hit  Dmg   HP | mean / peak / empty % by wave");
            for(int toy=0;toy<50;toy+=stride) Run(toy,mode,38+toy*12,seconds);
        }
    }
}
