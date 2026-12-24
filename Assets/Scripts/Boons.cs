using System;using System.Collections.Generic;using System.Linq;using UnityEngine;using static M;
/* Дары богов: выбор между этажами */
public class Mods{public float dmg=1,armor=1,spd=1,cd=1,fire=1,luck=1,leech,crit,ab=1,regen,heavy=1,ult=1;public bool wave,phoenix,bolt,gale;}
public partial class Game{
 public static readonly Dictionary<string,(string n,string d,Action<Mods> f)> BOONS=new Dictionary<string,(string,string,Action<Mods>)>{
  ["ares"]=("Копьё Ареса","Обычные удары и стрелы сильнее на 25%",b=>b.dmg*=1.25f),["athena"]=("Эгида Афины","Урона по тебе на 20% меньше",b=>b.armor*=.8f),["hermes"]=("Сандалии Гермеса","Бег быстрее, рывок чаще",b=>{b.spd*=1.13f;b.cd*=.6f;}),["heph"]=("Горн Гефеста","Способности сильнее на 40%",b=>b.fire*=1.4f),
  ["pos"]=("Волна Посейдона","Каждая третья атака пускает волну по кругу",b=>b.wave=true),["ascl"]=("Чаша Асклепия","+35 к запасу здоровья",b=>{}),["tyche"]=("Колесо Тихе","Амфоры и враги вдвое чаще роняют помощь",b=>b.luck=2),["isis"]=("Узел Исиды","Каждый поверженный враг лечит на 5",b=>b.leech+=5),
  ["phoenix"]=("Перо феникса","Раз за этаж спасает от гибели",b=>b.phoenix=true),["zeus"]=("Молния Зевса","Каждое четвёртое попадание бьёт молнией соседей",b=>b.bolt=true),["nike"]=("Венок Ники","Каждый пятый удар наносит двойной урон",b=>b.crit=.2f),["eol"]=("Мех Эола","Рывок ранит всех, сквозь кого проходишь",b=>b.gale=true),
  ["chron"]=("Часы Хроноса","Умения перезаряжаются на 35% быстрее",b=>b.ab*=.65f),["hest"]=("Очаг Гестии","Раны медленно затягиваются в бою",b=>b.regen=1.2f),["herc"]=("Палица Геракла","Тяжёлые удары и полные выстрелы сильнее на 45%",b=>b.heavy=1.45f),["muse"]=("Гимн Муз","Главное умение копится на 60% быстрее",b=>b.ult=1.6f)};
 public Mods B=new Mods();public List<string> own=new List<string>();public string[] offer=new string[0];[NonSerialized]public int floor;[NonSerialized]public bool phx;int nth,zc;
 [Serializable]public class SaveD{public int floor,kills,night;public float time;public string cls;public string[] own;}
 void Recalc(){B=new Mods();foreach(var k in own)BOONS[k].f(B);P.max=(cls=="sword"?120:90)+(own.Contains("ascl")?35:0);}
 public static SaveD LoadSave(){try{var s=JsonUtility.FromJson<SaveD>(PlayerPrefs.GetString("save",""));if(s==null||s.floor<1||s.floor>=Floors.F.Length||s.cls!="sword"&&s.cls!="bow")return null;s.own=(s.own??new string[0]).Where(k=>BOONS.ContainsKey(k)).Distinct().ToArray();return s;}catch{return null;}}
 void Save(){if(god||test)return;PlayerPrefs.SetString("save",floor>0?JsonUtility.ToJson(new SaveD{floor=floor,kills=kills,night=night?1:0,time=playT,cls=cls,own=own.ToArray()}):"");PlayerPrefs.Save();}
 void Third(){if(B.wave&&++nth%3==0){fx.RingAt(P.x,P.z,13,20*B.dmg,5.5f,"#4fe0d0");sfx.Dash();}}
 void Chain(){if(!B.bolt||++zc%4!=0)return;int k=0;foreach(var f in foes.ToArray())if(!Out(f)&&Dist(f)<9&&k++<4){HurtFoe(f,18,new Hit{fire=true,kb=1});fx.Column(f.x,f.z,.32f,"#bfe8ff",.24f);}sfx.Zap();}
}
