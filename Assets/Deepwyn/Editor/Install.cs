using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace Deepwyn.Editor
{
    public static class Install
    {
        const string Root="Assets/Deepwyn/";
        const string Data=Root+"Resources/Deepwyn/";
        const string Art=Data+"Art/";
        const string Setup=Root+"Setup/";
        const string Prefab=Data+"ValleyRoot.prefab";
        const string Scene=Root+"Valley.unity";
        [InitializeOnLoadMethod]
        static void Load()
        {
            if(!Application.isBatchMode)EditorApplication.delayCall+=FirstOpen;
        }
        static bool Ready()=>File.Exists(Prefab)
            &&AssetDatabase.LoadAllAssetsAtPath(Art+"DFacet.png").OfType<Sprite>().Count()==100
            &&AssetDatabase.LoadAllAssetsAtPath(Art+"MGuests.png").OfType<Sprite>().Count()==180
            &&AssetDatabase.LoadAllAssetsAtPath(Art+"DEyes.png").OfType<Sprite>().Count()==128
            &&AssetDatabase.LoadAllAssetsAtPath(Art+"DWild.png").OfType<Sprite>().Count()==640
            &&AssetDatabase.LoadAllAssetsAtPath(Art+"DTarn.png").OfType<Sprite>().Count()==4
            &&AssetDatabase.LoadAllAssetsAtPath(Art+"DVerge.png").OfType<Sprite>().Count()==48
            &&AssetDatabase.LoadAllAssetsAtPath(Art+"DStone.png").OfType<Sprite>().Count()==2048
            &&AssetDatabase.LoadAllAssetsAtPath(Art+"DScarp.png").OfType<Sprite>().Count()==256
            &&AssetDatabase.LoadAllAssetsAtPath(Art+"DBlade.png").OfType<Sprite>().Count()==88
            &&AssetDatabase.LoadAllAssetsAtPath(Art+"DGalleries.png").OfType<Sprite>().Count()==84
            &&AssetDatabase.LoadAllAssetsAtPath(Art+"DPeople.png").OfType<Sprite>().Count()==56
            &&AssetDatabase.LoadAllAssetsAtPath(Art+"DBeds.png").OfType<Sprite>().Count()==256&&AssetDatabase.LoadAllAssetsAtPath(Art+"DVeins.png").OfType<Sprite>().Count()==140&&AssetDatabase.LoadAllAssetsAtPath(Art+"Fittings.png").OfType<Sprite>().Any(s=>s.name=="Fit_HearthGlow");
        static void FirstOpen()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=FirstOpen;return;}
            if(!Ready())Prepare();
        }
        static T Get<T>(string path) where T:Object
        {
            var obj=AssetDatabase.LoadAssetAtPath<T>(path);
            if(!obj)throw new FileNotFoundException("Deepwyn asset unavailable",path);
            return obj;
        }
        static T Create<T>(string file,Func<T> factory) where T:Object
        {
            string path=Setup+file;
            var obj=AssetDatabase.LoadAssetAtPath<T>(path);
            if(obj)return obj;
            obj=factory();AssetDatabase.CreateAsset(obj,path);return obj;
        }
        static Sprite ArtSprite(string id)=>Get<Sprite>(Art+id+".png");
        static readonly Dictionary<string,(int width,int height,int columns,int rows)> Sheets=new(){
            {"DEyes",(80,64,16,8)},{"DFacet",(16,16,20,5)},{"SDrops",(12,12,12,8)},{"SFind",(24,24,8,1)},{"MGuests",(32,40,15,12)},{"DWild",(80,64,16,40)},{"DBlade",(80,64,8,11)},{"DTarn",(144,16,4,1)},{"DGalleries",(96,80,4,21)},{"DPeople",(64,40,8,7)},
            {"DSwing",(80,64,8,5)},{"DVerge",(16,40,8,6)},{"DScarp",(16,16,16,16)},{"DStone",(16,16,16,128)},{"DEdge",(16,16,16,128)},
            {"DBeds",(16,16,16,16)},{"DVeins",(16,16,20,7)},{"DMark",(20,20,16,1)},{"DShards",(8,8,12,1)},{"DChip",(16,16,4,1)},{"DDrop",(12,12,11,1)},{"DFire",(16,24,6,1)},{"DRelief",(48,64,12,1)}
        };
        static void ImportArt()
        {
            var clips=JsonUtility.FromJson<Valley>(File.ReadAllText(Data+"Valley.json")).clips;
            var files=Directory.GetFiles(Art,"*.png").Select(p=>p.Replace('\\','/')).OrderBy(p=>!p.EndsWith("_N.png"));
            foreach(string file in files){
                var imp=(TextureImporter)AssetImporter.GetAtPath(file);
                string key=Path.GetFileNameWithoutExtension(file);
                bool mining=Sheets.TryGetValue(key,out var spec);
                bool normal=key.EndsWith("_N"),sheet=key=="Fittings"||mining||key=="Explorer"||key=="TTrim";
                imp.textureType=normal?TextureImporterType.NormalMap:TextureImporterType.Sprite;
                imp.maxTextureSize=4096;imp.filterMode=FilterMode.Point;imp.wrapMode=TextureWrapMode.Clamp;
                imp.npotScale=TextureImporterNPOTScale.None;imp.mipmapEnabled=false;imp.anisoLevel=0;
                imp.textureCompression=TextureImporterCompression.Uncompressed;
                if(!normal){
                    imp.spritePixelsPerUnit=16;imp.alphaIsTransparency=true;
                    imp.spriteImportMode=sheet?SpriteImportMode.Multiple:SpriteImportMode.Single;
                    var settings=new TextureImporterSettings();imp.ReadTextureSettings(settings);
                    settings.spriteAlignment=(int)SpriteAlignment.Custom;
                    settings.spritePivot=key.StartsWith("Strata")?new Vector2(.5f,.5f):new Vector2(.5f,0);
                    settings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(settings);
                    string bump=Art+key+"_N.png";
                    if(File.Exists(bump))imp.secondarySpriteTextures=new[]{new SecondarySpriteTexture{name="_NormalMap",texture=Get<Texture2D>(bump)}};
                }
                imp.SaveAndReimport();
                if(!sheet)continue;
                var factory=new SpriteDataProviderFactories();factory.Init();
                var dp=factory.GetSpriteEditorDataProviderFromObject(AssetImporter.GetAtPath(file));
                dp.InitSpriteEditorDataProvider();
                var old=dp.GetSpriteRects();
                var frames=new List<SpriteRect>();
                if(key=="Fittings"){
                    var plan=JsonUtility.FromJson<Lodgings>(File.ReadAllText(Data+"Rooms.json"));
                    foreach(var part in plan.pieces){
                        string id="Fit_"+part.id;
                        var prior=Array.Find(old,a=>a.name==id);
                        frames.Add(new SpriteRect{name=id,rect=new Rect(part.x,part.y,part.w,part.h),
                            alignment=SpriteAlignment.Custom,pivot=new Vector2(.5f,0),spriteID=prior==null?GUID.Generate():prior.spriteID});
                    }
                }else if(mining){
                    for(int row=0;row<spec.rows;row++)for(int col=0;col<spec.columns;col++){
                        string id=key+"_"+(row*spec.columns+col);
                        var before=Array.Find(old,a=>a.name==id);
                        var pivot=new Vector2(.5f,(key=="DWild"||key=="DEyes")?.125f:(key=="MGuests"||key=="SFind"||key=="DTarn"||key=="DFire"||key=="DPeople"||key=="DGalleries"||key=="DRelief")?0:(key=="DSwing"||key=="DBlade")?.25f:.5f);
                        frames.Add(new SpriteRect{name=id,rect=new Rect(col*spec.width,(spec.rows-1-row)*spec.height,spec.width,spec.height),
                            alignment=SpriteAlignment.Custom,pivot=pivot,spriteID=before==null?GUID.Generate():before.spriteID});
                    }
                }else foreach(var clip in clips)for(int n=0;n<clip.count;n++){
                    string id=(key=="TTrim"?"trim_":"")+clip.name+"_"+n;
                    var prior=Array.Find(old,a=>a.name==id);
                    frames.Add(new SpriteRect{name=id,rect=new Rect(n*32,(6-clip.row)*32,32,32),
                        alignment=SpriteAlignment.Custom,pivot=new Vector2(.5f,0),spriteID=prior==null?GUID.Generate():prior.spriteID});
                }
                dp.SetSpriteRects(frames.ToArray());
                var names=dp.GetDataProvider<ISpriteNameFileIdDataProvider>();
                names.SetNameFileIdPairs(frames.Select(f=>new SpriteNameFileIdPair(f.name,f.spriteID)).ToList());
                dp.Apply();((TextureImporter)AssetImporter.GetAtPath(file)).SaveAndReimport();
            }
            var atlas=Create("Valley.spriteatlas",()=>new SpriteAtlas());
            var packing=atlas.GetPackingSettings();packing.enableRotation=false;packing.enableTightPacking=false;packing.padding=4;
            atlas.SetPackingSettings(packing);
            var tex=atlas.GetTextureSettings();tex.generateMipMaps=false;tex.filterMode=FilterMode.Point;atlas.SetTextureSettings(tex);
            var platform=atlas.GetPlatformSettings("DefaultTexturePlatform");
            platform.textureCompression=TextureImporterCompression.Uncompressed;atlas.SetPlatformSettings(platform);
            var existing=atlas.GetPackables();if(existing.Length>0)atlas.Remove(existing);
            atlas.Add(new[]{"Fittings","TSilk","TSilkGlow","TSpring","TLightGlow","TBasalt0","TBasalt1","TBasalt2","Talus0","Talus1","Talus2","DStone","DVerge","DScarp","DBeds","DEdge","DMark","DVeins","DFacet","SDrops","SFind","MGuests","DEyes","DShards","DSwing","DBlade","DWild","DTarn","DGalleries","DPeople","DChip","DRelief","DFire","DDrop","Explorer","TTrim","TGarden","TCart","TCrates","TBench","TLight","TMarket","TPot","TWell","TFringe0","TFringe1","TFringe2","Windows","Torch","Fence","Strata0","Strata1","Strata2","Cloud0","Cloud1","Cloud2","Shadow","Moon","Sun"}.Select(n=>(Object)Get<Texture2D>(Art+n+".png")).ToArray());
            var houses=Directory.GetFiles(Art,"*.png").Select(p=>Path.GetFileNameWithoutExtension(p))
                .Where(id=>id.StartsWith("THouse")||id.StartsWith("TGate")||id.StartsWith("TChurch")
                    ||id.StartsWith("THome")||id.StartsWith("TOutfit")||id.StartsWith("TForge")
                    ||id.StartsWith("TInn")||id.StartsWith("TBread")||id.StartsWith("TGoods")
                    ||id.StartsWith("TWood")||id=="Hearth"||id=="TWall")
                .Where(id=>!id.EndsWith("_N")).Select(id=>(Object)Get<Texture2D>(Art+id+".png"));
            atlas.Add(houses.ToArray());
            EditorUtility.SetDirty(atlas);
        }
        static RuleTile MakeBedrock()
        {
            var rule=ScriptableObject.CreateInstance<RuleTile>();
            rule.m_DefaultSprite=ArtSprite("Strata0");rule.m_DefaultColliderType=Tile.ColliderType.None;
            var varied=new RuleTile.TilingRule{m_NeighborPositions=new List<Vector3Int>{Vector3Int.up},
                m_Neighbors=new List<int>{RuleTile.TilingRuleOutput.Neighbor.This},
                m_Output=RuleTile.TilingRuleOutput.OutputSprite.Random,m_ColliderType=Tile.ColliderType.None,
                m_Sprites=new[]{ArtSprite("Strata1"),ArtSprite("Strata2")},m_PerlinScale=.43f};
            rule.m_TilingRules.Add(varied);return rule;
        }
        static Light2D LightPrefab()
        {
            string path=Setup+"Lantern.prefab";
            if(!File.Exists(path)){
                var obj=new GameObject("Lantern");var l=obj.AddComponent<Light2D>();l.lightType=Light2D.LightType.Point;
                var so=new SerializedObject(l);so.FindProperty("m_NormalMapQuality").intValue=(int)Light2D.NormalMapQuality.Fast;
                so.ApplyModifiedPropertiesWithoutUndo();PrefabUtility.SaveAsPrefabAsset(obj,path);Object.DestroyImmediate(obj);
            }
            return Get<GameObject>(path).GetComponent<Light2D>();
        }
        [MenuItem("Deepwyn/Prepare Valley")]
        public static void Prepare()
        {
            if(!AssetDatabase.IsValidFolder(Root+"Setup"))AssetDatabase.CreateFolder("Assets/Deepwyn","Setup");
            var renderer=Create("Renderer2D.asset",ScriptableObject.CreateInstance<Renderer2DData>);
            var pipeline=Create("Pipeline.asset",()=>UniversalRenderPipelineAsset.Create(renderer));
            GraphicsSettings.defaultRenderPipeline=pipeline;QualitySettings.renderPipeline=pipeline;
            ImportArt();
            var cfg=Create("Foundation.asset",()=>{var f=ScriptableObject.CreateInstance<Foundation>();f.Defaults();return f;});
            var lit=Create("Stone.mat",()=>new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default")));
            var flat=Create("Haze.mat",()=>new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")));
            var sway=Create("Canopy.mat",()=>new Material(Get<Shader>(Data+"Shaders/Sway.shader")));
            var glow=Create("Ember.mat",()=>new Material(Get<Shader>(Data+"Shaders/Ember.shadergraph")));
            var rule=Create("Bedrock.asset",MakeBedrock);
            var light=LightPrefab();
            var go=new GameObject("Deepwyn • Into the Depths");
            try{
                go.AddComponent<ValleyScene>().Bind(cfg,lit,flat,sway,glow,rule,light);
                PrefabUtility.SaveAsPrefabAsset(go,Prefab);
            } finally { Object.DestroyImmediate(go); }
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.Vulkan,GraphicsDeviceType.OpenGLES3});
            AssetDatabase.SaveAssets();Validate();
            var current=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if(!Application.isBatchMode&&!current.isDirty&&string.IsNullOrEmpty(current.path))
                EditorSceneManager.OpenScene(Scene);
        }
        [MenuItem("Deepwyn/Validate imports")]
        public static void Validate()
        {
            if(!Get<GameObject>(Prefab).GetComponent<ValleyScene>())throw new InvalidDataException(Prefab);
            var map=JsonUtility.FromJson<Valley>(File.ReadAllText(Data+"Valley.json"));
            foreach(var e in map.layers)ArtSprite(e.id);
            var poses=AssetDatabase.LoadAllAssetsAtPath(Art+"Explorer.png").OfType<Sprite>().Select(s=>s.name).ToHashSet();
            foreach(var c in map.clips)for(int n=0;n<c.count;n++)
                if(!poses.Contains(c.name+"_"+n))throw new InvalidDataException("Frame "+c.name+" "+n);
            foreach(string file in Directory.GetFiles(Data+"Shaders").Where(s=>s.EndsWith(".shader")||s.EndsWith(".shadergraph")))
                if(ShaderUtil.ShaderHasError(Get<Shader>(file.Replace('\\','/'))))throw new InvalidDataException(file);
            foreach(string name in new[]{"wind","foliage","birds","night","rain","lake","depths","gravel","soil","door","bell","creak","fire","cloth","timber","cobbles","stream","room"})
                Get<AudioClip>(Data+"Audio/"+name+".ogg");
            var city=JsonUtility.FromJson<Town>(File.ReadAllText(Data+"Town.json"));
            foreach(var e in city.objects){
                ArtSprite(e.id);
                if(e.kind=="facade")ArtSprite(e.id+"Glow");
            }
            var lodge=JsonUtility.FromJson<Lodgings>(File.ReadAllText(Data+"Rooms.json"));
            var parts=AssetDatabase.LoadAllAssetsAtPath(Art+"Fittings.png").OfType<Sprite>().Select(s=>s.name).ToHashSet();
            if(lodge.rooms.Length!=city.rooms.Length||parts.Count!=lodge.pieces.Length)throw new InvalidDataException("Rooms");
            foreach(var room in lodge.rooms)foreach(var p in room.items)
                if(!parts.Contains("Fit_"+p.id))throw new InvalidDataException(p.id);
            foreach(string id in new[]{"Ridge","Wilds","Quartz1","Quartz2","Quartz3","OldRoad","Rill","OldGrowth","Lodes","Sill","Footwall","Caprock","CaveSun","CaveFar","CaveArch","CaveShelf","CaveSpurs","Talus0","Talus1","Talus2","TBasalt0","TBasalt1","TBasalt2"})ArtSprite(id);
            var trims=AssetDatabase.LoadAllAssetsAtPath(Art+"TTrim.png").OfType<Sprite>().Select(s=>s.name).ToHashSet();
            foreach(var pose in poses)if(!trims.Contains("trim_"+pose))throw new InvalidDataException("Seams "+pose);
            foreach(var name in new[]{"Explorer","TTrim","DSwing","DBlade","DWild","DPeople","DVeins"}){
                var main=Get<Texture2D>(Art+name+".png");var bump=Get<Texture2D>(Art+name+"_N.png");
                var importer=(TextureImporter)AssetImporter.GetAtPath(Art+name+".png");
                if(main.width!=bump.width||main.height!=bump.height||bump.filterMode!=FilterMode.Point||
                    !importer.secondarySpriteTextures.Any(t=>t.name=="_NormalMap"&&t.texture==bump))
                    throw new InvalidDataException("Missing matching normal for "+name);
            }
            foreach(var sheet in Sheets){
                var sprites=AssetDatabase.LoadAllAssetsAtPath(Art+sheet.Key+".png").OfType<Sprite>().ToArray();
                if((sheet.Key=="DWild"||sheet.Key=="DEyes")&&sprites.Any(s=>s.pivot.y!=8||s.pivot.x!=40))throw new InvalidDataException("Creature feet");
                if((sheet.Key=="DTarn"||sheet.Key=="DRelief"||sheet.Key=="DGalleries")&&sprites.Any(s=>s.pivot.y!=0||s.pivot.x!=s.rect.width*.5f))
                    throw new InvalidDataException(sheet.Key+" contact pivot");
                if(sprites.Length!=sheet.Value.columns*sheet.Value.rows)throw new InvalidDataException(sheet.Key);
                var names=sprites.Select(s=>s.name).ToHashSet();
                for(int n=0;n<sprites.Length;n++)
                    if(!names.Contains(sheet.Key+"_"+n))throw new InvalidDataException(sheet.Key+" missing "+n);
                var importer=(TextureImporter)AssetImporter.GetAtPath(Art+sheet.Key+".png");
                if(importer.filterMode!=FilterMode.Point||importer.spritePixelsPerUnit!=16||importer.mipmapEnabled)
                    throw new InvalidDataException(sheet.Key+" sampling");
            }
            foreach(string name in new[]{"earth","strike","metal","chime","crumble","gather","kindle","satchel","shift","snap","seep","slip","coke","cupric","fissure","golden","tinkle","draft",
                "coins","knife","chop","anvil","thrust","string","swipe","straw","voice0","voice1","voice2","voice3","voice4","voice5","shoring","rill","mycelium","quartz","links","whistle"})
                Get<AudioClip>(Data+"Audio/"+name+".ogg");
            foreach(string name in new[]{"MGold","MThreshold","MOpen","MArcade","MDrape","MBook","DPanel","DSlot","DButton","DItems","DGuard","DLife","SForge","SBelt","SItems","SArrow","SDisplay","SBars","SPicks","SSuit0","SSuit1","SSuit2","SSuit3","SSuit4","SArms0","SArms1","SArms2","SArms3","SArms4"})ArtSprite(name);
            for(int i=0;i<10;i++)for(int j=0;j<6;j++)Get<AudioClip>(Data+"Audio/den"+i+"_"+j+".ogg");
            TownChecks.Run(city,map);
            DepthChecks.Run(File.ReadAllText(Data+"Depths.txt"));
            DepthChecks.Run(File.ReadAllText(Data+"Depths035.txt"));
            SilenceChecks.Run(File.ReadAllText(Data+"Depths.txt"),File.ReadAllText(Data+"Depths035.txt"));
            GeologyChecks.Run(File.ReadAllText(Data+"Depths.txt"),File.ReadAllText(Data+"Depths035.txt"));
            RebirthChecks.Run();
            CreatureChecks.Run();
            LightChecks.Run();
            SteelChecks.Run();
            MerchantChecks.Run();
            CheckDigCollision();
            Debug.Log("Deepwyn: imports OK, "+poses.Count+" poses.");
        }
        static void CheckDigCollision()
        {
            var go=new GameObject("Dig QA");
            var tile=ScriptableObject.CreateInstance<Tile>();
            try{
                go.AddComponent<Grid>();go.transform.position=new Vector3(200,0,0);
                var wall=new GameObject("Wall"){layer=8};
                wall.transform.SetParent(go.transform,false);
                var map=wall.AddComponent<Tilemap>();
                tile.sprite=ArtSprite("Strata0");tile.colliderType=Tile.ColliderType.Grid;
                map.SetTile(Vector3Int.zero,tile);map.SetTile(Vector3Int.right,tile);
                var collider=MineTerrain.Collision(map);
                bool Present(float x)=>Physics2D.Raycast(new Vector2(x,2),Vector2.down,3,1<<8).collider!=null;
                void Sync(){
                    collider.ProcessTilemapChanges();
                    wall.GetComponent<CompositeCollider2D>().GenerateGeometry();
                    Physics2D.SyncTransforms();
                }
                Sync();
                if(!Present(200.5f))throw new InvalidDataException("No rock collider");
                map.SetTile(Vector3Int.zero,null);Sync();
                if(Present(200.5f)||!Present(201.5f))throw new InvalidDataException("Collision after dig");
                Debug.Log("Deepwyn: Tilemap and composite collision before and after digging OK.");
            }finally{Object.DestroyImmediate(go);Object.DestroyImmediate(tile);}
        }
        static void Build(BuildTarget target,string path)
        {
            if(!Ready())Prepare();else Validate();
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report=BuildPipeline.BuildPlayer(new[]{Scene},path,target,BuildOptions.None);
            if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException(report.summary.result.ToString());
        }
        // Separate Linux capture build. No test hooks are compiled into normal players.
        public static void Gallery()
        {
            Prepare();
            Directory.CreateDirectory("Builds/Gallery");
            var options=new BuildPlayerOptions{
                scenes=new[]{Scene},locationPathName="Builds/Gallery/Deepwyn.x86_64",
                target=BuildTarget.StandaloneLinux64,options=BuildOptions.None,
                extraScriptingDefines=new[]{"DEEPWYN_VISUAL_CHECK"}
            };
            var result=BuildPipeline.BuildPlayer(options);
            if(result.summary.result!=BuildResult.Succeeded)throw new BuildFailedException(result.summary.result.ToString());
        }
        [MenuItem("Deepwyn/Build/Android ARM64")]
        public static void Android()=>Build(BuildTarget.Android,"Builds/Android/Deepwyn.apk");
        [MenuItem("Deepwyn/Build/Windows x64")]
        public static void Windows()=>Build(BuildTarget.StandaloneWindows64,"Builds/Windows/Deepwyn.exe");
        [MenuItem("Deepwyn/Build/Linux x64")]
        public static void Linux()=>Build(BuildTarget.StandaloneLinux64,"Builds/Linux/Deepwyn.x86_64");
    }
}
