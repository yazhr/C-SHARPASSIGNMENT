# Weekly Release Strategy

## GitFlow

GitFlow separates features, releases, and hotfixes into distinct branches. It provides clear isolation, but it adds branch management and merge overhead.

## Trunk-based development

Trunk-Based Development uses short-lived feature branches and merges small, tested changes into main frequently. The main branch remains deployable through automated checks and protected merges.

## Recommendation

Trunk-Based Development is the better fit for a retail pricing engine with weekly releases. It provides faster feedback and reduces stale branches and merge risk.

Protect main, require pull-request checks and tests, and use feature flags or small reversible changes for work that is not ready for release.
