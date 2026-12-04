ETERNAL QUEST - C# W06 PROJECT

CONTENTS
- Program.cs: Main menu and user interaction
- Goal.cs: Abstract base class shared by all goal types
- SimpleGoal.cs: One-time goal
- EternalGoal.cs: Repeating goal
- ChecklistGoal.cs: Goal requiring a target number of completions
- GoalManager.cs: Stores goals, score, saving/loading, levels and badges
- EternalQuest.csproj: .NET project file

HOW TO RUN
1. Extract the ZIP file.
2. Open the EternalQuest folder in Visual Studio or VS Code.
3. Make sure the .NET 8 SDK is installed.
4. Open a terminal in the project folder.
5. Run:
      dotnet run

HOW TO USE
1. Display goals to see your current goals and progress.
2. Create a new goal and choose Simple, Eternal, or Checklist.
3. Record progress by entering the goal number.
4. Show score and achievements to see your level, rank and badges.
5. Save goals to store your score and progress in a text file.
6. Load goals to restore previously saved progress.

NOTES
- The default save filename is eternalquest.txt.
- Keep the save file so you can load your progress later.
- Each class is in its own file, and the derived goal classes override
  methods from the abstract Goal base class.
