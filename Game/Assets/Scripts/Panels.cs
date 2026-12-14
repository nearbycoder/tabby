using System;
using UnityEngine;
using static NightShift.Ink;

namespace NightShift
{
    public sealed partial class NightGame
    {
        void Offers()
        {
            bool market=run.Mode==Play.Market;
            bool vertical=Narrow;
            float width=Mathf.Min(d.R-d.L-28,vertical?368:559);
            float h=vertical?Mathf.Min(d.B-d.T-12,568):319;
            float top=CY-h/2;
            d.Text(market?"NIGHT MARKET":"LEVEL UP!",CX,top+16,vertical?2.5f:3.1f,Gold,0,true,width,1,true);
            d.Text(market?"Spend tickets or head to the next rooftop":"Level "+run.level+"   /   Choose one upgrade",
                CX,top+40,1.32f,Paper,0,true,width-10,1,true);
            float cw=vertical?width:(width-24)/3;
            float ch=vertical?(h-136)/3:196;
            for(int i=0;i<3;i++)
            {
                var offer=run.offers[i];int id=offer.id;bool isToy=offer.IsToy;
                float cx=vertical?CX:CX+(i-1)*(cw+12);
                float y=top+60+(vertical?i*(ch+9):0),x=cx-cw/2;
                uint glow=offer.amount==3?Gold:offer.amount==2?Plum:Ice;
                bool hot=pad.Hot("pick"+i,new Rect(x-2,y-3,cw+4,ch+6))&&!offer.sold;
                if(hot)y-=2;
                if(hot)d.Cut(x-4,y-4,cw+8,ch+10,glow,1,6);
                d.Panel(x,y,cw,ch,offer.sold?Navy:Pool,hot?Paper:glow);
                if (offer.sold)
                {
                    d.Icon("tick",cx,y+ch*.36f,24,Mint);
                    d.Text("TAKEN",cx,y+ch*.62f,1.64f,Gray,0,true,cw-10);continue;
                }
                string label=offer.Name(catalog);
                float artSize=vertical?Math.Min(85,ch*.7f):68;
                float artX=vertical?x+cw*.17f:cx,artY=y+(vertical?ch*.5f:57);
                d.Glow(artX,artY,artSize*1.8f,glow,.36f);
                d.Icon(offer.Icon,artX,artY+(profile.still?0:Mathf.Sin(idle*3+i)),artSize);
                int n=run.rank[id];
                bool evolution=isToy && n<4 && n+offer.amount>=4;
                string before=isToy&&n==0?"NEW TOY":evolution?"EVOLUTION":isToy?"TOY":"PERK";
                string rank=before+"  +"+offer.amount;
                float col=vertical?cw*.61f:cw-12;
                float mid=vertical?x+cw*.655f:cx;
                d.Text(rank,mid,y+(vertical?ch*.13f:12),1.11f,evolution?Gold:glow,0,true,col);
                d.Text(label,mid,y+(vertical?ch*.32f:102),1.62f,White,0,true,col,1,true);
                string desc=isToy?(evolution?catalog.Toys[id].Evolution:catalog.Toys[id].Action):Catalog.Boosts[id-50].Description;
                string info=isToy?(evolution?catalog.Toys[id].Trick:catalog.Toys[id].Effect+"  /  Rank "+(n+offer.amount)):"Rank "+(n+offer.amount);
                d.Text(desc,mid,y+(vertical?ch*.49f:121),1.09f,Paper,0,false,col);
                d.Text(info,mid,y+(vertical?ch*.64f:138),1.13f,evolution?Gold:Gray,0,true,col);
                float footY=y+ch-(vertical?ch*.16f:23);
                bool poor=market&&run.tickets<offer.cost;
                float bh=vertical?Math.Min(24,ch*.24f):28;
                d.Cut(mid-col*.47f,footY-bh/2,col*.94f,bh,poor?Slate:hot?glow:0x364480,1,3);
                d.Text(market?offer.cost+" tickets":"Take",mid,footY,1.24f,poor?Gray:hot?Navy:Paper,0,true,col-24);
                d.Text((i+1).ToString(),mid-col*.47f+9,footY,1,hot&&!poor?Navy:Gray,0,true,9);
            }
            float line=top+h-23;
            string roll=run.RerollPrice==0?"Reroll ("+run.rerolls+")":"Reroll -"+run.RerollPrice;
            float bW=vertical?98:119;
            Button("roll",roll,CX-(market?bW*.6f:0),line,bW,25,false,"load",!run.CanReroll,1.23f);
            if(market)Button("next","Next roof",CX+bW*.6f,line,bW,25,true,"play",false,1.22f);
            float funds=CX-width/2+(vertical?17:23);
            d.Icon("ticket",funds-9,line,18);
            d.Text(run.tickets.ToString(),funds+4,line,1.23f,Gold,-1,true,vertical?24:48,1,true);
            if(!vertical || !market)d.Text("R  Reroll",CX+width/2-6,line,1.07f,Gray,1,true,67);
        }

        void Recap()
        {
            bool paused=page==Page.Pause;
            float w=Mathf.Min(d.R-d.L-24,412);
            Frame(paused?"PAUSED":"SHIFT OVER",w,318,out float x,out float y,false);
            Balance(x+w-54,y+20);
            d.Icon(d.portraits[run.outfit],x+53,y+88,74);
            float mid=x+w*.62f;
            d.Text(paused?catalog.Spirits[run.district*12].District:run.newRecord?"New high score!":"Final score",
                mid,y+56,1.42f,paused?Ice:Gold,0,true,w-122);
            d.Text(paused?"Wave "+run.wave+"   Lv "+run.level:run.Score.ToString(),mid,y+79,2.1f,Paper,0,true,w-121,1,true);
            d.Text(paused?TimeText(run.age)+"   /   "+run.kills+" defeated":"Wave "+run.wave+"   /   Lv "+run.level+"   /   "+TimeText(run.age),
                mid,y+99,1.12f,Gray,0,true,w-120);
            d.Text(paused?"HP "+(int)Math.Ceiling(run.hp)+"/"+(int)run.MaxHP+"   /   "+run.tickets+" tickets":run.kills+" defeated   /   +"+run.bells+" bells",
                mid,y+116,1.14f,Mint,0,true,w-120);
            float slotW=Mathf.Min(48,(w-26)/6);
            for(int i=0;i<Shift.Capacity;i++)
            {
                float sx=CX+(i-2.5f)*slotW;
                int id=run.slots[i];
                d.Cut(sx-slotW*.45f,y+133,slotW*.9f,40,Navy);
                if(i>=run.count){d.Text("+",sx,y+153,1.65f,Line);continue;}
                d.Icon(d.toys[id],sx,y+148,26);
                d.Text("R"+run.rank[id],sx,y+166,1.02f,run.rank[id]>=4?Gold:Paper,0,true,slotW-5);
            }
            float btnW=Math.Min(280,w-36);
            if(paused)
            {
                Button("resume","RESUME",CX,y+202,btnW,29,true,"play",false,1.65f);
                Button("settings","Settings",CX-btnW*.26f,y+240,btnW*.47f,26);
                Button("help","Controls",CX+btnW*.26f,y+240,btnW*.47f,26);
                Button("save","Save & exit",CX-btnW*.26f,y+277,btnW*.47f,26,false,null,false,1.3f);
                Button("retire","End shift",CX+btnW*.26f,y+277,btnW*.47f,26,false,null,false,1.3f);
                d.Text("Progress saves on this device",CX,y+306,1.02f,Gray);
            }
            else
            {
                Button("again","PLAY AGAIN",CX,y+202,btnW,29,true,"play",false,1.65f);
                Button("wardrobe","Wardrobe",CX,y+242,btnW,29,false,"portrait"+run.outfit);
                Button("home","Main menu",CX,y+282,btnW,29);
            }
        }

        void ConfirmEnd()
        {
            Frame("END THIS SHIFT?",Math.Min(d.R-d.L-20,360),156,out float x,out float y,false);
            d.Text("Keep your bells and records.",CX,y+62,1.27f,Paper);
            d.Text("This run and its upgrades will be lost.",CX,y+81,1.16f,Gray);
            Button("cancel","Go back",CX-72,y+120,123,31);
            Button("ok",confirmAction==1?"Start over":"End shift",CX+72,y+120,123,31,true);
        }
        void Settings()
        {
            float w=Math.Min(394,d.R-d.L-24);
            Frame("SETTINGS",w,316,out float x,out float y);
            for(int i=0;i<2;i++)
            {
                string id=i==0?"music":"fx";
                int level=i==0?profile.music:profile.effects;
                float row=y+67+39*i;
                d.Text(i==0?"Music":"Effects",x+20,row,1.43f,Paper,-1,true);
                float left=x+w-194;
                Button(id+"-","-",left,row,28,24);
                Button(id+"+","+",x+w-32,row,28,24);
                for(int j=0;j<10;j++)
                    d.Cut(left+23+j*12,row-7,10,14,j<level?Gold:Slate,1,1);
            }
            for(int i=0;i<3;i++)
            {
                float row=y+145+i*39;
                d.Text(i==0?"Spirit & toy art":i==1?"Screen motion":"Damage numbers",x+20,row,1.3f,Paper,-1,true,w-172);
                string value=i==0?(profile.simple?"Pocket":"Detailed"):i==1?(profile.still?"Reduced":"Full"):(profile.quietNumbers?"Hidden":"Visible");
                Button(i==0?"art":i==1?"shake":"numbers",value,x+w-81,row,125,26,false,null,false,1.22f);
            }
            d.Text("Controller",x+20,y+262,1.3f,Paper,-1,true,w-172);
            Button("gamepad","Map buttons",x+w-81,y+262,125,26,false,null,false,1.22f);
            d.Text("Progress and settings are saved locally.",CX,y+296,1.02f,Gray,0,false,w-30);
        }

        static readonly string[] PadActions={"Pounce / Select","Back","Reroll","Pause","Previous page","Next page"};
        static readonly string[] PadNames={"A","B","X","Start","LB","RB"};
        static readonly int[] DefaultMap=Profile.DefaultButtons();
        void ControllerSetup()
        {
            float w=Math.Min(394,d.R-d.L-24);
            Frame("CONTROLLER",w,324,out float x,out float y);
            for(int i=0;i<6;i++)
            {
                float row=y+63+i*34;
                bool reading=pad.Binding==i;
                d.Text(PadActions[i],x+20,row,1.31f,reading?Gold:Paper,-1,true,w-177);
                int code=pad.Map[i];
                string name=DefaultMap[i]==code?PadNames[i]+"  /  "+code:"Button "+code;
                Button("bind"+i,reading?"Press a button":name,x+w-85,row,133,24,reading,null,false,1.17f);
            }
            d.Text(pad.Binding<0?"Select an action, then press a controller button.":"Esc or click to cancel. Shared buttons swap.",
                CX,y+260,1.04f,pad.Binding<0?Gray:Gold,0,false,w-25);
            Button("resetpad","Restore defaults",CX,y+294,178,24,false,null,false,1.18f);
        }

        void Records()
        {
            float w=Math.Min(404,d.R-d.L-20);
            Frame("RECORDS",w,300,out float x,out float y);
            string[] labels={"High score","Best wave","Highest level","Longest shift","Spirits defeated","Bosses defeated","Bells found","Toys evolved","Shifts started"};
            int[] data={profile.bestScore,profile.bestWave,profile.bestLevel,profile.bestTime,profile.defeats,profile.bosses,profile.totalBells,profile.evolutions,profile.runs};
            for(int i=0;i<labels.Length;i++)
            {
                float at=y+60+i*27;
                if(i%2==0)d.Cut(x+13,at-10,w-26,22,Pool);
                d.Text(labels[i],x+25,at,1.33f,Paper,-1,true,w-132);
                d.Text(i==3?TimeText(data[i]):data[i].ToString(),x+w-24,at,1.44f,i<4?Gold:Ice,1,true,90);
            }
        }
        void Instructions()
        {
            float w=Math.Min(490,d.R-d.L-18);
            Frame("HOW TO PLAY",w,324,out float x,out float y);
            string[] entries={
                "Move to dodge. Your toys attack automatically.",
                "WASD / arrows, left stick, hold mouse or drag.",
                "Pounce through spirits to dodge and hit them.",
                "Space / Shift, right click, A or the dash button.",
                "Collect gems to level up. Pick a toy or perk.",
                "Carry six toys. At rank 4 a toy evolves.",
                "Find nine bells for a rush. Keep them for outfits.",
                "Buy upgrades with tickets after each boss.",
                "Choose with 1-3, click, tap or A. R / X rerolls.",
                "Pause with Esc, P, Start or the pause button."
            };
            string[] labels={"MOVE","POUNCE","LEVEL UP","COLLECT","CONTROLS"};
            string[] art={"portrait0","dash","xp","item10","gear"};
            for(int i=0;i<5;i++)
            {
                float row=y+55+i*54;
                d.Icon(art[i],x+26,row+14,24);
                d.Text(labels[i],x+49,row,1.12f,Gold,-1,true);
                d.Text(entries[i*2],x+49,row+15,1.21f,Paper,-1,false,w-63);
                d.Text(entries[i*2+1],x+49,row+30,1.17f,Gray,-1,false,w-63);
            }
        }
    }
}
