using System.IO;
using UnityEngine;
using UnityEditor;

public static class StoneRelief {
 [MenuItem("Pharos/Обновить рельеф камня")]
 public static void Bake(){
  foreach(var name in new[]{"lime","pave","mos_star","mos_wave","mos_sun"}){
   string path="Assets/Art/Textures/"+name;
   var src=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
   ImageConversion.LoadImage(src,File.ReadAllBytes(path+".png"));
   int w=src.width,h=src.height;
   var a=src.GetPixels32();var heights=new float[a.Length];
   for(int i=0;i<a.Length;i++){
    var c=a[i];float grey=(c.r+2*c.g+c.b)/1020f;
    heights[i]=name.StartsWith("mos")?Mathf.Min(.33f,grey)*.65f+grey*.06f:grey;
   }
   int X(int i)=>(i+w)%w;
   int Y(int i)=>((i+h)%h)*w;
   float H(int x,int y)=>heights[Y(y)+X(x)];
   float scale=name=="pave"?1.75f:1.12f;
   for(int y=0;y<h;y++)for(int x=0;x<w;x++){
    float dx=H(x-1,y)-H(x+1,y)+.61f*(H(x-3,y)-H(x+3,y));
    float dy=H(x,y-1)-H(x,y+1)+.61f*(H(x,y-3)-H(x,y+3));
    var v=new Vector3(dx*scale,dy*scale,1).normalized;
    a[y*w+x]=new Color(.5f+.5f*v.x,.5f+.5f*v.y,.5f+.5f*v.z);
   }
   src.SetPixels32(a);src.Apply();File.WriteAllBytes(path+"_n.png",src.EncodeToPNG());
   Object.DestroyImmediate(src);
  }
  AssetDatabase.Refresh();
 }
}
