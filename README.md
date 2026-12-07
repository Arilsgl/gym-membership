# Gym Membership System (ASP.NET Core MVC + MySQL)

Framework .NET Programming - FTI UNAI - Final Project

Group members: <Name 1 - NIM> / <Name 2 - NIM>

## Features
- Dashboard: total/active/expired members, revenue this month, memberships expiring in 7 days, recent payments
- CRUD (MVC pages): Members, Membership Plans, Trainers, Payments
- Business rules: unique member code, expiry date computed from plan duration,
  a payment extends the membership, plans in use cannot be deleted
- REST API: `GET/POST/PUT/DELETE /api/members` (by member code)

## Database (4 related tables)
MembershipPlans 1-N Members, Trainers 1-N Members (optional), Members 1-N Payments, MembershipPlans 1-N Payments

## Setup
1. Start MySQL
   - Docker / Codespaces: `docker compose -f docker-compose.mysql.yml up -d`
   - Local MySQL: create DB `gym_membership_db` and a user `gymapp` (see the Week 12 module)
2. Store the connection string outside Git (run inside this folder):
   ```
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=127.0.0.1;port=3306;database=gym_membership_db;user=gymapp;password=local_gym_only"
   ```
3. Install the EF tool once: `dotnet tool install --global dotnet-ef --version 8.0.11`
4. Create the migration and the tables:
   ```
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
5. Run: `dotnet run --urls http://0.0.0.0:5000` (Visual Studio: F5). Sample data is seeded in Development.

## Test the API
```
curl -i http://localhost:5000/api/members
curl -i -X POST http://localhost:5000/api/members -H "Content-Type: application/json" \
  -d '{"memberCode":"GYM-9001","fullName":"YOUR REAL NAME","gender":"Male","phone":"081234567890","joinDate":"2026-12-07","planId":1}'
curl -i -X PUT http://localhost:5000/api/members/GYM-9001 -H "Content-Type: application/json" \
  -d '{"memberCode":"GYM-9001","fullName":"YOUR REAL NAME Updated","gender":"Male","phone":"081234567890","planId":2}'
curl -i -X DELETE http://localhost:5000/api/members/GYM-9001
```
Expected: 201, 204, 204, then GET by code returns 404. Duplicate code returns 409.

## Git workflow
`git switch -c feature/<name>` -> commit -> push -> Pull Request -> partner review -> merge. Do not commit secrets.
