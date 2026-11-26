# À exécuter depuis le dossier GestPerso/ (celui qui contient GestPerso.csproj)
# Crée les dossiers et fichiers vides de l'arborescence de référence.
# Les fichiers déjà existants ne sont jamais écrasés.

if (-not (Test-Path "GestPerso.csproj")) {
    Write-Host "Erreur : lance ce script depuis le dossier GestPerso/ (GestPerso.csproj introuvable)." -ForegroundColor Red
    exit 1
}

$fichiers = @(
    # Models
    "Models\Employe.cs", "Models\Departement.cs", "Models\Poste.cs", "Models\Equipe.cs",
    # DTOs
    "DTOs\EmployeDto.cs", "DTOs\DepartementDto.cs", "DTOs\PosteDto.cs", "DTOs\EquipeDto.cs", "DTOs\StatistiquesDto.cs",
    # Data
    "Data\InMemoryDataStore.cs",
    # Repositories
    "Repositories\Interfaces\IEmployeRepository.cs", "Repositories\Interfaces\IDepartementRepository.cs",
    "Repositories\Interfaces\IPosteRepository.cs", "Repositories\Interfaces\IEquipeRepository.cs",
    "Repositories\EmployeRepository.cs", "Repositories\DepartementRepository.cs",
    "Repositories\PosteRepository.cs", "Repositories\EquipeRepository.cs",
    # Services
    "Services\Interfaces\IEmployeService.cs", "Services\Interfaces\IDepartementService.cs",
    "Services\Interfaces\IPosteService.cs", "Services\Interfaces\IEquipeService.cs",
    "Services\Interfaces\IStatistiquesService.cs",
    "Services\EmployeService.cs", "Services\DepartementService.cs", "Services\PosteService.cs",
    "Services\EquipeService.cs", "Services\StatistiquesService.cs",
    # Controllers
    "Controllers\EmployeController.cs", "Controllers\DepartementController.cs", "Controllers\PosteController.cs",
    "Controllers\EquipeController.cs", "Controllers\StatistiquesController.cs",
    # Clients
    "Clients\ApiClient.cs",
    # Console
    "Console\Gestionnaire\MenuGestionnaire.cs", "Console\Gestionnaire\MenuEmploye.cs",
    "Console\Gestionnaire\MenuDepartement.cs", "Console\Gestionnaire\MenuPoste.cs",
    "Console\Gestionnaire\MenuEquipe.cs", "Console\Gestionnaire\MenuRecherche.cs",
    "Console\Gestionnaire\MenuStatistiques.cs",
    "Console\Helpers\SaisieHelper.cs", "Console\Helpers\AffichageHelper.cs", "Console\Helpers\ValidationHelper.cs"
)

$crees = 0
foreach ($f in $fichiers) {
    if (-not (Test-Path $f)) {
        New-Item -ItemType File -Path $f -Force | Out-Null
        $crees++
    }
}

Write-Host "$crees fichier(s) créé(s) sur $($fichiers.Count)." -ForegroundColor Green
