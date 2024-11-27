
# APIuniversity

a faire au debut :

CSHARPIER extension à installer pour le format

si ef pas installé : 
    dotnet tool install --global dotnet-ef --version 8.0.0 
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
cd
Pour la doc de l'api : 
    dotnet add package Swashbuckle.AspNetCore.Annotations

Commandes pratiques : 

les migrations : 
dotnet ef migrations add <maMigration>
dotnet ef database update

gitignore : 
dotnet new gitignore 