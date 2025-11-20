using Fantasy.Data;
using Fantasy.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.Objects
{
	public class Note : MonoBehaviour
	{
		public NoteData data;

		public bool holding;

		public GameObject tail;

		public GameObject tailEnd;

		public float alpha;

		public float scrollSpeed;

		public bool controlledAlpha;

		private Image image;

		public void Setup(NoteData noteData, NoteSkinLane laneSkin, Transform tailParent)
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDestroy()
		{
		}

		public void SetHold()
		{
		}

		public void UnsetHold()
		{
		}

		public void SetTiledTail(Texture2D texture)
		{
		}

		public void ChangeNoteskin(NoteSkinLane laneSkin)
		{
		}
	}
}
