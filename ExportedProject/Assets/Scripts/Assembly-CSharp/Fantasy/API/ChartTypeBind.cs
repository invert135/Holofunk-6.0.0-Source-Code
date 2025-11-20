using System;
using Fantasy.Game;

namespace Fantasy.API
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public class ChartTypeBind : Attribute
	{
		public CharacterChartType chartType { get; private set; }

		public ChartTypeBind(CharacterChartType chartType)
		{
		}
	}
}
