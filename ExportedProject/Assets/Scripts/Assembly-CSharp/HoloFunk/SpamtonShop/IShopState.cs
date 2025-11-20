namespace HoloFunk.SpamtonShop
{
	public interface IShopState
	{
		void OnStart(SpamtonShopController shop);

		void OnEnd(SpamtonShopController shop);

		void OnUpdate(SpamtonShopController shop);
	}
}
