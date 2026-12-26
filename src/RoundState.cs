namespace MYFACE
{
    public sealed class RoundState
    {
        public int Score { get; private set; }
        public int Lives { get; private set; }
        public string Result { get; private set; }
        public bool IsRunning { get; private set; }
        public void Start()
        {
            Score = 0;
            Lives = 4;
            Result = "";
            IsRunning = true;
        }
        public void Catch()
        {
            if (!IsRunning) return;
            Score++;
            if (Score == 20) Finish("win");
        }
        public void Miss()
        {
            if (!IsRunning) return;
            Lives--;
            if (Lives == 0) Finish("lost");
        }
        private void Finish(string result)
        {
            IsRunning = false;
            Result = result;
        }
    }
}
