using UnityEngine;

namespace Kiloo.Common.Utility
{
	public static class GUIUtil
	{
		public static float ScaleGUI()
		{
			float num = (float)Screen.width / 320f;
			GUI.matrix = Matrix4x4.Scale(new Vector3(num, num, 1f));
			return num;
		}
	}
}
