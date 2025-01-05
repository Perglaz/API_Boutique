## Projet Génie Logiciel 2024

### Présentation du projet

Ce projet sert à gérer le backend d'une boutique en ligne. 
Les clients peuvent commander les produits en ligne.  
  
Voici la répartition des tâches : 

| Tâches | Personne(s)   |
|-------:|---------------|
| Func_1 | Nerea         |
| Func_2 | Lisa          |
| Func_3 | Nerea et Lisa |
| Func_4 | Lisa          |
| Func_5 | Nerea         |
| Func_6 | Lisa          |
| Tech_1 | Nerea et Lisa |
| Tech_2 | Lisa          |
| Tech_3 | Nerea et Lisa |
| Tech_4 | Nerea         |
| Tech_5 | Nerea         |
| Tech_6 | Nerea et Lisa |
| Tech_7 | Nerea et Lisa |

### Commandes à faire pour installer le projet 
> git clone git@github.com:ensc-glog/classroom-projet-bisrepetita-cornet-la_marre.git ou git clone https://github.com/ensc-glog/classroom-projet-bisrepetita-cornet-la_marre.git  
> cd classroom-projet-bisrepetita-cornet-la_marre  
> cd BoutiqueWeb  
> dotnet build   
> dotnet ef database update  
> dotnet run

### Commandes pratiques  
Pour les migrations : 
> dotnet ef migrations add <maMigration>
> dotnet ef database update

Si ef n'est pas installé : 
> dotnet tool install --global dotnet-ef --version 8.0.0

> dotnet add package Microsoft.EntityFrameworkCore.Design  
> dotnet add package Microsoft.EntityFrameworkCore.Sqlite

Pour la docmentation de l'api : 
> dotnet add package Swashbuckle.AspNetCore.Annotations

Lien du site : https://localhost:7044/api/ et https://localhost:7044/swagger/

### Diagramme UML 
![UML_Cornet_La_Marre](https://github.com/user-attachments/assets/6a812198-29d8-46a2-85e6-b9075e7de6ba)


