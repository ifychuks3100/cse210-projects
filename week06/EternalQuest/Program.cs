// Creative feature added: I implemented a Quest Level System. Users earn a new level for every 500 points. Their rank progresses from Beginner to Adventurer, Champion, and Legend.

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        manager.Start();
    }
}