# 💅 Kyutix: manicure & pedicure showcase and booking

A pink, cutesy Blazor Web App (.NET 10, interactive server) where nail artists showcase manicure and pedicure designs and customers book appointments. Styled with **Tailwind CSS**.

## Features

- **Browse freely:** Home, Designs (filter hands/feet, search, sort), Design details, Artists and artist profiles.
- **Booking needs login:** `/book/{id}` requires a *customer* account; anonymous visitors are sent to `/login` and returned afterwards.
- **Customers:** pick a date and time slot, add notes, and manage or cancel bookings at `/my-appointments`.
- **Artists:** `/seller` to confirm, decline or complete requests; `/seller/designs` to add, edit, hide and remove designs with uploaded photos.

## Tech stack

- .NET 10, Blazor Web App with interactive server rendering
- EF Core with **PostgreSQL** (Npgsql); migrations are applied automatically on startup
- **Supabase Storage** for design photos (public bucket)
- Cookie authentication, PBKDF2 password hashing, role-based `[Authorize]`, antiforgery-protected logout
- Tailwind CSS via the Play CDN

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A PostgreSQL database (a local install, Docker, or a free [Supabase](https://supabase.com) project)
- A Supabase project with a **public** storage bucket (default name `design-images`) for photo uploads

### Demo data (Development only)

In Development, demo artists, designs and a demo customer are seeded when the database is empty.

| Role | Email | Password |
|---|---|---|
| Customer | `buyer@kyutix.test` | `Kyutix123!` |
| Nail artist | `mika@kyutix.test` (also `bea@…`, `tala@…`) | `Kyutix123!` |

The seeded designs point at `/images/designs/...`. Those image files are not in the repository (`wwwroot/images/` is gitignored), so demo cards show broken images unless you add the files or upload your own photos as an artist.

## Project structure

```
Components/
  Layout/    Main layout, navbar, footer, reconnect modal
  Pages/     Routable pages (home, designs, artists, booking, seller dashboard, login/register)
  Shared/    Reusable components (design card, design form, status badge)
Data/        AppDbContext and DbSeeder
Migrations/  EF Core migrations
Models/      Entities (users, designs, appointments) and form models
Services/    Auth, designs, bookings, image upload, helpers
wwwroot/     Static assets, app.css and the Tailwind theme (tailwind.config.js)
```


