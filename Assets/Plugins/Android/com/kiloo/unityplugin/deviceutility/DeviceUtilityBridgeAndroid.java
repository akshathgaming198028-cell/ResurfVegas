package com.kiloo.unityplugin.deviceutility;

import android.app.Activity;
import android.app.AlertDialog;
import android.content.DialogInterface;
import android.os.Build;
import android.util.Log;

import com.unity3d.player.UnityPlayer;

// Called from Kiloo/Plugins/DeviceUtility/Internal/DeviceUtilityAndroid.cs through AndroidJavaObject.
// Only the members that the C# calls are here:
//   public no-arg constructor
//   showNativePopup(int, String, String, String, String, String)
//   field debugLogEnabled (boolean)
// Other DeviceUtilityAndroid calls are wrapped in try/catch on the C# side and fall back to Unity values.
// Strings are never null from C#; an empty string means "no button".
//
// Button mapping, as in the 1.56 bridge:
//   cancelButton    -> negative button (-2), also used for the back key (cancel)
//   optionalButton1 -> positive button (-1)
//   optionalButton2 -> neutral button (-3)
// The result is sent back as "<cookie>;<buttonIndex>" to the "DeviceUtility Receiver" object,
// method _callback_alertViewDidDismissWithButtonIndex, which the C# parses with Depository.
public class DeviceUtilityBridgeAndroid {

    private static final String TAG = "DeviceUtility Android Bridge";
    private static final String CALLBACK_RECEIVER_NAME = "DeviceUtility Receiver";
    private static final String CALLBACK_METHOD_NAME = "_callback_alertViewDidDismissWithButtonIndex";
    private static final String PARAMETER_SEPARATOR = ";";
    private static final int BUTTON_NEGATIVE = -2;
    // The Holo dialog theme exists from API 11. Below that the plain default theme is used.
    private static final int HOLO_DIALOG_MIN_API = 11;

    public boolean debugLogEnabled = false;

    public DeviceUtilityBridgeAndroid() {
    }

    private void log(String message) {
        if (debugLogEnabled) {
            Log.i(TAG, message);
        }
    }

    public void showNativePopup(final int cookie, final String title, final String message,
                                final String cancelButton, final String optionalButton1,
                                final String optionalButton2) {
        log("showNativePopup");
        final Activity activity = UnityPlayer.currentActivity;
        if (activity == null) {
            Log.w(TAG, "showNativePopup: no current activity, popup not shown");
            // Release the C# callback entry so it does not stay registered.
            sendResult(cookie, BUTTON_NEGATIVE);
            return;
        }

        activity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                AlertDialog.Builder builder;
                if (Build.VERSION.SDK_INT >= HOLO_DIALOG_MIN_API) {
                    builder = new AlertDialog.Builder(activity, android.R.style.Theme_Holo_Dialog);
                } else {
                    builder = new AlertDialog.Builder(activity);
                }

                DialogInterface.OnClickListener listener = new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        log("onClick " + which);
                        sendResult(cookie, which);
                    }
                };

                builder.setTitle(title);
                builder.setMessage(message);
                builder.setCancelable(true);
                builder.setOnCancelListener(new DialogInterface.OnCancelListener() {
                    @Override
                    public void onCancel(DialogInterface dialog) {
                        // Back key: treated as the negative (cancel) button.
                        sendResult(cookie, BUTTON_NEGATIVE);
                    }
                });
                if (hasText(cancelButton)) {
                    builder.setNegativeButton(cancelButton, listener);
                }
                if (hasText(optionalButton1)) {
                    builder.setPositiveButton(optionalButton1, listener);
                }
                if (hasText(optionalButton2)) {
                    builder.setNeutralButton(optionalButton2, listener);
                }
                builder.show();
            }
        });
    }

    // C# sends "" for an absent button (never null), so empty counts as absent.
    private static boolean hasText(String text) {
        return text != null && text.length() > 0;
    }

    private static void sendResult(int cookie, int buttonIndex) {
        String payload = cookie + PARAMETER_SEPARATOR + buttonIndex;
        UnityPlayer.UnitySendMessage(CALLBACK_RECEIVER_NAME, CALLBACK_METHOD_NAME, payload);
    }
}
