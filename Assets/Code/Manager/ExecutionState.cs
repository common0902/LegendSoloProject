namespace Code.Block
{
    public static class ExecutionState
    {
        public static bool IsStopped { get; private set; }
        public static bool IsRunning { get; private set; }

        public static void Begin()
        {
            IsStopped = false;
            IsRunning = true;
        }

        public static void Stop()
        {
            IsStopped = true;
            IsRunning = false;
        }
    }
}