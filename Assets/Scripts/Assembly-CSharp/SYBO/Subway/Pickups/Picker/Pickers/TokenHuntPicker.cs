using SYBO.Subway.Pickups.Pickers;

namespace SYBO.Subway.Pickups.Picker.Pickers
{
	public class TokenHuntPicker : BasePicker, IPicker
	{
		void IPicker.Add(PickupManager2 pickupManager)
		{
			AddProtected(pickupManager, PickerType.TokenHunt);
		}

		bool IPicker.UpdatePicker()
		{
			UpdatePickerProtected();
			return true;
		}
	}
}
