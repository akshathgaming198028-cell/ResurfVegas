using System;
using SYBO.Components.Json.Internal;
using UnityEngine;

namespace SYBO.Components.Json
{
	public class JsonContext
	{
		private class SerializeByKeyReferenceData
		{
			public object obj;

			public JsonFieldInfo field;

			public object json;

			public SerializeByKeyReferenceData next;
		}

		private class SerializationCallback
		{
			public ISerializationCallbackReceiver serializedInterface;

			public SerializationCallback next;
		}

		public JsonObjectStore ObjectStore = new JsonObjectStore();

		public JsonCustomSerializerCollection CustomSerializers = new JsonCustomSerializerCollection();

		public bool TolerateBlindReferencesOnSerialize;

		private int nestedDeserializeCounter;

		private int nestedSerializeCounter;

		private SerializeByKeyReferenceData _referenceDataToBeResolved;

		private SerializationCallback _lastSerializationCallback;

		private SerializationCallback _firstSerializationCallback;

		public object Serialize<T>(T data)
		{
			BeginSerialize();
			object result = JsonReflectionParser.Serialize(data, this);
			EndSerialize();
			return result;
		}

		public T Deserialize<T>(object json)
		{
			BeginDeserialize();
			T result = JsonReflectionParser.Deserialize<T>(json, this);
			EndDeserialize();
			return result;
		}

		public void BeginDeserialize()
		{
			nestedDeserializeCounter++;
		}

		public void EndDeserialize()
		{
			nestedDeserializeCounter--;
			if (nestedDeserializeCounter == 0)
			{
				ResolveReferences();
				InvokeSerializationEvents();
			}
		}

		public void BeginSerialize()
		{
			nestedSerializeCounter++;
		}

		public void EndSerialize()
		{
			nestedSerializeCounter--;
			if (nestedSerializeCounter == 0)
			{
				ValidateReferences();
			}
		}

		public void RegisterSerializeByKeyReference(object obj, JsonFieldInfo field, object json)
		{
			_referenceDataToBeResolved = new SerializeByKeyReferenceData
			{
				obj = obj,
				field = field,
				json = json,
				next = _referenceDataToBeResolved
			};
		}

		public void RegisterSerializationCallBack(ISerializationCallbackReceiver serializedInterface)
		{
			SerializationCallback serializationCallback = new SerializationCallback();
			serializationCallback.serializedInterface = serializedInterface;
			SerializationCallback serializationCallback2 = serializationCallback;
			if (_firstSerializationCallback == null)
			{
				_firstSerializationCallback = serializationCallback2;
				_lastSerializationCallback = serializationCallback2;
			}
			else
			{
				_lastSerializationCallback.next = serializationCallback2;
				_lastSerializationCallback = serializationCallback2;
			}
		}

		public JsonContext Duplicate()
		{
			JsonContext jsonContext = new JsonContext();
			jsonContext.CustomSerializers = CustomSerializers.Duplicate();
			jsonContext.ObjectStore = ObjectStore.Duplicate();
			jsonContext.TolerateBlindReferencesOnSerialize = TolerateBlindReferencesOnSerialize;
			return jsonContext;
		}

		private void ResolveReferences()
		{
			while (_referenceDataToBeResolved != null)
			{
				object value = JsonReflectionParser.ReadReference(_referenceDataToBeResolved.field.Field.FieldType, _referenceDataToBeResolved.json, this);
				_referenceDataToBeResolved.field.Field.SetValue(_referenceDataToBeResolved.obj, value);
				_referenceDataToBeResolved = _referenceDataToBeResolved.next;
			}
		}

		private void InvokeSerializationEvents()
		{
			while (_firstSerializationCallback != null)
			{
				_firstSerializationCallback.serializedInterface.OnAfterDeserialize();
				_firstSerializationCallback = _firstSerializationCallback.next;
			}
			_lastSerializationCallback = null;
		}

		private void ValidateReferences()
		{
			if (TolerateBlindReferencesOnSerialize)
			{
				_referenceDataToBeResolved = null;
			}
			while (_referenceDataToBeResolved != null)
			{
				if (!ObjectStore.HasObject(_referenceDataToBeResolved.field.ValueType, _referenceDataToBeResolved.json))
				{
					throw new ArgumentException(string.Format("Json references object {0} with key {1} which doesn't exist.", _referenceDataToBeResolved.field.ValueType.Name, _referenceDataToBeResolved.json.ToString()));
				}
				_referenceDataToBeResolved = _referenceDataToBeResolved.next;
			}
		}
	}
}
