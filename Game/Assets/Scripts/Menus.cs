using System;
using UnityEngine;
using static NightShift.Ink;

namespace NightShift
{
    public sealed partial class NightGame
    {
        void Menus()
        {
            switch(page)
            {
                case Page.Title: Title();break;
                case Page.Wardrobe:case Page.Guide:case Page.Toys: CatalogPage();break;
                case Page.Play: Offers();break;
                case Page.Confirm: ConfirmEnd();break;
                case Page.Pause:case Page.Results: Recap();break;
                case Page.Settings: Settings(); break;
                case Page.Controller: ControllerSetup();break;
                case Page.Help: Instructions(); break;
                case Page.Records: Records();break;
            }
        }

        bool PortraitTitle=>d.R-d.L<(d.B-d.T)*.95f;
        void Backdrop()
        {
            d.Box(0,0,d.W,d.H,0x08194au);
            float width=PortraitTitle?Mathf.Max(d.W*1.36f,d.H*1.07f):Mathf.Max(d.W,d.H*1.78f);
            float height=width*.5628f;
            float x=PortraitTitle?Mathf.Clamp(d.W*.55f-width*.63f,d.W-width,0):(d.W-width)*.5f;
            float y=PortraitTitle?0:(d.H-height)*.38f;
            d.Stamp("Skyline",x+width/2,y+height/2,width,height);
            if(PortraitTitle)
            {
                d.Box(0,height-1,d.W,d.H,0x091846u);
                d.Fade(0,height*.59f,d.W,height*.41f,0x091846u,0x091846u,0,1);
                float bottom=Mathf.Min(156,d.H*.23f);
                d.Stamp(d.views[profile.district],CX,d.H-bottom/2,d.W+42,bottom);
                d.Fade(0,d.H-bottom-1,d.W,bottom+2,0x091846u,0x091846u,1,.26f);
            }
            if(!profile.still)
            {
                for(int i=0;i<36;i++)
                {
                    float tx=(i*103.83f+.5f)%d.W;
                    float ty=(i*57.32f+18)%(Narrow?d.H*.43f:d.H*.75f);
                    float tw=Mathf.Sin(idle*(1.65f+i%3*.11f)+i*23.72f);
                    if(tw>.25f && (tx<d.W*.36f || i%5==0))
                        d.Icon("flash",tx,ty,2+tw*5,i%2==0?Paper:Gold,tw*.75f);
                }
                for(int i=0;i<10;i++)
                {
                    float px=d.W-Mathf.Repeat(idle*(8+i%5)+i*88,d.W);
                    float py=d.H-13-Mathf.Sin(i+idle*.9f)*12-i%5*9;
                    d.Icon("petal",px,py,4+i%3,White,.75f,i+idle*.72f);
                }
            }
            if(page!=Page.Title)d.Box(0,0,d.W,d.H,Deep,.77f);
        }

        // Each button registers its bounds for directional navigation as well
        // as mouse and touch hit testing. Coordinates always denote the center.
        void Button(string key,string text,float x,float y,float w,float h,bool primary=false,
            string icon=null,bool disabled=false,float scale=1.42f)
        {
            var hot=pad.Hot(key,new Rect(x-w/2-2,y-h/2-2,w+4,h+6)) && !disabled;
            float left=x-w/2,top=y-h/2+(hot?-1:0);
            uint rim=disabled?Slate:hot?White:primary?0xffedadu:0x7186cbu;
            uint fill=disabled?0x242b4du:primary?(hot?0xffe581u:0xffca49u):hot?0x434f96u:0x2a3466u;
            uint txt=disabled?Faded:primary?0x32152au:Paper;
            if(hot)d.Cut(left-3,top-3,w+6,h+9,primary?Gold:Ice,.88f,5);
            d.Cut(left-2,top-2,w+4,h+8,Deep,1,5);
            d.Cut(left,top+3,w,h+1,primary&&!disabled?0xaa471eu:0x191e44u,1,4);
            d.Cut(left,top,w,h+1,rim,1,4);
            d.Cut(left+1,top+1,w-2,h-1,fill,1,3);
            d.Box(left+4,top+1.5f,w-8,1.5f,White,primary?.44f:.12f);
            d.Box(left+4,top+h-2,w-8,2,primary?0xef7d29u:Deep,.58f);
            if(primary && !disabled)
            {
                d.Box(left+5,top+4,5,1,Paper,.85f);
                d.Box(left+w-8,top+h-5,2,1,Paper,.5f);
            }
            float ty=top+h/2;
            float space=0;
            if(icon!=null)
            {
                float iconSize=Math.Min(19,h*.57f);
                space=text.Length==0?0:iconSize+5;
                float ix=text.Length==0?x:left+9+iconSize/2;
                d.Icon(icon,ix,ty,iconSize,icon=="play"||icon=="gear"||icon=="load"||icon=="pointer"?txt:White);
            }
            d.Text(text,x+space*.42f,ty,scale,txt,0,true,w-12-space,1,!primary&&!disabled);
        }
        void Title()
        {
            bool small=PortraitTitle;
            float avail=d.R-d.L;
            float width=small?Math.Min(308,avail-40):Mathf.Clamp(avail*.345f,176,249);
            float cx=small?CX:d.L+Mathf.Max(width/2+17,avail*.202f);
            float start=small?Mathf.Min(d.T+(d.B-d.T)*.689f,d.B-167):CY-5;
            float logoW=small?Mathf.Min(Mathf.Min(299,width+10),(d.B-d.T)*.53f):Mathf.Min(width*1.12f,269);
            float logoY=start-logoW*.25f-31;
            float sway=profile.still?0:Mathf.Sin(idle*1.68f)*1.4f;
            d.Glow(cx,logoY,logoW*1.35f,0x2c41cbu,.32f);
            d.Stamp("Title",cx,logoY+sway,logoW,logoW*.5f);
            string lead=Active?"CONTINUE  W"+run.wave:"START SHIFT";
            Button("start",lead,cx,start,width,36,true,"play",false,Active?1.69f:2);
            float half=(width-10)/2,dx=(width+10)/4;
            Button("wardrobe","Wardrobe",cx-dx,start+46,half,31,false,"portrait"+profile.outfit);
            Button("toys","Toy box",cx+dx,start+46,half,31,false,"item"+profile.starter);
            Button("guide","Field guide",cx-dx,start+86,half,30,false,null,false,1.30f);
            Button("records","Records",cx+dx,start+86,half,30,false,null,false,1.32f);
            Button("help","How to play",cx-dx,start+126,half,30,false,null,false,1.25f);
            Button("settings","Settings",cx+dx,start+126,half,30,false,null,false,1.32f);
            Balance(d.R-50,d.T+19);
            if(Active)
            {
                Button("new","New shift",d.R-51,d.T+53,81,22,false,null,false,1.17f);
            }
#if UNITY_STANDALONE
            Button("quit","Quit",d.R-51,d.T+(Active?86:53),81,22,false,null,false,1.17f);
#endif
            if(!small)
            {
                d.Cut(d.R-57,d.B-18,52,15,Deep,.76f);
                d.Text("v"+Application.version,d.R-10,d.B-10,1.05f,Paper,1,true,44,.94f,true);
                if(!pad.PointerMode)
                {
                    d.Cut(cx-width*.5f,d.B-20,width,16,Deep,.78f);
                    d.Text(pad.joystick?"STICK   Move    A   Select":"WASD   Move    ENTER   Select",cx,d.B-12,1,Paper,0,true,width,.87f,true);
                }
            }
        }
        void Balance(float x,float y)
        {
            d.Cut(x-40,y-11,80,23,Deep,.9f,4);
            d.Icon("item10",x-26,y,20);
            d.Text(profile.bells.ToString(),x+10,y,1.45f,Gold,0,true,48);
        }

        void Frame(string title,float w,float h,out float left,out float top,bool back=true)
        {
            left=CX-w/2;top=CY-h/2;
            d.Panel(left,top,w,h,0x141b40u,0x6078b7u);
            d.Fade(left+4,top+4,w-8,42,0x313a72u,0x141b40u,.8f,1);
            d.Text(title,left+15,top+21,2.05f,Gold,-1,true,w-111,1,true);
            d.Box(left+12,top+40,w-24,1,0x394778u);
            if(back)Button("back","Back",left+w-38,top+20,53,20,false,null,false,1.15f);
        }

        void CatalogPage()
        {
            bool skins=page==Page.Wardrobe,gear=page==Page.Toys,small=Narrow;
            int per=gear?10:12,cols=gear?5:4;
            int selection=skins?outfit:gear?toy:spirit, group=selection/per;
            int first=per*group;
            float w=small?Mathf.Min(392,d.R-d.L-20):Mathf.Min(544,d.R-d.L-30);
            float h=small?Mathf.Min(gear?493:546,d.B-d.T-22):318;
            Frame(skins?"WARDROBE":gear?"TOY BOX":"FIELD GUIDE",w,h,out float x,out float y);
            float gx=small?CX:x+w*.306f;
            float gw=small?w-26:w*.555f;
            float gy=y+63;
            if(skins)
            {
                d.Text("CHOOSE A COAT",gx-gw/2+5,gy,1.16f,Ice,-1,true,gw-92);
                Balance(gx+gw/2-40,gy);
            }
            else
            {
                Button("prev","<",gx-gw/2+16,gy-1,28,22,false,null,false,1.55f);
                Button("more",">",gx+gw/2-16,gy-1,28,22,false,null,false,1.55f);
                d.Text(gear?"Toys "+(first+1)+"-"+(first+10)+" / 50":catalog.Spirits[spirit].District,gx,gy,1.36f,Ice,0,true,gw-72);
            }
            int rows=per/cols;
            float bottom=small?y+h-187:y+h-34;
            float cell=Mathf.Min((bottom-(gy+16))/rows,gw/cols);
            float oy=gy+17+cell/2;
            if(!small && gear)oy+=10;
            for(int i=0;i<per;i++)
            {
                int index=first+i;
                string key=(skins?"skin":gear?"toy":"spirit")+index;
                float px=gx+((i%cols)-(cols-1)*.5f)*cell;
                float py=oy+(i/cols)*cell;
                float half=cell/2-3;
                bool current=index==selection;
                bool mark=skins?index==profile.outfit:gear?index==profile.starter:profile.encountered[index]>0;
                bool locked=skins&&!profile.Owns(index);
                bool hot=pad.Hot(key,new Rect(px-cell/2,py-cell/2,cell,cell));
                uint outline=hot?White:current?Gold:mark?0x4bcbbbu:0x404b84u;
                d.Cut(px-half,py-half,2*half,2*half,outline,1,4);
                d.Cut(px-half+1.5f,py-half+1.5f,2*half-3,2*half-3,current?0x57365au:0x222d57u,1,3);
                if(current)d.Glow(px,py,cell*1.3f,Gold,.38f);
                Ink.Image art=skins?d.portraits[index]:gear?d.toys[index]:d.illustrated[index];
                d.Icon(art,px,py,(cell-14)*(hot?1.07f:1),White,locked?.68f:1);
                if(locked||mark)
                {
                    d.Icon("round",px+half-6,py+half-6,14,Deep);
                    d.Icon(locked?"lock":"tick",px+half-6,py+half-6,10,locked?Paper:Mint);
                }
            }
            int seen=0;
            if(!gear&&!skins)foreach(var n in profile.encountered)if(n>0)seen++;
            if(gear)
            {
                float statsY=oy+cell*1.5f+17;
                var data=catalog.Toys[toy];
                if(!small || statsY<bottom+10)
                {
                    d.Cut(gx-gw*.49f,statsY-10,gw*.98f,21,Navy,.93f);
                    d.Text("Power "+data.Damage+"    "+data.Delay.ToString("0.00")+"s    Best R"+profile.toyRanks[toy],
                        gx,statsY,1.14f,Ice,0,true,gw-12);
                    float limit=small?bottom+7:y+h-17;
                    float gap=limit-statsY;
                    if(gap>41)
                    {
                        float cy=statsY+gap*.52f;
                        float tx=gx-gw*.365f;
                        d.Icon(d.toys[toy],tx,cy,Mathf.Min(35,gap-17),White,.95f);
                        d.Text(data.Effect,gx+gw*.061f,cy-7,1.22f,Ink.Color(data.Color),0,true,gw*.71f);
                        d.Text(Catalog.EffectHints[toy%5],gx+gw*.061f,cy+7,1.04f,Paper,0,false,gw*.71f);
                    }
                }
            }
            if(!small || (h>=485 && oy+cell*(rows-.5f)<bottom+5))
            {
                string tip=gear?"Choose any starter toy":skins?"Four free colors / Eight unlocks":seen+" of 120 encountered";
                d.Text(tip,gx,small?bottom+7:y+h-17,1.12f,Gray,0,false,gw);
            }
            float infoX=small?x+11:x+w*.606f, infoY=small?y+h-163:y+51;
            float infoW=x+w-11-infoX,infoH=y+h-11-infoY;
            d.Panel(infoX,infoY,infoW,infoH,Pool,Slate,false);
            float mid=infoX+infoW/2;
            float textX=small?infoX+infoW*.675f:mid;
            float col=small?infoW*.60f:infoW-12;
            float artX=small?infoX+infoW*.18f:mid,artY=infoY+(small?54:56);
            var preview=skins?d.portraits[outfit]:gear?d.toys[toy]:d.illustrated[spirit];
            d.Glow(artX,artY,141,Plum,.35f);
            d.Icon(preview,artX,artY+(profile.still?0:Mathf.Sin(idle*3)*1.5f),small?Math.Min(90,infoW*.31f):92);
            float textY=infoY+(small?19:117);
            string name=skins?Catalog.Wardrobe[outfit].Name:gear?catalog.Toys[toy].Name:catalog.Spirits[spirit].Name;
            d.Text(name,textX,textY,1.94f,Paper,0,true,col,1,true);
            bool disabled=false;string action;
            if(skins)
            {
                var skin=Catalog.Wardrobe[outfit];
                bool owns=profile.Owns(outfit),equipped=outfit==profile.outfit;
                d.Text(outfit<4?Catalog.Coats[outfit]+" tabby":owns?"Unlocked":"Market outfit",textX,textY+19,1.25f,Ink.Color(skin.Color),0,true,col);
                d.Text(skin.Perk,textX,textY+40,1.16f,Gray,0,false,col);
                d.Text(Active?"For the next shift":owns?"Ready to play":skin.Cost+" bells",textX,textY+62,1.2f,Gold,0,true,col);
                action=equipped?"Equipped":owns?"Equip":"Unlock & equip";
                disabled=equipped||!owns&&profile.bells<skin.Cost;
            }
            else if(gear)
            {
                var t=catalog.Toys[toy];
                d.Text(t.Family+" / "+t.Effect,textX,textY+18,1.17f,Ink.Color(t.Color),0,true,col);
                d.Text(t.Action,textX,textY+35,1.13f,Paper,0,false,col);
                d.Text("RANK 4",textX,textY+52,1.02f,Gold,0,true,col);
                d.Text(t.Evolution,textX,textY+66,1.07f,Paper,0,false,col);
                d.Text(t.Trick,textX,textY+80,1.06f,Gray,0,false,col);
                action=toy==profile.starter?"Starter toy":"Set as starter";
                disabled=toy==profile.starter;
            }
            else
            {
                var s=catalog.Spirits[spirit];
                d.Text((s.IsBoss?"BOSS / ":"NO. ")+(spirit+1).ToString("000"),textX,textY+19,1.23f,s.IsBoss?Coral:Plum,0,true,col);
                d.Text(s.Label,textX,textY+35,1.2f,Paper,0,true,col);
                d.Text(s.Hint,textX,textY+51,1.04f,Gray,0,false,col);
                d.Text(s.Tip,textX,textY+64,1.04f,Gray,0,false,col);
                int visits=profile.encountered[spirit];
                d.Text(visits>0?"Seen "+visits+(visits==1?" time":" times"):"Not yet encountered",textX,textY+82,1.06f,visits>0?Mint:Faded,0,true,col);
                bool current=profile.district==group;
                action=current?"Starting district":"Start here";
                disabled=current;
            }
            Button(skins?"wear":gear?"equip":"route",action,mid,infoY+infoH-23,infoW-23,28,!disabled,null,disabled,1.33f);
        }
    }
}
