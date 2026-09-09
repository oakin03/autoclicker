# First GitHub upload and release

Repository:

```text
https://github.com/oakin03/autoclicker.git
```

## 1. Put your logo in place

Replace:

```text
AutoClicker/Assets/logo.png
```

Use a square PNG, preferably 512x512 or 1024x1024.

## 2. Test locally on Windows

From the repository root:

```powershell
dotnet restore .\AutoClicker\AutoClicker.csproj
dotnet run --project .\AutoClicker\AutoClicker.csproj
```

## 3. Upload the project to GitHub for the first time

Open PowerShell in the repository root and run:

```powershell
git init
git branch -M main
git remote add origin https://github.com/oakin03/autoclicker.git
git add .
git commit -m "Initial AutoClicker release"
git push -u origin main
```

If `origin` already exists, use this instead of `git remote add origin ...`:

```powershell
git remote set-url origin https://github.com/oakin03/autoclicker.git
```

## 4. Create v1.0.0

After the normal push succeeds:

```powershell
git tag v1.0.0
git push origin v1.0.0
```

The tag push starts `.github/workflows/build-release.yml` automatically.

GitHub Actions builds:

- `AutoClicker_windows.exe`
- `AutoClicker_linux.AppImage`
- `AutoClicker_linux.deb`
- `AutoClicker_macos.dmg`

When all three platform jobs succeed, GitHub creates the `v1.0.0` Release automatically and attaches those files.

## 5. Future versions

Commit and push your changes normally, then create a new tag:

```powershell
git add .
git commit -m "Update AutoClicker"
git push

git tag v1.0.1
git push origin v1.0.1
```

Use a new version tag each time. Do not reuse an old release tag.

## Manual build without creating a Release

In GitHub open:

`Actions -> Build and Release AutoClicker -> Run workflow`

A manual run builds platform artifacts for testing, but it does not create a public GitHub Release because no `v*` tag was pushed.
