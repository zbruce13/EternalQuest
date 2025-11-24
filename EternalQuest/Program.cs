// Exceeded Requirements:
// Added a creative "Eternal Quest" system with full save/load functionality, checklist progress tracking, 
// and polymorphism for goal types. Future feature idea: badges for reaching score milestones!

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
