using System.IO;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace NightShift.Editor
{
    [ScriptedImporter(1,"nightart")]
    public sealed class PackedArtImporter : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            string filename=File.ReadAllText(ctx.assetPath).Trim();
            string path="Assets/Graphics/"+Path.GetFileName(filename);
            ctx.DependsOnSourceAsset(path);
            var sheet=ScriptableObject.CreateInstance<PackedArt>();
            sheet.encoded=File.ReadAllBytes(path);
            ctx.AddObjectToAsset("image",sheet);
            ctx.SetMainObject(sheet);
        }
    }
}
