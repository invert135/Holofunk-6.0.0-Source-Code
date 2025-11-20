using System.Collections.Generic;
using UnityEngine;

namespace Animate
{
	public class LayerStateObject
	{
		public GameObject gobj;

		public Animation anim;

		public string LayerStateName;

		public string Clipped_by;

		public string Layer_type;

		public string Layer_typeClipper;

		public string SpriteType;

		public float zDepth;

		public int backLayerSortingOrder;

		public int frontLayerSortingOrder;

		public int SymbolDuration;

		public LayerStateObject ParentClipper;

		public LayerStateObject ParentLayer;

		public LayerStateObject parent;

		public LayerStateObject ParentSymbol;

		public List<string> children;

		public Dictionary<int, string> spriteMask;

		public Dictionary<int, string> spriteName;

		public Dictionary<int, decomposedMat> arr;

		public Dictionary<int, Matrix3> Matarr;

		public Dictionary<int, int> sortingorder;

		public Dictionary<int, ColorEffect> color;

		public Dictionary<int, Colour> colorraw;

		public Dictionary<int, bool> SpriteEnabled;
	}
}
