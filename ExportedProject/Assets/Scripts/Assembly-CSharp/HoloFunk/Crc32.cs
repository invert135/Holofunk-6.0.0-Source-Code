using System.Collections.Generic;

namespace HoloFunk
{
	public class Crc32
	{
		private const uint s_generator = 3988292384u;

		private readonly uint[] m_checksumTable;

		public uint Get(IEnumerable<byte> byteStream)
		{
			return 0u;
		}
	}
}
