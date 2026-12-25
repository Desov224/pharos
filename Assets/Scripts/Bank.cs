using System;using UnityEngine;
public class Bank:ScriptableObject{
 [Serializable]public struct Mt{public string n;public Material m;}
 [Serializable]public struct Tx{public string n;public Texture2D t;}
 [Serializable]public struct Pf{public string n;public GameObject g;}
 [Serializable]public class Obs{public float x,z,r,ry,s=1,w,d;public int brk,oil,wood,tall,box;}
 [Serializable]public class Room{public GameObject main,low,full;public float ap,ht;public int n,open;public Vector4 door,doorQ,exit,donkey,mirror;public Vector4[] normals,lamps,coals,flames;public Obs[] obs;}
 public GameObject guardian,archer,crate,amph,oil,land,tower,ship;
 public Pf[] parts;public Room[] rooms;public Mt[] mats;public Tx[] ui;public Vector4[] ships;public float[] shipPh;public Font font;public TextAsset skin,anim,archerSkin,archerAnim;public Mesh sphere,octa,shard;
 public Material Mat(string n){foreach(var m in mats)if(m.n==n)return m.m;throw new Exception("Нет материала "+n);}
 public GameObject Part(string n){foreach(var m in parts)if(m.n==n)return m.g;throw new Exception("Нет детали "+n);}
 public Texture2D Ui(string n){foreach(var m in ui)if(m.n==n)return m.t;return null;}}
