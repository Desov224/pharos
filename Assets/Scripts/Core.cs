using System;using System.Collections.Generic;using UnityEngine;
/* Общие функции. Логика считает в координатах прежней игры (ось X отражена), U() переводит их в координаты Unity. */
public static class M{
 public const float PI=Mathf.PI;
 public static float Sin(float a)=>Mathf.Sin(a);public static float Cos(float a)=>Mathf.Cos(a);
 public static float Atan2(float a,float b)=>Mathf.Atan2(a,b);
 public static float Hyp(float a,float b)=>Mathf.Sqrt(a*a+b*b);
 public static float Rnd(float a,float b)=>UnityEngine.Random.Range(a,b);public static float Rnd(float a)=>UnityEngine.Random.value*a;public static float R01=>UnityEngine.Random.value;
 public static float E(float x)=>Mathf.Clamp01(x);
 public static float L(float a,float b,float t)=>a+(b-a)*t;
 public static float Damp(float a,float b,float k,float dt)=>L(a,b,1-Mathf.Exp(-k*dt));
 public static float Angd(float a,float b){float d=(b-a)%(2*PI);if(d>PI)d-=2*PI;if(d<-PI)d+=2*PI;return d;}
 public static float Ease(float t)=>t*t*(3-2*t);
 public static Vector3 U(float x,float y,float z)=>new Vector3(-x,y,z);
 public static Vector3 U(Vector3 v)=>new Vector3(-v.x,v.y,v.z);
 public static Quaternion Eu(float x,float y,float z)=>Quaternion.AngleAxis(x*Mathf.Rad2Deg,Vector3.right)*Quaternion.AngleAxis(-y*Mathf.Rad2Deg,Vector3.up)*Quaternion.AngleAxis(-z*Mathf.Rad2Deg,Vector3.forward);
 public static Quaternion Eu(Vector3 e)=>Eu(e.x,e.y,e.z);
 public static Quaternion Yaw(float a)=>Quaternion.AngleAxis(-a*Mathf.Rad2Deg,Vector3.up);
 public static Color C(string h,float k=1){ColorUtility.TryParseHtmlString(h,out var c);return new Color(c.r*k,c.g*k,c.b*k,1);}
 public static Color Lin(string h,float k=1){var c=C(h).linear;return new Color(c.r*k,c.g*k,c.b*k,1);}
}
/* сустав на пружине: замах, инерция и отдача */
public class Joint{public Transform t;public Vector3 r,v;
 public Joint(Transform t){this.t=t;}
 public void To(float x,float y,float z,float w,float dt,float ze=.6f){int n=dt>.022f?3:dt>.01f?2:1;float h=dt/n;var g=new Vector3(x,y,z);for(int i=0;i<n;i++){v+=((g-r)*(w*w)-v*(2*ze*w))*h;r+=v*h;}Set();}
 public void Set(){t.localRotation=M.Eu(r);}}
public class Anim{public float v,rel,lean,leanF,vy,sq,p,roll,spin;public int dir=1;public bool air,stun,limp;public string atk;}
