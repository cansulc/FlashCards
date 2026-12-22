# FlashCards
This is my final project for CET 301. It is a small app for studying with flash cards. You type a question and its answer, and the app quizzes you on them later.

The app has three pages. Home shows how many cards you have learned so far. My Cards is where you add and delete cards. Quiz asks your cards in random order and shows your score at the end.

Cards are saved in a SQLite database, so they are still there after you close the app.

## Running it

You need Visual Studio with the .NET MAUI workload. Open FlashCards.csproj, pick Windows Machine next to the green arrow, and press the arrow.

I used .NET MAUI 10 and C#. The packages are CommunityToolkit.Mvvm and sqlite-net-pcl.

## Known problems

You can't edit a card. You have to delete it and add it again. If you leave the Quiz page in the middle of a quiz, it starts over.
