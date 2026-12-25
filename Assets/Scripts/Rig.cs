using System.Collections.Generic;using UnityEngine;using static M;
/* Тело: герой или враг. Готовых клипов нет: позы задаёт код, а двигают их пружины. */
public class Rig{
 public GameObject g;public Transform root;public string kind;public float run,ph,rel,seed,scale=1;public bool guard;
 public Joint hip,tor,head,armR,elR,handR,armL,elL,handL,legR,knR,legL,knL;public Transform rig,sword,bow,up,lo,arrow;public float swordZ,hipY,hipZ,hipX;
 public bool human=true;public System.Action<float,Anim> extra;public System.Action kill;public Cape cape;public List<Material> own=new List<Material>();public List<Renderer> rends=new List<Renderer>();public GameObject bar;public Material barM;public Skin skin;
 public float DrawWeight=>bu;float bu,pl,dr;static readonly Quaternion QB=Eu(-.38f,-1.25f,-.83f);Quaternion[] from=new Quaternion[5],goal=new Quaternion[5];Transform[] L;
 public Rig(GameObject prefab,string kind){this.kind=kind;g=new GameObject(kind);root=g.transform;var m=Object.Instantiate(prefab,root,false);seed=Rnd(6);ph=Rnd(6);
  var d=new Dictionary<string,Transform>();foreach(var t in m.GetComponentsInChildren<Transform>())d[t.name]=t;Joint J(string n)=>new Joint(d[n]);
  rig=d["rig"];hip=J("hip");tor=J("tor");head=J("head");armR=J("armR");elR=J("elR");handR=J("handR");armL=J("armL");elL=J("elL");handL=J("handL");legR=J("legR");knR=J("knR");legL=J("legL");knL=J("knL");
  d.TryGetValue("sword",out sword);d.TryGetValue("bow",out bow);if(bow)BindBow(bow);L=new[]{armR.t,elR.t,armL.t,elL.t,handL.t};
  if(d.TryGetValue("cape",out var c)){cape=new Cape(c,tor.t);c.gameObject.SetActive(false);Object.Destroy(c.gameObject);}Collect();}
 public Rig(string kind){this.kind=kind;human=false;g=new GameObject(kind);root=g.transform;seed=Rnd(6);ph=Rnd(6);}
 public void BindBow(Transform b){bow=b;foreach(var t in b.GetComponentsInChildren<Transform>(true)){if(t.name=="upper")up=t;if(t.name=="lower")lo=t;if(t.name=="arrow")arrow=t;}arrow.gameObject.SetActive(false);}
 public void Collect(){rends.Clear();foreach(var r in g.GetComponentsInChildren<Renderer>(true))rends.Add(r);if(cape!=null)foreach(var r in cape.root.GetComponentsInChildren<Renderer>(true))rends.Add(r);}
 /* свои копии материалов: для перекраски врага и вспышки при ударе */
 public void Own(System.Action<Material> f){var map=new Dictionary<Material,Material>();foreach(var r in rends){if(!r.sharedMaterial||!r.sharedMaterial.HasProperty("_Flash"))continue;if(!map.TryGetValue(r.sharedMaterial,out var m)){m=new Material(r.sharedMaterial){name=r.sharedMaterial.name};f?.Invoke(m);map[r.sharedMaterial]=m;own.Add(m);}r.sharedMaterial=m;}}
 public void Flash(Color c,float k){c.a=k;foreach(var m in own)m.SetColor("_Flash",c);}
 public void Show(bool v){if(g.activeSelf!=v)g.SetActive(v);if(cape!=null&&cape.root.activeSelf!=v)cape.root.SetActive(v);}
 public void Kill(){kill?.Invoke();foreach(var m in own)Object.Destroy(m);if(barM)Object.Destroy(barM);if(cape!=null)cape.Kill();Object.Destroy(g);}
 public static void Strings(Transform up,Transform lo,Transform ar,float d){foreach(var q in new[]{up,lo}){var h=new Vector3(0,-q.localPosition.y,-d);var s=q.localScale;s.y=h.magnitude;q.localScale=s;q.localRotation=Quaternion.FromToRotation(Vector3.up,h.normalized);}ar.localPosition=new Vector3(0,0,-.135f-d);}
 static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
 public void Animate(float dt,Anim a){if(skin!=null){if(kind=="bow"){
   // Restore solver coordinates after the previous frame placed the visual hand.
   tor.t.localPosition=Vector3.zero;
   handL.t.localPosition=new Vector3(0,-.358f,0);
   Body(dt,a);
  }skin.Step(dt,a);return;}if(human)Body(dt,a);extra?.Invoke(dt,a);}
 void Body(float dt,Anim a){float T=Time.time;run=Damp(run,Mathf.Clamp(a.v/4.8f,0,1.12f),10,dt);float r=a.air?run*.25f:run;ph+=dt*(1.4f+a.v*2/scale)*(a.air?.3f:1);
  float rl=a.rel;int sg=1;if(Mathf.Abs(rl)>PI/2+.15f){rl-=Mathf.Sign(rl)*PI;sg=-1;}rel=Damp(rel,a.v>.3f?rl:0,12,dt);float hy=Mathf.Clamp(rel,-1.1f,1.1f)*.85f;
  float s=Sin(ph)*sg,c=Cos(ph),id=1-Mathf.Min(1,r*2),br=Sin(T*2.1f+seed)*.035f,sw=Sin(T*.8f+seed)*id;const float k=22;
  float tr=-(s*.92f+.14f*sg)*r,tl=(s*.92f-.14f*sg)*r,kr=(.18f+Mathf.Max(0,c)*1.45f)*r+.05f,kl=(.18f+Mathf.Max(0,-c)*1.45f)*r+.05f,az=sw*.02f;
  if(a.air){float u=Mathf.Clamp(a.vy/7,-1,1);tr=-.95f-u*.25f;kr=1.35f+u*.3f;tl=.35f+u*.25f;kl=.65f;}
  if(sg<0){kr=(.18f+Mathf.Max(0,-c)*1.2f)*r+.05f;kl=(.18f+Mathf.Max(0,c)*1.2f)*r+.05f;}
  float tx=.2f*r*sg+br*.6f+a.leanF,ty=-hy+s*.22f*r,tz=-a.lean+sw*.02f,hR=-1.1f,hx=-.1f*r-a.leanF*.6f;
  Vector3 aR=V(s*1.05f*r-.1f+br,0,-.13f-r*.05f),eR=V(-.35f-r*.95f,0,0),aL=V(-s*1.05f*r-.06f+br,0,.15f+r*.05f),eL=eR;
  if(a.air){aR=V(-.5f,0,-.9f);aL=V(-.7f,0,.95f);tx+=.12f;}
  if(a.atk!=null){float p=a.p,w=Ease(E(p/.28f)),q=Ease(E((p-.28f)/.24f)),o=Ease(E((p-.62f)/.38f)),d=a.dir,ha=o*.55f;eR=V(-.12f,0,0);hR=-.1f;
   if(a.atk=="slash"){float f=L_(0,-1.55f*d,w)+q*3*d;ty+=(L_(0,-.85f,w)+q*1.95f)*d*(1-ha);aR=V(-1.45f+w*(1-q)*.25f*d,0,f*(1-ha));tx+=.1f+q*.2f;aL=V(.45f-w*.5f,0,.6f);eL=V(-.7f,0,0);}
   if(a.atk=="over"){aR=V(L_(-.4f,-3.1f,w)+q*2.7f,0,-.1f);tx+=L_(0,-.4f,w)+q*1.05f*(1-ha);aL=V(L_(0,-2.6f,w)+q*2.2f,0,.2f);ty+=-.35f*w+q*.5f;}
   if(a.atk=="thrust"){aR=V(L_(-.2f,.55f,w)-q*2.1f,0,-.05f);eR=V(L_(-.4f,-1.9f,w)+q*1.85f,0,0);hR=-1.5f+w*.2f+q*1.2f;ty+=(-.75f*w+q*1.35f)*(1-ha);tx+=.1f+q*.35f;aL=V(.4f,0,.6f);}
   if(a.atk=="bow"){float u=w*(1-q);ty=-1.2f;aL=V(-1.5f,0,1.18f);eL=V(0,0,0);aR=V(-1.5f,0,L_(-.25f,-1.05f,u)-q*.5f);eR=V(0,0,L_(1.1f,2.65f,u)*(1-q*.6f));hx=0;hR=0;tx=.02f-q*.06f;}
   if(a.atk=="cast"){aR=V(L_(0,-2.8f,w)+q*1.4f,0,-.25f);aL=V(L_(0,-2.8f,w)+q*1.4f,0,.25f);eL=V(-.2f,0,0);tx+=-.3f*w+q*.6f;}
   if(a.atk=="spin"){aR=V(-1.45f,0,-1.45f);aL=V(-1.3f,0,1.3f);eL=V(-.2f,0,0);tx=.12f;tr=-.25f;tl=.25f;}
   if(a.atk!="bow"&&a.atk!="cast"&&a.atk!="spin"&&!a.air&&r<.4f){tl=L_(tl,-.75f,q*(1-o));kl=L_(kl,.55f,q*(1-o));tr=L_(tr,.6f,q*(1-o));}}
  if(a.stun){tx=-.4f;aR=V(.5f,0,-.7f);aL=V(.5f,0,.7f);hx=-.4f;}
  if(a.limp){tx=0;aR=V(-.3f,0,-1.3f);aL=V(-.2f,0,1.4f);eR=V(-.3f,0,0);eL=V(-.5f,0,0);tr=-.25f;tl=.2f;kr=.5f;kl=.3f;hx=.1f;hR=.05f;}
  float sd=0,hb=-.55f;bool rolling=a.roll>0;if(rolling){tx=.95f;hx=1;ty=0;tr=-1.55f;tl=-1.35f;kr=2;kl=1.8f;aR=V(-1.1f,0,.1f);aL=V(-1.1f,0,-.1f);eR=eL=V(-1.5f,0,0);hR=.1f;}
  if(!a.stun&&!a.limp&&!a.air&&!rolling){sd=id*(a.atk!=null?.5f:1)*(sword?.17f:.13f);if(a.atk==null){aR.z-=.12f*id;aL.z+=.1f*id;if(sword){hR=.2f-r*.35f;aR.z-=.12f*id;eR=V(-.31f-r*.6f,0,0);}else hR=-.15f;}}
  if(guard&&!a.stun&&!a.limp){aL=V(-.3f,0,.22f);eL=V(-1.2f,0,0);if(a.atk==null){aR=V(-.25f+s*.12f*r,0,-.3f);eR=V(-.95f,0,0);}}
  bool bowing=a.atk=="bow";if(bowing){hb=Mathf.Clamp(hy,-.5f,.4f);ty=-1.14f-hb-.55f;}
  if(sword){swordZ=Damp(swordZ,a.atk!=null?0:-.47f*id,16,dt);sword.localRotation=Eu(0,0,swordZ);}
  float ff=a.atk!=null||rolling?34:a.limp?9:k,ze=a.limp?.35f:a.atk!=null?.72f:.58f;
  legR.To(tr,0,-.02f-az-sd,k,dt,.75f);legL.To(tl,0,.02f-az+sd,k,dt,.75f);knR.To(kr,0,0,26,dt,.8f);knL.To(kl,0,0,26,dt,.8f);
  var hp=hip.t.localPosition;hp.y=.09f+(Mathf.Abs(c)*.085f-.03f)*r+br*.12f;hip.t.localPosition=hp;hipY=Damp(hipY,bowing?hb:hy-s*.1f*r,14,dt);hipZ=c*.06f*r+sw*.035f;hip.t.localRotation=Eu(0,hipY,hipZ);if(bowing)ty+=.55f;
  tor.To(tx,ty,tz-c*.04f*r,ff,dt,ze);armR.To(aR.x,aR.y,aR.z,ff,dt,ze);elR.To(eR.x,eR.y,eR.z,ff,dt,ze);handR.To(hR,0,0,ff,dt,ze);armL.To(aL.x,aL.y,aL.z,ff,dt,ze);elL.To(eL.x,eL.y,eL.z,ff,dt,ze);handL.Set();head.To(hx-tx*.55f,Mathf.Clamp(-ty*.75f,-1.2f,1.2f),-tz*.6f,18,dt,.7f);
  float rx=rolling?Ease(a.roll)*2*PI:0,y=rolling?.85f-Sin(a.roll*PI)*.34f:.85f,sq=Mathf.Clamp(a.sq,-.2f,.3f);rig.localScale=V(1+sq*.5f,1-sq,1+sq*.5f);if(sq>0)y-=sq*.55f;if(rolling)y=Mathf.Max(y,.12f-1.08f*Cos(rx+tor.r.x*.9f));Pose(rx,a.spin,y);if(bow)Archer(dt,a);}
 public void Pose(float rx,float ry,float y){if(skin!=null)return;rig.localRotation=Eu(rx,ry,0);rig.localPosition=new Vector3(0,y,0);}
 static float L_(float a,float b,float t)=>a+(b-a)*t;
 /* лучник: левая рука держит лук прямо, правая по двухзвенной схеме тянется к тетиве */
 void Archer(float dt,Anim a){bool on=a.atk=="bow"&&!a.stun;float p=a.p;bu=Damp(bu,on?p<=.3f?1:Mathf.Clamp01((1-p)*2.2f):0,on?26:14,dt);float d=on&&p<=.3f?Ease(Mathf.Clamp01(p/.28f))*.6f:0;pl=d>=pl?d:Damp(pl,0,60,dt);if(on&&p<=.3f)dr=d;Strings(up,lo,arrow,pl);bool sh=on&&p<=.3f;if(arrow.gameObject.activeSelf!=sh)arrow.gameObject.SetActive(sh);
  bow.localRotation=QB;float u=bu;if(u<.01f)return;for(int i=0;i<5;i++)from[i]=L[i].localRotation;
  armL.t.localRotation=goal[2]=Eu(-1.53f,0,1.14f);elL.t.localRotation=goal[3]=Eu(-.045f,0,0);handL.t.localRotation=goal[4]=Quaternion.identity;
  var qb=Quaternion.Inverse(tor.t.localRotation*armL.t.localRotation*elL.t.localRotation);bow.localRotation=qb;
  var bt=tor.t.InverseTransformPoint(bow.TransformPoint(new Vector3(0,0,-.135f-dr-(on&&p>.3f?.05f:0))))-armR.t.localPosition;bt=bt.normalized*Mathf.Clamp(bt.magnitude,.04f,.68f);
  float l2=bt.sqrMagnitude;var bm=bt*(.5f+(.33f*.33f-.358f*.358f)/(2*l2));var bb=new Vector3(.6f,.22f,-1);bb-=bt*(Vector3.Dot(bb,bt)/l2);bm+=bb.normalized*Mathf.Sqrt(Mathf.Max(0,.33f*.33f-bm.sqrMagnitude));
  var qa=Quaternion.FromToRotation(Vector3.down,bm.normalized);goal[0]=qa;goal[1]=Quaternion.FromToRotation(Vector3.down,Quaternion.Inverse(qa)*(bt-bm).normalized);
  for(int i=0;i<5;i++)L[i].localRotation=Quaternion.Slerp(from[i],goal[i],u);bow.localRotation=Quaternion.Slerp(QB,qb,u);}
}
/* Плащ: сетка Верле закреплена на плечах, огибает тело, а модель плаща натянута на неё */
public class Cape{public float S=1;
 public GameObject root;public bool fresh=true;const int nx=8,ny=9,N=nx+1,n=N*(ny+1);const float w=.5f,l=1.06f,sp=.62f;Transform an;Vector3[] p=new Vector3[n],q=new Vector3[n],G=new Vector3[n],A=new Vector3[N];float acc;
 class Part{public Mesh m;public Vector3[] d,nn,P,Q;}List<Part> parts=new List<Part>();
 static float Half(float y)=>M.L(.25f,.41f,Mathf.Clamp01(-y/1.06f));
 static float Zr(float y){float[] a={0,.276f,.747f,1.045f,1.2f},b={0,-.091f,-.142f,-.202f,-.23f};float t=-y;for(int i=1;i<5;i++)if(t<=a[i]||i==4)return M.L(b[i-1],b[i],(t-a[i-1])/(a[i]-a[i-1]));return 0;}
 public Cape(Transform c,Transform tor){c.localRotation=Quaternion.identity;an=new GameObject("cape_anchor").transform;an.SetParent(tor,false);an.localPosition=new Vector3(0,.67f,-.145f);root=new GameObject("cape_cloth");
  foreach(var f in c.GetComponentsInChildren<MeshFilter>(true)){var src=f.sharedMesh;var mx=c.worldToLocalMatrix*f.transform.localToWorldMatrix;var v=src.vertices;var no=src.normals;var pt=new Part{d=new Vector3[v.Length],nn=new Vector3[v.Length],P=new Vector3[v.Length],Q=new Vector3[v.Length]};
   for(int i=0;i<v.Length;i++){var a=mx.MultiplyPoint3x4(v[i]);pt.d[i]=new Vector3(Mathf.Clamp01(a.x/Half(a.y)*.5f+.5f)*nx,Mathf.Clamp01(-a.y/1.06f)*ny,a.z-Zr(a.y));pt.nn[i]=mx.MultiplyVector(no[i]).normalized;}
   pt.m=Object.Instantiate(src);pt.m.MarkDynamic();pt.m.bounds=new Bounds(Vector3.zero,Vector3.one*4000);var o=new GameObject("cape_part");o.transform.SetParent(root.transform,false);o.AddComponent<MeshFilter>().sharedMesh=pt.m;o.AddComponent<MeshRenderer>().sharedMaterial=f.GetComponent<MeshRenderer>().sharedMaterial;parts.Add(pt);}}
 public void Kill(){foreach(var x in parts)Object.Destroy(x.m);Object.Destroy(root);}
 void Lk(int a,int b,float L){var d=p[b]-p[a];float e=d.magnitude;if(e<1e-4f)e=1e-4f;d*=(e-L)/e;if(a<N){p[b]-=d;}else{p[a]+=d*.5f;p[b]-=d*.5f;}}
 public void Step(float dt,Rig h,Vector3 wind,float gy){for(int i=0;i<N;i++){float u=i/(float)nx-.5f;A[i]=an.TransformPoint(new Vector3(u*w,-Mathf.Abs(u)*.1f,-.03f+u*u*.45f));}
  if(fresh||(A[0]-p[0]).sqrMagnitude>2.25f*S*S){fresh=false;for(int j=0;j<=ny;j++)for(int i=0;i<N;i++)p[j*N+i]=q[j*N+i]=A[i]+Vector3.down*(j/(float)ny*l*S);}
  Vector3 b=h.hip.t.position,t=h.head.t.position-b;float tl=Mathf.Max(1e-4f,t.sqrMagnitude),T=Time.time;acc=Mathf.Min(.05f,acc+dt);const float H=1/120f;
  /* цельный герой сильно гнётся: плащ держим за спиной, чтобы не падал на голову */bool bk=h.skin!=null;var fw=h.tor.t.forward;var mid=an.position+fw*.03f;while(acc>=H){acc-=H;for(int k=0;k<n;k++){if(k<N){p[k]=q[k]=A[k];continue;}float f=Mathf.Sin(T*3.1f+k*.7f)*.5f+.5f;var v=(p[k]-q[k])*.978f;if(bk){v.y=Mathf.Min(v.y,.01f);v=Vector3.ClampMagnitude(v,.075f);}q[k]=p[k];p[k]+=v+(wind*f+Vector3.down*15)*(H*H);}
   for(int it=0;it<3;it++){for(int j=1;j<=ny;j++)for(int i=0;i<N;i++){int k=j*N+i;Lk(k-N,k,l*S/ny);if(i<nx)Lk(k,k+1,w*S/nx*(1+j/(float)ny*sp));}
    for(int k=N;k<n;k++){float u=Mathf.Clamp(Vector3.Dot(p[k]-b,t)/tl,-1.1f,1);var c=b+t*u;var d=p[k]-c;float e=Mathf.Max(1e-4f,d.magnitude),R=(u<0?.3f:.25f)*S;if(e<R)p[k]+=d*((R-e)/e);if(bk){float o=Vector3.Dot(p[k]-mid,fw);if(o>0){var m=fw*(o*(k<N*6?.5f:.25f));p[k]-=m;q[k]-=m;}}if(p[k].y<gy+.03f)p[k].y=gy+.03f;}}}
  for(int j=0;j<=ny;j++)for(int i=0;i<N;i++){int k=j*N+i;var x=p[j*N+Mathf.Min(nx,i+1)]-p[j*N+Mathf.Max(0,i-1)];var y=p[Mathf.Max(0,j-1)*N+i]-p[Mathf.Min(ny,j+1)*N+i];G[k]=Vector3.Cross(x,y).normalized;}
  foreach(var P in parts){for(int i=0;i<P.d.Length;i++){var d=P.d[i];int x=Mathf.Min(nx-1,(int)d.x),y=Mathf.Min(ny-1,(int)d.y);float fu=d.x-x,fv=d.y-y;int a=y*N+x,c=a+1,s=a+N,z=s+1;float w0=(1-fu)*(1-fv),w1=fu*(1-fv),w2=(1-fu)*fv,w3=fu*fv;var gn=G[a]*w0+G[c]*w1+G[s]*w2+G[z]*w3;P.P[i]=p[a]*w0+p[c]*w1+p[s]*w2+p[z]*w3+gn*(d.z*S);P.Q[i]=(p[c]-p[a]).normalized*P.nn[i].x+(p[a]-p[s]).normalized*P.nn[i].y+gn*P.nn[i].z;}P.m.SetVertices(P.P);P.m.SetNormals(P.Q);}}
}
