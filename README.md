
# Premier League Teams Manager

A learning project built with .NET 10, ASP.NET Core Web API, WPF and Entity Framework Core.

The application allows users to manage Premier League football teams, including their stadium capacity, establishment date and club crest.

## Technologies

- C# / .NET 10
- ASP.NET Core Web API
- WPF
- Entity Framework Core
- SQL Server LocalDB
- CommunityToolkit.Mvvm
- WPF UI
- Microsoft.Extensions.DependencyInjection
- HttpClient

## Project Structure

- `Team.Api` - ASP.NET Core Web API responsible for handling HTTP requests and database operations.
- `Teams.Wpf` - WPF desktop application providing the user interface.
- `Teams.Contracts` - Shared class library containing DTOs and validation rules used by both the API and WPF application.

## Architecture

The WPF application communicates with the ASP.NET Core Web API over HTTP. The API handles data operations and uses Entity Framework Core to persist team information in SQL Server LocalDB.

Shared DTOs in `Teams.Contracts` ensure consistent data structures between the API and WPF application.

The WPF application uses the MVVM pattern with CommunityToolkit.Mvvm. Dependency injection is used to manage application services and their dependencies.

## Planned Features

### API and Database

- [x] SQL Server database setup
- [x] Team entity and database migrations
- [x] Team DTOs
- [x] Create, read teams
- [x] Update and delete teams
- [x] Basic DTO validation
- [x] Custom DTO validation
- [x] Shared contracts project
- [x] Shared DTOs and validation rules
- [x] Store crest images as binary data
- [x] PNG and JPEG image validation
- [x] Maximum crest image size of 5 MB

### WPF Application

- [x] WPF application setup
- [x] WPF UI library integration
- [x] MVVM setup using CommunityToolkit.Mvvm
- [x] Basic team list and selection
- [x] Add and remove team commands (temporary test data)
- [x] Image picker using Windows file dialog
- [x] PNG and JPEG file selection
- [x] Display selected crest image preview
- [x] Read selected image into byte array
- [x] Dependency injection setup
- [x] API service foundation using HttpClient
- [ ] Complete dependency injection and window/ViewModel integration
- [ ] Connect WPF application to the API
- [ ] Retrieve and display teams from the database
- [ ] Add and edit teams through the WPF application
- [ ] Delete teams through the WPF application
- [ ] Upload and store club crest images through the API
- [ ] Display retrieved club crest images

## Data Storage

Team information is stored in SQL Server LocalDB using Entity Framework Core.

Club crests are stored as binary image data (`varbinary(max)`) rather than URLs.

Supported image formats are PNG and JPEG, with a maximum file size of 5 MB.

## Getting Started

Coming soon.
