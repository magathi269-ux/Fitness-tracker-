using UnityEngine;
using System.Collections.Generic;

public class World : MonoBehaviour {
    public string room="Gym", theme="urban", action="Idle";
    public int level=1; public bool mini=true; public float stature=170, body=1; public int skin=0;
    public int attempts, baskets; public float shotPower=.6f;
    Transform scene, avatar, torso, head, leftArm,rightArm,leftLeg,rightLeg,ball;
    Camera cam; Vector3 shotStart,shotEnd; float shotTime=-1; bool made;
    Dictionary<string,Material> mats=new Dictionary<string,Material>();
    Color accent, wall, floor;
    Material Mat(Color c) {
      string key=ColorUtility.ToHtmlStringRGBA(c);
      if(!mats.ContainsKey(key)){var shader=Shader.Find("Standard"); if(shader==null)shader=Shader.Find("Diffuse"); var m=new Material(shader);m.color=c;mats[key]=m;}return mats[key];
    }
    Color C(string hex){ Color c;ColorUtility.TryParseHtmlString("#"+hex,out c);return c; }
    Transform Add(string n,PrimitiveType type,Vector3 p,Vector3 scale,Color c,Transform parent){
      var o=GameObject.CreatePrimitive(type);o.name=n;o.transform.SetParent(parent,false);o.transform.localPosition=p;o.transform.localScale=scale;
      o.GetComponent<Renderer>().sharedMaterial=Mat(c);return o.transform;
    }
    Transform Pivot(string n,Vector3 p,Transform parent){var t=new GameObject(n).transform;t.SetParent(parent,false);t.localPosition=p;return t;}
    Transform Box(string n,Vector3 p,Vector3 s,Color c,Transform par){return Add(n,PrimitiveType.Cube,p,s,c,par);}
    Transform Sphere(string n,Vector3 p,Vector3 s,Color c,Transform par){return Add(n,PrimitiveType.Sphere,p,s,c,par);}
    void Awake(){
      cam=new GameObject("World camera").AddComponent<Camera>();cam.tag="MainCamera";cam.transform.position=new Vector3(5.8f,4.35f,-8.4f);cam.transform.LookAt(new Vector3(0,1.2f,0));cam.orthographic=true;cam.orthographicSize=4.25f;
      var l=new GameObject("Key light").AddComponent<Light>();l.type=LightType.Directional;l.intensity=1.35f;l.transform.rotation=Quaternion.Euler(48,-25,0);l.shadows=LightShadows.Soft;
      RenderSettings.ambientLight=new Color(.67f,.70f,.76f); Rebuild();
    }
    public void Rebuild(){
      if(scene!=null)Destroy(scene.gameObject);scene=Pivot("Better Me • "+room,Vector3.zero,transform);ball=null;shotTime=-1;
      accent=C(theme=="cozy"?"D091B2":theme=="nature"?"8CAD78":theme=="neon"?"A88BFA":"B9ED72");
      wall=C(theme=="cozy"?"D7C1BC":theme=="nature"?"A9BC9B":theme=="neon"?"434366":"54677D");
      floor=C(theme=="cozy"?"EAE0D7":theme=="nature"?"C2AB84":theme=="neon"?"313249":"8395A1");
      cam.backgroundColor=C(theme=="cozy"?"F2DCE9":theme=="nature"?"DAE7CE":theme=="neon"?"141225":"132331");cam.clearFlags=CameraClearFlags.SolidColor;
      Box("Platform",new Vector3(0,-.18f,0),new Vector3(8,.32f,7),floor,scene);
      if(room!="Court"&&room!="Park"){
        Box("Back wall",new Vector3(0,1.55f,3.47f),new Vector3(8,3.3f,.18f),wall,scene);
        Box("Side wall",new Vector3(-3.95f,1.55f,0),new Vector3(.18f,3.3f,7),wall,scene);
        for(int i=0;i<3;i++)Box("Window",new Vector3(-2.7f+i*2.4f,2.05f,3.34f),new Vector3(1.85f,1.45f,.06f),C("D9EFF0"),scene);
        Box("Accent rail",new Vector3(0,.22f,3.31f),new Vector3(7.8f,.14f,.07f),accent,scene);
      }
      if(room=="Gym"){
        for(int i=0;i<3;i++){float x=-2.8f+i*2.2f;Box("Bench base",new Vector3(x,.33f,1.6f),new Vector3(.65f,.65f,1.35f),C("273747"),scene);Box("Bench cushion",new Vector3(x,.71f,1.6f),new Vector3(.82f,.18f,1.55f),accent,scene);}
        for(int i=0;i<4;i++){float x=-2.9f+i*.7f; Dumbbell(new Vector3(x,.19f,-1.8f),scene);}
        Box("Rack",new Vector3(2.85f,1.1f,2),new Vector3(.12f,2.2f,.12f),C("283747"),scene);Box("Rack",new Vector3(1.45f,1.1f,2),new Vector3(.12f,2.2f,.12f),C("283747"),scene);Box("Pull up bar",new Vector3(2.15f,2.18f,2),new Vector3(1.5f,.09f,.09f),accent,scene);
      }else if(room=="Studio"){
        for(int i=0;i<3;i++)Box("Pilates mat",new Vector3(-2.5f+i*2.5f,.025f,.9f),new Vector3(1.2f,.05f,2.4f),accent,scene);
        Sphere("Exercise ball",new Vector3(3,.48f,2.4f),Vector3.one*.95f,C("D8A6D4"),scene);
      }else if(room=="Court"){
        Box("Court surface",new Vector3(0,.01f,0),new Vector3(7.6f,.04f,6.6f),C("BE8B5C"),scene);
        for(int i=-1;i<=1;i+=2){Box("Sideline",new Vector3(i*3.65f,.045f,0),new Vector3(.045f,.02f,6.4f),Color.white,scene);Box("Baseline",new Vector3(0,.045f,i*3.2f),new Vector3(7.3f,.02f,.045f),Color.white,scene);}
        Box("Hoop pole",new Vector3(0,1.5f,2.98f),new Vector3(.16f,3,.16f),C("334155"),scene);
        Box("Backboard",new Vector3(0,3,2.8f),new Vector3(1.65f,1.0f,.12f),C("E5E7EB"),scene);
        Box("Target",new Vector3(0,2.96f,2.72f),new Vector3(.65f,.5f,.02f),C("F59E0B"),scene);
        for(int i=0;i<24;i++){float r=i*Mathf.PI*2/24;Sphere("Rim",new Vector3(Mathf.Cos(r)*.31f,2.6f,2.34f+Mathf.Sin(r)*.31f),Vector3.one*.085f,C("DE6941"),scene);}
        for(int i=0;i<12;i++){float r=i*Mathf.PI*2/12;var net=Box("Net",new Vector3(Mathf.Cos(r)*.22f,2.39f,2.34f+Mathf.Sin(r)*.22f),new Vector3(.025f,.38f,.025f),Color.white,scene);net.rotation=Quaternion.Euler(12*Mathf.Cos(r),0,12*Mathf.Sin(r));}
        ball=Sphere("Basketball",new Vector3(.52f,1,-.5f),Vector3.one*.37f,C("E77B33"),scene);
      }else if(room=="Kitchen"){
        Box("Counter",new Vector3(0,.52f,2.65f),new Vector3(6,1.05f,1.0f),C("ECE2CE"),scene);
        for(int i=0;i<5;i++)Sphere("Fruit",new Vector3(-2+i*.38f,1.17f,2.45f),Vector3.one*.24f,i%2==0?C("A5C76E"):C("EAA66B"),scene);
      }else if(room=="Park"){
        for(int i=0;i<6;i++){float x=-3.3f+i*1.3f;Box("Trunk",new Vector3(x,.65f,2.65f),new Vector3(.21f,1.3f,.21f),C("876B51"),scene);Sphere("Tree",new Vector3(x,1.65f,2.65f),new Vector3(1.1f,1.65f,1.1f),C("6A936D"),scene);}
        Box("Track",new Vector3(0,.02f,-1.65f),new Vector3(7.6f,.04f,1.6f),C("B66B5C"),scene);
      }else{
        Box("Bed",new Vector3(-2,.35f,2),new Vector3(2,.7f,2.5f),C("DED8D1"),scene);Box("Blanket",new Vector3(-2,.77f,1.75f),new Vector3(1.9f,.2f,1.8f),accent,scene);
      }
      CreateAvatar();
    }
    void Dumbbell(Vector3 p,Transform par){Box("Grip",p,new Vector3(.55f,.09f,.09f),C("313C48"),par);for(int i=-1;i<=1;i+=2)Box("Weight",p+new Vector3(i*.27f,0,0),new Vector3(.16f,.33f,.33f),C("263544"),par);}
    void CreateAvatar(){
      avatar=Pivot("Original avatar",new Vector3(0,.08f,-.65f),scene);
      Color flesh=C(new[]{"E1AE8D","B67C56","80513C","F1C7AC"}[Mathf.Clamp(skin,0,3)]),cloth=accent, pants=C("25384C"),hair=C("352921");
      float h=Mathf.Clamp(stature/170,.65f,1.45f),w=Mathf.Clamp(body,.75f,1.25f);
      avatar.localScale=Vector3.one*h;
      float leg=mini?.65f:.92f, chest=mini?.64f:.69f, headSize=mini?.62f:.39f;
      torso=Pivot("Torso",new Vector3(0,leg,0),avatar);
      Add("Athletic top",mini?PrimitiveType.Cube:PrimitiveType.Capsule,new Vector3(0,chest*.48f,0),new Vector3(.60f*w,mini?chest:chest*.58f,.31f*w),cloth,torso);
      Sphere("Hips",new Vector3(0,.05f,0),new Vector3(.57f*w,.28f,.31f),pants,torso);
      head=Pivot("Head",new Vector3(0,chest+.15f,0),torso);
      Add("Face",mini?PrimitiveType.Cube:PrimitiveType.Sphere,Vector3.zero,new Vector3(headSize*.86f,headSize,headSize*.80f),flesh,head);
      Sphere("Hair",new Vector3(0,headSize*.33f,.045f),new Vector3(headSize*.94f,headSize*.47f,headSize*.85f),hair,head);
      for(int i=-1;i<=1;i+=2)Sphere("Eye",new Vector3(i*headSize*.18f,.015f,-headSize*.40f),Vector3.one*headSize*.085f,C("242C34"),head);
      leftArm=Limb("Left arm",torso,new Vector3(-.36f*w,chest*.8f,0),mini?.49f:.62f,.15f,flesh,mini);
      rightArm=Limb("Right arm",torso,new Vector3(.36f*w,chest*.8f,0),mini?.49f:.62f,.15f,flesh,mini);
      leftLeg=Limb("Left leg",avatar,new Vector3(-.15f*w,leg,0),leg,.21f*w,pants,mini);
      rightLeg=Limb("Right leg",avatar,new Vector3(.15f*w,leg,0),leg,.21f*w,pants,mini);
      if(level>=2){Box("Progress badge",new Vector3(0,chest*.6f,-.19f),new Vector3(.13f,.13f,.035f),C("F2D079"),torso);for(int i=0;i<Mathf.Min(5,level-1);i++)Sphere("Skill badge",new Vector3(-.28f+i*.14f,chest+.08f,-.2f),Vector3.one*.08f,C("F1D27D"),torso);}
      foreach(var t in new[]{leftLeg,rightLeg})Box("Trainer",new Vector3(0,-leg+.07f,-.09f),new Vector3(.25f,.15f,.40f),Color.white,t);
    }
    Transform Limb(string n,Transform parent,Vector3 p,float l,float width,Color color,bool block){
      var t=Pivot(n,p,parent);Add(n,block?PrimitiveType.Cube:PrimitiveType.Capsule,new Vector3(0,-l*.48f,0),new Vector3(width,block?l:l*.5f,width),color,t);return t;
    }
    public void Turn(float angle){if(avatar!=null)avatar.Rotate(0,angle,0);}
    public void Walk(float x,float z){if(avatar==null)return;var p=avatar.localPosition+new Vector3(x,0,z)*Time.deltaTime*2f;p.x=Mathf.Clamp(p.x,-3,3);p.z=Mathf.Clamp(p.z,-2.6f,2.3f);avatar.localPosition=p;action="Walk";}
    public void Shoot(){if(room!="Court"||ball==null||shotTime>=0)return;attempts++;made=Mathf.Abs(shotPower-.68f)<.12f;shotStart=ball.position;shotEnd=new Vector3(made?0:1.1f,2.6f,2.34f);shotTime=0;action="Shoot";}
    void Update(){
      if(avatar==null)return;float t=Time.time;float s=Mathf.Sin(t*3.5f);
      float arm=action=="Idle"?4:action=="Walk"?35:65,leg=action=="Walk"?30:action=="Squat"?28:action=="Pilates"?22:action=="Push-up"?15:4;
      leftArm.localRotation=Quaternion.Euler(action=="Shoot"?-115:s*arm,0,10);rightArm.localRotation=Quaternion.Euler(action=="Shoot"?-125:-s*arm,0,-10);
      leftLeg.localRotation=Quaternion.Euler(s*leg,0,0);rightLeg.localRotation=Quaternion.Euler(-s*leg,0,0);
      torso.localRotation=Quaternion.Euler(action=="Pilates"?Mathf.Sin(t*2)*23:action=="Squat"?Mathf.Abs(s)*15:action=="Push-up"?65+Mathf.Sin(t*3)*10:0,0,0);
      head.localRotation=Quaternion.Euler(0,Mathf.Sin(t)*7,0);
      if(shotTime>=0&&ball!=null){shotTime+=Time.deltaTime;float q=Mathf.Clamp01(shotTime/1.1f);ball.position=Vector3.Lerp(shotStart,shotEnd,q)+Vector3.up*Mathf.Sin(q*Mathf.PI)*1.65f;if(q>=1){if(made)baskets++;shotTime=-1;ball.position=new Vector3(.52f,1,-.5f);action="Idle";}}
    }
}
