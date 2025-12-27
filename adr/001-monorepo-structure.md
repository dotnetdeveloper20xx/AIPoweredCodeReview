# ADR 001: Monorepo Structure with Clear Project Boundaries

**Date**: 2025-12-27
**Status**: Accepted
**Sprint**: 1

## Context

We need to organize the codebase for an AI-powered code review system that will eventually include:
- ASP.NET Core API
- Azure Durable Functions orchestrator
- Roslyn analysis engine
- AI integration layer (Semantic Kernel + Azure OpenAI)
- SignalR real-time updates
- Blazor WebAssembly dashboard
- Shared contracts and DTOs

### Decision Drivers

1. **Developer Experience**: Easy to navigate, clear separation of concerns
2. **Build Performance**: Fast incremental builds, minimal unnecessary rebuilds
3. **Testing**: Easy to test in isolation, clear test boundaries
4. **Deployment**: Ability to deploy components independently later
5. **Maintainability**: Clear ownership and boundaries as team grows

## Decision

We will use a **monorepo structure** with separate projects organized by architectural layer:

```
/src
  /Api                 # ASP.NET Core Web API (ingestion, webhooks)
  /Orchestrator        # Azure Durable Functions (Sprint 4+)
  /Analysis            # Roslyn analysis engine (Sprint 2+)
  /Ai                  # Semantic Kernel + OpenAI (Sprint 3+)
  /Realtime            # SignalR hub (integrated into Api for now)
  /Dashboard           # Blazor WebAssembly
  /Shared              # Contracts, DTOs, shared models

/tests
  /Unit                # xUnit unit tests
  /Integration         # Integration tests (Sprint 2+)
  /E2E                 # End-to-end tests (Sprint 5+)

/docs                  # Living documentation
/adr                   # Architecture Decision Records
/scripts               # Dev setup, deployment scripts
/infra                 # Infrastructure as Code (Sprint 4+)
```

### Project References

- **Api** → Shared
- **Dashboard** → Shared
- **Orchestrator** → Shared, Analysis, Ai (when added)
- **Analysis** → Shared
- **Ai** → Shared
- **Tests.Unit** → Api, Shared

## Rationale

### Why Monorepo?

1. **Atomic Changes**: Changes to contracts (Shared) and implementations (Api, Dashboard) in single commit
2. **Simplified Dependency Management**: Single NuGet package version across all projects
3. **Better Refactoring**: IDE refactoring works across projects
4. **Easier Onboarding**: Single clone, single build command

### Why Project-per-Layer?

1. **Clear Boundaries**: Each layer has explicit dependencies
2. **Testability**: Can test each layer in isolation
3. **Future Flexibility**: Can extract to microservices if needed
4. **Compilation Performance**: Changed project only rebuilds dependent projects

### Why NOT Monolith?

- Considered single large project but rejected because:
  - Harder to enforce architectural boundaries
  - Slower builds (everything rebuilds on any change)
  - Harder to test in isolation
  - Future migration to microservices more difficult

### Why NOT Polyrepo?

- Considered separate repos but rejected because:
  - Cross-cutting changes require multiple PRs
  - Version skew between contract changes and implementations
  - More complex CI/CD
  - Harder to maintain consistency

## Consequences

### Positive

- ✅ Fast developer onboarding (single clone, single setup script)
- ✅ Atomic commits across API and UI changes
- ✅ Single CI/CD pipeline
- ✅ Easy to enforce architectural rules (project references)
- ✅ Shared tooling configuration (editorconfig, analyzers)

### Negative

- ⚠️ Larger repo size over time (mitigated by Git partial clone)
- ⚠️ More complex .gitignore (multiple projects)
- ⚠️ Risk of tight coupling if boundaries not enforced (mitigated by code reviews + analyzers)

### Neutral

- ℹ️ All teams work in same repo (requires good branch strategy)
- ℹ️ Single NuGet package version (simplifies dependency management but reduces flexibility)

## Compliance

To enforce this decision:

1. **Project References**: Only allow dependencies that follow the architecture
2. **Code Reviews**: Check for violations of project boundaries
3. **CI Validation**: Fail build if circular references detected
4. **Documentation**: Keep docs/02-architecture.md in sync with structure

## Alternatives Considered

### Alternative 1: Single Monolith Project
- **Pros**: Simplest initial setup
- **Cons**: Poor separation of concerns, harder to test, worse build performance
- **Rejected**: Doesn't scale as system grows

### Alternative 2: Polyrepo (Separate Repos per Component)
- **Pros**: Maximum independence, clear ownership
- **Cons**: Complex versioning, harder cross-cutting changes, more overhead
- **Rejected**: Premature optimization for a new system

### Alternative 3: Feature-Based Structure
- **Pros**: Aligns with product features
- **Cons**: Technical layers span multiple features, harder to find code
- **Rejected**: Better for mature systems with stable architecture

## Related Decisions

- ADR 002: Roslyn vs External Tools (Sprint 2)
- ADR 003: Semantic Kernel vs Direct OpenAI SDK (Sprint 3)
- ADR 004: Durable Functions vs Custom Queue (Sprint 4)

## References

- [Monorepo vs Polyrepo](https://en.wikipedia.org/wiki/Monorepo)
- [.NET Solution Structure Best Practices](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)

---

**Review Date**: Sprint 3 (reassess if structure causes friction)
