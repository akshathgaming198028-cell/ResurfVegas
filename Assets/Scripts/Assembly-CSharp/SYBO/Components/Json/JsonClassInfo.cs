using System;
using System.Collections.Generic;
using System.Reflection;
using SYBO.Components.Utilities;
using UnityEngine;

namespace SYBO.Components.Json
{
	public class JsonClassInfo
	{
		public JsonFieldInfo[] CachedSerializedFields;

		public Type type;

		private FieldInfo _keyField;

		private FieldInfo _jsonContextField;

		private static Dictionary<Type, JsonClassInfo> _cachedSerializedFields = new Dictionary<Type, JsonClassInfo>();

		public bool TypeHasKey
		{
			get
			{
				return _keyField != null;
			}
		}

		public string GetKey(object obj)
		{
			return (_keyField == null) ? null : _keyField.GetValue(obj).ToString();
		}

		public void SetKeyField(FieldInfo field)
		{
			_keyField = field;
		}

		public object Construct(JsonContext context)
		{
			ConstructorInfo constructor = ReflectionWrapper.GetConstructor(type);
			object obj = ((constructor == null) ? ReflectionWrapper.GetUninitializedObject(type) : constructor.Invoke(null));
			if (_jsonContextField != null)
			{
				_jsonContextField.SetValue(obj, context);
			}
			return obj;
		}

		public static JsonClassInfo GetJsonTypeReflection(Type settingsType)
		{
			JsonClassInfo value;
			if (!_cachedSerializedFields.TryGetValue(settingsType, out value))
			{
				FieldInfo[] fields = ReflectionWrapper.GetFields(settingsType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				value = new JsonClassInfo();
				value.type = settingsType;
				List<JsonFieldInfo> list = new List<JsonFieldInfo>(fields.Length);
				FieldInfo[] array = fields;
				foreach (FieldInfo fieldInfo in array)
				{
					if (fieldInfo.FieldType == typeof(JsonContext))
					{
						value._jsonContextField = fieldInfo;
					}
					bool serializeAsKey;
					bool isKeyField;
					bool enumAsString;
					string serializedName;
					int sizeLimit;
					bool failOnSizeLimit;
					if (ShouldSerializeField(fieldInfo, out serializeAsKey, out isKeyField, out enumAsString, out serializedName, out sizeLimit, out failOnSizeLimit))
					{
						JsonFieldInfo jsonFieldInfo = new JsonFieldInfo();
						jsonFieldInfo.Field = fieldInfo;
						jsonFieldInfo.ValueType = LookupValueType(fieldInfo);
						jsonFieldInfo.SerializeByKey = serializeAsKey;
						jsonFieldInfo.EnumAsString = enumAsString;
						jsonFieldInfo.SerializedName = serializedName;
						jsonFieldInfo.SizeLimit = sizeLimit;
						jsonFieldInfo.FailOnSizeLimit = failOnSizeLimit;
						if (isKeyField)
						{
							value.SetKeyField(fieldInfo);
						}
						jsonFieldInfo.SerializeByKey = serializeAsKey;
						list.Add(jsonFieldInfo);
					}
				}
				value.CachedSerializedFields = list.ToArray();
				_cachedSerializedFields.Add(settingsType, value);
			}
			return value;
		}

		private static Type LookupValueType(FieldInfo field)
		{
			Type fieldType = field.FieldType;
			Type @interface;
			if ((@interface = ReflectionWrapper.GetInterface(fieldType, typeof(IList<>))) != null)
			{
				return ReflectionWrapper.GetGenericArguments(@interface)[0];
			}
			if ((@interface = ReflectionWrapper.GetInterface(fieldType, typeof(IDictionary<, >))) != null)
			{
				return ReflectionWrapper.GetGenericArguments(@interface)[1];
			}
			return fieldType;
		}

		private static bool ShouldSerializeField(FieldInfo field, out bool serializeAsKey, out bool isKeyField, out bool enumAsString, out string serializedName, out int sizeLimit, out bool failOnSizeLimit)
		{
			bool result = field.IsPublic;
			serializeAsKey = false;
			isKeyField = false;
			enumAsString = false;
			serializedName = field.Name;
			sizeLimit = -1;
			failOnSizeLimit = false;
			object[] customAttributes = field.GetCustomAttributes(true);
			foreach (object obj in customAttributes)
			{
				if (obj is SerializedSizeLimitAttribute)
				{
					sizeLimit = (obj as SerializedSizeLimitAttribute).Size;
					failOnSizeLimit = (obj as SerializedSizeLimitAttribute).FailOnLimit;
				}
				if (obj is SerializedAsAttribute)
				{
					serializedName = (obj as SerializedAsAttribute).SerializedAsName;
				}
				if (obj is EnumAsStringAttribute)
				{
					enumAsString = true;
				}
				if (obj is SerializeField)
				{
					result = true;
				}
				if (obj is NonSerializedAttribute)
				{
					result = false;
				}
				if (obj is JsonKeyAttribute)
				{
					isKeyField = true;
				}
				if (obj is JsonSerializeKeyOnlyAttribute)
				{
					serializeAsKey = true;
				}
			}
			return result;
		}
	}
}
