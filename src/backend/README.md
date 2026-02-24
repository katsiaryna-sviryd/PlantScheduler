# Plant Scheduler API

A production-ready ASP.NET Core Web API with OData support for managing plant watering schedules.

## Technologies

- .NET 8
- ASP.NET Core Web API
- OData (Microsoft.AspNetCore.OData)
- Entity Framework Core
- SQLite Database
- Docker

## Features

- Full CRUD operations for Plants and Waterings
- OData query support ($filter, $select, $expand, $orderby, $count, $top)
- Automatic database migrations on startup
- Swagger/OpenAPI documentation
- Docker containerization

## Getting Started

### Prerequisites

- .NET 8 SDK
- Docker (optional, for containerized deployment)

### Local Development

1. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

2. **Create initial migration (if not exists):**
   ```bash
   dotnet ef migrations add InitialCreate
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

   The API will be available at:
   - HTTP: `http://localhost:5000`
   - HTTPS: `https://localhost:5001`
   - Swagger UI: `http://localhost:5000/swagger`

### Database Migrations

The application automatically applies migrations on startup. To manually manage migrations:

**Add a new migration:**
```bash
dotnet ef migrations add <MigrationName>
```

**Update database manually:**
```bash
dotnet ef database update
```

**Remove last migration:**
```bash
dotnet ef migrations remove
```

### Docker Deployment

**Build and run with Docker Compose:**
```bash
cd ../
docker-compose up -d
```

The API will be available at `http://localhost:5000`

**Build Docker image manually:**
```bash
docker build -t plantscheduler-api .
```

**Run Docker container:**
```bash
docker run -d -p 5000:8080 -v plant-data:/data plantscheduler-api
```

## API Endpoints

### OData Endpoints

- **Plants:** `/odata/Plants`
- **Waterings:** `/odata/Waterings`

### Example Queries

**Get all plants:**
```
GET /odata/Plants
```

**Get a specific plant with waterings:**
```
GET /odata/Plants(1)?$expand=Waterings
```

**Filter plants that need watering every 3 days:**
```
GET /odata/Plants?$filter=WaterEveryNDays eq 3
```

**Get waterings ordered by date:**
```
GET /odata/Waterings?$orderby=WateringDate desc
```

**Create a new plant:**
```
POST /odata/Plants
Content-Type: application/json

{
  "name": "Spider Plant",
  "latinName": "Chlorophytum comosum",
  "waterEveryNDays": 7,
  "startDate": "2026-02-12T00:00:00Z"
}
```

**Update a plant:**
```
PUT /odata/Plants(1)
Content-Type: application/json

{
  "id": 1,
  "name": "Spider Plant Updated",
  "latinName": "Chlorophytum comosum",
  "waterEveryNDays": 5,
  "startDate": "2026-02-12T00:00:00Z"
}
```

**Partial update (PATCH):**
```
PATCH /odata/Plants(1)
Content-Type: application/json

{
  "waterEveryNDays": 10
}
```

**Delete a plant:**
```
DELETE /odata/Plants(1)
```

## Entity Models

### Plant
- `Id` (int) - Primary key
- `Name` (string, required, max 200) - Plant name
- `LatinName` (string, optional, max 200) - Scientific name
- `Picture` (byte[], nullable) - Plant image as blob
- `WaterEveryNDays` (int, required, > 0) - Watering frequency
- `StartDate` (DateTime, required) - Schedule start date
- `Waterings` (collection) - Related watering records

### Watering
- `Id` (int) - Primary key
- `PlantId` (int, required) - Foreign key to Plant
- `WateringDate` (DateTime, required) - When watering occurred
- `Notes` (string, optional, max 1000) - Additional notes
- `Plant` (navigation) - Related plant

## Database

The application uses SQLite for data persistence:
- **Development:** `plantscheduler.db` (local file)
- **Docker:** `/data/plantscheduler.db` (persisted in Docker volume)

## Project Structure

```
PlantScheduler/
├── Controllers/
│   ├── PlantsController.cs
│   └── WateringsController.cs
├── Data/
│   └── PlantSchedulerDbContext.cs
├── Models/
│   ├── Plant.cs
│   └── Watering.cs
├── Properties/
│   └── launchSettings.json
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
├── PlantScheduler.csproj
├── Dockerfile
├── .dockerignore
└── README.md
```

## NuGet Packages

- Microsoft.AspNetCore.OData (8.2.5)
- Microsoft.EntityFrameworkCore.Sqlite (8.0.0)
- Microsoft.EntityFrameworkCore.Design (8.0.0)
- Swashbuckle.AspNetCore (6.5.0)

## License

This project is for demonstration purposes.
