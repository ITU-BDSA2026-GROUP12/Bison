---
title: Bison Project Report
subtitle: ITU BDSA 2026 Group 12
author:
- "Alex Saini github:AlexSaini0606"
- "Daniel Agerfeld Lenz github:dlen-itu"
- "Frederik Otto Alving github:SpringyLogicrest"
- "Thea Stabell Vosgerau github:Thea707"
- "Tommy Søgaard Nielsen github:TommyITU"
numbersections: true
---

<div style="text-align: center; min-height: 245mm; display: flex; flex-direction: column; font-family: 'Times New Roman', serif; page-break-after: always;">
<img src="../src/Bison.Razor/wwwroot/images/icon1.png" style="width: 300px; margin: 30px auto 0;">
<h1>Bison Project Report</h1>
<p>ITU BDSA 2026 Group 12</p>
https://github.com/ITU-BDSA2026-GROUP12
<table style="width: 100%; margin-top: 40px;">
<tr><th>Name</th><th>ITU mail</th><th>GitHub username</th></tr>
<tr><td>Alex Saini</td><td>alesa@itu.dk</td><td>AlexSaini0606</td></tr>
<tr><td>Daniel Agerfeld Lenz</td><td>dlen@itu.dk</td><td>dlen-itu</td></tr>
<tr><td>Frederik Otto Alving</td><td>falv@itu.dk</td><td>SpringyLogicrest</td></tr>
<tr><td>Thea Stabell Vosgerau</td><td>thev@itu.dk</td><td>Thea707</td></tr>
<tr><td>Tommy Søgaard Nielsen</td><td>tomn@itu.dk</td><td>TommyITU</td></tr>
</table>
<p>Analysis, Design and Software Architecture 2026<br>Course code: BSANDSA1KU</p>
<div style="margin-top: auto; display: flex; justify-content: space-between;">
<span>Handed in: 21st December 2026</span>
<span>Number of characters: XXX</span>
</div>
</div>

## Table of Contents
**[0. Introduction](#0-introduction)**  
**[1. Design and Architecture of Bison](#1-design-and-architecture-of-bison)**  
&nbsp;&nbsp;&nbsp;&nbsp;[1.1. Domain model](#11-domain-model)  
&nbsp;&nbsp;&nbsp;&nbsp;[1.2. Architecture — In the small](#12-architecture--in-the-small)  
&nbsp;&nbsp;&nbsp;&nbsp;[1.3. Architecture of deployed application](#13-architecture-of-deployed-application)  
&nbsp;&nbsp;&nbsp;&nbsp;[1.4. User activities](#14-user-activities)  
&nbsp;&nbsp;&nbsp;&nbsp;[1.5. Sequence of functionality/calls through Bison](#15-sequence-of-functionalitycalls-through-bison)  
&nbsp;&nbsp;&nbsp;&nbsp;[1.6. Own Feature](#16-own-feature)  
**[2. Process](#2-process)**  
&nbsp;&nbsp;&nbsp;&nbsp;[2.1. Build, test, release, and deployment](#21-build-test-release-and-deployment)  
&nbsp;&nbsp;&nbsp;&nbsp;[2.2. Team work](#22-team-work)  
&nbsp;&nbsp;&nbsp;&nbsp;[2.3. How to make Bison work locally](#23-how-to-make-bison-work-locally)  
&nbsp;&nbsp;&nbsp;&nbsp;[2.4. How to run test suite locally](#24-how-to-run-test-suite-locally)  
**[3. Ethics](#3-ethics)**  
&nbsp;&nbsp;&nbsp;&nbsp;[3.1. License](#31-license)  
&nbsp;&nbsp;&nbsp;&nbsp;[3.2. LLMs, ChatGPT, CoPilot, and others](#32-llms-chatgpt-copilot-and-others)  
**[4. Appendix](#4-appendix)**  
&nbsp;&nbsp;&nbsp;&nbsp;[4.1. GitHub organization link](#41-github-organization-link)  
&nbsp;&nbsp;&nbsp;&nbsp;[4.2. Bison website link](#42-bison-website-link)

<br>
<br>
<br>
<br>
<br>
<br>
<br>
<br>
<br>
<br>
<br>
<br>

## 0. Introduction
As a part of the Analysis, Design and Software Architecture course at IT University of Copenhagen, group 12 has created and gradually enhanced a Bison application. The application is an interactive web application, allowing users to post observations of wildlife and interact with other user’s posts through comments, taxon proposals and various other features. In this report, we will discuss our final implementation via elements such as  diagrams, reflections and analysis regarding our development process.

## 1. Design and Architecture of Bison

### 1.1. Domain Model

The diagram below illustrates the domain model of Bison, including all its entities and their relationships. 

![Domain Model](images/Domain%20Model%20diagram.png)

*Figure 1: Domain Model*


### 1.2. Architecture — In the small 

We have implemented the *Onion Architecture* that consists of three layers. The layers are Core, Infrastructure and the Presentation layer. Our Core contains our main entities, our infrastructure contains several logic handling features, with our DTOs and the presentation layers contains the UI logic and the program.cs that’s used to start the program.

![OnionArchitecture](images/BisonOnionArchitecture.png){width=70%}

*Figure 2: Onion Architecture*

### 1.3. Architecture of deployed application
The following diagram shows the architecture of the deployed application:

![Deployment Diagram](images/Deployment%20Diagram.png)

*Figure 3: Deployment diagram*

Bison is a client-server application deployed to Azure App Service. Here the client communicates with the server through HTTPS requests and responses. The server accesses the database through Entity Framework Core.

### 1.4. User activities 
The following diagram shows possible user journeys for non-authorized users. They can browse observations and filter by taxon or author. They can also view observation details, showing comments and proposed taxons.

To get authorized, they can register or login.

![Deployment Diagram](images/User_Journey_Unauthenticated_a.png)

*Figure 4: User journeys for non-authorized users*

![Deployment Diagram](images/User_Journey_Unauthenticated_b.png)

*Figure 5: Register: zoomed in*
  
![Deployment Diagram](images/User_Journey_Unauthenticated_c.png)

*Figure 6: Login: zoomed in*

<br>
<br>
<br>
<br>
<br>
<br>

The following diagram shows possible user journeys for authorized users. In addition to the above mentioned possibilities, the users can now comment on observations and propose taxons. Furthermore they can post their own observations. They can also view any data about them that has been stored by Bison. The data stored includes: name, email, observations posted, comments and proposed taxons. If they want to, they have the option to delete their user. Finally they can choose to log out of Bison.

![Deployment Diagram](images/User_Journey_Authenticated_a.png)

*Figure 7: User journeys for authorized users*

### 1.5. Sequence of functionality/calls through Bison 

![Deployment Diagram](images/Sequence%20of%20cuntionality_calls%20through%20Bison.png){width= 80%}

*Figure 8: Sequence diagram showcasing an unauthenticated user entering our website*

In the above image, an illustration of a UML sequence diagram can be found, depicting the process of an unauthorized user visiting our Bison website for the very first time. This section will therefore go over the sequence of calls and functionalities of our Bison website, upon visiting the website.

To start off, when the user visits our website, it tells the browser to send an HTTPS request to our ASP.NET Core, which is then processed through our ASP.NET Core’s middleware to determine the endpoint of ‘/’, and determine whether the user is unauthenticated. This is important in case the user is authenticated, and should therefore be logged on. In this example, we’ll say that the user is unauthenticated. It then tells our PublicModel class to retrieve the public timeline page, which sends off a large chain of events through PublicModel, ObservationService, PostRepository, BisonDBContext and the database.

First, it triggers a chain of events that retrieves all taxa as a list for the filter drop-down the user can select. Second, it triggers a chain of events that retrieves the number of observations so it can be determined how many pages the public timeline needs to have for the paginer. Thirdly and lastly, it triggers a chain of events that retrieves the observations for the front page, also known as page one, and converts the observations into DTOs through a For Loop.

Following these chains of events, the retrieved data, also known as PageResult, is then returned to ASP.NET Core to then tell our Razor View Engine to render our public timeline page. After it finishes rendering the page, it sends the page back to the browser, receiving a 200 OK response (successfully processed the client's request) so it can show the user our public timeline page.


### 1.6. Own Feature

During week 13, we were given the opportunity to design and implement our own feature. Our group discussed several possibilities, but finally decided on a ‘pinned-favorite’ feature. This feature allows users to mark their own observation posts as favorites. These observations will then be displayed on top of their page. To favorite an observation, the user will simply have to navigate to ‘my observations’ and click the pin button in the bottom right corner of the observation that they wish to favorite.

Through this feature, users can decide how their observations are presented. Some observations may be more important to a user than others, and the ability to keep those observations visible at top, may encourage users to continue posting without worrying that their favorite observations will be hidden behind new ones.

The implementation of this feature meant we had to make several changes in multiple layers of our project, making it a great example of how an Onion Architecture supports the development of adding new functionality. The development of the feature and the implementation of the onion architecture was an overlapping process. This further proved how practical it would’ve been to have worked with an onion architecture from the beginning.

 In the innermost layer, Bison.Coreour observation was extended with a boolean, isPinned, which determines whether an observation is pinned as favorite. The boolean is initially set to false, ensuring that new observations are unpinned by default.

In Bison.Infrastructure, the ObservationDTO is updated to include the pinned boolean. The PostRepository was modified to take priority to pinned observations when retrieving them for a user. Furthermore, we included a method to change the pinned status to either pinned or unpinned and save these changes to the database, while also ensuring that users can only pin their own observations. 

In the outermost layer, Bison.Razor, the user interface was given the pinned button, which is only shown to the author of the observation. Clicking the button sends a POST request, which is then handled and sent to the service layer. Working across these different layers ensures swift and manageable development.

The development of the pinned-favorite implementation followed a feature-based development approach where the feature was implemented in a separate branch, before being reviewed in a pull request and merged. Our CI/CD pipeline supported by automating the building and testing of the application and deployment to Azure.

## 2. Process

### 2.1. Build, test, release, and deployment 

![GitHubWorkflows](images/Build_To_Deployment_a.png)

*Figure 9: GitHub workflows*

When a branch is merged to develop or a PR is made to develop, GitHub will build it and test it if the build succeeds.

When a branch is merged to main, GitHub will build and publish main. If both build and publish succeeds, the resulting artifacts will get deployed to Azure.

When a tag starting with “v” is pushed, GitHub will build it and test it. If that succeeds, releases will be published for Windows, macOs and Linux. They will get zipped and attached to the release on GitHub.

Our release flow works as follows:
- A branch (e.g. “v1.2.3”) is made from the tested develop branch
- The branch is tested locally by the release person
- If any tests fail, it gets fixed and tested until all tests succeeds
- The release branch is merged to main and develop
- The “v1.2.3” tag is pushed

So during a release all our GitHub Actions workflows are being run.


### 2.2. Team work 

![Activity Diagram](images/ProjectBoard.png)

*Figure 10: Screenshot of our project board*

Our work often reflected feature-based development where tasks are distributed between members, all working on individual features before finally merging into our shared branch.

Though at times, our work also reflected trunk-based development. Here, changes were often more minor and frequent, instead of the long-lived feature branches seen in feature-based development. This was especially evident whenever we coded together as a group. 

The activity diagram below illustrates our development progress from creating an issue, to merging the finished implementation.

![Activity Diagram](images/Activity%20Diagram%20-Teamwork.png)

*Figure 11: Activity diagram*

### 2.3. How to make Bison work locally
To run Bison locally after cloning you need to follow the following steps.

1. Install .NET 8  SDK
2.  Open your terminal and clone the repository using the command:
```git clone https://github.com/ITU-BDSA2026-GROUP12/Bison.git``` 
3. Go to the right directory with the following commands. If you haven't set up github secrets go to "Github secrets flow"
```cd src```
```cd Bison.Razor```
```dotnet build```
```dotnet run```
4. After that ```localhost:5273``` will appear cmd/ctrl click on it  
   

Github secrets flow:

1. Open your terminal  
2. Paste in the following command to add client id:
```bash
   dotnet user-secrets set "Authentication:GitHub:ClientId" "<your client id>"
   ```
3. Paste the following command to add client secret:
 ```bash
   dotnet user-secrets set "Authentication:GitHub:ClientSecret" "<your client secret>"
   ``` 
4. Once both are added you can return to step 3 on how to run the program. 


### 2.4. How to run test suite locally
We have written multiple tests covering the various parts of our program, like taxonomy, dafny Bison.Razor, WebService and, for an older branch, Bison.CLI. In order to run all test, aside from the ones marked as “skip” in the code, can be run with the following command in a terminal:
<br>
```bash
dotnet test
```

This will build the program and run all tests that we have. However, this can be a lengthy process if we only wanted to test one specific test project, so we can be more specific. As such, you can run the following command in a terminal:
<br>

```bash
dotnet test test/path/to/project
```

Say for example you want to test all Bison.Razor tests, then you’d simply write the path to the Bison.Razor project in the test folder. However, there may also be cases where we only want to test a specific class, and not just a project. In such a case, write the following command:
<br>
```bash
dotnet test test/path/to/project –filter "FullyQualifiedName~TestClass"
```

Similarly, you first write the path to the project like before, followed up by filtering a specific test class through “FullyQualifiedName”. This allows you to test a specific class, but there may also be times where it’s just a single test method you want to test. As such, you can write the following command in a terminal:
<br>
```bash
dotnet test test/path/to/project –filter "FullyQualifiedName~TestClass.TestMethod"
```

The process is the same as before, but with the added “.TestMethod”, which refers to a specific method within a test class. Below an example can be found of using the full command:
<br>
```bash
dotnet test test/Bison.Razor.Tests/Bison.Razor.Tests.csproj --filter "FullyQualifiedName~NavigationTest.HasTitle"
```

This tests the method “HasTitle” within the test file “NavigationTest” located in the project folder “Bison.Razor.Tests”. However, this method is not the exact same if we want to run Playwright tests. For our Playwright tests, we’ve added a profile in our launcher specifically to make playwright tests easier, as it stores the test-data in locally stored databases, which is kept local through our gitignore. To run our Playwright tests, you’d first need to open a terminal and launch our application with the following command:
<br>
```bash
dotnet run --project src/Bison.Razor --launch-profile Playwright
```

This should launch our Bison application at the local host, so that testing can begin. There are two ways to then test Playwright, either by using Visual Studio Code’s built in UI by clicking on the green triangle by each test, or by typing the following command in a second terminal:
<br>
```bash
dotnet test test/Bison.Razor.Tests/PlaywrightTests/PlaywrightTests.csproj
```

This command will build and run each test in the PlaywrightTests project, excluding those marked to be skipped in the code. The tests that exist here are tests related to the taxon filter, creating observations, uploaded image rules, UI and how public consensus works with the proposed taxons.

However, we also have some Playwright tests outside the PlaywrightTest folder, which can be run with the following command in the second terminal:
<br>
```bash
dotnet test test/Bison.Razor.Tests/Bison.Razor.Tests.csproj --filter "FullyQualifiedName~PlaywrightTests"
```

As opposed to the previous command, this one has a filter that makes sure we only target the test class “PlaywrightTests.cs”. This is done through the filter, using “FullyQualifiedName” like explained earlier, to filter the specific test class, and add “.TestMethod” after PlaywrightTests like explained prior to test a specific PlayWright method. These tests mostly revolve around registration, logon and making sure the authentication rules are applied. Alternatively, you can also run these commands in the first terminal:
<br>
```bash
dotnet build
```
<br>


```bash
dotnet run --project src/Bison.Razor --no-build --urls "http://localhost:5274"
```

And then the following command in the second terminal:
<br>
```bash
dotnet test --no-build
```

This will run all tests, not just the Playwright tests.

## 3. Ethics 

### 3.1. License 

During week 12, our group had to implement a feature, allowing users to select a license for their uploaded pictures. We chose to implement the following licenses:

- CC0 1.0 = No restrictions.
- CC BY 4.0 = Credit required.
- CC BY-ND 4.0 = No sharing adaptations.
- CC BY-NC 4.0 = Non-commercial use only.

Further licenses could easily be added, but we concluded that these covered the necessary needs without overwhelming the user with choices.  

For our project, we chose the MIT license, allowing others to use, modify, copy and sell our code as long as they include the orginal copyright notice and licsense text. It's important to note that the project is provided '"as is", meaning that if others do use our code, and something fails or breaks, our group won't be held responsible. This way, others get to use and inspect our code, without any problematic legal barriers. The full MIT license text is provided on our GitHub.

### 3.2. LLMs, ChatGPT, CoPilot, and others
Throughout the project, our group has actively used LLMs (large language models) for various tasks, primarily CoPilot and ChatGPT. Whenever AI contributed to any code, we ensured that specific AI was credited as a co-author in the applicable commits.

AI was predominantly used to explain code syntax and help debugging when we struggled to resolve the issues on our own. Furthermore, we used AI to find relevant resources that would teach us how to code our given tasks, such as finding us Microsoft’s documentation on writing Playwright tests. In this sense, AI primarily served as a learning and research tool or a teacher, rather than completely doing the work for us.

In order to validate the code we were given by the AI, we relied on our code reviews. Each new implementation required approval from at least two other members of our group, before it could be merged into our main branch. This helped us identify potential mistakes and gave an additional safety net when including AI-generated code, inputs and ideas to our project.

Although AI played an active role throughout the project, our priority was always to solve problems alone, before seeking artificial help. At times, we spent nearly two hours attempting to resolve a single issue before asking AI. In those situations, AI helped us significantly speed up our work, without taking away the learning experience/process. Whenever we resorted to using AI, we made sure to understand the given solution and share it with the group, ensuring that we understood the code fully, even if we hadn’t written it ourselves. If we were coding alone and relying on AI, other members were always free to ask questions in the pull request, if they were unsure about specific parts.

## 4. Appendix

### 4.1 GitHub organization link
The following link redirects you to our GitHub organisation, which contains the Bison repository for our entire project:<br>
&nbsp;&nbsp;&nbsp;&nbsp;https://github.com/ITU-BDSA2026-GROUP12

### 4.2. Bison website link

The following link redirects you to our bison website:<br>
&nbsp;&nbsp;&nbsp;&nbsp;https://bdsagroup12bison-ade4hjeqa2f8agam.denmarkeast-01.azurewebsites.net 