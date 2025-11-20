using System;
using TMPro;
using UnityEngine;

namespace Fantasy.Menus.Credits
{
	public class CreditsGenericMenu : MenuSelector
	{
		[Serializable]
		public class CreditsGenericData
		{
			public string Name;

			public string URL;

			public string LongName;

			public string Work;
		}

		private const int COLUMN_HEIGHT = 17;

		[Header("Data")]
		[SerializeField]
		private CreditsGenericData[] data;

		[Header("Previous Menu")]
		public GameObject PreviousMenu;

		public GameObject TextParent;

		[Header("Text Options")]
		public GameObject TextReference;

		public TextMeshProUGUI DescriptionText;

		public Vector2 StartingPosition;

		public float Spacing;

		protected override void Start()
		{
		}

		public void Up()
		{
		}

		public void Down()
		{
		}

		public void LeftRight()
		{
		}

		public void Select()
		{
		}

		public void Back()
		{
		}

		public override void UpdateSelection()
		{
		}
	}
}
