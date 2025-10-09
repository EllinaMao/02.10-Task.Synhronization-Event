namespace Task2
{
    public class BusStopEventArgs : EventArgs
    {
        public string StopName { get; }
        public bool IsEndStop { get; }

        public BusStopEventArgs(string stopName, bool isEndStop = false)
        {
            StopName = stopName;
            IsEndStop = isEndStop;
        }
    }
}
