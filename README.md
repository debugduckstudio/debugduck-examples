# Debug Duck C# & .NET Examples (Companion Repo)

Runnable C# and ASP.NET Core (.NET 9) snippets matching **C# & .NET Complete Visual Mastery (Zero to Architect)** on **Debug Duck** (`@TheDebugDuckDev`).

Watch the full visual playlist on YouTube:
https://www.youtube.com/playlist?list=PLC8sjOub1nOo

## Episodes Included (All 18 Episodes: Modules 1, 2 & 3)
| Episode | Topic | Watch on YouTube | Folder |
| :--- | :--- | :--- | :--- |
| **Ep 01** | OOP in C# Explained Simply (Modern C# 12) | https://youtu.be/mlIwvvNxD4s | [`Ep01_OOP/`](./Ep01_OOP/) |
| **Ep 02** | Stack vs. Heap, Boxing & `Span<T>` | https://youtu.be/ZvlW650BXgM | [`Ep02_StackVsHeap/`](./Ep02_StackVsHeap/) |
| **Ep 03** | Immutability, Records, Value Equality & Null Safety | https://youtu.be/ApW7xNspptk | [`Ep03_RecordsAndNullSafety/`](./Ep03_RecordsAndNullSafety/) |
| **Ep 04** | SOLID Principles in Real C# (Modern C# 12 DI) | https://youtu.be/nGBxt2f3wjQ | [`Ep04_SOLIDPrinciples/`](./Ep04_SOLIDPrinciples/) |
| **Ep 05** | Generics, Constraints, Reification, Variance & `INumber<T>` | https://youtu.be/ihzpzBRWx1c | [`Ep05_Generics/`](./Ep05_Generics/) |
| **Ep 06** | C# Collections Under the Hood (List, Dict, HashSet, Queue, Stack & Concurrent) | https://youtu.be/nVDrxzuNJs4 | [`Ep06_Collections/`](./Ep06_Collections/) |
| **Ep 07** | Delegates, Func, Action, Predicates & Closures (Old vs. Modern C# 12) | https://youtu.be/oZT--0DA4-w | [`Ep07_DelegatesAndClosures/`](./Ep07_DelegatesAndClosures/) |
| **Ep 08** | C# Events vs. Delegates & Memory Leaks | https://youtu.be/fvy_xTj84iw | [`Ep08_EventsAndDelegates/`](./Ep08_EventsAndDelegates/) |
| **Ep 09** | LINQ Under the Hood (Deferred Execution, Multiple Enumeration & `IQueryable`) | https://youtu.be/LJd7aaKAKZE | [`Ep09_LinqUnderTheHood/`](./Ep09_LinqUnderTheHood/) |
| **Ep 10** | `async / await` & `Task` Under the Hood (`.Result` Deadlocks & `ValueTask`) | https://youtu.be/8VqA1aUvJEQ | [`Ep10_AsyncAwaitTask/`](./Ep10_AsyncAwaitTask/) |
| **Ep 11** | C# Threads, Race Conditions, `SemaphoreSlim` & C# 13 `Lock` | https://youtu.be/svxNkiLSI8Y | [`Ep11_ThreadsLockSemaphoreSlim/`](./Ep11_ThreadsLockSemaphoreSlim/) |
| **Ep 12** | .NET Garbage Collection (Gen 0/1/2, LOH) & `IDisposable` | https://youtu.be/u5F0gRA9Pvk | [`Ep12_GcLohDisposable/`](./Ep12_GcLohDisposable/) |
| **Ep 13** | ASP.NET Core Middleware Pipeline, Short-Circuit & .NET 9 Order Traps | https://youtu.be/p8NRRJkrRoA | [`Ep13_Middleware/`](./Ep13_Middleware/) |
| **Ep 14** | ASP.NET Core DI Lifetimes (Transient, Scoped, Singleton) & .NET 9 Keyed Services | https://youtu.be/GUNgytr9mZ0 | [`Ep14_DiLifetimes/`](./Ep14_DiLifetimes/) |
| **Ep 15** | ASP.NET Core Minimal APIs vs. Controllers, `TypedResults` & .NET 9 OpenAPI | https://youtu.be/JB8pH_ggDFA | [`Ep15_MinimalApis/`](./Ep15_MinimalApis/) |
| **Ep 16** | EF Core 9 Under the Hood vs. Dapper (N+1, `AsNoTracking` & `AsSplitQuery`) | https://youtu.be/U0JeISAdL8w | [`Ep16_EfCoreDapper/`](./Ep16_EfCoreDapper/) |
| **Ep 17** | ASP.NET Core Auth, JWT & OAuth 2.0 / OIDC (Claims, Policies & Refresh Rotation) | https://youtu.be/XHHBauHUFg0 | [`Ep17_AuthJwtOidc/`](./Ep17_AuthJwtOidc/) |
| **Ep 18** | Clean Architecture vs. Vertical Slices, .NET 9 Resilience & Testcontainers | https://youtu.be/wknCvpqr730 | [`Ep18_CleanArchResilience/`](./Ep18_CleanArchResilience/) |

## Free Visual Interview Guide PDFs
- **C# & .NET Visual Interview Guide (Now Including Module 3, Ep 13 to 18):** https://thedebugduck.com/products/csharp-interview.html
- **AI Engineer Roadmap 2027 Visual Cheat Sheet (All 7 AI Episodes):** https://thedebugduck.com/products/guide-roadmaps-2027.html

## Run Locally
```bash
dotnet --version   # .NET 8 / 9 / 10
# Open any folder and run or copy the standalone example into a console or webapi app:
dotnet new console -n Demo && cd Demo
```
