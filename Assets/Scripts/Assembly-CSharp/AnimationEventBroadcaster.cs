using System.Runtime.CompilerServices;
using UnityEngine;

public class AnimationEventBroadcaster : MonoBehaviour
{
	public delegate void SendDoKeyframeAnimationDelegate(int soundIndex);

	public delegate void SendPlayKeyframeAnimationDelegate(int soundIndex);

	public delegate void SendSetAnimationSpeedEventDelegate(AnimationEvent animEvent);

	[method: MethodImpl(32)]
	public event SendDoKeyframeAnimationDelegate SendDoKeyframeAnimation;

	[method: MethodImpl(32)]
	public event SendPlayKeyframeAnimationDelegate SendPlayKeyframeAnimation;

	[method: MethodImpl(32)]
	public event SendSetAnimationSpeedEventDelegate SendSetAnimationSpeedEvent;

	private void DoKeyframeAnimation(int soundIndex)
	{
		if (this.SendDoKeyframeAnimation != null)
		{
			this.SendDoKeyframeAnimation(soundIndex);
		}
	}

	private void PlayKeyframeAnimation(int soundIndex)
	{
		if (this.SendPlayKeyframeAnimation != null)
		{
			this.SendPlayKeyframeAnimation(soundIndex);
		}
	}

	private void SetAnimationSpeedEvent(AnimationEvent animEvent)
	{
		if (this.SendSetAnimationSpeedEvent != null)
		{
			this.SendSetAnimationSpeedEvent(animEvent);
		}
	}
}
