
# Film API

A RESTful Web API built with ASP.NET Core for movie management.

## Endpoints

| Method | URL | Description |
|--------|-----|-------------|
| GET | /api/film | Get all movies |
| GET | /api/film/{id} | Get movie by ID |
| POST | /api/film | Add new movie |
| DELETE | /api/film/{id} | Delete movie |

## Tech Stack
- ASP.NET Core Web API
- C#
- Swagger / OpenAPI

## Sample Request (POST)
```json
{
    "baslik": "Inception",
    "yonetmen": "Christopher Nolan",
    "yil": 2010
}
```
