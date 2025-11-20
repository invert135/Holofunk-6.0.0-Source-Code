using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

namespace HoloFunk.SpamtonShop
{
	public class StateTalkStart : IShopState
	{
		public DeltaruneTextBox LeftBox;

		public DeltaruneTextBox RightBox;

		public List<TextMeshProUGUI> OtherText;

		public List<TextMeshProUGUI> ItemList;

		public Image Soul;

		public int selection;

		public void OnStart(SpamtonShopController shop)
		{
		}

		public void OnEnd(SpamtonShopController shop)
		{
		}

		public void OnUpdate(SpamtonShopController shop)
		{
		}

		public void UpdateSoul()
		{
		}
	}
}
