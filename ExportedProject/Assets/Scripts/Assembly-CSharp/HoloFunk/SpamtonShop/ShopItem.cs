using System;

namespace HoloFunk.SpamtonShop
{
	[Serializable]
	public class ShopItem
	{
		public string Name;

		public string Description;

		public int Count;

		public int PriceMin;

		public int PriceMax;

		public int Discount;

		public string Flag;

		[NonSerialized]
		public int Price;
	}
}
