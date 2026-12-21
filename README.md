# Hotel Room Booking API

A small ASP.NET Core Web API (.NET 8) for creating hotel rooms and booking them for a date range.
The booking rules live in the domain model, so a room can never hold two bookings that overlap,
even when two requests for the same dates arrive at the same time.

## Features

- Create a room with a name and a capacity
- Book a room for a date range
- Reject a booking whose end date is not after its start date
- Reject a booking that overlaps an existing booking for the same room
- List all rooms, one room, and the bookings of a room
- Clear HTTP status codes: `201`, `400`, `404`, `409`
- Swagger UI in the Development environment
- Unit tests for the domain and the service, and integration tests for the API

## Project structure

```
HotelBooking.Domain/           entities and business rules (Room, Booking), domain exceptions
HotelBooking.Application/      use cases (RoomService), DTOs, the IRoomRepository interface
HotelBooking.Infrastructure/   in-memory implementation of IRoomRepository
HotelBooking/                  Web API: controllers, error handling, Swagger
HotelBooking.Tests/            unit and integration tests (xUnit)
```

Dependencies point inward:

```
HotelBooking (API) ──► Application ──► Domain
        └──────────► Infrastructure ──► Application
```

The Application layer defines `IRoomRepository` and Infrastructure implements it,
so the use cases do not depend on how rooms are stored.

## Domain rules

The rules are enforced inside the entities, not in the controller:

- `Booking.Create` throws `ArgumentException` when the end date is not after the start date.
- `Room.AddBooking` throws `BookingConflictException` when the new booking overlaps an existing one.
- Two bookings overlap when `start1 < end2 && end1 > start2`, so a booking that starts on the day another one ends is allowed.
- The overlap check and the add run under one lock, so concurrent requests for the same dates cannot both succeed.

## API

| Method | Route | Body | Success |
|---|---|---|---|
| `POST` | `/Rooms` | `{ "name": "Room 101", "capacity": 2 }` | `201 Created`, `{ "roomId": "..." }` |
| `GET` | `/Rooms` | | `200 OK`, all rooms |
| `GET` | `/Rooms/{roomId}` | | `200 OK`, the room and its bookings |
| `POST` | `/Rooms/{roomId}/book` | `{ "startDate": "2025-10-01", "endDate": "2025-10-05" }` | `200 OK`, `{ "bookingId": "..." }` |
| `GET` | `/Rooms/{roomId}/bookings` | | `200 OK`, the bookings of that room |

Errors come back as `{ "error": "..." }`:

| Status | When |
|---|---|
| `400 Bad Request` | invalid input: empty name, capacity of 0 or less, end date not after start date |
| `404 Not Found` | the room does not exist |
| `409 Conflict` | the dates overlap an existing booking |
| `500 Internal Server Error` | anything unexpected (details are not exposed) |

## Getting started

Prerequisite: the .NET 8 SDK.

```bash
dotnet run --project HotelBooking
```

Then open `/swagger` on the address printed in the console,
or send the requests in [`HotelBooking/HotelBooking.http`](HotelBooking/HotelBooking.http).

Run the tests:

```bash
dotnet test
```

## Tests

| File | What it covers |
|---|---|
| `BookingTests` | overlap rule (including bookings that touch or contain each other) and date validation |
| `RoomTests` | room validation, rejecting overlaps, and 100 concurrent bookings for the same dates where only one succeeds |
| `RoomServiceTests` | use cases with the in-memory repository, including an unknown room |
| `RoomsApiTests` | the real API over HTTP with `WebApplicationFactory`: status codes `201`, `400`, `404`, `409` |

## Built with

C# 12 · .NET 8 · ASP.NET Core Web API · xUnit · WebApplicationFactory · Swashbuckle (Swagger)

## Next steps

- Store rooms in SQL Server with EF Core, and prevent overlaps in the database as well
- Cancel a booking
- Return DTOs from the API instead of the domain entities
