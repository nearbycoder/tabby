using UnityEngine;

namespace NightShift
{
    // The build stores indexed PNG / JPEG file bytes, not uncompressed GPU data.
    // Decode once, leave the texture on the GPU and discard the encoded copy.
    public sealed class PackedArt : ScriptableObject
    {
        [HideInInspector] public byte[] encoded;
        public static Texture2D Open(string key)
        {
            var source=Resources.Load<PackedArt>(key);
            if(source==null)throw new System.InvalidOperationException("Image not packed: "+key);
            var tex=new Texture2D(2,2,TextureFormat.RGBA32,key=="Illustrated",false);
            tex.name=key;
            tex.filterMode=key=="Atlas"?FilterMode.Point:FilterMode.Bilinear;
            tex.wrapMode=TextureWrapMode.Clamp;
            if(!tex.LoadImage(source.encoded,true))throw new System.InvalidOperationException("Image not readable: "+key);
            Resources.UnloadAsset(source);
            return tex;
        }
    }
}
