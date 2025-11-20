namespace HoloFunk.SpamtonShop
{
	public class StateLeave : IShopState
	{
		public DeltaruneTextBox DialogueBox;

		private float time;

		private string[] text;

		private int index;

		private bool done;

		public StateLeave(string[] dialogue)
		{
		}

		public void OnStart(SpamtonShopController shop)
		{
		}

		public void OnEnd(SpamtonShopController shop)
		{
		}

		public void OnUpdate(SpamtonShopController shop)
		{
		}

		public void AdvanceDialogue()
		{
		}
	}
}
