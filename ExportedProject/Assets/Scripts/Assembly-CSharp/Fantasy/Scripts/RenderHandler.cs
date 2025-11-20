using System;
using UnityEngine;

namespace Fantasy.Scripts
{
	public class RenderHandler : MonoBehaviour
	{
		[NonSerialized]
		public RenderTexture RenderTexture;

		public GameObject Quad;

		public Camera MainCamera;

		[SerializeField]
		private Shader shader;

		public Shader Shader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		public void ResetRenderTexture()
		{
		}
	}
}
