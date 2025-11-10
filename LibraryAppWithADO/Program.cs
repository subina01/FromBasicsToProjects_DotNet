using LibraryAppWithADO.Interfaces;
using LibraryAppWithADO.Services;
using LibraryAppWithADO.UI;

string connectionString = "Server=DESKTOP-NP9TQ4B\\SQLEXPRESS;Database=LibraryDatabase;Trusted_Connection=True;TrustServerCertificate=True;";

ILibraryService databaselibraryservice = new DatabaseLibraryService(connectionString);
var consoleUI = new ConsoleUI(databaselibraryservice);

await consoleUI.Run();
