using System;
using System.Collections;
using System.Linq;
using System.Globalization;
using System.Text;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class BetterMeApp : MonoBehaviour {
    World world; State state=new State(); string token="",status="Connect to your wellness world.";
    string server="http://127.0.0.1:8000",email="",password="",tab="World";
    string name="",height="",weight="",logKind="workout",logValue="20",logLabel="",goalKind="steps",goalTitle="",goalTarget="6000";
    string video="",transcript="",workoutTitle="",scheduleDate="",scheduleTime="17:00",exerciseText="";
    string board="Inspiration",pinTitle="",pinUrl="",pinImage="",pinNote="",chat="",reminderTime="17:00";
    string session="Squat"; float started=-1; int lastScore=0; bool busy,dirty,saving,autoSteps;
    Vector2 scroll; GUIStyle heading,caption,button,field,panel,small; Texture2D bg,card,highlight;
    Dictionary<string,Texture2D> images=new Dictionary<string,Texture2D>();
    string Day=>DateTime.Now.ToString("yyyy-MM-dd"); bool SignedIn=>!string.IsNullOrEmpty(token);
    void Start(){
      Application.targetFrameRate=60;Screen.sleepTimeout=SleepTimeout.SystemSetting;
      server=PlayerPrefs.GetString("server",Application.platform==RuntimePlatform.Android?"http://192.168.1.2:8000":"http://127.0.0.1:8000");
      world=gameObject.AddComponent<World>();world.GetComponentInChildren<Camera>();Camera.main.rect=new Rect(0,.51f,1,.39f);scheduleDate=Day;
    }
    Texture2D ColorTex(string hex){Color c;ColorUtility.TryParseHtmlString("#"+hex,out c);var t=new Texture2D(1,1);t.SetPixel(0,0,c);t.Apply();return t;}
    void Styles(){
      if(bg!=null)return;bg=ColorTex("101D28");card=ColorTex("203545");highlight=ColorTex("B8ED75");
      heading=new GUIStyle(GUI.skin.label){fontSize=36,fontStyle=FontStyle.Bold,wordWrap=true};heading.normal.textColor=Color.white;
      caption=new GUIStyle(GUI.skin.label){fontSize=23,wordWrap=true};caption.normal.textColor=new Color(.77f,.86f,.89f);
      small=new GUIStyle(caption){fontSize=19};
      button=new GUIStyle(GUI.skin.button){fontSize=23,fontStyle=FontStyle.Bold,wordWrap=true,padding=new RectOffset(12,12,9,9),margin=new RectOffset(5,5,5,5)};button.normal.background=card;button.normal.textColor=Color.white;
      field=new GUIStyle(GUI.skin.textField){fontSize=23,padding=new RectOffset(12,12,10,10),wordWrap=true};field.normal.background=card;field.normal.textColor=Color.white;field.focused.textColor=Color.white;
      panel=new GUIStyle(GUI.skin.box){padding=new RectOffset(18,18,14,14)};panel.normal.background=card;
    }
    void Label(string x){GUILayout.Label(x,caption);}
    void Title(string x){GUILayout.Label(x,heading);}
    bool Btn(string x,params GUILayoutOption[] opts){return GUILayout.Button(x,button,opts.Length==0?new[]{GUILayout.MinHeight(54)}:opts);}
    string Input(string title,string value){Label(title);return GUILayout.TextField(value,field,GUILayout.MinHeight(48));}
    string Multi(string title,string value){Label(title);return GUILayout.TextArea(value,field,GUILayout.MinHeight(110));}
    void Row(string[] choices,string current,Action<string> select){GUILayout.BeginHorizontal();foreach(var x in choices){var prior=GUI.backgroundColor;if(x==current)GUI.backgroundColor=new Color(.66f,.94f,.43f);if(Btn(x,GUILayout.MinHeight(52)))select(x);GUI.backgroundColor=prior;}GUILayout.EndHorizontal();}
    void OnGUI(){
      Styles();float scale=Mathf.Min(Screen.width/720f,Screen.height/1280f);float w=Screen.width/scale,h=Screen.height/scale;
      GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(scale,scale,1));GUI.DrawTexture(new Rect(0,0,w,h*.10f),bg);GUI.DrawTexture(new Rect(0,h*.49f,w,h*.51f),bg);
      GUILayout.BeginArea(new Rect(22,13,w-44,h*.09f-10));GUILayout.BeginHorizontal();GUILayout.BeginVertical();Title("better me");GUILayout.Label(SignedIn?"YOUR WELLNESS WORLD  •  "+state.profile.name:"WELLNESS WORLD",small);GUILayout.EndVertical();GUILayout.FlexibleSpace();if(SignedIn){GUILayout.Label("LV "+(1+XP()/100)+"  /  "+XP()+" XP",caption);}GUILayout.EndHorizontal();GUILayout.EndArea();
      if(!SignedIn){GUI.DrawTexture(new Rect(0,h*.49f,w,h*.51f),bg);GUILayout.BeginArea(new Rect(24,h*.50f,w-48,h*.48f));scroll=GUILayout.BeginScrollView(scroll);Title("Make today yours.");Label(status);server=Input("Backend address",server);email=Input("Email",email);Label("Password");password=GUILayout.PasswordField(password,'•',field,GUILayout.MinHeight(48));GUILayout.BeginHorizontal();if(Btn("Sign in")&&!busy)StartCoroutine(Login(false));if(Btn("Create account")&&!busy)StartCoroutine(Login(true));GUILayout.EndHorizontal();GUILayout.EndScrollView();GUILayout.EndArea();return;}
      GUILayout.BeginArea(new Rect(18,h*.43f,w-36,h*.055f));GUILayout.BeginHorizontal();if(Btn("‹ Rotate",GUILayout.MinHeight(48)))world.Turn(-30);if(Btn(world.mini?"Mini-me":"Athlete",GUILayout.MinHeight(48))){state.profile.avatar=world.mini?"athlete":"mini";ApplyProfile();Save();}if(Btn("Rotate ›",GUILayout.MinHeight(48)))world.Turn(30);GUILayout.EndHorizontal();GUILayout.EndArea();
      GUILayout.BeginArea(new Rect(18,h*.5f,w-36,h*.42f));scroll=GUILayout.BeginScrollView(scroll);Label(status);
      switch(tab){case "World":WorldPanel();break;case "Track":TrackPanel();break;case "Goals":GoalsPanel();break;case "Schedule":SchedulePanel();break;case "Coach":CoachPanel();break;case "Boards":BoardsPanel();break;case "Profile":ProfilePanel();break;}
      GUILayout.EndScrollView();GUILayout.EndArea();
      GUILayout.BeginArea(new Rect(8,h*.928f,w-16,h*.071f));Row(new[]{"World","Track","Goals","Schedule","Coach","Boards","Profile"},tab,x=>{tab=x;scroll=Vector2.zero;});GUILayout.EndArea();
    }
    void WorldPanel(){
      Title(world.room=="Court"?"Basketball court":world.room+" • your space");
      Row(new[]{"Gym","Studio","Court"},world.room,Room);Row(new[]{"Park","Kitchen","Rest"},world.room,Room);
      GUILayout.BeginHorizontal();if(GUILayout.RepeatButton("←",button,GUILayout.MinHeight(48)))world.Walk(-1,0);if(GUILayout.RepeatButton("↑",button,GUILayout.MinHeight(48)))world.Walk(0,1);if(GUILayout.RepeatButton("↓",button,GUILayout.MinHeight(48)))world.Walk(0,-1);if(GUILayout.RepeatButton("→",button,GUILayout.MinHeight(48)))world.Walk(1,0);GUILayout.EndHorizontal();
      if(world.room=="Court"){
        Label("Virtual hoops • "+world.baskets+" / "+world.attempts+"  (not exercise)");
        Label("Shot power: "+Mathf.RoundToInt(world.shotPower*100)+"%");world.shotPower=GUILayout.HorizontalSlider(world.shotPower,0,1,GUILayout.Height(32));if(Btn("Shoot basket"))world.Shoot();
      }
      Row(new[]{"Squat","Pilates","Push-up","Walk","Basketball"},session,x=>session=x);
      if(started<0){if(Btn("Start real-life "+session+" session")){started=Time.realtimeSinceStartup;world.action=session;status="Session running • move at your own pace.";}}
      else {Label("Session running: "+TimeSpan.FromSeconds(Time.realtimeSinceStartup-started).ToString(@"mm\:ss"));if(Btn("Finish and log session")){float m=Mathf.Max(1,Mathf.Round((Time.realtimeSinceStartup-started)/60));AddEntry("workout",m,session);started=-1;world.action="Idle";}}
      Label("Mini-me and athlete share the same goals and progress. Real movement earns XP, virtual shots don't.");
    }
    void Room(string r){world.room=r;world.Rebuild();}
    void TrackPanel(){
      Title("Daily rhythm");Label("Steps "+Sum("steps",true)+"  •  Water "+Sum("water",true)+" ml  •  Movement "+Sum("workout",true)+" min");
      if(Btn(autoSteps?"Refresh step sensor":"Enable Android step counter")){autoSteps=true;SensorStart();ReadSteps();}
      Row(new[]{"workout","steps","water","sleep"},logKind,x=>{logKind=x;logValue=x=="water"?"250":x=="sleep"?"8":"20";});
      Row(new[]{"meal","mood","rest","weight","height"},logKind,x=>{logKind=x;logValue=x=="weight"?state.profile.weight.ToString(CultureInfo.InvariantCulture):x=="height"?state.profile.height.ToString(CultureInfo.InvariantCulture):"1";});
      logValue=Input(logKind=="workout"?"Minutes":logKind=="water"?"Millilitres":logKind=="sleep"?"Hours":logKind=="weight"?"Kilograms":logKind=="height"?"Centimetres":logKind=="steps"?"Additional steps":"Quantity (1 for a check-in)",logValue);
      logLabel=Input("Notes / activity",logLabel);
      if(Btn("Save "+logKind)){if(Number(logValue,out float n)&&n>=0&&n<=100000&&(logKind!="weight"||(n>=20&&n<=350))&&(logKind!="height"||(n>=80&&n<=250))){AddEntry(logKind,n,logLabel);if(logKind=="weight"){state.profile.weight=n;weight=logValue;Save();}if(logKind=="height"){state.profile.height=n;height=logValue;ApplyProfile();Save();}}else status="Check the measurement or quantity.";}
      Title("Activity history");foreach(var e in state.entries.Reverse().Take(18))Label(e.date+"  •  "+e.kind+"  "+e.value+"  "+e.label);
    }
    void GoalsPanel(){
      Title("Goals & progress");foreach(var g in state.goals){float v=g.kind=="workout"?Weekly("workout"):Sum(g.kind,true);Label(g.title+"  "+v+" / "+g.target);Progress(v/g.target);if(Btn("Remove "+g.title)){state.goals=state.goals.Where(x=>x!=g).ToArray();Save();break;}}
      goalKind=Input("Metric (steps, workout, water, sleep, rest)",goalKind);goalTitle=Input("Goal title",goalTitle);goalTarget=Input("Target",goalTarget);
      if(Btn("Add goal")&&Number(goalTarget,out float n)&&n>0&&n<=100000&&!string.IsNullOrWhiteSpace(goalTitle)){state.goals=state.goals.Concat(new[]{new Goal{kind=goalKind,title=goalTitle,target=n}}).ToArray();Save();}
      Title("Measurement history");Label("Height "+state.profile.height+" cm   Weight "+state.profile.weight+" kg");foreach(var e in state.entries.Where(x=>x.kind=="height"||x.kind=="weight").Reverse().Take(12))Label(e.date+"   "+e.kind+"  "+e.value);
      Title("Skills");foreach(string k in new[]{"Squat","Pilates","Push-up","Walk","Basketball"}){int count=state.entries.Count(e=>e.kind=="workout"&&e.label.IndexOf(k,StringComparison.OrdinalIgnoreCase)>=0);Label(k+"  •  "+count+" sessions");Progress(Mathf.Min(1,count/5f));}
    }
    void Progress(float n){Rect r=GUILayoutUtility.GetRect(20,13,GUILayout.ExpandWidth(true));GUI.DrawTexture(r,card);r.width*=Mathf.Clamp01(n);GUI.DrawTexture(r,highlight);}
    void SchedulePanel(){
      Title("Move on your terms");video=Input("Paste YouTube workout URL",video);transcript=Multi("Paste transcript or exercise description",transcript);
      if(Btn("Import workout")&&!busy)StartCoroutine(Import());
      workoutTitle=Input("Workout title",workoutTitle);exerciseText=Multi("Review exercises, sets, reps and duration",exerciseText);
      scheduleDate=Input("Date • YYYY-MM-DD",scheduleDate);scheduleTime=Input("Time • HH:mm",scheduleTime);
      if(Btn("Confirm & add to schedule")&&!string.IsNullOrWhiteSpace(workoutTitle)&&ValidDate(scheduleDate)&&ValidTime(scheduleTime)){
        state.schedule=state.schedule.Concat(new[]{new ScheduleItem{id=Guid.NewGuid().ToString("N"),title=workoutTitle,date=scheduleDate,time=scheduleTime,url=video,exercises=exerciseText.Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries)}}).ToArray();Save();NotifySchedule(state.schedule.Last());workoutTitle="";exerciseText="";video="";transcript="";
      }
      foreach(var s in state.schedule.OrderBy(x=>x.date+" "+x.time).ToArray()){
        Label(s.date+" • "+s.time+"  "+s.title+(s.completed?" ✓":""));Label(string.Join(" | ",s.exercises??new string[0]));
        GUILayout.BeginHorizontal();if(!s.completed&&Btn("Complete")){CancelSchedule(s);s.completed=true;status="Completed! Log actual duration in Track.";Save();}if(!string.IsNullOrEmpty(s.url)&&Btn("Open video")&&SafeUrl(s.url))Application.OpenURL(s.url);if(Btn("Remove")){CancelSchedule(s);state.schedule=state.schedule.Where(x=>x!=s).ToArray();Save();}GUILayout.EndHorizontal();
      }
    }
    void CoachPanel(){
      Title("Your mini-me coach");Label("Tell me how you're feeling or ask about your progress. AI replies require a configured backend key.");foreach(var m in state.messages.TakeLastCompat(12)){GUILayout.BeginVertical(panel);Label((m.role=="user"?"You":"Better Me")+"  •  "+m.text);GUILayout.EndVertical();}
      chat=Multi("Message",chat);if(Btn("Send message")&&!busy&&!string.IsNullOrWhiteSpace(chat))StartCoroutine(Chat());
    }
    void BoardsPanel(){
      Title("Inspiration boards");board=Input("Board name",board);pinTitle=Input("Pin title",pinTitle);pinUrl=Input("Pinterest or other source link",pinUrl);pinImage=Input("Direct HTTPS image URL (optional)",pinImage);pinNote=Input("Notes",pinNote);
      if(Btn("Save pin")&&!string.IsNullOrWhiteSpace(pinTitle)&&(string.IsNullOrEmpty(pinUrl)||SafeUrl(pinUrl))&&(string.IsNullOrEmpty(pinImage)||pinImage.StartsWith("https://"))){state.pins=state.pins.Concat(new[]{new Pin{title=pinTitle,board=board,url=pinUrl,image=pinImage,note=pinNote}}).ToArray();Save();pinTitle="";pinUrl="";pinImage="";pinNote="";}
      foreach(var group in state.pins.GroupBy(x=>x.board)){Title(group.Key);foreach(var p in group){GUILayout.BeginVertical(panel);if(!string.IsNullOrEmpty(p.image)){if(images.TryGetValue(p.image,out Texture2D img)&&img!=null)GUILayout.Label(img,GUILayout.Height(180));else if(!images.ContainsKey(p.image)){images[p.image]=null;StartCoroutine(LoadImage(p.image));}}Label(p.title+"  •  "+p.note);GUILayout.BeginHorizontal();if(Btn("Open source")&&SafeUrl(p.url))Application.OpenURL(p.url);if(Btn("Remove")){state.pins=state.pins.Where(x=>x!=p).ToArray();Save();GUILayout.EndHorizontal();GUILayout.EndVertical();return;}GUILayout.EndHorizontal();GUILayout.EndVertical();}}
    }
    void ProfilePanel(){
      Title("Your digital self");name=Input("Name",name);height=Input("Height cm",height);weight=Input("Weight kg",weight);Label("Optional body shape • manually set, not inferred from weight");state.profile.build=GUILayout.HorizontalSlider(state.profile.build,.75f,1.25f,GUILayout.Height(30));Label("Skin tone");Row(new[]{"0","1","2","3"},state.profile.skin.ToString(),x=>{state.profile.skin=int.Parse(x);ApplyProfile();Save();});Row(new[]{"urban","cozy","nature","neon"},state.profile.theme,x=>{state.profile.theme=x;ApplyProfile();Save();});
      if(Btn("Save profile")&&Number(height,out float h)&&Number(weight,out float w)&&h>=80&&h<=250&&w>=20&&w<=350){state.profile.name=name;state.profile.height=h;state.profile.weight=w;ApplyProfile();Save();}
      Title("Daily check-in");reminderTime=Input("Reminder time • HH:mm",reminderTime);if(Btn(state.reminder?"Disable daily reminder":"Enable daily reminder")&&ValidTime(reminderTime)){state.reminder=!state.reminder;state.reminderTime=reminderTime;Reminder();Save();}
      if(Btn("Sign out")&&!saving&&!dirty&&!busy)StartCoroutine(Logout());if(Btn("Retry saving")&&dirty&&!saving)Save();
    }
    void ApplyProfile(){world.level=1+XP()/100;world.mini=state.profile.avatar=="mini";world.stature=state.profile.height;world.body=state.profile.build;world.skin=state.profile.skin;world.theme=state.profile.theme;world.Rebuild();}
    int XP(){return state.entries.Where(x=>x.kind=="workout"||x.kind=="rest"||x.kind=="meal"||x.kind=="mood"||x.kind=="sleep").GroupBy(x=>x.date).Sum(g=>Mathf.Min(60,g.Select(x=>x.kind).Distinct().Count()*10));}
    float Sum(string kind,bool daily){return state.entries.Where(e=>e.kind==kind&&(!daily||e.date==Day)).Sum(e=>e.value);}
    float Weekly(string kind){string start=DateTime.Now.AddDays(-6).ToString("yyyy-MM-dd");return state.entries.Where(e=>e.kind==kind&&string.CompareOrdinal(e.date,start)>=0&&string.CompareOrdinal(e.date,Day)<=0).Sum(e=>e.value);}
    void AddEntry(string kind,float v,string label){state.entries=state.entries.Concat(new[]{new Entry{kind=kind,value=v,label=label,date=Day,id=Guid.NewGuid().ToString("N")}}).ToArray();status="Saved to your journey.";if(world.level!=1+XP()/100){world.level=1+XP()/100;world.Rebuild();}Save();}
    bool Number(string s,out float n)=>float.TryParse(s,NumberStyles.Float,CultureInfo.InvariantCulture,out n)&&!float.IsNaN(n)&&!float.IsInfinity(n);
    bool ValidDate(string s)=>DateTime.TryParseExact(s,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out _);
    bool ValidTime(string s)=>DateTime.TryParseExact(s,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out _);
    bool SafeUrl(string s)=>Uri.TryCreate(s,UriKind.Absolute,out Uri u)&&(u.Scheme=="https"||u.Scheme=="http");
    IEnumerator Req(string method,string path,string json,Action<string> done){
      using(var r=new UnityWebRequest(server.TrimEnd('/')+path,method)){r.downloadHandler=new DownloadHandlerBuffer();if(json!=null){r.uploadHandler=new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));r.SetRequestHeader("Content-Type","application/json");}if(SignedIn)r.SetRequestHeader("Authorization","Bearer "+token);r.timeout=45;yield return r.SendWebRequest();if(r.result!=UnityWebRequest.Result.Success){status="Request failed: "+r.responseCode+" "+r.error;done(null);}else done(r.downloadHandler.text);}
    }
    IEnumerator Login(bool create){busy=true;status="Connecting…";string result=null;yield return Req("POST",create?"/auth/register":"/auth/login",JsonUtility.ToJson(new Credentials{email=email,password=password}),r=>result=r);if(result!=null){token=JsonUtility.FromJson<AuthResponse>(result).token;string data=null;yield return Req("GET","/state",null,r=>data=r);if(data!=null){state=JsonUtility.FromJson<State>(data);name=state.profile.name;height=state.profile.height.ToString(CultureInfo.InvariantCulture);weight=state.profile.weight.ToString(CultureInfo.InvariantCulture);reminderTime=state.reminderTime;ApplyProfile();PlayerPrefs.SetString("server",server);password="";status="Welcome to your world.";tab="World";}else token="";}busy=false;}
    void Save(){dirty=true;if(!saving)StartCoroutine(Sync());}
    IEnumerator Sync(){saving=true;while(dirty&&SignedIn){dirty=false;string result=null;yield return Req("PUT","/state",JsonUtility.ToJson(state),r=>result=r);if(result==null){dirty=true;break;}}saving=false;}
    IEnumerator Logout(){busy=true;yield return Req("POST","/auth/logout",null,_=>{});token="";state=new State();autoSteps=false;lastScore=world.baskets;started=-1;world.action="Idle";
#if UNITY_ANDROID && !UNITY_EDITOR
      try{using(var plugin=new AndroidJavaClass("com.betterme.nativebridge.WellnessBridge"))plugin.CallStatic("stopSteps");}catch(Exception){}
#endif
      status="Signed out.";busy=false;}
    IEnumerator Chat(){if(saving||dirty){status="Wait for progress to sync before chatting.";yield break;}busy=true;string result=null;yield return Req("POST","/chat",JsonUtility.ToJson(new ChatRequest{text=chat}),r=>result=r);if(result!=null){var reply=JsonUtility.FromJson<ChatReply>(result);state.messages=reply.messages;chat="";status=reply.mode=="ai"?"AI coach replied.":"Local check-in • AI not configured.";}busy=false;}
    IEnumerator Import(){busy=true;yield return Req("POST","/import",JsonUtility.ToJson(new ImportRequest{url=video,transcript=transcript}),r=>{if(r==null)return;var d=JsonUtility.FromJson<ImportReply>(r);workoutTitle=d.title;video=d.url;exerciseText=string.Join("\n",d.exercises);status=d.notice;});busy=false;}
    IEnumerator LoadImage(string url){if(!url.StartsWith("https://"))yield break;using(var q=UnityWebRequestTexture.GetTexture(url)){q.timeout=15;yield return q.SendWebRequest();if(q.result==UnityWebRequest.Result.Success)images[url]=DownloadHandlerTexture.GetContent(q);}}
    void Update(){if(autoSteps&&SignedIn&&Time.frameCount%300==0)ReadSteps();if(world!=null&&world.baskets>lastScore&&SignedIn){lastScore=world.baskets;AddEntry("basketball_game",1,"Virtual basket");}}
    void SensorStart(){
#if UNITY_ANDROID && !UNITY_EDITOR
      if(!UnityEngine.Android.Permission.HasUserAuthorizedPermission("android.permission.ACTIVITY_RECOGNITION"))UnityEngine.Android.Permission.RequestUserPermission("android.permission.ACTIVITY_RECOGNITION");
      try{using(var p=new AndroidJavaClass("com.betterme.nativebridge.WellnessBridge"))p.CallStatic("startSteps");status="Step sensor enabled if your device supports it. Tap again after allowing permission.";}catch(Exception e){status=e.Message;}
#else
      status="Automatic steps are available on supported Android hardware only.";
#endif
    }
    void ReadSteps(){
#if UNITY_ANDROID && !UNITY_EDITOR
      try{using(var p=new AndroidJavaClass("com.betterme.nativebridge.WellnessBridge")){int n=p.CallStatic<int>("todaySteps");if(n<0)return;var e=state.entries.FirstOrDefault(x=>x.kind=="steps"&&x.date==Day&&x.label=="Android sensor");if(e==null){AddEntry("steps",n,"Android sensor");}else if(n>e.value){e.value=n;Save();}}}catch(Exception){}
#endif
    }
    void Reminder(){
#if UNITY_ANDROID && !UNITY_EDITOR
      try{using(var p=new AndroidJavaClass("com.betterme.nativebridge.WellnessBridge"))p.CallStatic("dailyReminder",state.reminder,state.reminderTime);}catch(Exception e){status=e.Message;}
#else
      status="Reminder preference saved; Android is required for device notifications.";
#endif
    }
    void NotifySchedule(ScheduleItem s){
#if UNITY_ANDROID && !UNITY_EDITOR
      try{using(var p=new AndroidJavaClass("com.betterme.nativebridge.WellnessBridge"))p.CallStatic("schedule",s.id,s.title,s.date+" "+s.time);}catch(Exception e){status=e.Message;}
#endif
    }
    void CancelSchedule(ScheduleItem s){
#if UNITY_ANDROID && !UNITY_EDITOR
      try{using(var p=new AndroidJavaClass("com.betterme.nativebridge.WellnessBridge"))p.CallStatic("cancel",s.id);}catch(Exception){}
#endif
    }
}
public static class EnumerableTools {public static IEnumerable<T> TakeLastCompat<T>(this IEnumerable<T> source,int n){return source.Reverse().Take(n).Reverse();}}
