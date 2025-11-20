using System.Collections.Generic;
using UnityEngine;

namespace Animate
{
	public class MainAnimation
	{
		public Sprite[] sprites;

		public float framerate;

		public TimeLine MainTimeline;

		private Dictionary<string, SpriteObject> SpriteDict;

		private Dictionary<string, TimeLine> SymDict;

		private Dictionary<string, int> LayerState;

		private Dictionary<string, int> FrameLevelDict;

		public Dictionary<string, LayerStateObject> LayerStateObjDICT;

		public LayerStateObject mainGameObject;

		private int updateCounter;

		private int startCounter;

		private int endCounter;

		public void Init()
		{
		}

		public void SpriteSlice()
		{
		}

		public void AnimationParser()
		{
		}

		public void AnimationPreprocessor()
		{
		}

		public int ProcessMainLayer(Layer layer, int currentFrameIndex, LayerStateObject ParentLSO, int Layercounter, LayerStateObject ParentSymbol)
		{
			return 0;
		}

		public int ProcessMainFrame(Frame frame, int currentFrameIndex, string uniqueID, LayerStateObject ParentLSO, int Layercounter)
		{
			return 0;
		}

		public LayerStateObject LayerInitialize(LayerStateObject ParentLSO, Layer nestedlayer, string uniqueSymbolID, int Layercounter, LayerStateObject ParentSymbol)
		{
			return null;
		}

		public void AtlasSpriteInitialize(AtlasSprite ele, float zDepth, int currentFrameIndex, int duration, string uniqueSymbolID, LayerStateObject ParentLSO, int counter, Element Parentele, string spritetype)
		{
		}

		public int ProcessSymbolInstance(Element ele, float zDepth, int currentFrameIndex, int duration, string uniqueSymbolID, LayerStateObject ParentLSO, int counter)
		{
			return 0;
		}

		public ColorEffect AlphaToAdvanced(Colour color)
		{
			return null;
		}

		public ColorEffect Advanced(Colour color)
		{
			return null;
		}

		public ColorEffect TintToAdvanced(Colour color)
		{
			return null;
		}

		public ColorEffect BrightnessToAdvanced(Colour color)
		{
			return null;
		}

		public ColorEffect BlendColor(ColorEffect child, ColorEffect parent)
		{
			return null;
		}

		public int ProcessMovieClip(Element ele, TimeLine nestedTimeline, int currentFrameIndex, int duration, string uniqueSymbolID, LayerStateObject ParentLSO, int SymbolCounter)
		{
			return 0;
		}

		public int ProcessGraphicLoop(Element ele, TimeLine nestedTimeline, int currentFrameIndex, int duration, string uniqueSymbolID, LayerStateObject ParentLSO, int SymbolCounter)
		{
			return 0;
		}

		public int ProcessGraphicPlayOnce(Element ele, TimeLine nestedTimeline, int currentFrameIndex, int duration, string uniqueSymbolID, LayerStateObject ParentLSO, int SymbolCounter)
		{
			return 0;
		}

		public int ProcessGraphicSingleFrame(Element ele, TimeLine nestedTimeline, int currentFrameIndex, int duration, string uniqueSymbolID, LayerStateObject ParentLSO, int SymbolCounter)
		{
			return 0;
		}

		public void PlayAnimation(string framelevel)
		{
		}

		public void CreateGameObject(string name, GameObject Parent, string framelevel)
		{
		}

		public void PlayGameObject(string name, string framelevel)
		{
		}

		public void UpdateTimeline(float time)
		{
		}
	}
}
