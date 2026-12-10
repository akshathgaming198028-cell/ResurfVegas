using System;

namespace SYBO.Components.Json
{
	public class JsonCustomSerializer
	{
		public virtual object Deserialize(JsonDict json, JsonContext context)
		{
			throw new NotImplementedException();
		}

		public virtual JsonDict Serialize(object obj, JsonContext context)
		{
			throw new NotImplementedException();
		}
	}
}
