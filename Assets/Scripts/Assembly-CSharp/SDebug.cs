using System;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

public static class SDebug
{
	[Conditional("ENABLE_LOGGING_LOG")]
	public static void Log(object message, UnityEngine.Object context = null)
	{
		Debug.Log(message, context);
	}

	[Conditional("ENABLE_LOGGING_WARNING")]
	public static void LogWarning(object message, UnityEngine.Object context = null)
	{
		Debug.LogWarning(message, context);
	}

	public static void LogError(object message, UnityEngine.Object context = null)
	{
		Debug.LogError(message, context);
	}

	[Conditional("ENABLE_LOGGING_LOG")]
	public static void LogFormat(UnityEngine.Object context, string msg, params object[] args)
	{
		Debug.LogFormat(context, msg, args);
	}

	[Conditional("ENABLE_LOGGING_LOG")]
	public static void LogFormat(string msg, params object[] args)
	{
		Debug.LogFormat(msg, args);
	}

	[Conditional("ENABLE_LOGGING_WARNING")]
	public static void LogWarningFormat(UnityEngine.Object context, string msg, params object[] args)
	{
		Debug.LogWarningFormat(context, msg, args);
	}

	[Conditional("ENABLE_LOGGING_WARNING")]
	public static void LogWarningFormat(string msg, params object[] args)
	{
		Debug.LogWarningFormat(msg, args);
	}

	public static void LogErrorFormat(UnityEngine.Object context, string msg, params object[] args)
	{
		Debug.LogErrorFormat(context, msg, args);
	}

	public static void LogErrorFormat(string msg, params object[] args)
	{
		Debug.LogErrorFormat(msg, args);
	}

	public static void LogAssertion(object message)
	{
	}

	public static void LogAssertion(object message, UnityEngine.Object context)
	{
	}

	public static void LogAssertionFormat(string format, params object[] args)
	{
	}

	public static void LogAssertionFormat(UnityEngine.Object context, string format, params object[] args)
	{
	}

	public static void LogException(Exception exception)
	{
		Debug.LogException(exception);
	}

	public static void LogException(Exception exception, UnityEngine.Object context)
	{
		Debug.LogException(exception, context);
	}
}
