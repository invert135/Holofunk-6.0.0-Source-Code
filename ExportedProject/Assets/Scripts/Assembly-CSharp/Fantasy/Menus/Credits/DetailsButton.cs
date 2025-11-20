using UnityEngine;

namespace Fantasy.Menus.Credits
{
	public class DetailsButton : MouseButtonReactor
	{
		[SerializeField]
		private AudioClip selectAudio;

		[SerializeField]
		private Animator detailsAnimator;

		[SerializeField]
		private Animator menuAnimator;

		public bool detailsShown;

		public void WhenMouseEnter()
		{
		}

		public void WhenMouseExit()
		{
		}

		public void WhenMouseClick()
		{
		}
	}
}
