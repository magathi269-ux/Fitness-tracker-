package com.betterme.nativebridge;
import android.app.*;
import android.content.*;
import android.os.Build;
public class ReminderReceiver extends BroadcastReceiver{
  @Override public void onReceive(Context c,Intent i){
    NotificationManager n=(NotificationManager)c.getSystemService(Context.NOTIFICATION_SERVICE);
    String channel="betterme_reminders";
    if(Build.VERSION.SDK_INT>=26)n.createNotificationChannel(new NotificationChannel(channel,"Wellness reminders",NotificationManager.IMPORTANCE_DEFAULT));
    Intent open=c.getPackageManager().getLaunchIntentForPackage(c.getPackageName());
    String title=i.getStringExtra("title");if(title==null)title="Better Me";
    Notification.Builder b=new Notification.Builder(c,channel).setSmallIcon(android.R.drawable.ic_dialog_info).setContentTitle(title).setContentText("A little time for yourself.").setAutoCancel(true);
    if(open!=null)b.setContentIntent(PendingIntent.getActivity(c,0,open,PendingIntent.FLAG_IMMUTABLE|PendingIntent.FLAG_UPDATE_CURRENT));
    try{n.notify(i.getIntExtra("id",77),b.build());}catch(SecurityException ignored){}
  }
}
