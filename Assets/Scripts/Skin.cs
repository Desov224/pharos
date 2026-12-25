using System.Collections.Generic;using System.IO;using System.Linq;using System.Text;using UnityEngine;using static M;
/* Цельное тело со скелетом и записанными движениями. Старый набор суставов остаётся опорой для плаща и отдачи от ударов. */
public class Skin{
 class Clip{public int n,loop;public float stride,ph;public Vector3[] p;public Quaternion[] q;}
 class Pose{public Vector3 p;public Quaternion[] q;public Pose(int k){q=new Quaternion[k];}public void Set(Pose o){p=o.p;System.Array.Copy(o.q,q,q.Length);}}
 readonly bool archer;readonly Rig h;readonly Transform skel;readonly Transform[] b;readonly Dictionary<string,Clip> C=new Dictionary<string,Clip>();readonly int nb;readonly int iC,iSp,iH,iHd,uL,uR;readonly bool[] leg;readonly Vector3 torO,headO,hipO;
 readonly Pose cur,from,loc,act,tmp;string key="";float w=1,dur=.1f,ph,tI,tD,wL,mv;
 static string S(BinaryReader r)=>Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));static Vector3 V(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
 public Skin(Rig h,Bank bank){this.h=h;archer=h.kind=="bow";skel=new GameObject("skel").transform;skel.SetParent(h.root,false);var r=new BinaryReader(new MemoryStream((archer?bank.archerSkin:bank.skin).bytes));nb=r.ReadInt32();b=new Transform[nb];var nm=new string[nb];var wp=new Vector3[nb];
  for(int i=0;i<nb;i++){nm[i]=S(r);int p=r.ReadInt32();var v=V(r);b[i]=new GameObject(nm[i]).transform;b[i].SetParent(p<0?skel:b[p],false);b[i].localPosition=v;wp[i]=v+(p<0?Vector3.zero:wp[p]);}
  var bind=wp.Select(x=>Matrix4x4.Translate(-x)).ToArray();var old=h.g.GetComponentsInChildren<MeshRenderer>(true);
  for(int k=r.ReadInt32();k>0;k--){string mt=S(r);int vc=r.ReadInt32();var v=new Vector3[vc];var no=new Vector3[vc];var u=new Vector2[vc];var co=new Color[vc];var bw=new BoneWeight[vc];
   for(int i=0;i<vc;i++){v[i]=V(r);no[i]=V(r);u[i]=new Vector2(r.ReadSingle(),r.ReadSingle());co[i]=new Color(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),1);var x=new BoneWeight{weight0=r.ReadSingle(),weight1=r.ReadSingle(),weight2=r.ReadSingle(),weight3=r.ReadSingle()};x.boneIndex0=r.ReadInt32();x.boneIndex1=r.ReadInt32();x.boneIndex2=r.ReadInt32();x.boneIndex3=r.ReadInt32();bw[i]=x;}
   var ix=new int[r.ReadInt32()];for(int i=0;i<ix.Length;i++)ix[i]=r.ReadInt32();var m=new Mesh{name="skin_"+mt,vertices=v,normals=no,uv=u,colors=co,triangles=ix,boneWeights=bw,bindposes=bind};m.RecalculateTangents();m.RecalculateBounds();
   var g=new GameObject("skin_"+mt);g.transform.SetParent(skel,false);var s=g.AddComponent<SkinnedMeshRenderer>();s.sharedMesh=m;s.bones=b;s.rootBone=b[0];s.quality=SkinQuality.Bone4;s.localBounds=new Bounds(Vector3.zero,Vector3.one*3.4f);s.sharedMaterial=bank.Mat(mt);s.skinnedMotionVectors=false;}
  int I(string n)=>System.Array.IndexOf(nm,n);iC=I("Chest");iSp=I("Spine");iH=I("RightHand");iHd=I("Head");uL=I("LeftUpperLeg");uR=I("RightUpperLeg");leg=nm.Select(n=>n=="Hips"||n.Contains("Leg")||n.Contains("Foot")||n.Contains("Toes")).ToArray();
  /* старые детали тела больше не рисуем, меч и плащ переезжают */
  foreach(var o in old)if(o){var t=o.transform;while(t!=h.root&&!t.name.EndsWith("_surface")&&t.name!="head_base")t=t.parent;if(t!=h.root)Object.DestroyImmediate(o);}
  foreach(bool left in new[]{true,false}){
   var plate=(left?h.armL:h.armR).t.Find(left?"PauldronL":"PauldronR");
   if(plate){plate.SetParent(b[I(left?"LeftUpperArm":"RightUpperArm")],false);plate.localRotation=Rest(left);}
  }
  if(!archer){h.sword.SetParent(b[iH],false);h.sword.localPosition=V(r);h.sword.localRotation=new Quaternion(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
  }
  torO=new Vector3(0,.94f,0)-wp[iC];headO=new Vector3(0,archer?1.72095f:1.818f,0)-wp[iHd];hipO=new Vector3(0,.94f,0)-wp[0];
  r=new BinaryReader(new MemoryStream((archer?bank.archerAnim:bank.anim).bytes));for(int k=r.ReadInt32();k>0;k--){string n=S(r);var c=new Clip{n=r.ReadInt32(),loop=r.ReadInt32(),stride=r.ReadSingle(),ph=r.ReadSingle()};c.p=new Vector3[c.n];c.q=new Quaternion[c.n*nb];for(int f=0;f<c.n;f++){c.p[f]=V(r);for(int i=0;i<nb;i++)c.q[f*nb+i]=new Quaternion(r.ReadInt16()/32767f,r.ReadInt16()/32767f,r.ReadInt16()/32767f,r.ReadInt16()/32767f);}C[n]=c;}
  cur=new Pose(nb);from=new Pose(nb);loc=new Pose(nb);act=new Pose(nb);tmp=new Pose(nb);Get("idle",0,cur);}
 void Get(string n,float f,Pose o){var c=C[n];if(c.loop==1)f=Mathf.Repeat(f,c.n);else f=Mathf.Clamp(f,0,c.n-1);int a=Mathf.Min((int)f,c.n-1),z=c.loop==1?(a+1)%c.n:Mathf.Min(a+1,c.n-1);float t=f-a;o.p=Vector3.Lerp(c.p[a],c.p[z],t);for(int i=0;i<nb;i++)o.q[i]=Quaternion.Slerp(c.q[a*nb+i],c.q[z*nb+i],t);}
 void Mix(Pose o,Pose x,float t){if(t<=0)return;o.p=Vector3.Lerp(o.p,x.p,t);for(int i=0;i<nb;i++)o.q[i]=Quaternion.Slerp(o.q[i],x.q[i],t);}
 /* шаги: вперёд, назад и вбок с общей фазой, длина шага подогнана под скорость */
 void Move(float dt,Anim a){float v=a.v,c=Cos(a.rel),s=Sin(a.rel);tI+=dt*30;mv=Damp(mv,E((v-.25f)/1.1f),14,dt);wL=Damp(wL,E((v-1.7f)/1.8f),10,dt);Get("idle",tI,loc);if(mv<.01f)return;
  float wf=Mathf.Max(0,c),wb=Mathf.Max(0,-c),ws=Mathf.Abs(s);wf*=wf;wb*=wb;ws*=ws;float walk=wf*(1-wL),run=wf*wL,sum=wf+wb+ws;string sd=s>0?"left":"right";float st=(walk*C["walk"].stride+run*C["run"].stride+wb*C["back"].stride+ws*C[sd].stride)/sum*1.06f;ph=Mathf.Repeat(ph+v*dt/Mathf.Max(.5f,st),1);
  float acc=0;bool first=true;void Add(string n,float k){if(k<.001f)return;acc+=k;var q=C[n];Get(n,(ph+q.ph)*q.n,first?act:tmp);if(!first)Mix(act,tmp,k/acc);first=false;}Add("walk",walk);Add("run",run);Add("back",wb);Add(sd,ws);Mix(loc,act,mv);}
 static float Map(float p,float hit,float a,float m,float z)=>p<hit?L(a,m,p/hit):L(m,z,(p-hit)/(1-hit));
 public void Step(float dt,Anim a){Move(dt,a);string k="move";float d=.13f,legs=0;var o=act;
  if(a.limp){tD+=dt;k="fall";d=.12f;Get(k,12+tD*46,o);}else{tD=0;
   if(a.roll>0){k="roll";d=.05f;Get(k,1+a.roll*33,o);}
   else if(a.atk=="bow"){o=loc;}
   else if(a.atk=="slash"){bool one=a.dir>0;k=one?"s1":"s2";d=.07f;legs=.75f;Get(k,one?Map(a.p,.32f,9,17,33):Map(a.p,.32f,14,24,40),o);}
   else if(a.atk=="over"){k="over";d=.09f;Get(k,Map(a.p,.36f,27,40,60),o);if(a.air)o.p.y=Mathf.Min(o.p.y,C["idle"].p[0].y);}
   else if(a.atk=="thrust"){k="fire";d=.07f;legs=1;Get(k,Map(a.p,.32f,1,8,31),o);}
   else if(a.atk=="spin"&&!archer){k="spin";d=.08f;Get("s2",25,o);}
   else if(a.atk!=null){k="cast";d=.1f;legs=1;Get("fire",12,o);}
   else if(a.air){k="jump";d=.1f;Get(k,L(9,23,E((7-a.vy)/14)),o);}
   else o=loc;}
  if(o==act&&legs>0&&mv>.02f){float g=legs*mv;/* ноги бегут, корпус бьёт */var hb=act.q[0];act.p=Vector3.Lerp(act.p,loc.p,g);act.q[0]=Quaternion.Slerp(act.q[0],loc.q[0],g);act.q[iSp]=Quaternion.Inverse(act.q[0])*hb*act.q[iSp];for(int i=1;i<nb;i++)if(leg[i])act.q[i]=Quaternion.Slerp(act.q[i],loc.q[i],g);}
  if(k!=key){key=k;from.Set(cur);w=0;dur=d;}w=Mathf.Min(1,w+dt/dur);if(w<1){float e=Ease(w);cur.p=Vector3.Lerp(from.p,o.p,e);for(int i=0;i<nb;i++)cur.q[i]=Quaternion.Slerp(from.q[i],o.q[i],e);}else cur.Set(o);
  b[0].localPosition=cur.p;for(int i=0;i<nb;i++)b[i].localRotation=cur.q[i];
  /* отдача от удара и наклон при разгоне поверх записи */
  if(!archer)h.tor.To(0,0,0,17,dt,.5f);if(!a.limp&&!archer){var add=Eu(h.tor.r.x*.5f+a.leanF*.7f,h.tor.r.y*.5f,h.tor.r.z*.5f-a.lean*.8f);b[iSp].localRotation=Quaternion.Slerp(Quaternion.identity,add,.5f)*b[iSp].localRotation;b[iC].localRotation=Quaternion.Slerp(Quaternion.identity,add,.5f)*b[iC].localRotation;}
  float sq=Mathf.Clamp(a.sq,-.12f,.2f);skel.localScale=new Vector3(1+sq*.4f,1-sq,1+sq*.4f);skel.localRotation=Eu(0,a.spin,0);
  if(archer) AimBow(a);
  h.hip.t.SetPositionAndRotation(b[0].TransformPoint(hipO),b[0].rotation);h.tor.t.SetPositionAndRotation(b[iC].TransformPoint(torO),b[iC].rotation);h.head.t.SetPositionAndRotation(b[iHd].TransformPoint(headO),b[iHd].rotation);
  if(archer){
   h.handL.t.SetPositionAndRotation(b[8].position,b[8].rotation*Rest(true));
   if(a.atk=="bow"&&a.p<=.30f) FitString();
  }}
 // Anchor the drawing fingers at the nock in the final, blended skeleton pose.
 void FitString(){
  Transform arm=b[14], elbow=b[15], hand=b[16];
  Vector3 shoulder=arm.position, line=h.arrow.position-shoulder;
  float l1=Vector3.Distance(shoulder,elbow.position),l2=Vector3.Distance(elbow.position,hand.position);
  float d=Mathf.Clamp(line.magnitude,Mathf.Abs(l1-l2)+.001f,l1+l2-.001f);
  var dir=line.normalized;
  var pole=Vector3.ProjectOnPlane(skel.right*.55f+skel.up*.2f-skel.forward,dir).normalized;
  float along=(l1*l1-l2*l2+d*d)/(2*d);
  Vector3 bend=dir*along+pole*Mathf.Sqrt(Mathf.Max(0,l1*l1-along*along));
  float w=h.DrawWeight;
  arm.rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(elbow.position-shoulder,bend),w)*arm.rotation;
  elbow.rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(hand.position-elbow.position,dir*d-bend),w)*elbow.rotation;
 }

 // Blender binds the arms 0.55 rad away from the torso. The IK solver uses vertical arms.
 static Quaternion Rest(bool left)=>Quaternion.AngleAxis((left?-.55f:.55f)*Mathf.Rad2Deg,Vector3.forward);
 void AimBow(Anim a){
  float draw=h.DrawWeight;
  void Blend(int i,Quaternion q,float w){b[i].localRotation=Quaternion.Slerp(b[i].localRotation,q,w);}
  if(draw>.001f){
   Blend(0,h.hip.t.localRotation,draw);
   Blend(iSp,Quaternion.identity,draw);
   Blend(iC,h.tor.t.localRotation,draw);
   Blend(3,Quaternion.identity,draw);
   Blend(iHd,h.head.t.localRotation,draw);
  }
  // Keep the bow clear of the legs and blend into the two-link draw solution.
  float carry=a.limp||a.roll>0||a.atk=="cast"?0:1;
  for(int side=0;side<2;side++){
   bool left=side==0;int j=left?5:13;
   var rest=Rest(left);var inv=Quaternion.Inverse(rest);
   var upper=left?h.armL:h.armR;var lower=left?h.elL:h.elR;var hand=left?h.handL:h.handR;
   float weight=left?Mathf.Max(draw,carry):draw;
   Blend(j,Quaternion.identity,weight);
   var lift=Eu(-.28f-.14f*Sin(ph*2*PI),0,.51f);
   Blend(j+1,Quaternion.Slerp(lift,upper.t.localRotation,draw)*inv,weight);
   Blend(j+2,rest*Quaternion.Slerp(Eu(-.48f,0,0),lower.t.localRotation,draw)*inv,weight);
   Blend(j+3,rest*hand.t.localRotation,weight);
  }
 }
}
