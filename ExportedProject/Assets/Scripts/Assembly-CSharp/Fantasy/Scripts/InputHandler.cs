using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fantasy.Scripts
{
	public class InputHandler : MonoBehaviour
	{
		[SerializeField]
		protected List<InputAction> inputs;

		public int InputCount => 0;

		protected InputAction RegisterInput(InputAction action)
		{
			return null;
		}

		protected InputAction RegisterInput(InputAction action, Action<InputAction.CallbackContext> callback)
		{
			return null;
		}

		protected void ClearInputs()
		{
		}

		protected void ClearInput(InputAction action)
		{
		}

		public void EnableInputs()
		{
		}

		public void DisableInputs()
		{
		}

		public InputAction GetInput(int index)
		{
			return null;
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
