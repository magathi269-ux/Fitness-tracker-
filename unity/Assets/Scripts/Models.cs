using System;
[Serializable] public class Profile {public string name="Player",avatar="mini",theme="urban";public float height=170,weight=70,build=1;public int skin;}
[Serializable] public class Entry {public string kind,label,date,id;public float value;}
[Serializable] public class Goal {public string kind,title;public float target;}
[Serializable] public class ScheduleItem {public string id,title,date,time,url;public string[] exercises=new string[0];public bool completed;}
[Serializable] public class Pin {public string title,board,url,note,image;}
[Serializable] public class Message {public string role,text;}
[Serializable] public class State {public Profile profile=new Profile();public Entry[] entries=new Entry[0];public Goal[] goals=new[]{new Goal{kind="steps",target=6000,title="Daily steps"},new Goal{kind="workout",target=90,title="Weekly movement minutes"}};public ScheduleItem[] schedule=new ScheduleItem[0];public Pin[] pins=new Pin[0];public Message[] messages=new Message[0];public bool reminder;public string reminderTime="17:00";}
[Serializable] public class Credentials {public string email,password;}
[Serializable] public class AuthResponse {public string token,uid;}
[Serializable] public class ChatRequest {public string text;}
[Serializable] public class ChatReply {public string reply,mode;public Message[] messages;}
[Serializable] public class ImportRequest {public string url,transcript;}
[Serializable] public class ImportReply {public string title,url,notice;public string[] exercises;}
