using Fantasy.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.Menus
{
	public class StoryMenu : MenuSelector
	{
		private static int globalSelection;

		private static int globalDifficulty;

		[Header("Story Mode Menu")]
		public WeekData[] WeekData;

		public WeekData[] WeekDataFubuki;

		public GameObject WeekButton;

		public GameObject WeekParent;

		public GameObject SongName;

		public Image Image;

		public Image Background;

		public Image Checker;

		public TextMeshProUGUI Character;

		public TextMeshProUGUI Title;

		public RectTransform SongList;

		public TextMeshProUGUI Description;

		public Animator LeftArrow;

		public Animator RightArrow;

		public Animator DifficultyText;

		public Animator AloeDifficulty;

		public Animator FubukiDifficulty;

		public int CurrentDifficulty;

		public float WeekLerp;

		private float groupLerp;

		protected override void Start()
		{
		}

		public void Up()
		{
		}

		public void Down()
		{
		}

		public void Left()
		{
		}

		public void Right()
		{
		}

		public void Back()
		{
		}

		public void Select()
		{
		}

		private void FixedUpdate()
		{
		}

		private void UpdateDifficulty()
		{
		}

		private string ConvertIntToDifficulty(int diff)
		{
			return null;
		}

		public override void UpdateSelection()
		{
		}
	}
}
