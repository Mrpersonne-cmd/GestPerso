using GestPerso.Data;
using GestPerso.Repositories;
using GestPerso.Repositories.Interfaces;
using GestPerso.Services;
using GestPerso.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------
// 1. Stockage en mémoire : UNE seule instance partagée (Singleton)
//    -> les quatre Repositories utilisent les mêmes listes.
// ---------------------------------------------------------------
builder.Services.AddSingleton<InMemoryDataStore>();

// ---------------------------------------------------------------
// 2. Repositories (interfaces définies avant les implémentations)
// ---------------------------------------------------------------
builder.Services.AddScoped<IEmployeRepository, EmployeRepository>();         // Membre 1
builder.Services.AddScoped<IDepartementRepository, DepartementRepository>(); // Membre 2
builder.Services.AddScoped<IPosteRepository, PosteRepository>();             // Membre 2
builder.Services.AddScoped<IEquipeRepository, EquipeRepository>();           // Membre 3

// ---------------------------------------------------------------
// 3. Services
// ---------------------------------------------------------------
builder.Services.AddScoped<IEmployeService, EmployeService>();               // Membre 1
builder.Services.AddScoped<IDepartementService, DepartementService>();       // Membre 2
builder.Services.AddScoped<IPosteService, PosteService>();                   // Membre 2
builder.Services.AddScoped<IEquipeService, EquipeService>();                 // Membre 3

// ---------------------------------------------------------------
// 4. Contrôleurs (découverts automatiquement dans l'assembly :
//    EmployeController, DepartementController, PosteController,
//    EquipeController, StatistiquesController)
// ---------------------------------------------------------------
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

// ---------------------------------------------------------------
// 5. Démarrage du serveur en arrière-plan (l'URL vient de appsettings.json)
// ---------------------------------------------------------------
await app.StartAsync();

var apiUrl = app.Configuration["GestPerso:ApiBaseUrl"];
Console.WriteLine($"API GestPerso démarrée sur {apiUrl}");

try
{
    // -----------------------------------------------------------
    // 6. Interface console du Gestionnaire (Membre 4)
    //    TODO : à brancher quand le nom de la classe et de la méthode
    //    d'entrée de MenuGestionnaire seront convenus avec le Membre 4.
    //    Exemple possible :
    //        var menu = new MenuGestionnaire(new ApiClient(apiUrl!));
    //        await menu.AfficherAsync();
    //
    //    En attendant, le serveur reste actif jusqu'à Ctrl+C.
    // -----------------------------------------------------------
    await app.WaitForShutdownAsync();
}
finally
{
    // -----------------------------------------------------------
    // 7. Arrêt propre du serveur à la fermeture
    // -----------------------------------------------------------
    await app.StopAsync();
    Console.WriteLine("API GestPerso arrêtée.");
}