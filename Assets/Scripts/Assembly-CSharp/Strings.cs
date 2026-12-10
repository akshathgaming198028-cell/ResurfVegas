#define ENABLE_ERROR_LOGS
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Kiloo.Common.Utility;
using UnityEngine;

public class Strings
{
	private static string language;

	private static Dictionary<string, string> values;

	public static string LOCALE_FILES_FOLDER = "text";

	public static string LOCALE_FILES_MANDATORY_ENDING = "_locale";

	public static string Language
	{
		get
		{
			return language;
		}
		set
		{
			Load(value);
		}
	}

	public static string Get(StringID key)
	{
		if (language == null)
		{
			LogWarning("Strings not loaded. Loading default language. Tried to get string: " + key);
			Language = "english";
		}
		return (key != StringID.NULL) ? values[key.ToString()] : null;
	}

	public static string Get(string keyString)
	{
		return (!string.IsNullOrEmpty(keyString)) ? values[keyString] : null;
	}

	public static bool Exists(string keyString)
	{
		try
		{
			Get(keyString);
		}
		catch (ArgumentException)
		{
			return false;
		}
		return true;
	}

	private static void Load(string language)
	{
		if (!(Strings.language != language))
		{
			return;
		}
		Strings.language = language;
		string path = LOCALE_FILES_FOLDER + "/" + language + LOCALE_FILES_MANDATORY_ENDING;
		TextAsset textAsset = (TextAsset)Resources.Load(path, typeof(TextAsset));
		string text = textAsset.text;
		int num = 0;
		values = new Dictionary<string, string>(Enum.GetValues(typeof(StringID)).Length);
		string key;
		string value;
		while ((num = StringUtility.GetNextKeyValuePair(text, num, out key, out value)) >= 0)
		{
			values[key] = value;
			if (num == text.Length)
			{
				break;
			}
		}
		foreach (KeyValuePair<string, string> value2 in values)
		{
			if (value2.Value == null && Enum.IsDefined(typeof(StringID), value2.Key))
			{
				throw new Exception("Strings.Load: String not set for " + Enum.GetName(typeof(StringID), value2.Key));
			}
		}
	}

	[Conditional("ENABLE_ERROR_LOGS")]
	public static void LogError(string msg, UnityEngine.Object context = null)
	{
		SDebug.LogError(msg, context);
	}

	[Conditional("ENABLE_ERROR_LOGS")]
	public static void LogWarning(string msg, UnityEngine.Object context = null)
	{
		if (!Globals.DEBUG_STRINGS_CLASS_WARNINGS)
		{
		}
	}

	[Conditional("ENABLE_STRINGS_LOGS")]
	public static void Log(string msg, UnityEngine.Object context = null)
	{
	}
}
