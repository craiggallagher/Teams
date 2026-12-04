# Premier League Teams Manager

A learning project built with .NET 10, ASP.NET Core Web API, WPF and Entity Framework Core.

The application will allow users to manage Premier League football teams, including their stadium capacity, establishment date and club crest.

## Technologies

- C# / .NET 10
- ASP.NET Core Web API
- WPF
- Entity Framework Core
- SQL Server LocalDB
- CommunityToolkit.Mvvm
- WPF UI

## Project Structure

- `Team.Api` - ASP.NET Core Web API responsible for handling HTTP requests and database operations.
- `Teams.Wpf` - WPF desktop application providing the user interface.
- `Teams.Contracts` - Shared class library containing DTOs and validation rules used by both the API and WPF application.

## Architecture

The WPF application will communicate with the ASP.NET Core Web API over HTTP. The API will handle data operations and use Entity Framework Core to persist team information in SQL Server LocalDB.

Shared DTOs in `Teams.Contracts` will ensure consistent data structures between the API and WPF application.

## Planned Features

- [x] SQL Server database setup
- [x] Team entity and database migrations
- [x] Team DTOs
- [x] Create, read teams
- [x] Update and delete teams
- [x] Basic DTO validation
- [x] Custom DTO validation
- [x] Shared contracts project
- [x] Shared DTOs and validation rules
- [x] PNG and JPEG image validation
- [x] Maximum crest image size of 5 MB
- [ ] WPF user interface
- [ ] Connect WPF application to the API
- [ ] Display club crests and team information
- [ ] Add and edit teams through the WPF application
- [ ] Select club crest images from the local device
- [ ] Store and retrieve club crest image data through the API

## Data Storage

Team information will be stored in SQL Server LocalDB using Entity Framework Core.

Club crests will be stored as image data rather than URLs, allowing users to select images directly from their local device.

## Getting Started

Coming soon.