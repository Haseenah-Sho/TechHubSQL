// See https://aka.ms/new-console-template for more information
using TechHubSql.Infrastructure.Context;
using TechHubSql.Presentation;

AdoTechHubContext context = new AdoTechHubContext();
context.Run();

MainMenu mainMenu = new MainMenu();
mainMenu.Start();