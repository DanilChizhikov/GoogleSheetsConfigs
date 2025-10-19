using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal sealed class TimeCap : IDisposable
	{
		private readonly long _loadTimeBudgetMs;
		private readonly Stopwatch _stopwatch;

		public TimeCap(long time = 200)
		{
			_loadTimeBudgetMs = time;
			_stopwatch = new Stopwatch();
			_stopwatch.Start();
		}

		public async Task WaitIfNecessaryAsync()
		{
			if (_stopwatch.ElapsedMilliseconds > _loadTimeBudgetMs)
			{
				await Task.Yield();
				_stopwatch.Restart();
			}
		}

		public void Dispose()
		{
			_stopwatch.Stop();
		}
	}
}