using System;
using UnityEngine;

namespace Animate
{
	[Serializable]
	public class InstanceProperties
	{
		public string SYMBOL_name;

		public string Instance_Name;

		public AtlasSprite bitmap;

		public string symbolType;

		public int firstFrame;

		public string loop;

		public Vector2 transformationPoint;

		public Matrix3 Matrix3D;

		public decomposedMat DecomposedMatrix;

		public Colour color;
	}
}
