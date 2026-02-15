# Push FitForge to GitHub

## 1. Create the repo on GitHub

1. Go to [github.com/new](https://github.com/new).
2. **Repository name:** `FitForge` (or e.g. `FitForge-Fitness`).
3. **Description (optional):** `AI-powered fitness app — workouts, nutrition, BMI & diet plans. ASP.NET Core, .NET 9.`
4. Choose **Public**.
5. **Do not** add a README, .gitignore, or license (we already have them).
6. Click **Create repository**.

## 2. Push from FitForge folder (if FitForge is its own repo)

If you init FitForge as its own Git repo:

```bash
cd /Users/mohammedriyan/Projects/GitTime/projects/FitForge
git init
git add .
git status
git commit -m "Initial commit: FitForge — AI fitness, workouts, nutrition, diet plans"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/FitForge.git
git push -u origin main
```

Replace `YOUR_USERNAME` with your GitHub username.

## 3. Or push as part of GitTime (monorepo)

If you keep everything under the GitTime repo:

```bash
cd /Users/mohammedriyan/Projects/GitTime
git add projects/FitForge/
git add .gitignore
git status
git commit -m "Add FitForge: workouts, nutrition, diet, premium UI"
git push origin master
```

`bin/`, `obj/`, and `*.db` are ignored by `.gitignore`, so they won’t be committed.

## 4. Auth

If GitHub asks for a password, use a **Personal Access Token** (Settings → Developer settings → Personal access tokens) as the password.
