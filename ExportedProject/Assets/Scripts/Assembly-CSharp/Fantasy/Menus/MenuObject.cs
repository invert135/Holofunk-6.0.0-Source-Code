using System;
using UnityEngine;

namespace Fantasy.Menus
{
	[Serializable]
	public class MenuObject
	{
		public GameObject Object;

		[HideInInspector]
		public bool Selected;

		public string SelectedAnim;

		public string UnselectedAnim;
	}
}
