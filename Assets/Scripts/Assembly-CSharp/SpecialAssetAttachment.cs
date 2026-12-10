using UnityEngine;

public class SpecialAssetAttachment : CharacterCustomizationProp
{
	public enum AttachmentPoint
	{
		LeftHand = 0,
		RightHand = 1,
		Head = 2,
		AttachmentPoint1 = 3,
		AttachmentPoint2 = 4,
		AttachmentPoint3 = 5
	}

	[SerializeField]
	private AttachmentPoint attachmentPoint;

	public override void Initialize(CharacterRig characterRig, bool alternateSetup)
	{
		if (attachmentPoint == AttachmentPoint.LeftHand)
		{
			transform.parent = characterRig.LeftFoot;
		}
		else if (attachmentPoint == AttachmentPoint.RightHand)
		{
			transform.parent = characterRig.RightHand;
		}
		else if (attachmentPoint == AttachmentPoint.Head)
		{
			transform.parent = characterRig.HeadJoint;
		}
		else if (attachmentPoint == AttachmentPoint.AttachmentPoint1)
		{
			transform.parent = characterRig.AttachPoint1;
		}
		else if (attachmentPoint == AttachmentPoint.AttachmentPoint2)
		{
			transform.parent = characterRig.AttachPoint2;
		}
		else if (attachmentPoint == AttachmentPoint.AttachmentPoint3)
		{
			transform.parent = characterRig.AttachPoint3;
		}
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
	}
}
