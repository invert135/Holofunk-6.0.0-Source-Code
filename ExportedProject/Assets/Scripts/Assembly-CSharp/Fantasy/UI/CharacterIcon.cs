using Fantasy.Data;
using Fantasy.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.UI
{
	[RequireComponent(typeof(Image), typeof(AutoSizeImage))]
	public class CharacterIcon : MonoBehaviour
	{
		public enum IconState
		{
			Neutral = 0,
			Losing = 1,
			Winning = 2
		}

		public CharacterIconSet icon;

		public CharacterIconSet altIcon;

		public IconState iconState;

		public bool useAltIcon;

		public void LoadSprites(CharacterIconSet iconSet, CharacterIconSet altIconSet = null)
		{
		}

		public void SetIconState(IconState state)
		{
		}

		public void SetAltIcon(bool useAlt)
		{
		}

		public void Bounce()
		{
		}
	}
}
