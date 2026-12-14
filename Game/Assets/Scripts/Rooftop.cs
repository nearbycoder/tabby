using UnityEngine;
using static NightShift.Ink;

namespace NightShift
{
    public sealed partial class NightGame
    {
        static readonly uint[] Accents={0xff8581,0xff86bd,0x54eff3,0x86f696,0xe7afff,0xffbc68,0xfda35e,0xff7348,0xc8a6ff,0x83caff};
        static readonly uint[] TileTints={0xfff6ff,0xffd4fd,0xc0fcff,0xbdeecf,0xd8c8ff,0xffe3d7,0xefdafa,0xffc0c6,0xe5b8ff,0xbbdfff};
        static readonly string[] CityKeys={"city0","city1","city2"};
        static readonly uint[] Tones={Gold,Ice,0xff7554,Plum,Mint};
        V cameraOffset;
        V View(V p)=>p+cameraOffset;
        V CameraCenter()
        {
            float halfX=d.W/2,halfY=d.H/2;
            float x=d.W>=Shift.Width+144?Shift.Width*.5f:Mathf.Clamp(run.cat.x,halfX-72,Shift.Width-halfX+72);
            float y=d.H>=Shift.Height+210?Shift.Height*.5f-22:Mathf.Clamp(run.cat.y-41,halfY-125,Shift.Height-halfY+80);
            return new V(x,y);
        }
        void DrawWorld()
        {
            var center=CameraCenter();
            if(!profile.still && shake>0)center+=V.Polar(idle*183)*shake;
            cameraOffset=new V(Mathf.Round(d.W/2-center.x),Mathf.Round(d.H/2-center.y));
            int district=run.district;
            float x=cameraOffset.x,y=cameraOffset.y;
            uint accent=Accents[district];
            // A distant panorama scrolls more slowly than the lanterns. Extra
            // buildings continue down the sides for tall or ultrawide screens.
            d.Fade(0,0,d.W,d.H,0x15173e,0x080d25);
            float horizon=Mathf.Max(107,y);
            float vw=Mathf.Max(d.W+96,(horizon+42)*2.515f);
            float vh=vw/2.515f;
            float skyX=Mathf.Clamp(d.W/2+(352-center.x)*.16f,d.W-vw/2,vw/2);
            d.Stamp(d.views[district],skyX,vh*.5f-6,vw,vh);
            d.Fade(0,0,d.W,vh,Deep,Deep,.04f,.23f);
            for(int i=0;i<46;i++)
            {
                float sx=Mathf.Repeat(137.183f*i-center.x*.08f,d.W);
                float sy=Mathf.Repeat(43.2f*i-center.y*.13f,horizon);
                d.Icon("flash",sx,sy,i%7==0?5:1.5f,i%3==0?Paper:Ice,.54f+.35f*Mathf.Sin(i+idle*1.6f));
            }
            for(int layer=0;layer<3;layer++)
            {
                float start=-Mathf.Repeat(center.x*(.18f+.12f*layer),512);
                for(float cy=vh-19+layer*16;cy<d.H+80;cy+=106)
                    for(float q=start;q<d.W;q+=512)d.Stamp(CityKeys[layer],q+256,cy,512,160,TileTints[district]);
            }
            d.Fade(0,horizon-5,d.W,d.H,Deep,Deep,.08f,.54f);
            // Wide stone tiles, varied joints and a faint stamped paw in the center.
            const int rw=Shift.Width,rh=Shift.Height;
            d.Box(x-9,y-14,rw+18,rh+37,Deep);
            uint tile=TileTints[district];
            for(int row=0;row<rh/64+1;row++)
                for(int col=0;col<rw/88;col++)
                {
                    float tx=x+col*88,ty=y+row*64;
                    if(tx<-88||tx>d.W||ty<-64||ty>d.H)continue;
                    d.Stamp(d.decks[district,(col*47+row*31+row*col)%4],tx+44,ty+32,88,64);
                }
            d.Icon("emblem",x+rw*.5f,y+rh*.5f,118,0x8c93d6,.20f);
            d.Icon("emblem",x+rw*.5f,y+rh*.5f+1,114,0x7b79b6,.13f);
            for(int u=0;u<5;u++)
            {
                float bx=x+u*142+46,by=y+(u%2==0?118:233);
                d.Glow(bx,by,190,accent,.09f);
                d.Glow(bx+79,by-80,230,0x425edd,.13f);
            }
            for(int k=0;k<4;k++)
            {
                float cx=x+(k%2==0?40:rw-40),cy=y+(k<2?46:rh-46);
                d.Stamp("vent",cx,cy,27,17,White,.78f);
            }
            for(int i=0;i<92;i++)
            {
                float px=x+(i*193+15)%rw,py=y+(i*97+44)%rh;
                if(i%3==1)d.Icon("petal",px,py,3+i%4,White,.57f,i);
                if(i%5==0)
                {
                    d.Box(px,py,3,.85f,0x9496d1,.38f);
                    d.Box(px+4,py+1,2,.8f,0x9496d1,.24f);
                }
            }
            d.Fade(x,y,rw,46,0x0c1335,0x0c1335,.53f,0);
            d.Fade(x,y+rh-40,rw,40,0x0c1335,0x0c1335,0,.36f);
            for(int side=0;side<2;side++)
            {
                float sx=x+(side==0?-8:rw+8);
                d.Box(sx-5,y+3,10,rh,Deep);
                for(int row=0;row<6;row++)d.Stamp("ridge",sx,y+row*64+26,64,18,White,1,side==0?Shift.Pi/2:-Shift.Pi/2);
                for(int j=0;j<4;j++)
                {
                    float tx=sx+(side==0?-39:39),ty=y+j*108+28;
                    d.Stamp((j+district)%3==2?"pine":"sakura",tx,ty,98,110,tile,1,0,side==1);
                    d.Icon("lantern",sx,ty+29,30);
                    d.Glow(sx,ty+27,82,0xff7954,.46f);
                }
            }
            d.Box(x,y+rh,rw,Mathf.Max(0,d.H-y-rh),Deep);
            for(int q=0;q<8;q++)d.Stamp("shop",x+44+q*88,y+rh+47,88,62,tile);
            if(d.H>y+rh+75)
            {
                d.Fade(x,y+rh+57,rw,37,Deep,Deep,0,1);
                for(int q=0;q<8;q++)
                {
                    d.Stamp("ridge",x+44+q*88,y+rh+89,88,26,tile);
                    d.Glow(x+44+q*88,y+rh+130,120,accent,.23f);
                }
            }
            for(int q=0;q<11;q++)
            {
                float tx=x+32+q*64;
                d.Stamp("ridge",tx,y-10,64,26);
                d.Stamp("ridge",tx,y+rh+11,64,26);
                if(q%2==0)
                {
                    d.Box(tx-2,y-48,4,36,Deep);
                    d.Box(tx-1,y-47,1,33,0x65598c);
                    d.Box(tx-4,y-50,9,5,0x342659);
                    if(q!=10)
                    {
                        for (int i=0;i<16;i++)
                        {
                            float a=i/16f,b=(i+1)/16f;
                            d.LineAt(tx+i*8,y-46+Mathf.Sin(a*Shift.Pi)*13,tx+i*8+8,y-46+Mathf.Sin(b*Shift.Pi)*13,1.3f,Deep);
                            if(i%4==2)d.Icon("flash",tx+i*8,y-46+Mathf.Sin(a*Shift.Pi)*13,3,Gold);
                        }
                    }
                }
                float ly=y-(q%2==0?33:24);
                d.Glow(tx,ly,70,0xff593c,.65f);
                d.Stamp("lantern",tx,ly,14,25,White,1,profile.still?0:.06f*Mathf.Sin(iTime+q));
                d.Glow(tx,y+1,135,accent,.27f);
                d.Stamp("bloom",tx,y+12,32,91,0xff9167,.16f);
                if(q%3!=0)
                {
                    d.Icon("lantern",tx,y+rh+29,27);
                    d.Glow(tx,y+rh+27,83,0xff734f,.49f);
                }
            }
            Actors();
            if(!profile.still)
                for(int j=0;j<21;j++)
                {
                    float tx=Mathf.Repeat(53.4f*j-iTime*14+Mathf.Cos(j+iTime)*9-center.x*.5f,d.W);
                    float ty=Mathf.Repeat(125.36f*j+iTime*(9+j%8)-center.y*.6f,d.H);
                    if(district==0 || district==3 || district==6)d.Icon("petal",tx,ty,3+j%4,White,.52f,j+iTime*1.1f);
                    else d.Icon("flash",tx,ty,2+j%5,accent,.66f,j+iTime*.34f);
                }
            if(run.hurt>0)
            {
                float intensity=run.hurt*2;
                d.Fade(0,0,d.W,65,Coral,Coral,intensity,0);
                d.Fade(0,d.H-65,d.W,65,Coral,Coral,0,intensity);
            }
        }
        float iTime=>run.age;
        Ink.Image ToyImage(int toyId)=>profile.simple?d.smallToys[toyId]:d.toys[toyId];

        void Actors()
        {
            float t=iTime;
            V me=View(run.cat);
            foreach(var drop in run.drops)
            {
                V p=View(drop.p);
                float bob=Mathf.Sin(4*drop.age)*1.3f;
                bool gem=drop.kind==Loot.Gem;
                var art=gem?d.Get("xp"):drop.kind==Loot.Heart?d.Get("heart"):drop.kind==Loot.Bell?d.toys[10]:d.toys[16];
                uint c=gem?Ice:drop.kind==Loot.Heart?Coral:Gold;
                d.Glow(p.x,p.y,gem?20:35,c,gem?.45f:.68f);
                d.Icon(art,p.x,p.y+bob,gem?(drop.amount==1?10:14):17);
                if(!gem)d.Icon("flash",p.x+6,p.y-5,6+bob*2,Paper);
            }
            foreach(var b in run.shots)
            {
                V q=View(b.p);
                if(b.type==Pattern.Hazard)
                {
                    float pct=Mathf.Min(1,b.age/b.delay);
                    d.Icon("round",q.x,q.y,b.radius*2,Coral,.17f);
                    d.Icon("ring",q.x,q.y,b.radius*2,Coral,.95f);
                    d.Icon("round",q.x,q.y,pct*b.radius*2,Coral,.32f);
                    d.Icon("cross",q.x,q.y,11,Paper);
                }
                if(b.type==Pattern.Trap)
                {
                    float fade=Mathf.Clamp01(1-b.age/b.life);
                    d.Icon("ring",q.x,q.y,b.radius*.94f,Tones[b.toy%5],.25f*fade);
                    d.Icon(ToyImage(b.toy),q.x,q.y,16,White,.37f+.59f*fade);
                }
                if(b.type==Pattern.Falling)d.Icon("ring",q.x,q.y,b.radius*2,Tones[b.toy%5],.44f);
            }
            foreach(var m in run.foes)
            {
                V p=View(m.p);
                if(m.Boss && (p.x<d.L+5 || p.x>d.R-5 || p.y<d.T+18 || p.y>d.B-8))
                {
                    float bx=Mathf.Clamp(p.x,d.L+20,d.R-20),by=Mathf.Clamp(p.y,d.T+84,d.B-73);
                    float angle=(p-new V(bx,by)).Angle;
                    d.Icon("round",bx,by,30,Deep,.88f);
                    d.Icon(d.illustrated[m.id],bx,by,24);
                    d.Icon("play",bx+Mathf.Cos(angle)*15,by+Mathf.Sin(angle)*15,10,Coral,1,angle);
                }
                if(p.x< -60 || p.x>d.W+60 || p.y< -60 || p.y>d.H+60)continue;
                int type=catalog.Spirits[m.id].Move;
                if(m.age<0)
                {
                    float pct=Mathf.Clamp01(1+m.age/.58f);
                    float r=m.Boss?69:25;
                    d.Icon("ring",p.x,p.y,r,Coral,.41f+.52f*pct);
                    d.Icon("flash",p.x,p.y,12*(1-pct),Coral);
                    d.Icon(d.illustrated[m.id],p.x,p.y-4,r*.92f,White,.6f*pct,0,p.x>me.x);
                    continue;
                }
                float hop=type==2?Mathf.Max(0,Mathf.Sin((m.age%1.48f)/.61f*Shift.Pi))*7:0;
                float bob=profile.still?0:-Mathf.Abs(Mathf.Sin(m.age*(m.Boss?2.5f:5)+m.serial))*2.8f-hop;
                float size=m.size*(m.Boss?3.13f:3.17f);
                float y=p.y+bob-m.size*.36f;
                d.Stamp("round",p.x,p.y+m.size*.72f,size*.80f,size*.3f,Deep,.59f);
                if(m.elite!=0)
                {
                    d.Glow(p.x,y,size*2,Gold,.61f);
                    d.Icon("flash",p.x,y-size*.62f,9,Gold);
                }
                if(m.Boss)
                {
                    uint flame=m.phase==2?Coral:m.phase==1?Gold:Plum;
                    d.Glow(p.x,y,size*1.68f,flame,.52f);
                    if(m.windup>0)
                    {
                        d.Icon("ring",p.x,y,size*(1+m.windup*.65f),flame,.87f);
                        d.Icon("ring",p.x,y,size*1.09f,Paper,.46f);
                    }
                    // The winding sparks anticipate the next volley.
                    if(m.attack<.55f)
                    {
                        for(int j=0;j<6;j++)
                        {
                            V at=new V(p.x,y)+V.Polar(Shift.Tau*j/6+(profile.still?0:t*2.3f))*(size*.54f+29*m.attack);
                            d.Glow(at.x,at.y,22,Coral,.74f);
                            d.Icon(d.omens[m.id/12],at.x,at.y,13,White,.97f);
                        }
                    }
                }
                else if(!m.mini && m.attack>0 && m.attack<.42f)
                {
                    // Mark ranged spirits during their wind-up. Mobile players
                    // can see which side a shot will come from before it leaves.
                    int talent=catalog.Spirits[m.id].Talent;
                    if(talent==1 || talent==2 || talent==3 || talent==7)
                    {
                        V spot=p+(me-p).Unit*(size*.48f);
                        float amount=1-m.attack/.42f;
                        d.Glow(spot.x,spot.y,22,Coral,.78f);
                        d.Icon("ring",spot.x,spot.y,18-amount*9,talent==3?Plum:Coral,.74f);
                        d.Icon("flash",spot.x,spot.y,5+amount*6,Paper);
                    }
                }
                if(m.warning>0)
                {
                    var aim=View(type==10?m.point:m.p+m.aim*95);
                    if(type!=10)d.LineAt(p.x,p.y,aim.x,aim.y,5,Coral,.58f);
                    d.Icon("ring",aim.x,aim.y,25,Coral);
                    d.Text("!",p.x,y-size*.74f,1.65f,Coral,0,true,0,1,true);
                }
                if(!m.Boss && catalog.Spirits[m.id].Talent==8)
                {
                    var s=View(run.Satellite(m));
                    d.Icon("ring",p.x,p.y,52,Coral,.22f);EnemyOrb(s,4,Coral);
                }
                float tilt=profile.still?0:(type==8||type==4?m.aim.x*.1f:Mathf.Sin(m.age*4+m.serial)*.049f);
                bool flip=m.p.x>run.cat.x;
                var art=profile.simple?d.pocket[m.id,(int)(m.age*6)%4]:d.illustrated[m.id];
                if(profile.simple)size*=1.2f;
                d.Icon(art,p.x,y,size,m.cold>0?0x92f4ff:m.burn>0?0xffc5a9:White,1,tilt,flip,m.flash>0?(m.Boss?.22f:.5f):0);
                if(m.burn>0)d.Icon("flash",p.x+size*.36f,y-size*.25f,8+Mathf.Sin(m.age*10)*3,Mango);
                if(m.cold>0)d.Icon("flash",p.x-size*.36f,y-size*.25f,7,Ice,1,.75f);
                if(m.hp<m.maxHp && !m.Boss && (m.elite!=0 || m.maxHp>52))
                {
                    d.Box(p.x-9,p.y+size*.45f,18,2,Deep);
                    d.Box(p.x-9,p.y+size*.45f,18*Mathf.Clamp01(m.hp/m.maxHp),1.5f,Coral);
                }
            }
            for(int i=0;i<run.count;i++)
            {
                int id=run.slots[i],family=id/5;
                if(family!=1 && family!=5 && family!=9)continue;
                int amount=family==1?run.Satellites(id):run.rank[id]>=4?2:1;
                for(int j=0;j<amount;j++)
                {
                    V q=View(family==1?run.Orbit(i,j):family==5?run.Buddy(i,j):j==0?run.posts[i]:run.twins[i]);
                    d.Glow(q.x,q.y,28,Tones[id%5],.65f);
                    if(id==(int)Charm.IceCastle && run.rank[id]>=4)
                        d.Icon("ring",q.x,q.y,110*run.Range,Ice,.24f);
                    d.Icon(ToyImage(id),q.x,q.y,family==1?18:21,White,1,family==1?t*2:0);
                }
            }
            DrawCat(me);
            foreach(var b in run.shots)
            {
                V p=View(b.p);
                if(b.type==Pattern.Enemy)
                {
                    uint signal=b.phase==1?Plum:Coral;
                    if(b.omen>0 && !profile.simple)
                    {
                        float diameter=b.radius*2+7;
                        d.LineAt(p.x,p.y,p.x-b.velocity.x*.092f,p.y-b.velocity.y*.092f,b.radius*1.5f,signal,.53f);
                        d.Glow(p.x,p.y,35,signal,.85f);
                        d.Icon("round",p.x,p.y,diameter+2,Deep);
                        d.Icon("round",p.x,p.y,diameter,signal);
                        d.Icon(d.omens[b.omen-1],p.x,p.y,diameter-1,White,1,profile.still?0:Mathf.Sin(7*b.age)*.19f);
                    }
                    else EnemyOrb(p,b.radius,signal);
                    continue;
                }
                if(b.Hostile || b.type==Pattern.Trap || b.type==Pattern.Pulse)continue;
                uint color=Tones[b.toy%5];
                d.Glow(p.x,p.y,23,color,.52f);
                if(b.type==Pattern.Falling)
                {
                    float h=94*(1-b.age/b.life);
                    d.Icon(ToyImage(b.toy),p.x,p.y-h,23,White,1,b.age*5);
                }
                else
                {
                    d.LineAt(p.x,p.y,p.x-b.velocity.x*.065f,p.y-b.velocity.y*.065f,b.radius*.69f,color,.44f);
                    if(b.toy/5==5||b.toy/5==9)
                    {
                        d.Icon("round",p.x,p.y,9,color);d.Icon("flash",p.x,p.y,13,Paper);
                    }
                    else if(b.phase==1 && b.radius>=16)d.Icon(d.cats[run.outfit,9],p.x,p.y,31,Gold,.81f,0,b.velocity.x<0);
                    else d.Icon(ToyImage(b.toy),p.x,p.y,b.type==Pattern.Return?19:14,White,1,
                        b.type==Pattern.Return?b.age*10:b.velocity.Angle);
                }
            }
            DrawEffects();
        }

        void EnemyOrb(V p,float r,uint color)
        {
            d.Glow(p.x,p.y,31,color,.8f);
            d.Icon("round",p.x,p.y,r*2+4,Deep);
            d.Icon("round",p.x,p.y,r*2+2,color);
            d.Icon("round",p.x,p.y,r*1.05f,Paper);
        }
        void DrawCat(V at)
        {
            float x=at.x,y=at.y-7;
            d.Stamp("round",x,y+17,31,10,Deep,.65f);
            if(run.grace>0 || run.rush>0)
            {
                d.Icon("ring",x,y,48,run.rush>0?Gold:Ice,.57f);
                d.Glow(x,y,88,run.rush>0?Gold:Ice,.54f);
            }
            d.Glow(x,y,60,Gold,.26f);
            int anim=run.pounce>0?9:run.hurt>0?10:run.breakTime>0?11:run.running?3+(int)run.step%6:iTime%4<.15f?2:(int)(iTime*2)%2;
            d.Icon(d.cats[run.outfit,anim],x,y,43,White,1,0,run.facingLeft,run.hurt>.13f?.58f:0);
            d.Icon("down",x,y-25+Mathf.Sin(iTime*4),10,Gold);
            if(run.hp<run.MaxHP || run.cooldown>0)
            {
                d.Box(x-14,y+19,28,4,Deep);
                d.Box(x-13,y+20,26*run.hp/run.MaxHP,2,run.hp<run.MaxHP*.3f?Coral:Mint);
            }
        }
    }
}
