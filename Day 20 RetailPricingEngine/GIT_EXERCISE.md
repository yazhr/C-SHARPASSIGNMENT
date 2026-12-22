# Git Exercise Evidence

## Remotes

Configure the fork and upstream repositories in the local clone:

```text
origin   = https://github.com/yazhr/C-SHARPASSIGNMENT.git
upstream = https://github.com/yazhr/Retail-Pricing-Engine-Original.git
```

Verified remote configuration:

```text
git remote -v
origin   https://github.com/yazhr/C-SHARPASSIGNMENT.git
upstream https://github.com/yazhr/Retail-Pricing-Engine-Original.git
```

Verified locally:

```text
git fetch upstream
git ls-remote --heads upstream
```

The upstream repository was reachable, but no branches or commits were present when fetched, so it has no `main` branch and no upstream tracking branch yet.

Example commands:

```powershell
git clone <fork-url>
git remote add upstream <original-repository-url>
git remote -v
git fetch upstream
git switch main
git merge upstream/main
git push origin main
```

## Feature branch

Create a short-lived branch for the festive-discount rule:

```powershell
git switch -c feature/festive-discount
# Make the first small, reviewed change.
git add <changed-files>
git commit -m "Add festive discount validation"
# Make the next focused change.
git add <changed-files>
git commit -m "Add festive discount calculation"
git push -u origin feature/festive-discount
```

Open a pull request from `feature/festive-discount` into `main`.

## Stash

```powershell
git stash push -m "unfinished festive validation"
git switch main
git switch feature/festive-discount
git stash pop
```

Verified locally: the stash was created on `feature/festive-discount`, the branch was switched, and the change was restored successfully with `git stash pop`.

## Cherry-pick

```powershell
git cherry-pick <specific-commit-id>
```

This applies one selected commit from another branch without copying the complete branch history.

Verified cherry-pick:

- Source commit: `f57907c Add weekly pricing report changes`
- Source branch: `day20-conflict-a3`
- Target branch: `main`
- Result: `6405850 Add weekly pricing report changes`

## Three-file merge conflict

Create or merge two branches that change the same pricing files. The exercise should use three files, for example:

```text
PriceRules.cs
PricingCatalog.cs
Program.cs
```

Start the merge from the target branch:

```powershell
git switch main
git merge <second-feature-branch>
```

Git will stop if the same lines conflict. Open all three conflicted files and remove the conflict markers:

```text
<<<<<<< HEAD
=======
>>>>>>> <second-feature-branch>
```

Keep the intended behavior from both branches when possible. Do not discard a valid change merely to make the merge complete.

After reviewing each file:

```powershell
git add PriceRules.cs PricingCatalog.cs Program.cs
git diff --check
git commit
git status
```

Use `git merge --abort` to cancel the merge if the conflict cannot be resolved safely.

Verified conflict exercise:

- Branch A: `day20-conflict-a`
- Branch A commit: `ffabd5c Add weekly pricing conflict changes`
- Branch B: `day20-conflict-b`
- Branch B commit: `455d8d1 Add regional pricing conflict changes`
- Conflicted files:
  - `PriceRules.cs`
  - `PricingCatalog.cs`
  - `Program.cs`
- Merge result: `dd8ebd4 Resolve three-file weekly regional merge conflict`
- Final merge into main: `66b3ffd Merge resolved three-file pricing conflict`
- Verified result: build succeeded with 0 warnings and 0 errors; sample price remained `$85.50`.

## Bisect

Use the known-good and known-bad commits to locate the first bad commit:

```powershell
git bisect start
git bisect good 652ac5c
git bisect bad 94b09c8

# At each checked-out commit, run the pricing check.
# Mark it good or bad:
git bisect good
git bisect bad

git bisect reset
```
