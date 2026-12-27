# NET-Tutos — Product Definition

## Purpose
NET-Tutos is a bilingual (Vietnamese / English) learning, coding practice, and technical interview platform dedicated to the **pure .NET 10 / C# 14** ecosystem — from fundamentals and OOP/LINQ to EF Core, ASP.NET Core Web API, Microservices, CLR performance, and DevOps.

## Target Audience
- **University students & freshers** in Vietnam and internationally building practical C# and ASP.NET Core fundamentals.
- **Junior-to-mid backend developers** preparing for `.NET` technical interviews via flashcards, coding challenges, and mock interviews with Atus.
- **Instructors & cohort admins** curating tutorials, question banks, capstone reviews, and observability telemetry.

## Core Product Surfaces
- **Learning & Curriculum**: Interactive Markdown tutorials with inline C# sandboxes, 8-category progression roadmap, 101-topic syllabus metadata, and bilingual Geo-IP defaults (`VN` → `vi`, elsewhere → `en`).
- **Practice & Assessment**: Monaco C# Playground, read-only SQL Playground, Coding Arena (SignalR + ELO), timed exams with verifiable `QuestPDF` + `QRCoder` certificates, and capstone projects.
- **Atus AI Mentor & Interview Prep**: Gemini-backed streaming chat, code review, Big-O diagnostics, xUnit test generation, Leitner flashcards, and live coding mock interviews with Neural TTS.
- **Companion Clients**: Flutter/Dart mobile app ([`KaitoDeus/NET-Tutos-Mobile`](https://github.com/KaitoDeus/NET-Tutos-Mobile), linked at `mobile-flutter/`) and `Atus` VS Code extension (`v0.2.0`).

## Non-Negotiable Constraints
1. **Pure .NET 10 / C# 14 stack** — ASP.NET Core MVC / Razor Views / Bootstrap 5 on Web (no Next.js/React SPA migration).
2. **Design System**: Follows [docs/DESIGN.md](docs/DESIGN.md) — developer-tool restraint (Linear/Raycast/GitHub Primer), neutral Slate/Zinc surfaces, single brand accent (`#512bd4` / `#a78bfa` dark), disciplined `6–8px` radii, WCAG 2.2 contrast, and `prefers-reduced-motion`.
3. **Bilingual Parity & Clean Repo**: Every user-facing feature works in `vi` and `en`; zero secrets or demo credentials in UI/git; agent folders stay gitignored to preserve GitHub C# language stats.
4. **Honest Metrics**: Distinguish seeded interactive DB lessons from broader syllabus roadmap topics.
