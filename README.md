# TeamChat

Educational ASP.NET Core web chat demonstrating collaborative Git workflow.

TeamChat is a small team messenger: users pick a name, create chat rooms and
exchange messages through a REST API and a plain browser client. The project
exists to practice a real team Git workflow — feature branches, meaningful
commits, pull requests and merges — on top of a working networked web service.

## Features

- Create users and list existing ones (usernames are unique).
- Create chat rooms and list them (room names are unique).
- Send messages to a room as the selected user.
- Read a room's message history sorted by send time, with author name,
  text and timestamp.
- Browser client with auto-refresh of the open room every 3 seconds.
- Swagger UI for exploring and testing the API.
- Input validation with clear error messages and proper HTTP status codes
  (400 for bad input, 404 for missing users/rooms, 409 for duplicates).

## Technology stack

- .NET 8 / ASP.NET Core Web API (C#)
- Entity Framework Core 8 with SQLite
- Swagger / OpenAPI (Swashbuckle)
- Plain HTML, CSS and JavaScript client (no frameworks, no npm)

All dependencies are standard .NET components under MIT/Apache 2.0 licenses.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Git
- Any modern browser

## Getting started

```bash
git clone <repository-url>
cd team-chat-web-service
dotnet restore
dotnet run --project src/TeamChat.Api
```

Then open:

- **Web client:** <http://localhost:5080>
- **Swagger UI:** <http://localhost:5080/swagger>

The SQLite database file (`src/TeamChat.Api/teamchat.db`) is created
automatically on first start — no migrations or manual setup needed. The file
is intentionally not committed to Git.

## API overview

| Method | Route                          | Description                          |
|--------|--------------------------------|--------------------------------------|
| GET    | `/api/users`                   | List users                           |
| GET    | `/api/users/{id}`              | Get one user (404 if missing)        |
| POST   | `/api/users`                   | Create user (409 on duplicate name)  |
| GET    | `/api/rooms`                   | List chat rooms                      |
| GET    | `/api/rooms/{id}`              | Get one room (404 if missing)        |
| POST   | `/api/rooms`                   | Create room (409 on duplicate name)  |
| GET    | `/api/rooms/{roomId}/messages` | Room history sorted by send time     |
| POST   | `/api/rooms/{roomId}/messages` | Send message (404 if room/user missing) |

Request/response bodies use DTOs (see `src/TeamChat.Api/Dtos`); EF entities are
never exposed directly. Empty or whitespace-only names and messages are
rejected with a descriptive error.

## Project structure

```
TeamChat.sln
src/TeamChat.Api/
├── Controllers/     # UsersController, RoomsController, MessagesController
├── Data/            # AppDbContext (EF Core, SQLite)
├── Dtos/            # Request/response models
├── Models/          # User, ChatRoom, Message entities
├── wwwroot/         # Browser client (index.html, css/, js/)
├── Program.cs       # App configuration: EF Core, Swagger, static files
└── appsettings.json # SQLite connection string
```

## Git workflow

The repository follows a simple git-flow:

- `main` — stable, released state; only receives merges from `develop`.
- `develop` — shared integration branch; feature branches merge here first.
- `feature/*` — one branch per logical piece of work.

Branches used while building the project:

- `feature/project-setup` — solution, Web API skeleton, EF Core, Swagger
- `feature/users` — user entity and endpoints
- `feature/chat-rooms` — chat room entity and endpoints
- `feature/messages` — message entity, history and sending
- `feature/web-interface` — browser client in `wwwroot`
- `feature/documentation` — this README and the license
- `fix/utc-timestamps` — bugfix: UTC timestamps read back from SQLite

Every branch contains meaningful commits and is merged into `develop` with a
merge commit, so the history clearly shows who did what and when.

## How to contribute (for team members)

```bash
git clone <repository-url>
cd team-chat-web-service
git checkout develop
git pull origin develop
git checkout -b feature/my-feature
# ...make your changes...
git add .
git commit -m "feat: describe the change"
git push -u origin feature/my-feature
```

Then open a Pull Request on GitHub from `feature/my-feature` into `develop`,
wait for review and merge it. Please keep commits focused and written in
English (`feat: …`, `fix: …`, `docs: …`, `chore: …`).

### Small tasks you can pick up

Each of these is intentionally small — perfect for making your own branch,
commit and pull request:

1. **Stats endpoint** — add `GET /api/stats` returning total counts of users,
   rooms and messages (branch idea: `feature/stats-endpoint`).
2. **Message counter** — show the number of messages next to each room in the
   sidebar (`feature/room-message-count`).
3. **Room search** — add a search box that filters the room list in the
   browser client (`feature/room-search`).
4. **Clear-form button** — add a button that clears the message input
   (`feature/clear-form-button`).
5. **Message styling** — improve message bubbles, e.g. avatars with initials
   or grouped consecutive messages (`feature/message-styling`).
6. **README screenshot** — run the app, take a screenshot of the chat and add
   it to this README (`feature/readme-screenshot`).

## License

This project is licensed under the [MIT License](LICENSE).
