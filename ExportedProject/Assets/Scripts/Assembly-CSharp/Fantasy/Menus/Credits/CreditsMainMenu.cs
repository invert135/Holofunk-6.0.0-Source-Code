using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.Menus.Credits
{
	public class CreditsMainMenu : MenuSelector
	{
		[SerializeField]
		private AudioSource CreditsMusic;

		[SerializeField]
		private AudioSource[] MenuMusic;

		public string LastScene;

		[SerializeField]
		private Image backgroundDesat;

		[SerializeField]
		private GameObject[] OptionPointers;

		protected override void Start()
		{
		}

		public void Up()
		{
		}

		public void Down()
		{
		}

		public void Back()
		{
		}

		public void Select()
		{
		}

		public override void UpdateSelection()
		{
		}

		private void UpdateMusic(bool resetMenuMusic)
		{
		}
	}
}
