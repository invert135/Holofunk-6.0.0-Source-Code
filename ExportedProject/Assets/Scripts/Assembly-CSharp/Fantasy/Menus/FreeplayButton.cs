using Fantasy.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.Menus
{
	public class FreeplayButton : MonoBehaviour
	{
		[Header("Chart Info")]
		public string Name;

		public SongMeta Metadata;

		public int Difficulty;

		[Header("Properties")]
		public Color[] RankColors;

		public Sprite[] ComboIcons;

		[Header("References")]
		public Image Icon;

		public Image New;

		public TextMeshProUGUI Title;

		public TextMeshProUGUI Artist;

		public TextMeshProUGUI Score;

		public TextMeshProUGUI Rank;

		public Image ComboIcon;

		public Image IgnoreCharacter;

		public Image DisallowPlayOpponent;

		[Header("Movement Parameters")]
		public float TargetX;

		public float LerpSpeed;

		private Sprite icon;

		private Sprite selectedIcon;

		public void Setup(string name, SongMeta meta)
		{
		}

		public void SetSelected(bool selected)
		{
		}

		public SongDifficulty SetDifficulty(int index)
		{
			return null;
		}

		private void FixedUpdate()
		{
		}
	}
}
