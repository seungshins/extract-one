using UnityEngine;
public partial class Floodline {
 Material reconstruction;
 RenderTexture backdrop;
 string sourceKey;
 // Only cache the current panorama. Zoom, floor movement and UI still use their own transforms.
 Texture SceneArt(string key){
  var src=art[key];
  int factor=key switch{
   "YardTiles" or "EastStrip" or "HighStrip" or "DeepStrip"=>3,
   "forest" or "TollHall" or "Sluice" or "Platform"=>2,
   _=>1
  };
  bool distant=key.StartsWith("Horizon")||key=="SkyDock"||key=="SkyGarden"||key=="CoreHall";
  if(factor==1&&!distant)return src;
  if(sourceKey==key&&backdrop&&backdrop.IsCreated())return backdrop;
  if(!reconstruction){
   var shader=Resources.Load<Shader>("SceneDetail");
   if(!shader||!shader.isSupported)return src;
   reconstruction=new Material(shader);
  }
  int cap=Mathf.Min(4096,SystemInfo.maxTextureSize);
  float ratio=Mathf.Min(factor,cap/(float)Mathf.Max(src.width,src.height));
  int w=Mathf.RoundToInt(src.width*ratio),h=Mathf.RoundToInt(src.height*ratio);
  if(!backdrop||backdrop.width!=w||backdrop.height!=h){
   FreeBackdrop();
   backdrop=new RenderTexture(w,h,0,RenderTextureFormat.ARGB32){name="Field panorama",wrapMode=TextureWrapMode.Clamp};
  }
  if(!backdrop.IsCreated()&&!backdrop.Create())return src;
  reconstruction.SetFloat("_Distance",distant?1:0);
  reconstruction.SetFloat("_Strength",factor==3?.43f:key=="forest"?.32f:.23f);
  var previous=RenderTexture.active;
  Graphics.Blit(src,backdrop,reconstruction);
  RenderTexture.active=previous;
  sourceKey=key;
  return backdrop;
 }
 void FreeBackdrop(){
  if(backdrop){backdrop.Release();Destroy(backdrop);}
  sourceKey=null;
 }
 void OnDestroy(){
  FreeBackdrop();
  if(reconstruction)Destroy(reconstruction);
  if(copperShot)Destroy(copperShot);
 }
}
