================================================================================
  SET UP THE PROJECT FROM THE START, THEN SWITCH TO ANOTHER DATABASE
  (Plain English, no jargon)
================================================================================

PART 1 — SET UP THE PROJECT FROM THE START
-------------------------------------------

Step 1: Open a folder for your project
   - Create a folder where you want the project to live (e.g. on your Desktop).
   - Remember this folder; all the files will go inside it.

Step 2: Open a terminal in that folder
   - In Windows: open PowerShell or Command Prompt.
   - Type:  cd  and then a space, then drag the folder into the window and press Enter.
   - Or type the full path, e.g.:  cd C:\Users\matty\OneDrive\Desktop\pro1

Step 3: Create a new .NET console project
   - Type:  dotnet new console -n MyProject
   - (Use any name instead of MyProject, e.g. pro1 or BooksApp.)
   - This creates the project folder and basic files.

Step 4: Go into the project folder
   - Type:  cd MyProject
   - (Use the same name you used in Step 3.)

Step 5: Add the database package
   - Type:  dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 9.0.0
   - This lets your program use a SQLite database file.

Step 6: Add the three files that talk to the database
   - You need three files. Each one has a job:
     (1) One file describes one "row" (e.g. one book: its id, title, author, year).
     (2) One file tells the program which database file to use and which table to use.
     (3) One file (Program.cs) uses those to read, add, update, and delete rows.
   - Create these three files in the same folder as your project:
     - BookEntities.cs   (the row description)
     - BookContext.cs    (which database file and table)
     - Program.cs        (already there; you change it to use books)

   For Books, the row has: BookID, Title, Author, Year.
   The database file is called Books.db. The table is called Books.

Step 7: Run the project
   - Type:  dotnet run
   - The first time you run, the program will create the Books.db file and the Books table and add 8 sample books. You should see them listed.

   If you get an error like "the file is being used":
   - Another copy of the program is still running. Close that window, or in PowerShell run:
     Get-Process -Name "pro1" -ErrorAction SilentlyContinue | Stop-Process -Force
     (Use your project name instead of pro1 if it's different.)
   - Then run  dotnet run  again.


PART 2 — HOW TO SWITCH TO ANOTHER DATABASE (e.g. Games instead of Books)
-------------------------------------------------------------------------

You only change the same three files. You swap the word "Book" for your new thing (e.g. Game).

Rule: Use one word for your "thing" (e.g. Game) and use it everywhere in the same way.
  - One item:  Game
  - Many items:  Games
  - The row file:  GameEntities
  - The "which database" file:  GameContext
  - The database class:  GamesDatabase
  - The ID:  GameID
  - The file on disk:  Games.db

So: Book → Game, Books → Games, BookEntities → GameEntities, BookContext → GameContext, BooksDatabase → GamesDatabase, BookID → GameID, Books.db → Games.db.


File 1: BookEntities.cs  →  change to your new thing (e.g. GameEntities.cs)
   - The file name:  BookEntities.cs  →  GameEntities.cs  (or whatever you call your thing).
   - Inside the file:
     - Change  namespace BookEntities  to  namespace GameEntities
     - Change  public class Book  to  public class Game
     - Change  BookID  to  GameID
     - Change or add the other columns to match your table (e.g. Title, Platform, Year for games).
   - So: every "Book" becomes "Game", every "BookID" becomes "GameID", and the list of columns (Title, Author, Year) becomes whatever your table has (e.g. Title, Platform, Year).


File 2: BookContext.cs  →  change to your new thing (e.g. GameContext.cs)
   - The file name:  BookContext.cs  →  GameContext.cs
   - Inside the file:
     - Change  using BookEntities  to  using GameEntities
     - Change  namespace BookContext  to  namespace GameContext
     - Change  BooksDatabase  to  GamesDatabase
     - Change  DbSet<Book> Books  to  DbSet<Game> Games
     - Change  "Filename=Books.db"  to  "Filename=Games.db"
   - So: the program will now use a file called Games.db and a table called Games.


File 3: Program.cs
   - At the top: change  using BookEntities  to  using GameEntities  and  using BookContext  to  using GameContext
   - Change  BooksDatabase  to  GamesDatabase
   - Change  Books  to  Games  and  Book  to  Game  everywhere in the file
   - Change  book  and  books  (variable names) to  game  and  games
   - Change  BookID  to  GameID
   - Change the list of sample items: instead of 8 books, add your own sample rows (e.g. games with Title, Platform, Year) in the same place where the 8 books are added.
   - Change any messages (e.g. "Enter a book title") to match your thing ("Enter a game title").


After you change the three files:
   - Run  dotnet run  again.
   - The program will create the new database file (e.g. Games.db) and the new table and add your sample rows. You only edit those three files; the rest of the project stays the same.


PART 3 — IF THE PROGRAM WON'T RUN BECAUSE IT'S ALREADY RUNNING
--------------------------------------------------------------

If you see an error that the .exe file is in use:
   - Another copy of the program is still open (e.g. waiting for "Press any key").
   - Close that window, or stop the process:
     In PowerShell run:
       Get-Process -Name "pro1" -ErrorAction SilentlyContinue | Stop-Process -Force
     (Use your project name instead of pro1 if different.)
   - Then run  dotnet run  again.


================================================================================
  QUICK REMINDER
================================================================================

  From the start: create folder → dotnet new console → cd into project → add Sqlite package → add the 3 files (Entities, Context, Program) → dotnet run.

  To use another database: change the same 3 files. Swap Book/Books for your word (e.g. Game/Games) and the database filename (e.g. Books.db → Games.db). Keep the structure the same; only the names and the list of columns change.
