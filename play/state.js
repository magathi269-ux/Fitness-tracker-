(function(root){
"use strict";
const key="betterme.world.v2";
const date=(now=new Date())=>[now.getFullYear(),String(now.getMonth()+1).padStart(2,"0"),String(now.getDate()).padStart(2,"0")].join("-");
const id=()=>globalThis.crypto?.randomUUID?.()||Date.now().toString(36)+Math.random().toString(36).slice(2);
const initial=()=>({profile:{name:"Explorer",height:170,weight:70,avatar:"mini",skin:0,build:1,theme:"nature"},entries:[],goals:[{kind:"steps",target:6000,title:"Daily steps"},{kind:"workout",target:90,title:"Weekly movement minutes"}],schedule:[],pins:[],messages:[],reminder:false,reminderTime:"17:00"});
function normalize(s){const a=initial(); if(!s||typeof s!=="object")return a;const p=s.profile||{};a.profile={...a.profile,...p};for(const k of ["entries","goals","schedule","pins","messages"])if(Array.isArray(s[k]))a[k]=s[k];a.reminder=!!s.reminder;a.reminderTime=typeof s.reminderTime==="string"?s.reminderTime:"17:00";return a}
function load(storage){try{return normalize(JSON.parse(storage.getItem(key)))}catch{return initial()}}
function save(storage,s){storage.setItem(key,JSON.stringify(s))}
const sum=(s,kind,from=date(),to=date())=>s.entries.filter(e=>e.kind===kind&&e.date>=from&&e.date<=to).reduce((a,e)=>a+Number(e.value||0),0);
function log(s,kind,value,label="",when=date()){const n=Number(value);if(!["workout","steps","water","sleep","meal","mood","weight","height","rest","basketball_game"].includes(kind)||!Number.isFinite(n)||n<0||n>100000)throw Error("Check your activity value");if(kind==="height"&&(n<80||n>250)||kind==="weight"&&(n<20||n>350))throw Error("Check the measurement");s.entries.push({kind,value:n,label:String(label).slice(0,500),date:when,id:id()});if(kind==="height"||kind==="weight")s.profile[kind]=n;return s.entries.at(-1)}
function xp(s){const by={};for(const e of s.entries)if(["workout","sleep","meal","mood","rest","water","steps"].includes(e.kind)&&e.value>0)(by[e.date]??=new Set()).add(e.kind);return Object.values(by).reduce((a,v)=>a+Math.min(60,v.size*10),0)}
function goalProgress(s,g){let start=date();if(g.kind==="workout"){let d=new Date();d.setDate(d.getDate()-6);start=date(d)}return sum(s,g.kind,start)}
function videoId(raw){try{let u=new URL(raw);if(!["http:","https:"].includes(u.protocol))return null;let v=u.hostname==="youtu.be"?u.pathname.split("/")[1]:["youtube.com","www.youtube.com","m.youtube.com"].includes(u.hostname)?u.pathname==="/watch"?u.searchParams.get("v"):/^\/(shorts|embed|live)\//.test(u.pathname)?u.pathname.split("/")[2]:null:null;return /^[\w-]{11}$/.test(v||"")?v:null}catch{return null}}
function link(raw){try{let u=new URL(raw);return ["http:","https:"].includes(u.protocol)?u.href:""}catch{return ""}}
function image(raw){return /^data:image\/(png|jpeg);base64,[A-Za-z0-9+/=]+$/.test(raw||"")||String(raw||"").startsWith("https://")?raw:""}
function localCoach(s,m){let n=s.entries.filter(e=>e.kind==="workout").length;if(/tired|rest|sore|stress/i.test(m))return "A little rest is part of progress, too. How about a quiet check-in, gentle movement if it feels comfortable, or simply taking time for yourself?";if(/schedule|video|youtube/i.test(m))return "Open Train → Schedule to paste a workout link and review the exercise list before saving it. You can move the date or time any time.";if(/progress|week|goal/i.test(m))return "You've logged "+n+" movement sessions and earned "+xp(s)+" wellness XP. Which small goal feels most meaningful to you next?";return "Hey "+s.profile.name+"! We can take this one day at a time. Would you like to explore the studio, track a small win, or have a rest day?"}
const api={initial,normalize,load,save,log,xp,sum,date,id,goalProgress,videoId,link,image,localCoach,key};if(typeof module!=="undefined")module.exports=api;else root.BM=api;
})(globalThis);
