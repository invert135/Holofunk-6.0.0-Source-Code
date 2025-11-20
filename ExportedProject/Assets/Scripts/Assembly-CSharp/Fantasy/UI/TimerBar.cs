using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.UI
{
	public class TimerBar : MonoBehaviour
	{
		[Header("Objects")]
		public Image Bar;

		public TextMeshProUGUI Text;

		public float length;

		private Material material;

		public Color OpponentColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color PlayerColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public void Start()
		{
		}

		private void Update()
		{
		}
	}
}
