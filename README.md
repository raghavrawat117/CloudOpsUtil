# CloudOpsUtil
White Labelled Code for Util Operations required in cloud

- Create Blank Solution<br>
`dotnet new sln -o <SolName>`

- Create Console App<br>
`dotnet new console -n <AppName>`

- Create WebAPI Project <br>
`dotnet new webapi -n <APIProjName>`
> This is for minimal API

`dotnet new webapi -f net10.0 --use-controllers -o <APIProjName>`
> This is API with controller

- Add app to solution<br>
`dotnet sln add <FolderPathToCSProj>/File.csproj`

- `dotnet sln add <FolderPathToCSProj>/File.csproj`

> Note : It is path to the .csproj file.

[Template for namespaced code](https://www.geeksforgeeks.org/c-sharp/c-sharp-hello-world/) 

[How to Debug](https://www.youtube.com/watch?v=XKCzdFOxOwA)

> Update Package
- `dotnet package update`