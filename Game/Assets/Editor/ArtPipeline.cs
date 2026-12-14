using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace NightShift.Editor
{
    // Art comes in as uncompressed pixel sheets. Keep the source sheets
    // outside Resources so only the packed atlases ship in the player.
    public sealed class ArtPipeline : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Graphics/") && assetPath != "Assets/Icon.png") return;
            var ti = (TextureImporter)assetImporter;
            bool pixel = assetPath.EndsWith("/Atlas.png");
            ti.textureType = TextureImporterType.Default;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.maxTextureSize = pixel ? 4096 : 2048;
            ti.mipmapEnabled = assetPath.EndsWith("/Illustrated.png");
            ti.filterMode = pixel ? FilterMode.Point : FilterMode.Bilinear;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.alphaIsTransparency = true;
            ti.isReadable = false;
        }

        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Resources/Audio/")) return;
            var ai = (AudioImporter)assetImporter;
            bool track = assetPath.Contains("theme");
            var settings = ai.defaultSampleSettings;
            settings.compressionFormat = track ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;
            settings.quality = .75f;
            settings.loadType = track ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            ai.defaultSampleSettings = settings;
            ai.forceToMono = !track;
            ai.loadInBackground = false;
        }

        // Each illustration occupies a regular grid cell. Find the transparent
        // gutter nearest a nominal cut so hand-drawn outlines aren't clipped.
        static int Seam(Color32[] pixels, int w, int h, int guess, int half, int start, int end, bool vertical)
        {
            int best = guess, score = int.MaxValue;
            for (int i = guess-half; i <= guess+half; i++)
            {
                int cost = Mathf.Abs(i-guess);
                for (int j = start; j < end; j++)
                {
                    int x = vertical ? i : j;
                    int y = vertical ? j : i;
                    if (pixels[(h-1-y)*w+x].a > 90) cost += 1000;
                }
                if (cost < score) { best = i; score = cost; }
            }
            return best;
        }

        static RectInt Region(Color32[] raw, int w, int h, int col, int row, int cols, int rows)
        {
            int x = col*w/cols, y = row*h/rows, right = (col+1)*w/cols, bottom = (row+1)*h/rows;
            int dx = w/cols/7, dy = h/rows/7;
            int x0 = col == 0 ? 0 : Seam(raw,w,h,x,dx,y+dy,bottom-dy,true);
            int x1 = col+1 == cols ? w : Seam(raw,w,h,right,dx,y+dy,bottom-dy,true);
            int y0 = row == 0 ? 0 : Seam(raw,w,h,y,dy,x0+dx,x1-dx,false);
            int y1 = row+1 == rows ? h : Seam(raw,w,h,bottom,dy,x0+dx,x1-dx,false);
            int left = x1, top = y1, end = x0, last = y0;
            for (int v = y0; v < y1; v++)
                for (int u = x0; u < x1; u++)
                    if (raw[(h-1-v)*w+u].a > 100)
                    {
                        left = Math.Min(u,left); end = Math.Max(end,u);
                        top = Math.Min(v,top); last = Math.Max(last,v);
                    }
            if (end-left < 20 || last-top < 20) throw new InvalidDataException("Empty cell " + col + "," + row);
            return new RectInt(left, top, end-left+1, last-top+1);
        }

        // Box-filter in premultiplied alpha for small, bright edges on dark roofs.
        static Color32 Sample(Color32[] pixels, int w, int h, RectInt src, int x, int y, int outW, int outH)
        {
            int u0 = src.x + x*src.width/outW, u1 = src.x + (x+1)*src.width/outW;
            int v0 = src.y + y*src.height/outH, v1 = src.y + (y+1)*src.height/outH;
            int r=0,g=0,b=0,a=0,count=0;
            for (int v = v0; v < Math.Max(v0+1,v1); v++)
                for (int u = u0; u < Math.Max(u0+1,u1); u++)
                {
                    var c = pixels[(h-1-v)*w+u];
                    r += c.r*c.a; g += c.g*c.a; b += c.b*c.a; a += c.a; count++;
                }
            return a==0 ? new Color32() : new Color32((byte)(r/a),(byte)(g/a),(byte)(b/a),(byte)(a/count));
        }

        static void Pack(string file, string key, int page, int first, int cols, int rows, Color32[] atlas, StringBuilder table)
        {
            var tex = new Texture2D(2,2,TextureFormat.RGBA32,false);
            if (!tex.LoadImage(File.ReadAllBytes(file))) throw new IOException(file);
            int w=tex.width,h=tex.height;
            var pixels = tex.GetPixels32();
            for (int i=0; i<rows*cols; i++)
            {
                int index = page*cols*rows + i;
                var src = Region(pixels,w,h,i%cols,i/cols,cols,rows);
                float scale = 136f / Math.Max(src.width,src.height);
                int sizeX = Mathf.RoundToInt(src.width*scale), sizeY = Mathf.RoundToInt(src.height*scale);
                int x0 = (first+index)%14 * 146 + (146-sizeX)/2;
                int y0 = (first+index)/14 * 146 + (146-sizeY)/2;
                for (int y=0; y<sizeY; y++)
                    for (int x=0; x<sizeX; x++)
                        atlas[(2047-y-y0)*2048+x0+x] = Sample(pixels,w,h,src,x,y,sizeX,sizeY);
                table.AppendLine($"{key}{index} {x0} {y0} {sizeX} {sizeY}");
            }
            UnityEngine.Object.DestroyImmediate(tex);
        }

        [MenuItem("Night Shift/Pack illustrated sprites")]
        public static void Bake()
        {
            string root = Path.GetFullPath("../Art/Illustrated");
            var data = new Color32[2048*2048];
            var table = new StringBuilder();
            for (int i=0; i<10; i++) Pack(Path.Combine(root,"mob"+i+".png"),"enemy",i,0,4,3,data,table);
            for (int i=0; i<5; i++) Pack(Path.Combine(root,"toy"+i+".png"),"item",i,120,5,2,data,table);
            Pack(Path.Combine(root,"cats.png"),"portrait",0,170,4,3,data,table);
            Pack(Path.Combine(root,"perks.png"),"perk",0,182,4,3,data,table);
            var atlas = new Texture2D(2048,2048,TextureFormat.RGBA32,false);
            atlas.SetPixels32(data);
            atlas.Apply();
            File.WriteAllBytes("Assets/Graphics/Illustrated.png",atlas.EncodeToPNG());
            File.WriteAllText("Assets/Resources/IllustratedMap.txt",table.ToString());
            UnityEngine.Object.DestroyImmediate(atlas);
            PackViews();
            Debug.Log("Packed all 194 illustrated sprites.");
        }

        [MenuItem("Night Shift/Pack district vistas")]
        public static void PackViews()
        {
            const int width=1024, height=408;
            var data=new Color32[2048*2048];
            for (int page=0;page<5;page++)
            {
                var input=new Texture2D(2,2,TextureFormat.RGB24,false);
                string path=$"../Art/Skylines/pair{page}.png";
                if(!input.LoadImage(File.ReadAllBytes(path)))throw new IOException(path);
                var pixels=input.GetPixels32();
                for(int i=0;i<2;i++)
                {
                    var src=new RectInt(0,input.height*i/2+3,input.width,input.height/2-6);
                    for(int y=0;y<height;y++)
                        for(int x=0;x<width;x++)
                            data[(2047-page*height-y)*2048+i*width+x]=Sample(pixels,input.width,input.height,src,x,y,width,height);
                }
                UnityEngine.Object.DestroyImmediate(input);
            }
            var atlas=new Texture2D(2048,2048,TextureFormat.RGB24,false);
            atlas.SetPixels32(data);
            atlas.Apply();
            File.WriteAllBytes("Assets/Graphics/Views.jpg",atlas.EncodeToJPG(94));
            UnityEngine.Object.DestroyImmediate(atlas);
            AssetDatabase.Refresh();
            Debug.Log("Packed all 10 district vistas.");
        }
    }
}
