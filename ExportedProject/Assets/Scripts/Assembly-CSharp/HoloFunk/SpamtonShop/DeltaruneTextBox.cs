using TMPro;
using UnityEngine;

namespace HoloFunk.SpamtonShop
{
	public class DeltaruneTextBox : MonoBehaviour
	{
		private static char[] IgnoreTextSound;

		public float TextDelay;

		public AudioSource TextSound;

		public TextMeshProUGUI TextMesh;

		public bool PadNewLines;

		private string writtenText;

		private int textIndex;

		private float time;

		public RectTransform rectTransform => null;

		public string Text { get; private set; }

		public bool IsFinishedWriting => false;

		private void Update()
		{
		}

		public void SetText(string text, bool force = false)
		{
		}

		public void CompleteText()
		{
		}

		public void AdvanceText(bool playSound = true)
		{
		}

		public string FormatText(string text)
		{
			return null;
		}
	}
}
