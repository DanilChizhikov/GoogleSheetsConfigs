using System;

namespace DTech.GoogleSheetsConfigs
{
	[Serializable]
	public class TestConfig
	{
		[Column("TestId")] public string Id;
		[Column("TestValue")] public float TestValue;
		[Column("TestValue2")] public int TestValue2;
	}
}