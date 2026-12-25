using System;using System.Collections;using System.Collections.Generic;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
/* Проверка в редакторе: кадры и бои бота. В игру не попадает. */
public static class PharosTest{public static void Refresh(){PharosBuild.Scene();Run();}
 public static void Run(){EditorSceneManager.OpenScene("Assets/Pharos.unity");SessionState.SetString("pharos","go");SessionState.SetBool("oldhero",Environment.GetEnvironmentVariable("PHAROS_OLD")=="1");EditorUtility.audioMasterMute=true;Game.oldHero=Environment.GetEnvironmentVariable("PHAROS_OLD")=="1";EditorApplication.update-=Go;EditorApplication.update+=Go;EditorApplication.isPlaying=true;}
 [InitializeOnLoadMethod]static void Hook(){if(SessionState.GetString("pharos","")!="go")return;Game.oldHero=SessionState.GetBool("oldhero",false);EditorApplication.update-=Go;EditorApplication.update+=Go;}
 static int wait;static IEnumerator run;static void Go(){AudioListener.volume=0;if(EditorApplication.timeSinceStartup>400){Debug.LogError("PHAROS timeout");EditorApplication.Exit(3);return;}if(!EditorApplication.isPlaying||Game.I==null||Game.I.ui==null||wait++<6)return;SessionState.SetString("pharos","");try{if(run==null)run=All();if(run.MoveNext()){if(run.Current is int n)wait=6-n;return;}EditorApplication.Exit(0);}catch(Exception e){Debug.LogError("PHAROS fail "+e);EditorApplication.Exit(2);}}
 static IEnumerator All(){G.enabled=false;G.test=true;string cl=PlayerPrefs.GetString("cls","sword"),vw=PlayerPrefs.GetString("view","tp");int ni=PlayerPrefs.GetInt("night",0);var a=Environment.GetEnvironmentVariable("PHAROS_DO")??"floors";foreach(var x in a.Split(',')){var r=x=="gallery"?Gallery():x=="floors"?Floors_():x=="foes"?FoeShots():x=="ui"?UiShots():x=="flow"?Flow():x=="archer"?Hero_(true):x=="hero"?Hero_():x=="clip"?Clip_():Fights(x);while(r.MoveNext())yield return r.Current;}PlayerPrefs.SetString("cls",cl);PlayerPrefs.SetString("view",vw);PlayerPrefs.SetInt("night",ni);PlayerPrefs.Save();Debug.Log("PHAROS done");}
 const float DT=1/40f,PI=Mathf.PI;static Game G=>Game.I;static string Out=>Environment.GetEnvironmentVariable("PHAROS_OUT")??"Logs";
 static void Ticks(int n,Action f=null){for(int i=0;i<n;i++){f?.Invoke();G.Tick(DT);}}
 static void Shot(string n,int w=960,int h=540){var rt=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);var cv=UnityEngine.Object.FindFirstObjectByType<Canvas>();cv.renderMode=RenderMode.ScreenSpaceCamera;cv.worldCamera=G.cam;cv.planeDistance=G.cam.nearClipPlane*1.5f;G.cam.targetTexture=rt;Canvas.ForceUpdateCanvases();G.ui.Step(0);Canvas.ForceUpdateCanvases();foreach(var sk in UnityEngine.Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None))sk.forceMatrixRecalculationPerRender=true;G.cam.Render();var o=RenderTexture.active;RenderTexture.active=rt;var t=new Texture2D(w,h,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,w,h),0,0);RenderTexture.active=o;G.cam.targetTexture=null;cv.renderMode=RenderMode.ScreenSpaceOverlay;File.WriteAllBytes(Out+"/"+n+".jpg",t.EncodeToJPG(94));rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(t);}
 static void Start(int fl,string cls,string view,bool night){G.god=true;G.fade=0;G.SetNight(night);G.SetCls(cls);G.SetView(view);G.own.Clear();G.StartFloor(fl);G.V.pitch=view=="fp"?-.04f:-.14f;}
 static void Cam(Vector3 p,Vector3 t,float fov){G.cam.fieldOfView=fov;G.cam.transform.position=p;G.cam.transform.LookAt(t);}
 static void Aim(){var f=Near();if(f!=null)G.V.yaw=M.Atan2(f.x-G.P.x,f.z-G.P.z);Ticks(3);}
 static Foe Near()=>G.foes.Where(q=>!q.dead&&q.st!="spawn"&&q.st!="blink").OrderBy(q=>M.Hyp(q.x-G.P.x,q.z-G.P.z)).FirstOrDefault();
 static IEnumerator Gallery(){
   G.Title();yield return 6;Ticks(100);
   var canvas=UnityEngine.Object.FindFirstObjectByType<Canvas>();
   canvas.enabled=false;
   void Print(string id,Vector3 p,Vector3 aim,float lens){
    Cam(p,aim,lens);Shot(id,1600,960);
   }
   Print("Heroes",new Vector3(-1.2f,1.24f,17.6f),new Vector3(-.76f,1.07f,12.8f),32);
   yield return 6;
   Print("Pharos",new Vector3(-.7f,1.24f,17.2f),new Vector3(-.71f,1.05f,12.8f),35);
   foreach(int level in new[]{0,4,8,11}){
    Start(level,"bow","tp",false);G.waveT=1e9f;G.wave=0;yield return 6;Ticks(48);
    var p=G.hero.root.position;
    Print("Scene"+level,p+new Vector3(0,2.74f,4.15f),p+new Vector3(0,1.03f,-3.05f),48);
    G.P.st="draw";G.BotInput(0,0,true);Ticks(28);yield return 4;
    Print("Draw"+level,p+new Vector3(2.65f,1.45f,-1.62f),p+new Vector3(0,1.31f,-.31f),34);
    G.BotInput(0,0,false);Ticks(12);
   }
   canvas.enabled=true;
 }
 static IEnumerator Floors_(){for(int i=0;i<12;i++){Start(i,i%2==0?"sword":"bow","tp",false);yield return 3;Ticks(100);Shot($"f{i:00}_a");Aim();Ticks(10);Shot($"f{i:00}_b");Start(i,"sword","iso",i%2==1);yield return 3;Ticks(110);Shot($"f{i:00}_c");Start(i,i%2==0?"bow":"sword","fp",true);yield return 3;Ticks(100);Aim();Shot($"f{i:00}_d");}}
 /* раскадровка движений героя: PHAROS_OLD=1 показывает прежнее тело */
 static IEnumerator Hero_(bool bow=false){Start(4,bow?"bow":"sword","tp",false);G.waveT=1e9f;G.wave=0;yield return 3;foreach(var k in G.hero.g.GetComponentsInChildren<SkinnedMeshRenderer>(true))k.forceMatrixRecalculationPerRender=true;string pre=Environment.GetEnvironmentVariable("PHAROS_OLD")=="1"?"o_":"n_";if(bow)pre="bow_";var P=G.P;
  void Snap(string n,float yaw=.9f){var p=G.hero.root.position;var q=G.hero.root.rotation*Quaternion.Euler(0,yaw*57.3f,0);Cam(p+q*new Vector3(0,1.35f,3.1f),p+Vector3.up*.95f,44);Shot(pre+n,420,420);}
  void Reset(){P.x=0;P.z=5;P.vx=P.vz=0;P.st="free";P.cd=0;G.V.yaw=PI;P.ang=PI;G.BotInput(0,0,false);Ticks(24);}
  if(bow){Reset();Snap("warm");yield return 4;P.st="draw";G.BotInput(0,0,true);Ticks(26);Snap("draw");Snap("rear",3.4f);G.BotInput(0,0,false);Ticks(18);}
  Reset();Snap("idle0");Ticks(20);Snap("idle1",PI);
  Reset();G.BotInput(0,-1,false);Ticks(16);for(int i=0;i<6;i++){Ticks(4);Snap("run"+i);}
  Reset();G.BotInput(-1,0,false);G.P.face=9;Ticks(14);for(int i=0;i<3;i++){Ticks(5);G.P.face=9;Snap("side"+i);}
  for(int c=0;c<3;c++){Reset();P.combo=(c+2)%3;P.comboT=1;P.buf=.2f;for(int i=0;i<6;i++){Ticks(c==2?4:3);Snap("hit"+c+i);}}
  Reset();P.dbuf=.2f;for(int i=0;i<6;i++){Ticks(2);Snap("roll"+i);}
  Reset();P.jbuf=.2f;for(int i=0;i<4;i++){Ticks(6);Snap("jump"+i);}
  Reset();P.ch=3;P.fbuf=.2f;for(int i=0;i<3;i++){Ticks(4);Snap("fire"+i);}
  Reset();G.god=false;P.hp=1;P.inv=0;G.HurtHero(50,P.x,P.z+1);for(int i=0;i<6;i++){Ticks(8);Snap("die"+i);}}
 /* ролик для сравнения: бег, три удара, перекат, огонь, прыжок */
 static IEnumerator Clip_(){Start(4,"sword","tp",false);G.waveT=1e9f;G.wave=0;yield return 3;foreach(var k in G.hero.g.GetComponentsInChildren<SkinnedMeshRenderer>(true))k.forceMatrixRecalculationPerRender=true;string pre=Environment.GetEnvironmentVariable("PHAROS_OLD")=="1"?"co_":"cn_";var P=G.P;P.x=0;P.z=10;G.V.yaw=PI;Ticks(150);
  for(int i=0;i<150;i++){float iz=i<44||i>=96&&i<112?-1:0;if(i==44||i==52||i==61)P.buf=.3f;if(i==84)P.dbuf=.2f;if(i==114){P.ch=3;P.fbuf=.2f;}if(i==132)P.jbuf=.2f;G.BotInput(0,iz,false);Ticks(2);P.inv=0;G.hero.Show(true);var p=G.hero.root.position;p.y=0;Cam(p+new Vector3(2.9f,1.25f,-1.5f),p+Vector3.up*1.05f,50);Shot(pre+i.ToString("000"),400,440);if(i%30==0)yield return 1;}}
 static IEnumerator FoeShots(){string[] k={"raider","archer","hoplite","bronze","crab","spirit","harpy","shadow","mino","triton","colossus"};foreach(var n in k){bool b=Game.KIND[n].boss;Start(n=="triton"?5:n=="colossus"?11:4,"sword","tp",n=="shadow"||n=="triton");yield return 3;G.P.x=0;G.P.z=b?7:3.6f;G.waveT=1e9f;G.wave=0;var f=G.Spawn(n,new Vector2(0,b?1:-.5f));f.cd=99;Debug.Log("PHAROS dye "+n+" "+string.Join(" ",f.h.own.Select(m=>m.name+(m.HasProperty("_Statue")?"/"+m.GetFloat("_Statue")+"/"+m.GetColor("_ClothTint"):""))));Ticks(b?90:50);f.x=0;f.z=b?1:-.5f;float s=b?2.1f:n=="bronze"?1.45f:1;Vector3 c=new Vector3(.9f*s,1.5f*s,(b?1:-.5f)+3.1f*s),t=new Vector3(0,(n=="crab"?.45f:n=="harpy"?1.75f:1.02f)*s,b?1:-.5f);yield return 2;Cam(c,t,46);Shot("e_"+n+"_1",720,720);
   if(b){f.cd=0;f.st="chase";Ticks(14);Cam(c+new Vector3(-3.5f,.5f,1),t,50);Shot("e_"+n+"_2",720,720);Ticks(24);Cam(c+new Vector3(-3.5f,.5f,2),t,54);Shot("e_"+n+"_3",720,720);f.hp=f.max*.3f;for(int q=0;q<400&&f.sum==0;q++)Ticks(1);Ticks(70);Aim();Shot("e_"+n+"_4");}else{f.st="chase";f.cd=0;f.x=0;f.z=G.P.z-1.4f;for(int q=0;q<120&&f.st!="atk";q++)Ticks(1);Ticks(4);t=M.U(f.x,1*s,f.z);Cam(t+new Vector3(3.2f*s,.5f,.8f),t,50);Shot("e_"+n+"_2",720,720);}G.stop=0;}}
 static IEnumerator UiShots(){G.god=true;PlayerPrefs.SetString("cls","sword");G.SetView("tp");G.SetNight(false);G.Title();Ticks(60);Shot("u_title",1280,720);G.cam.aspect=.5f;Ticks(20);Shot("u_title_n",540,1080);G.cam.ResetAspect();
  Start(4,"bow","tp",false);yield return 3;G.own.AddRange(new[]{"ares","pos","ascl"});G.StartFloor(4);yield return 2;Ticks(140);Shot("u_hud",1280,720);G.Pause(true);Shot("u_pause",1280,720);G.mode="play";G.ui.Lost();G.ui.Show("lost");Shot("u_lost",1280,720);G.ui.Show(null);
  foreach(int fl in new[]{0,5,10}){Start(fl,"sword","tp",fl==5);yield return 2;G.cleared=true;G.world.open=1;G.P.x=G.world.exit.x;G.P.z=G.world.exit.y;Ticks(130);yield return 2;Shot("u_between"+fl,1280,720);}G.cam.aspect=.5f;Ticks(30);Shot("u_between_n",540,1080);G.cam.ResetAspect();
  Start(11,"sword","tp",true);yield return 2;typeof(Game).GetMethod("Cleared",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(G,null);G.wave=9;Ticks(110);Shot("u_ignite",1280,720);Ticks(400);yield return 2;Shot("u_end",1280,720);}
 /* весь путь через выход и дары, враги падают сразу */
 static IEnumerator Flow(){G.test=true;G.god=true;G.SetNight(false);G.SetCls("sword");G.SetView("tp");G.Begin();int n=0;string log="";for(;n<40*600&&G.mode!="end";n++){if(n%60==0)yield return 1;if(G.mode=="between"){log+=" "+(G.floor+1)+":"+G.offer[0];Ticks(40);G.Pick(G.offer[0]);}if(G.mode=="play"){foreach(var f in G.foes.ToArray())if(!f.dead&&f.st!="spawn")G.HurtFoe(f,9999,new Hit{heavy=true});if(G.cleared&&G.world.open>=1){G.P.x=G.world.exit.x;G.P.z=G.world.exit.y;}}G.Tick(DT);}Debug.Log($"PHAROS flow {G.mode} floor={G.floor} t={n*DT:0} own={G.own.Count} max={G.P.max}{log}");
  G.Title();G.god=false;Start(6,"bow","tp",true);G.god=false;int k=0;for(;k<8000&&G.mode=="play";k++)G.Tick(DT);Debug.Log($"PHAROS idle death {G.mode} {k*DT:0}s");G.Retry();Ticks(60);Debug.Log($"PHAROS retry {G.mode} floor={G.floor} hp={G.P.hp}");}
 /* режим "sword-tp-0": герой, камера, ночь; все этажи подряд */
 static IEnumerator Fights(string x){var q=x.Split('-');string c=q[0],v=q[1];bool n=q[2]=="1";var pool=Game.BOONS.Keys.ToArray();int from=q.Length>3?int.Parse(q[3]):0,to=q.Length>4?int.Parse(q[4]):11;
  for(int fl=from;fl<=to;fl++){UnityEngine.Random.InitState(7+fl);Start(fl,c,v,n);var gift=pool.OrderBy(_=>UnityEngine.Random.value).Take(fl).ToArray();G.own.AddRange(gift);G.StartFloor(fl);yield return 2;G.god=false;int hits=0,i=0,heal=0,far=0;float dmg=0;bool nan=false;string bad="";var me=new Foe{K=new Kind{k="me",r=.45f,boss=true}};int kl=G.kills;
   for(;i<40*260&&G.mode=="play";i++){if(i%400==0)yield return 1;var P=G.P;float hp=P.hp;if(P.hp<P.max*.35f&&P.st!="dead"){P.hp=P.max;heal++;}hp=P.hp;var f=Near();float ix=0,iz=0;bool held=false;me.x=P.x;me.z=P.z;if(f!=null){float a=M.Atan2(f.x-P.x,f.z-P.z),d=M.Hyp(f.x-P.x,f.z-P.z),rr=f.K.r;var g=G.Round(me,f.x,f.z,DT);bool wall=M.Hyp(g.x-f.x,g.y-f.z)>.01f;if(wall)a=M.Atan2(g.x-P.x,g.y-P.z);G.V.yaw=a;if(c=="sword"){iz=wall||d>1.1f+rr?-1:0;held=!wall&&d<2.4f+rr;}else{held=!wall&&(P.st!="draw"||P.pw<1);iz=wall||d>11?-1:d<4.5f?1:0;}if(!wall){if(P.ch>=1&&i%50==0)P.fbuf=.4f;if(i%210==0)P.qbuf=.3f;if(P.ult>=100)P.rbuf=.3f;}if(i%95==0)P.dbuf=.2f;if(i%130==0)P.jbuf=.15f;ix=wall?0:Mathf.Sin(i*.03f)*.5f;}else if(G.cleared&&fl<11){var g=G.Round(me,G.world.exit.x,G.world.exit.y,DT);G.V.yaw=M.Atan2(g.x-P.x,g.y-P.z);iz=-1;}
    if(v=="iso"){float a=G.V.yaw,w=-iz,sx=Mathf.Sin(a),sz=Mathf.Cos(a);G.botAim=new Vector2(P.x+sx*6,P.z+sz*6);if(f!=null)G.botAim=new Vector2(f.x,f.z);(ix,iz)=(w*sx-ix*sz,w*sz+ix*sx);}else G.botAim=null;
    G.BotInput(ix,iz,held);G.Tick(DT);if(G.mode!="play")break;if(P.hp<hp){hits++;dmg+=hp-P.hp;}nan|=float.IsNaN(P.x+P.z+G.hero.tor.r.x+G.cam.transform.position.x)||G.foes.Any(z=>float.IsNaN(z.x+z.z));if(G.world.Outside(P.x,P.z,-.3f))far++;foreach(var z in G.foes)if(!z.dead&&z.st!="spawn"&&G.world.Outside(z.x,z.z,-.5f))bad=z.K.k;}
   string res=$"PHAROS {(G.mode=="load"?"ok  ":"FAIL")} {x} f{fl+1:00} {G.mode} {i*DT:0}s kills={G.kills-kl} hits={hits} dmg={dmg:0} heals={heal}{(nan?" NAN":"")}{(far>0?" OUT"+far:"")}{(bad!=""?" FOEOUT "+bad:"")}{(G.mode!="load"?$" wave={G.wave} left={string.Join("/",G.foes.Where(z=>!z.dead).Select(z=>z.K.k+"@"+z.x.ToString("0")+","+z.z.ToString("0")+z.st))} P={G.P.x:0.0},{G.P.z:0.0}":"")}";Debug.Log(res);G.god=true;for(int e=0;e<400&&G.mode=="load";e++)G.Tick(DT);}}
}
