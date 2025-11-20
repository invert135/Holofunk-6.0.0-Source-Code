using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Fantasy.Menus
{
	public class MouseButtonReactor : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
	{
		public int Index;

		public UnityEvent MouseEnter;

		public UnityEvent MouseExit;

		public UnityEvent MouseClick;

		public UnityEvent MouseDown;

		public UnityEvent MouseUp;

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}
	}
}
