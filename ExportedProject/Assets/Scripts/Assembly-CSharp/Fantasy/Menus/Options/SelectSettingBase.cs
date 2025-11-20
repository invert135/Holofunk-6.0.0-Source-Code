namespace Fantasy.Menus.Options
{
	public abstract class SelectSettingBase<T> : OptionsButton
	{
		public T[] Options;

		protected int index;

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
	}
}
