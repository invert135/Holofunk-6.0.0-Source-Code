using TMPro;
using UnityEngine;

namespace Fantasy.Menus.Options
{
	public abstract class OptionsButton : MonoBehaviour
	{
		[HideInInspector]
		public OptionsMenu Menu;

		public bool Active;

		[Header("Save Data Binds")]
		public string Target;

		[TextArea(1, 4)]
		public string Description;

		public bool UpdateDisplay;

		public bool UpdateAudio;

		[Header("Settings")]
		public TextMeshProUGUI ValueLabel;

		public string ValueLabelFormat;

		[SerializeField]
		protected object Value;

		[HideInInspector]
		public Animator Animator;

		protected virtual void Start()
		{
		}

		public abstract void OnLeft();

		public abstract void OnRight();

		public abstract void Select();

		public virtual void UpdateLabel()
		{
		}

		public virtual object GetValue()
		{
			return null;
		}

		public virtual void SetValue()
		{
		}

		public virtual void Initialize()
		{
		}
	}
}
