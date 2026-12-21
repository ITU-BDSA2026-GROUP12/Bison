# Bison Project ITU-BDSA2026-GROUP12

Bison is a web application, where people can post and discuss about their finds. Users can upload observations, that can include images, and other users may interact with them through comments, and discussions. 

This project is built by students from the IT University of Copenhagen for the course *Analysis, Design and Software Architecture (autumn 2026)* made by group 12.

**Link to our website:** https://bdsagroup12bison-ade4hjeqa2f8agam.denmarkeast-01.azurewebsites.net

## Report
Our report can be found in the docs/2026_itubdsa_group12_report.pdf directory. It’s made in markdown, edited through visual studio code using extensions for support. This readme structure is helped by ChatGPT.

## Features
Our web application has the following features:
* Browsing observation with pagination.
* Interact with observation with comments.
* Filter by Taxons.
* Sign up with GitHub or email.
* Post observations, it can include images, license and taxons. (log in required)
* Pin you own posts.
* About me section with all data and forget me.
* Show your own observations.

## Project Structure

```
Bison/
├── .github/
│   ├── ISSUE_TEMPLATE/
│   └── workflows/                  # CI/CD pipelines
├── docs/
│   ├── diagrams/                   # UML diagrams and source files
│   ├── images/                     # Report illustrations
│   └── Bison Project Report.md
├── src/
│   ├── Bison.Core/                 # Domain layer
│   │   ├── Model/
│   │   └── Bison.Core.csproj
│   │
│   ├── Bison.Infrastructure/       # Infrastructure layer
│   │   ├── DTOs/
│   │   ├── Dafny/
│   │   ├── Database/
│   │   │   └── Migrations/
│   │   ├── Repositories/
│   │   ├── Services/
│   │   └── Bison.Infrastructure.csproj
│   │
│   └── Bison.Razor/                # Presentation layer
│       ├── Areas/
│       │   └── Identity/
│       ├── Pages/
│       │   └── Shared/
│       ├── Properties/
│       ├── wwwroot/
│       │   ├── css/
│       │   ├── favicon/
│       │   └── images/
│       ├── Program.cs
│       └── Bison.Razor.csproj
├── test/
│   ├── Bison.Razor.Tests/
│   │   └── PlaywrightTests/
│   ├── Dafny.Tests/
│   └── Taxonomy.Tests/
├── Bison.sln
├── License
├── report.md
└── README.md
```
## Technicals
* ASP.NET Core Razor Pages .NET8
* EF Core SQLite
* ASP.NET Core identity, GitHub OAuth
* Playwright
* Github Actions, Azure App Service.


## Prerequisites
* .NET 8 SDK
* GitHub OAuth App
* IDE or text editor like Visual Studio Code or Microsoft Visual Studio (Optional but recommended)

## How to run the program
1. Clone the repository: ```git clone https://github.com/ITU-BDSA2026-GROUP12/Bison.git ```
2. Change directory to Bison.Razor with the follwing commands: ```cd src``` -> ```cd Bison.Razor```
3. Build the project ```dotnet build```
4. run the project ```dotnet run```
5. After that ```localhost:5273``` should appear ctrl/cmd click on it.

**If you need to add secrets then follow these steps:** 
1. Open your terminal
2. Paste in the following command to add clientid ```dotnet user-secrets set "Authentication:GitHub:ClientId" "<your client id>```
3. Paste in the following command to add client secret ```dotnet user-secrets set "Authentication:GitHub:ClientSecret" "<your client secret>”```
4. Once both are added you can continue to run the program locally.


## Github workflows
```build_and_test.yml``` : It runs when we push or make pull requests to develop branch. It makes sure the project gets build and verifies dafny. 

```main_bdsagroup12bison.yml``` : Runs on main branch, it builds and deploys our project to Azure,

```release.yml``` : Runs when a tag is pushed and adds a release. Publishes executable files for Linux, Windows and MacOS. 

```label-new-issues.yml``` : Automatically manages issue labels based on the status of the issue. 



## Team and Team workflow
For this project, we had a mix of both trunc based and feature based workflow. Where some of our branches, were shortlived and some held for a longer time. 


<table style="width: 100%; margin-top: 40px;">
<tr><th>Name</th><th>ITU mail</th><th>GitHub username</th></tr>
<tr><td>Alex Saini</td><td>alesa@itu.dk</td><td>AlexSaini0606</td></tr>
<tr><td>Daniel Agerfeld Lenz</td><td>dlen@itu.dk</td><td>dlen-itu</td></tr>
<tr><td>Frederik Otto Alving</td><td>falv@itu.dk</td><td>SpringyLogicrest</td></tr>
<tr><td>Thea Stabell Vosgerau</td><td>thev@itu.dk</td><td>Thea707</td></tr>
<tr><td>Tommy Søgaard Nielsen</td><td>tomn@itu.dk</td><td>TommyITU</td></tr>




