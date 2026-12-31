package com.betterme.nativebridge;
import android.app.*;
import android.content.*;
import android.content.pm.PackageManager;
import android.hardware.*;
import android.os.Build;
import java.text.SimpleDateFormat;
import java.util.*;
import com.unity3d.player.UnityPlayer;

public class WellnessBridge implements SensorEventListener {
  static WellnessBridge listener;
  static SensorManager manager;
  static int steps=-1;
  static Context ctx(){return UnityPlayer.currentActivity;}
  static String day(){return new SimpleDateFormat("yyyy-MM-dd",Locale.US).format(new Date());}
  public static void startSteps(){
    Context c=ctx(); if(Build.VERSION.SDK_INT>=29&&c.checkSelfPermission("android.permission.ACTIVITY_RECOGNITION")!=PackageManager.PERMISSION_GRANTED)return;
    manager=(SensorManager)c.getSystemService(Context.SENSOR_SERVICE);
    Sensor s=manager.getDefaultSensor(Sensor.TYPE_STEP_COUNTER);
    if(s==null)return;
    if(listener==null)listener=new WellnessBridge();
    manager.registerListener(listener,s,SensorManager.SENSOR_DELAY_NORMAL);
  }
  public static void stopSteps(){if(manager!=null&&listener!=null)manager.unregisterListener(listener);steps=-1;}
  public static int todaySteps(){return steps;}
  public void onAccuracyChanged(Sensor s,int a){}
  public void onSensorChanged(SensorEvent e){
    int total=(int)e.values[0];String d=day();
    android.content.SharedPreferences p=ctx().getSharedPreferences("betterme_sensor",0);
    int base=p.getInt("base",total);
    if(!d.equals(p.getString("day",""))||total<base){base=total;p.edit().putString("day",d).putInt("base",base).apply();}
    steps=Math.max(0,total-base);
  }
  static void permission(){
    if(Build.VERSION.SDK_INT>=33&&ctx().checkSelfPermission("android.permission.POST_NOTIFICATIONS")!=PackageManager.PERMISSION_GRANTED)UnityPlayer.currentActivity.runOnUiThread(()->UnityPlayer.currentActivity.requestPermissions(new String[]{"android.permission.POST_NOTIFICATIONS"},77));
  }
  static PendingIntent intent(int id,String title){
    Intent i=new Intent(ctx(),ReminderReceiver.class).putExtra("title",title).putExtra("id",id);
    return PendingIntent.getBroadcast(ctx(),id,i,PendingIntent.FLAG_UPDATE_CURRENT|PendingIntent.FLAG_IMMUTABLE);
  }
  public static void dailyReminder(boolean enabled,String time){
    int id=77;AlarmManager a=(AlarmManager)ctx().getSystemService(Context.ALARM_SERVICE);
    if(!enabled){a.cancel(intent(id,"Daily check-in"));return;}
    permission();String[] s=time.split(":");Calendar c=Calendar.getInstance();c.set(Calendar.HOUR_OF_DAY,Integer.parseInt(s[0]));c.set(Calendar.MINUTE,Integer.parseInt(s[1]));c.set(Calendar.SECOND,0);if(c.getTimeInMillis()<=System.currentTimeMillis())c.add(Calendar.DATE,1);
    a.setInexactRepeating(AlarmManager.RTC_WAKEUP,c.getTimeInMillis(),AlarmManager.INTERVAL_DAY,intent(id,"Time for your Better Me check-in"));
  }
  public static void schedule(String key,String title,String date){
    permission();try{Date d=new SimpleDateFormat("yyyy-MM-dd HH:mm",Locale.US).parse(date);if(d.getTime()>System.currentTimeMillis()){AlarmManager a=(AlarmManager)ctx().getSystemService(Context.ALARM_SERVICE);a.setAndAllowWhileIdle(AlarmManager.RTC_WAKEUP,d.getTime(),intent(key.hashCode(),title));}}catch(Exception ignored){}
  }
  public static void cancel(String key){((AlarmManager)ctx().getSystemService(Context.ALARM_SERVICE)).cancel(intent(key.hashCode(),""));}
}
