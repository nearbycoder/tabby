using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace NightShift
{
    // A single transparent mesh keeps the 2D world and its pixel UI in draw
    // order even on WebGL. Units are independent of the display's pixel ratio.
    public sealed class Ink : IDisposable
    {
        public struct Image
        {
            public int bank,w,h;
            public float u,l,v,b;
            public Image(int bank,int x,int y,int w,int h,Texture2D texture)
            {
                this.bank=bank;this.w=w;this.h=h;
                u=(x+.02f)/texture.width; l=(x+w-.02f)/texture.width;
                v=1-(y+.02f)/texture.height;b=1-(y+h-.02f)/texture.height;
            }
        }
        public const uint Paper=0xfff6de,White=0xffffff,Gold=0xffd160,Mango=0xff9c43,Coral=0xff5264,
            Ice=0x69eff6,Mint=0x83f3b2,Plum=0xb89aff,Navy=0x101332,Deep=0x090d27,Pool=0x202553,
            Slate=0x30396b,Line=0x535f9b,Gray=0xaab7df,Faded=0x798aca;
        readonly Camera cam;
        readonly Mesh mesh;
        readonly Material brush;
        readonly Texture2D[] textures=new Texture2D[5];
        readonly List<Vector3> xy=new List<Vector3>(24000);
        readonly List<Vector4> uv=new List<Vector4>(24000);
        readonly List<Color32> colors=new List<Color32>(24000);
        readonly List<int> indices=new List<int>(36000);
        readonly Dictionary<string,Image> art=new Dictionary<string,Image>(1152);
        readonly Image[,] chars=new Image[2,128];
        readonly Image solid;
        public readonly Image[] illustrated=new Image[120], toys=new Image[50], portraits=new Image[12], smallToys=new Image[50];
        public readonly Image[] views=new Image[10], omens=new Image[10];
        public readonly Image[,] decks=new Image[10,4];
        public readonly Image[,] cats=new Image[12,12], pocket=new Image[120,4];
        public float W,H,Scale,L,R,T,B;
        public Ink(GameObject root,Camera camera)
        {
            cam=camera;
            brush=new Material(Resources.Load<Shader>("Ink"));
            int bank=-1;
            foreach(string name in new[]{"Atlas","Illustrated","Skyline","Title","Views"})
            {
                bank++;
                var tex=textures[bank]=PackedArt.Open(name);
                brush.SetTexture(new[]{"_MainTex","_Rich","_Sky","_Title","_Views"}[bank],tex);
                if(bank==4)
                {
                    for(int i=0;i<views.Length;i++)
                        views[i]=new Image(bank,(i%2)*1024+1,i/2*408+1,1022,406,tex);
                }
                else if(bank>1)art.Add(name,new Image(bank,0,0,tex.width,tex.height,tex));
                else
                {
                    foreach(var row in Resources.Load<TextAsset>(name+"Map").text.Split('\n'))
                    {
                        if(row.Trim().Length==0)continue;
                        var a=row.Split(' ');
                        art.Add(a[0],new Image(bank,int.Parse(a[1]),int.Parse(a[2]),int.Parse(a[3]),int.Parse(a[4]),tex));
                    }
                }
            }
            for(int i=32;i<128;i++)
            {
                if(!art.TryGetValue("a"+i,out chars[0,i]))chars[0,i]=art["a63"];
                if(!art.TryGetValue("b"+i,out chars[1,i]))chars[1,i]=art["b63"];
            }
            for(int i=0;i<120;i++)
            {
                illustrated[i]=art["enemy"+i];
                for(int j=0;j<4;j++)pocket[i,j]=art["mob"+i+"_"+j];
            }
            for(int i=0;i<50;i++){toys[i]=art["item"+i];smallToys[i]=art["toy"+i];}
            for(int i=0;i<12;i++)
            {
                portraits[i]=art["portrait"+i];
                for(int j=0;j<12;j++)cats[i,j]=art["cat"+i+"_"+j];
            }
            for(int i=0;i<10;i++)
            {
                omens[i]=art["omen"+i];
                for(int j=0;j<4;j++)decks[i,j]=art["deck"+i+"_"+j];
            }
            solid=art["white"];
            mesh=new Mesh{name="Night Shift 2D canvas",indexFormat=IndexFormat.UInt32};
            mesh.MarkDynamic();
            root.AddComponent<MeshFilter>().sharedMesh=mesh;
            var mr=root.AddComponent<MeshRenderer>();
            mr.sharedMaterial=brush;
            mr.shadowCastingMode=ShadowCastingMode.Off;mr.receiveShadows=false;
            mr.lightProbeUsage=LightProbeUsage.Off;mr.reflectionProbeUsage=ReflectionProbeUsage.Off;
        }

        public void Begin()
        {
            float w=Math.Max(1,Screen.width),h=Math.Max(1,Screen.height);
            var safe=Screen.safeArea;
#if NIGHTSHIFT_QA
            if(cam.targetTexture!=null)
            {
                w=cam.targetTexture.width;h=cam.targetTexture.height;safe=new Rect(0,0,w,h);
            }
#endif
            if(safe.width<=0 || safe.height<=0)safe=new Rect(0,0,w,h);
            float sw=safe.width,sh=safe.height;
            Scale=sw>=sh*1.18f?Math.Min(sh/360f,sw/500f):Math.Min(sw/360f,sh/440f);
            W=w/Scale;H=h/Scale;
            L=safe.xMin/Scale;R=safe.xMax/Scale;T=H-safe.yMax/Scale;B=H-safe.yMin/Scale;
            if(R-L<250 || B-T<250){L=T=0;R=W;B=H;}
            cam.orthographicSize=H*.5f;
            cam.transform.position=new Vector3(W*.5f,-H*.5f,-10);
            xy.Clear();uv.Clear();colors.Clear();
        }
        public void End()
        {
            for(int i=indices.Count/6*4;i<xy.Count;i+=4)
            {
                indices.Add(i);indices.Add(i+1);indices.Add(i+2);
                indices.Add(i+2);indices.Add(i+3);indices.Add(i);
            }
            mesh.Clear(false);
            mesh.SetVertices(xy);
            mesh.SetUVs(0,uv);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices,0,xy.Count/4*6,0,false);
            mesh.bounds=new Bounds(new Vector3(W/2,-H/2,0),new Vector3(W*4,H*4,5));
        }
        public void Dispose()
        {
            UnityEngine.Object.Destroy(mesh);
            UnityEngine.Object.Destroy(brush);
            foreach(var tex in textures)UnityEngine.Object.Destroy(tex);
        }
        public Image Get(string key)=>art[key];
        public static Color32 C(uint hex,float alpha=1)=>new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,(byte)Mathf.Clamp(alpha*255+.5f,0,255));
        public static uint Color(string html)=>Convert.ToUInt32(html,16);

        void Quad(Image a,float x,float y,float w,float h,Color32 c,Color32 bottom,float angle=0,bool flip=false,float flash=0)
        {
            if(c.a==0 && bottom.a==0)return;
            if(x>W+h || y>H+w || x+w+h<0 || y+h+w<0)return;
            if(angle==0)
            {
                xy.Add(new Vector3(x,-y));xy.Add(new Vector3(x+w,-y));
                xy.Add(new Vector3(x+w,-y-h));xy.Add(new Vector3(x,-y-h));
            }
            else
            {
                float co=Mathf.Cos(angle)*.5f,si=Mathf.Sin(angle)*.5f;
                var dx=new Vector3(w*co,-w*si);var dy=new Vector3(-h*si,-h*co);
                var p=new Vector3(x+w*.5f,-y-h*.5f);
                xy.Add(p-dx-dy);xy.Add(p+dx-dy);xy.Add(p+dx+dy);xy.Add(p-dx+dy);
            }
            float u=flip?a.l:a.u,r=flip?a.u:a.l;
            uv.Add(new Vector4(u,a.v,a.bank,flash));uv.Add(new Vector4(r,a.v,a.bank,flash));
            uv.Add(new Vector4(r,a.b,a.bank,flash));uv.Add(new Vector4(u,a.b,a.bank,flash));
            colors.Add(c);colors.Add(c);colors.Add(bottom);colors.Add(bottom);
        }
        public void Box(float x,float y,float w,float h,uint color,float alpha=1)
        {
            if(w<=0 || h<=0)return;
            var tint=C(color,alpha);Quad(solid,x,y,w,h,tint,tint);
        }
        public void Fade(float x,float y,float w,float h,uint color,uint bottom,float alpha=1,float low=1)
            =>Quad(solid,x,y,w,h,C(color,alpha),C(bottom,low));
        public void Cut(float x,float y,float w,float h,uint color,float a=1,float k=3)
        {
            Box(x+k,y,w-2*k,h,color,a);
            Box(x,y+k,k,h-2*k,color,a);Box(x+w-k,y+k,k,h-2*k,color,a);
            if(k>=3) {
                Box(x+1,y+1,k-1,k-1,color,a);Box(x+w-k,y+1,k-1,k-1,color,a);
                Box(x+1,y+h-k,k-1,k-1,color,a);Box(x+w-k,y+h-k,k-1,k-1,color,a);
            }
        }
        public void Panel(float x,float y,float w,float h,uint fill=Pool,uint border=Line,bool shadow=true)
        {
            if(shadow)Cut(x-2,y+2,w+4,h+3,Deep,.8f,5);
            Cut(x-2,y-2,w+4,h+4,Deep,1,5);
            Cut(x,y,w,h,border,1,4);Cut(x+1.5f,y+1.5f,w-3,h-3,fill,1,3);
            Box(x+5,y+2,w-10,1,White,.055f);
        }
        public void LineAt(float x,float y,float x2,float y2,float thickness,uint color,float alpha=1)
        {
            float dx=x2-x,dy=y2-y,len=Mathf.Sqrt(dx*dx+dy*dy);
            var c=C(color,alpha);
            Quad(solid,(x+x2-len)*.5f,(y+y2-thickness)*.5f,len,thickness,c,c,Mathf.Atan2(dy,dx));
        }
        public void Stamp(Image a,float cx,float cy,float w,float h,uint color=White,float alpha=1,float angle=0,bool flip=false,float flash=0)
        {
            var c=C(color,alpha);
            Quad(a,cx-w*.5f,cy-h*.5f,w,h,c,c,angle,flip,flash);
        }
        public void Stamp(string name,float x,float y,float w,float h,uint color=White,float alpha=1,float angle=0,bool flip=false,float flash=0)
            => Stamp(art[name],x,y,w,h,color,alpha,angle,flip,flash);
        public void Icon(Image a,float x,float y,float size,uint color=White,float alpha=1,float angle=0,bool flip=false,float flash=0)
        {
            float scale=size/Math.Max(a.w,a.h);
            Stamp(a,x,y,a.w*scale,a.h*scale,color,alpha,angle,flip,flash);
        }
        public void Icon(string key,float x,float y,float size,uint color=White,float alpha=1,float angle=0,bool flip=false,float flash=0)
            =>Icon(art[key],x,y,size,color,alpha,angle,flip,flash);
        public void Glow(float x,float y,float size,uint color,float alpha=.4f)=>Stamp("bloom",x,y,size,size,color,alpha);

        public float Measure(string label,float scale=1,bool bold=false)
        {
            float len=0;
            for(int i=0;i<label.Length;i++)
            {
                int code=label[i];
                len+=chars[bold?1:0,code<32||code>=128?63:code].w*.5f+1;
            }
            return Math.Max(0,len-1)*scale;
        }
        // Baseline-independent alignment. Centers refer to the cap height.
        public void Text(string label,float x,float y,float scale=1,uint color=Paper,int align=0,bool bold=false,
            float max=0,float alpha=1,bool shade=false)
        {
            if(string.IsNullOrEmpty(label))return;
            float width=Measure(label,scale,bold);
            if(max>0 && width>max){ scale*=max/width;width=max; }
            x-=align==0?width*.5f:align>0?width:0;
            float dy=Mathf.Round((y-scale*3.5f)*Scale)/Scale;
            if(shade)Text(label,x,y+Mathf.Max(1,scale*.8f),scale,Deep,-1,bold,0,alpha*.85f);
            var c=C(color,alpha);
            for(int i=0;i<label.Length;i++)
            {
                int code=label[i];var g=chars[bold?1:0,code<32||code>=128?63:code];
                if(code!=32)Quad(g,Mathf.Round(x*Scale)/Scale,dy,g.w*.5f*scale,g.h*.5f*scale,c,c);
                x+=(g.w*.5f+1)*scale;
            }
        }
    }
}
