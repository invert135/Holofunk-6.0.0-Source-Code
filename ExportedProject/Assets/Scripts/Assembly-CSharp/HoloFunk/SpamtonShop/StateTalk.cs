namespace HoloFunk.SpamtonShop
{
	public class StateTalk : IShopState
	{
		public DeltaruneTextBox DialogueBox;

		private float time;

		private string[] text;

		private int index;

		public bool backToMain;

		public bool useDefaultSound;

		public int TalkIndex;

		public StateTalk(string[] dialogue)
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
