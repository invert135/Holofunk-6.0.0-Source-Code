using UnityEngine.UI;

namespace Fantasy.Menus.Options
{
	public class SliderSetting : OptionsButton
	{
		public enum LabelDisplay
		{
			Normal = 0,
			Percent = 1,
			Named0 = 2
		}

		public Slider Slider;

		public float Increment;

		public LabelDisplay DisplayType;

		public string LabelAt0;

		protected override void Start()
		{
		}

		public override void Select()
		{
		}

		public override void OnLeft()
		{
		}

		public override void OnRight()
		{
		}

		public override void UpdateLabel()
		{
		}
	}
}
