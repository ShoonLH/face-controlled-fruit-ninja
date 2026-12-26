using System;
using MYFACE;
class Program
{
    static void Check(bool actual, string label)
    {
        if (!actual) throw new Exception(label);
        Console.WriteLine("PASS " + label);
    }
    static void Main()
    {
        var round = new RoundState();
        round.Start();
        Check(round.Score == 0 && round.Lives == 4 && round.IsRunning, "start has four lives and zero score");
        for (int i = 0; i < 19; i++) round.Catch();
        Check(round.Score == 19 && round.IsRunning, "nineteenth catch still running");
        round.Catch();
        Check(round.Score == 20 && round.Result == "win" && !round.IsRunning, "twentieth catch wins");
        round.Catch(); round.Miss();
        Check(round.Score == 20 && round.Lives == 4, "terminal win ignores later events");
        round.Start();
        for (int i = 0; i < 3; i++) round.Miss();
        Check(round.Lives == 1 && round.IsRunning, "three misses leave one life");
        round.Miss(); round.Miss(); round.Catch();
        Check(round.Lives == 0 && round.Score == 0 && round.Result == "lost" && !round.IsRunning, "final simultaneous misses cannot go below zero or change result");
        round.Start();
        Check(round.Score == 0 && round.Lives == 4 && round.IsRunning, "restart resets round");
    }
}
