using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI;


ILibraryService libraryService = new LibraryService(); 
var consoleUI = new ConsoleUI(libraryService);         
consoleUI.Run();