sealed class InlineDispatcherProvider : IDispatcherProvider
{
	readonly InlineDispatcher dispatcher = new();

	public IDispatcher GetForCurrentThread() => dispatcher;

	sealed class InlineDispatcher : IDispatcher
	{
		public bool IsDispatchRequired => false;
		public bool Dispatch(Action action) { action(); return true; }
		public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException();
		public IDispatcherTimer CreateTimer() => throw new NotSupportedException();
	}
}
