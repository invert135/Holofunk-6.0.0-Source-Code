using System;
using Fantasy.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Fantasy.Menus
{
	public class CharacterSelectButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		[Header("References")]
		public Image Highlight;

		public Image Icon;

		public TextMeshProUGUI Text;

		public int Index;

		[NonSerialized]
		public CharacterSelect CharacterSelect;

		public void Setup(CharacterDatabase character, int index, CharacterSelect parent)
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void Deselect()
		{
		}
	}
}
