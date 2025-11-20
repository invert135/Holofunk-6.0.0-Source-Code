using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.Menus.Options
{
	public class OptionsTab : MonoBehaviour
	{
		public ScrollRect Contents;

		[HideInInspector]
		public MenuObject[] Buttons;

		private void Start()
		{
		}
	}
}
