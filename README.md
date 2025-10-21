 Hotel Room Booking System
A clean, domain-driven implementation of a hotel room booking system in .NET 8, following Clean Architecture principles.

🎯 Features
✅ Create new hotel rooms
✅ Book a room for a specific date range
✅ Prevent overlapping bookings (domain validation)
✅ View all bookings for a room
✅ In-memory persistence (for simplicity)
✅ RESTful API endpoints
✅ Comprehensive domain tests

🧱 Architecture
This project follows Clean Architecture with strict layer separation:
src/
├── HotelBooking.Domain       → Entities, Value Objects, Domain Rules
├── HotelBooking.Application  → Use Cases, DTOs, Interfaces
├── HotelBooking.Infrastructure → In-Memory Repositories
└── HotelBooking.Api          → Web API (Controllers)
tests/
└── HotelBooking.Tests        → Domain & Integration Tests

📦 Domain Rules (Enforced in Domain Layer)
End date must be after start date
No overlapping bookings allowed for the same room
Booking conflicts throw InvalidOperationException

🛠 Built With
C# 12 & .NET 8
Clean Architecture
Domain-Driven Design (DDD)
xUnit for testing
In-Memory Repository (no database)
