package com.kiloo.unityplugins.localnotifications;

import java.util.List;

import android.app.ActivityManager;
import android.app.Notification;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.util.Log;

// Receives the AlarmManager broadcast scheduled by LocalNotificationsManager and shows the notification.
// Must be declared as a <receiver> in the AndroidManifest.xml (see Assets/Plugins/Android/AndroidManifest.xml).
public class NotificationService extends BroadcastReceiver {

    private static final String LOG_TAG = "NotificationServiceSS";
    public static final String NOTIFICATION_ID = "NotifId";
    public static final String NOTIFICATION_MESSAGE = "NotifMessage";
    public static final String NOTIFICATION_SOUND_PATH = "NotifSoundName";
    public static final String NOTIFICATION_TITLE = "NotifTitle";
    public static final String SHOULD_SHOW_LOG_PREF = "ShouldShowLogPlayerPref";
    public static final String SHOW_LOG_KEY = "ShouldShowLog";

    private static final long[] VIBRATE_PATTERN = {100L, 250L, 100L, 500L};
    private static final String[] STRIPPED_EXTENSIONS = {".wav", ".mp3", ".aiff", ".caf"};

    private static boolean showLog;

    public NotificationService() {
    }

    @Override
    public void onReceive(Context context, Intent intent) {
        showLog = context.getSharedPreferences(SHOULD_SHOW_LOG_PREF, 0).getBoolean(SHOW_LOG_KEY, false);
        showNotification(context, intent);
    }

    private static String stripExtensions(String name) {
        for (String ext : STRIPPED_EXTENSIONS) {
            name = name.replace(ext, "");
        }
        return name;
    }

    private static boolean isApplicationActive(Context context) {
        ActivityManager am = (ActivityManager) context.getSystemService(Context.ACTIVITY_SERVICE);
        if (am == null) {
            return false;
        }
        List<ActivityManager.RunningAppProcessInfo> processes = am.getRunningAppProcesses();
        if (processes == null) {
            return false;
        }
        String pkg = context.getPackageName();
        for (ActivityManager.RunningAppProcessInfo info : processes) {
            if (pkg.equals(info.processName)
                    && info.importance == ActivityManager.RunningAppProcessInfo.IMPORTANCE_FOREGROUND) {
                return true;
            }
        }
        return false;
    }

    private void showNotification(Context context, Intent intent) {
        if (isApplicationActive(context)) {
            if (showLog) {
                Log.v(LOG_TAG, "Application is active. Can not show local notification!");
            }
            return;
        }

        Bundle extras = intent.getExtras();
        if (extras == null) {
            return;
        }
        int notifId = extras.getInt(NOTIFICATION_ID);
        String message = extras.getString(NOTIFICATION_MESSAGE);
        String title = extras.getString(NOTIFICATION_TITLE);
        String soundName = extras.getString(NOTIFICATION_SOUND_PATH);

        if (showLog) {
            Log.v(LOG_TAG, "Will show notification with title: " + title + " and message: " + message);
        }

        Intent launch = context.getPackageManager().getLaunchIntentForPackage(context.getPackageName());
        if (launch == null) {
            return;
        }
        launch.putExtra(NOTIFICATION_ID, notifId);
        launch.setFlags(Intent.FLAG_ACTIVITY_NEW_TASK | Intent.FLAG_ACTIVITY_CLEAR_TOP);
        PendingIntent contentIntent = PendingIntent.getActivity(context, 0, launch, 0);

        Notification.Builder builder = new Notification.Builder(context)
                .setSmallIcon(context.getApplicationInfo().icon)
                .setTicker(message)
                .setContentTitle(title)
                .setContentText(message)
                .setWhen(System.currentTimeMillis())
                .setContentIntent(contentIntent)
                .setAutoCancel(true)
                .setVibrate(VIBRATE_PATTERN);

        if (soundName != null) {
            String resName = stripExtensions(soundName);
            if (resName.length() > 0) {
                // Resolves to res/raw/<resName>, i.e. Assets/Plugins/Android/res/raw/cpush.wav -> "cpush".
                Uri sound = Uri.parse("android.resource://" + context.getPackageName() + "/raw/" + resName);
                builder.setSound(sound);
            }
        }

        Notification notification = (Build.VERSION.SDK_INT >= 16) ? builder.build() : builder.getNotification();

        NotificationManager nm = (NotificationManager) context.getSystemService(Context.NOTIFICATION_SERVICE);
        nm.notify(notifId, notification);
    }
}
