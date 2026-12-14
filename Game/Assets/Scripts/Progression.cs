using System;

namespace NightShift
{
    public sealed partial class Shift
    {
        public void Heal(int amount)
        {
            if(hp>=MaxHP) return;
            hp=Math.Min(MaxHP,hp+amount);
            Signal(Cue.Heart,cat,amount);
        }

        void Hurt(float damage,bool frost=false)
        {
            if(grace>0 || hp<=0) return;
            int loss=Math.Max(1,(int)Math.Round(damage/(1+.13f*rank[55])));
            hp=Math.Max(0,hp-loss);
            grace=.74f; hurt=.22f; combo=0;
            if(frost)chill=1.5f;
            Signal(Cue.Hurt,cat,loss);
            if(hp>0) return;
            if(lives>0)
            {
                lives--; hp=MaxHP*.65f; grace=3; rush=3;
                Signal(Cue.Purr,cat);
            }
            else End();
        }

        public void End()
        {
            if(finished)return;
            Mode=Play.Over;
            finished=true;
            newRecord=Score>Player.bestScore;
            Player.bestWave=Math.Max(wave,Player.bestWave);
            Player.bestTime=Math.Max((int)age,Player.bestTime);
            Player.bestLevel=Math.Max(level,Player.bestLevel);
            Player.bestScore=Math.Max(Score,Player.bestScore);
            Signal(Cue.Finish,cat);
        }

        void Collect()
        {
            for(int i=drops.Count-1;i>=0;i--)
            {
                var g=drops[i];
                g.age+=FixedDelta;
                float attract=Attraction+(g.kind==Loot.Bell ? 30:0);
                if(g.age>.14f && (rush>0 || cat.Near(g.p,attract)))g.pulled=true;
                if(g.pulled)
                {
                    if(g.p.Near(cat,16))
                    {
                        switch(g.kind)
                        {
                            case Loot.Gem:
                                xp+=g.amount*(1+.05f*rank[54]+.18f*rank[60]);
                                Signal(Cue.Pickup,g.p,g.amount); break;
                            case Loot.Heart: Heal(g.amount); break;
                            case Loot.Magnet: PullAll(); Signal(Cue.Burst,cat,0,-1,96); break;
                            case Loot.Bell: PayBell(g.amount); break;
                        }
                        RemoveDrop(i);continue;
                    }
                    float speed=breakTime>0?950:375;
                    g.p+=(cat-g.p).Unit*(speed*FixedDelta);
                }
                drops[i]=g;
            }
        }

        void PayBell(int amount)
        {
            bells+=amount; Player.bells+=amount; Player.totalBells+=amount;
            luck+=amount;
            Signal(Cue.Bell,cat,amount);
            if (luck>=9)
            {
                luck%=9;
                rush=6+Math.Min(6,.5f*rank[61]); grace=Math.Max(1.2f,grace);
                PullAll();
                Signal(Cue.Purr,cat);
                for(int k=0;k<9;k++)
                    Fire(cat,V.Polar(k*Tau/9)*285,slots[0],DamageScale*(36+rank[61]*4),Pattern.Bolt,7,2,16,1);
            }
        }

        void PullAll()
        {
            for(int i=0;i<drops.Count;i++)
            {
                var g=drops[i]; g.pulled=true; drops[i]=g;
            }
        }

        void RemoveDrop(int i)
        {
            int last=drops.Count-1; drops[i]=drops[last]; drops.RemoveAt(last);
        }

        void DropAt(V point,Loot type,int amount)
        {
            // Coalesce loose gems if players stay in one corner for a long time.
            if(drops.Count>=280)
            {
                for(int i=0;i<drops.Count;i++)
                {
                    var d=drops[i];
                    if(d.kind!=type) continue;
                    d.amount+=amount; drops[i]=d; return;
                }
            }
            drops.Add(new Drop {p=point.OnRoof(5),kind=type,amount=amount});
        }

        void Reap()
        {
            for (int i=foes.Count-1;i>=0;i--)
            {
                var m=foes[i];
                if (m.hp>0)continue;
                int last=foes.Count-1;
                foes[i]=foes[last]; foes.RemoveAt(last);
                kills++; Player.defeats++;
                combo++; chain=2; bestCombo=Math.Max(combo,bestCombo);
                Signal(Cue.Spark,m.p,0,m.id,m.size);
                if(m.Boss)
                {
                    bossDone=true; bosses++; Player.bosses++;
                    tickets+=10; DropAt(m.p,Loot.Bell,4); DropAt(m.p+new V(12,0),Loot.Heart,16);
                }
                else if(!m.mini)
                {
                    if(kills%(15+Math.Min(23,wave))==0 || Roll(300)<Math.Min(27,1+rank[61]*2))DropAt(m.p+new V(-5,-5),Loot.Bell,1);
                    if(kills%6==0 || Roll(100)<Math.Min(35,(outfit==7?8:0)+rank[60]*2))tickets++;
                    int pick=Roll(520+Math.Min(800,wave*38));
                    if(pick<5)DropAt(m.p+new V(7,5),Loot.Heart,8);
                    else if(pick<7)DropAt(m.p,Loot.Magnet,1);
                    if(Book.Spirits[m.id].Talent==6 && foes.Count<116)
                    {
                        for(int k=-1;k<=1;k+=2)
                            Spawn(m.id,(m.p+new V(k*12,0)).OnRoof(12),.34f,true);
                    }
                }
                if(!m.mini || Roll(2)==1)DropAt(m.p,Loot.Gem,m.Boss?6:m.elite>0?3:1);
            }
        }

        void ClearWave()
        {
            breakTime=1.35f;
            shopPending=BossRound;
            foreach(var e in foes) if(e.age>0)Signal(Cue.Spark,e.p,0,e.id,5);
            foes.Clear(); shots.Clear();
            PullAll();
            Heal(BossRound?18:6);
            PayBell(BossRound?5:2);
            tickets+=3;
            if(BossRound)rerolls++;
            Signal(Cue.Clear,cat);
        }

        public void AdvanceWave()
        {
            if(Mode==Play.Over || Mode==Play.Choose) return;
            wave++; Mode=Play.Hunt;
            if (shopPending)
            {
                district=(district+1)%Catalog.DistrictCount;
                cycle=(wave-1)/30;
                cat=new V(Width*.5f,Height*.42f);
                shopPending=false;
            }
            BeginWave();
        }

        public bool Reroll()
        {
            if((Mode!=Play.Choose && Mode!=Play.Market) || !CanReroll) return false;
            int price=RerollPrice;
            if(price==0)rerolls--;else tickets-=price;
            RollOffers(); Signal(Cue.Reroll,cat);
            return true;
        }

        void RollOffers()
        {
            bool market=Mode==Play.Market;
            for(int i=0;i<3;i++)
            {
                int id;
                // An owned toy, a fresh toy while there's room, and a passive.
                // Randomize placement below. Never offer an unusable seventh toy.
                if (i==0) id=slots[Roll(count)];
                else if ((i==1 && count<Capacity) || (i==2 && market && count<Capacity && Roll(3)==0))
                {
                    id=Roll(Catalog.ToyCount);
                    while(rank[id]>0 || (i==2 && offers[1].id==id))id=(id+1)%Catalog.ToyCount;
                }
                else if(i==1 && count>1)
                {
                    int slot=Roll(count);
                    if(slots[slot]==offers[0].id)slot=(slot+1)%count;
                    id=slots[slot];
                }
                else id=Catalog.ToyCount+Roll(Catalog.Boosts.Length);
                int rarity=Roll(100);
                int amount=rarity<(market?10:4)?3:rarity<(market?42:22)?2:1;
                offers[i]=new Offer{id=id,amount=amount,cost=market?(7+amount*5+wave):0};
            }
            for (int i=2;i>0;i--)
            {
                int r=Roll(i+1);
                var tmp=offers[i]; offers[i]=offers[r]; offers[r]=tmp;
            }
            offerCount++;
        }

        public bool Choose(int i)
        {
            if ((Mode!=Play.Choose && Mode!=Play.Market) || i<0 || i>2) return false;
            var o=offers[i];
            if (o.sold || tickets<o.cost)return false;
            if(o.IsToy && rank[o.id]==0 && count>=Capacity)return false;
            tickets-=o.cost; o.sold=true; offers[i]=o;
            AddRank(o.id,o.amount);
            if(Mode==Play.Choose)
            {
                Mode=Play.Hunt; grace=Math.Max(grace,.35f);
            }
            else if(count>=Capacity)
            {
                for(int j=0;j<3;j++)
                    if(offers[j].IsToy && rank[offers[j].id]==0 && !offers[j].sold)
                        offers[j].id=Catalog.ToyCount+Roll(Catalog.Boosts.Length);
            }
            return true;
        }

        internal void AddRank(int id,int amount)
        {
            int before=rank[id];
            if (id<Catalog.ToyCount && before==0)
            {
                if (count>=Capacity)throw new InvalidOperationException("All toy slots occupied");
                slots[count]=id; posts[count]=twins[count]=cat; count++;
            }
            rank[id]+=amount;
            if(id==52)Heal(12*amount);
            if(id==55)Heal(4*amount);
            if(id<Catalog.ToyCount)
            {
                Player.toyRanks[id]=Math.Max(Player.toyRanks[id],rank[id]);
                if(before<4 && rank[id]>=4)
                {
                    Player.evolutions++;
                    Signal(Cue.Evolve,cat,rank[id],id);
                    return;
                }
            }
            Signal(Cue.Rank,cat,rank[id],id);
        }
    }
}
