using JetBrains.Annotations;
using Kiloo.HTTP.Internal;
using UnityEngine;

namespace Kiloo.HTTP
{
	public static class ResponseExtensions
	{
		public static bool IsJSON(this IResponse response)
		{
			string text = response.headers["Content-Type"];
			return text.Contains("json") || text.Contains("javascript");
		}

		public static bool IsTexture(this IResponse response)
		{
			string text = response.headers["Content-Type"];
			return text.Equals("image/jpeg") || text.Equals("image/png");
		}

		[CanBeNull]
		public static Texture2D AsTexture(this IResponse response)
		{
			byte[] bytes = response.bytes;
			if (bytes != null && bytes.Length > 0)
			{
				Texture2D texture2D = new Texture2D(4, 4);
				if (texture2D.LoadImage(bytes))
				{
					return texture2D;
				}
			}
			return null;
		}

		[CanBeNull]
		public static string AsString(this IResponse response)
		{
			return Util.ContentAsString(response.bytes, response.headers);
		}
	}
}
