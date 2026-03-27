# GitHub Cloud Connector - .NET 8

A clean, modular, and production-ready **GitHub Cloud Connector** built with ASP.NET Core 8.  
It demonstrates secure authentication using Personal Access Token (PAT), integration with GitHub REST API, and exposes REST endpoints for various GitHub operations.


##  Features Implemented

- Secure PAT Authentication (using User Secrets - no hardcoding)
- Fetch Repositories (User & Organization)
- List Issues from a Repository
- Create New Issue
- Fetch Commits from a Repository
- Create Pull Request
- Proper Error Handling & Validation
- Swagger UI Documentation
- Health Check Endpoint
- Clean Layered Architecture (Controllers → Services → Models)


##  Tech Stack

- .NET 8
- ASP.NET Core Web API
- HttpClient
- Swagger / OpenAPI
- GitHub REST API
- User Secrets


##  Prerequisites

1. .NET 8 SDK installed  
2. GitHub Personal Access Token (PAT)  



##  How to Generate GitHub PAT

1. Go to GitHub → Settings → Developer Settings  
2. Click **Personal Access Tokens → Tokens (classic)**  
3. Click **Generate new token (classic)**  
4. Generate and copy your token  

##  Setup Instructions

### 1. Clone the Repository

git clone <https://github.com/Abhisheks0n1/GitHubCloudConnector>
cd GitHubCloudConnector/src/GitHubCloudConnector

### 2. Add GitHub Token using User Secrets

dotnet user-secrets init
dotnet user-secrets set "GitHub:Token" "your_token_here"

### 3. Run the Project

dotnet run

### 4. Open Swagger UI

http://localhost:5188/swagger

##  API Endpoints

### 🔹 Get Repositories

GET /api/github/repos/{owner}?isOrg=false

Example:

http://localhost:5188/api/github/repos/Abhisheks0n1?isOrg=false


### 🔹 Get Issues

GET /api/github/repos/{owner}/{repo}/issues

Example:

http://localhost:5188/api/github/repos/Abhisheks0n1/Hipster-Assesment/issues

### 🔹 Create Issue

POST /api/github/repos/{owner}/{repo}/issues

Body:
json
{
  "title": "Bug Report",
  "body": "Something is not working"
}


### 🔹 Get Commits

GET /api/github/repos/{owner}/{repo}/commits

Example:

http://localhost:5188/api/github/repos/Abhisheks0n1/Hipster-Assesment/commits

### 🔹 Create Pull Request

POST /api/github/repos/{owner}/{repo}/pulls

Example:

http://localhost:5188/api/github/repos/Abhisheks0n1/Hipster-Assesment/pulls
Body:

json
{
  "title": "New Feature",
  "head": "feature-branch",
  "base": "main",
  "body": "Adding new feature"
}


### 🔹 Health Check

GET /health

##  Common Issues

### 403 Forbidden Error

Resource not accessible by personal access token

**Fix:**

* Use **classic token**
* Enable `repo` permission
* Ensure branch exists for PR


##  Project Structure

src/
 ├── Controllers/
 ├── Services/
 ├── Models/
 ├── Program.cs
 └── appsettings.json
