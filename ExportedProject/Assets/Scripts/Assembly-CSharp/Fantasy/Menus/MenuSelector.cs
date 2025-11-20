using System;
using Fantasy.Scripts;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Fantasy.Menus
{
	public abstract class MenuSelector : InputHandler
	{
		[Header("Menu Options")]
		public int Selection;

		public MenuObject[] Options;

		[Header("Inputs")]
		public bool AllowInputs;

		public bool AllowMouse;

		public bool ScrollUpDown;

		public bool ScrollLeftRight;

		public AudioClip MoveCursor;

		public AudioClip SelectOption;

		[Header("Input Events")]
		public UnityEvent UpPressed;

		public UnityEvent DownPressed;

		public UnityEvent LeftPressed;

		public UnityEvent RightPressed;

		public UnityEvent ConfirmPressed;

		public UnityEvent BackPressed;

		public UnityEvent<float> Scroll;

		public Action<int> OnSelectionChanged;

		[HideInInspector]
		public Animator animator;

		protected virtual void Awake()
		{
		}

		protected virtual void Start()
		{
		}

		public virtual void UpdateSelection()
		{
		}

		private void OnUp(InputAction.CallbackContext obj)
		{
		}

		private void OnDown(InputAction.CallbackContext obj)
		{
		}

		private void OnLeft(InputAction.CallbackContext obj)
		{
		}

		private void OnRight(InputAction.CallbackContext obj)
		{
		}

		private void OnScroll(InputAction.CallbackContext obj)
		{
		}

		private void OnConfirm(InputAction.CallbackContext obj)
		{
		}

		private void OnBack(InputAction.CallbackContext obj)
		{
		}
	}
}
