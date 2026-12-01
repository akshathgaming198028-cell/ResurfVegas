package com.kiloo.unityplugins.localnotifications;

import java.util.Date;
import java.util.Map;

import android.app.Activity;
import android.app.AlarmManager;
import android.app.PendingIntent;
import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.util.Log;

import com.unity3d.player.UnityPlayer;

// Called from AndroidLocalNotificationsController.cs through AndroidJavaClass / AndroidJavaObject.
// Method names and signatures must stay in sync with the C# side:
//   GetInstance()                                       (static)
//   ScheduleLocalNotification(java.util.Date, String, String, String)
//   RemoveAllActiveNotifications()
//   ShowLog(boolean)
public class LocalNotificationsManager {

    private static final String LOG_TAG = "NotificationServiceSS";
    private static final String PREFS_NAME = "NotificationsPrefs";
    private static final String SHOW_LOG_PREFS = "ShouldShowLogPlayerPref";
    private static final String SHOW_LOG_KEY = "ShouldShowLog";
    private static final int NOTIF_ID = 241521;

    private static LocalNotificationsManager _instance;
    private static Activity appActivity;
    private static Context appContext;
    private static boolean showLog;

    public LocalNotificationsManager() {
    }

    public static LocalNotificationsManager GetInstance() {
        if (_instance == null) {
            _instance = new LocalNotificationsManager();
            appActivity = UnityPlayer.currentActivity;
            appContext = appActivity.getApplicationContext();
            showLog = appActivity.getSharedPreferences(SHOW_LOG_PREFS, 0).getBoolean(SHOW_LOG_KEY, false);
        }
        return _instance;
    }

    private void saveNotificationToPrefs(int requestCode) {
        SharedPreferences.Editor editor = appActivity.getSharedPreferences(PREFS_NAME, 0).edit();
        editor.putInt(String.valueOf(System.currentTimeMillis()), requestCode);
        editor.commit();
    }

    public void RemoveAllActiveNotifications() {
        SharedPreferences prefs = appActivity.getSharedPreferences(PREFS_NAME, 0);
        Map<String, ?> all = prefs.getAll();
        AlarmManager alarm = (AlarmManager) appActivity.getSystemService(Context.ALARM_SERVICE);

        for (Object value : all.values()) {
            if (!(value instanceof Integer)) {
                continue;
            }
            Intent intent = new Intent(appActivity, NotificationService.class);
            // FLAG_NO_CREATE: only cancel alarms that still exist. Null means it already fired.
            PendingIntent pending = PendingIntent.getBroadcast(appContext,
                    ((Integer) value).intValue(), intent, PendingIntent.FLAG_NO_CREATE);
            if (pending != null) {
                alarm.cancel(pending);
                pending.cancel();
            }
        }

        SharedPreferences.Editor editor = prefs.edit();
        editor.clear();
        editor.commit();

        if (showLog) {
            Log.v(LOG_TAG, "Local notifications available left: " + prefs.getAll().size());
        }
    }

    public void ScheduleLocalNotification(Date date, String title, String message, String soundName) {
        Intent intent = new Intent(appActivity, NotificationService.class);
        intent.putExtra(NotificationService.NOTIFICATION_ID, NOTIF_ID);
        if (title != null) {
            intent.putExtra(NotificationService.NOTIFICATION_TITLE, title);
        }
        if (message != null) {
            intent.putExtra(NotificationService.NOTIFICATION_MESSAGE, message);
        }
        if (soundName != null) {
            intent.putExtra(NotificationService.NOTIFICATION_SOUND_PATH, soundName);
        }

        int requestCode = (int) System.currentTimeMillis();
        AlarmManager alarm = (AlarmManager) appActivity.getSystemService(Context.ALARM_SERVICE);
        PendingIntent pending = PendingIntent.getBroadcast(appContext, requestCode, intent, 0);
        alarm.set(AlarmManager.RTC_WAKEUP, date.getTime(), pending);

        saveNotificationToPrefs(requestCode);

        if (showLog) {
            Log.v(LOG_TAG, "Local notification has been scheduled for " + date.toString()
                    + " with title: " + title + " and message: " + message);
        }
    }

    public void ShowLog(boolean enable) {
        SharedPreferences.Editor editor = appActivity.getSharedPreferences(SHOW_LOG_PREFS, 0).edit();
        editor.putBoolean(SHOW_LOG_KEY, enable);
        showLog = enable;
        editor.commit();
    }
}
