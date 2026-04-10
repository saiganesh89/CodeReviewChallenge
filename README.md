# Code Review Challenge

## Overview

This project contains **5 C# code snippets**, each with intentional bugs, performance issues, and design problems. Your job is to find them all.

## Instructions

1. Clone this repository
2. Open the solution in your IDE of choice
3. Review each file in `CodeReviewChallenge/Snippets/`
4. Create a file called **ANSWERS.md** in the project root
5. For each snippet, list every issue you find with:
   - **What** the issue is
   - **Why** it is a problem
   - **How** you would fix it

## You MAY use AI tools

You are encouraged to use any AI tool (Copilot, ChatGPT, Claude, etc.) to help you. We are evaluating:

- How well you use AI as an assistant
- Whether you can verify and explain AI-generated answers
- Your ability to catch issues that AI might miss
- Your understanding of the underlying concepts

## Snippets

| # | File | Topic |
|---|------|-------|
| 1 | `Snippet1_ThreadSafety.cs` | Multi-threaded processing, race conditions, concurrency |
| 2 | `Snippet2_EntityFramework.cs` | EF Core queries, N+1 problems, pagination |
| 3 | `Snippet3_StoredProcedure.cs` | ADO.NET, connection management, SQL injection, transactions |
| 4 | `Snippet4_AsyncCaching.cs` | Async/await patterns, deadlocks, thread-safe caching |
| 5 | `Snippet5_LinqAndReporting.cs` | LINQ, null safety, string performance, memory |

## Domain Models

The `Models/Models.cs` file contains all entity classes and the DbContext. **Do not modify this file** — it is provided for reference so the snippets compile.

## Time Limit

You have **60 minutes** to complete the challenge.

## Build

```bash
dotnet build
```

The project targets .NET 8.0.
