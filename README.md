# EDUQuest

A small e-learning platform: an ASP.NET Core 8 API (`EDUQuest.API`) with a Blazor WebAssembly
front end (`EDUQuest.UI`), sharing DTOs, services and the EF Core model through
`EDUQuest.Application`, `EDUQuest.Domain` and `EDUQuest.Infrastructure`.

## Running it

1. Create the database (SQL Server, connection string `DefaultConnection` in
   `EDUQuest.API/appsettings.json`):

   ```
   dotnet ef database update --project EDUQuest.Infrastructure --startup-project EDUQuest.API
   ```

2. Set the JWT signing key. It is **not** stored in `appsettings.json` any more:

   ```
   cd EDUQuest.API
   dotnet user-secrets set "Jwt:Secret" "<at least 32 characters>"
   ```

   or set the environment variable `Jwt__Secret` (double underscore) on the server.

   The API refuses to start when the key is missing, so a deployment cannot quietly
   fall back to a weak or empty key.

3. Start the API, then the UI:

   ```
   dotnet run --project EDUQuest.API
   dotnet run --project EDUQuest.UI
   ```

   The UI talks to the API address in `EDUQuest.UI/wwwroot/appsettings.json` (`IP`).

### Running without SQL Server

`Database:Provider` can be set to `Sqlite` for a quick local run or a test pass; the schema is
then created from the model. SQL Server stays the real provider and the migrations target it.

```
Database__Provider=Sqlite ConnectionStrings__DefaultConnection="Data Source=eduquest.db" dotnet run --project EDUQuest.API
```

## Uploaded files

Course files and course/profile images are stored in `EDUQuest.API/uploads/`, **outside**
`wwwroot`, and are only reachable through the API:

- `GET /api/materials/download/{id}` - enrolled students, the course instructor, admins
- `GET /api/courses/{id}/image` and `GET /api/users/{id}/profile-image` - public pictures

Uploads are limited to 200 MB and to a whitelist of file extensions. Files uploaded before this
change still sit in `wwwroot/uploads` and are still served by the same actions.

## Security notes

- **Rotate the JWT signing key.** The previous key was committed in `appsettings.json`, so it is
  in the git history and has to be treated as public. Generate a new one and set it through
  user-secrets or the environment.
- **The old uploaded media is in the git history.** Roughly 400 MB of videos and PDFs were
  committed under `wwwroot/uploads` and stay in the history even though new uploads are ignored
  by git. To remove them from history (this rewrites every commit and needs a force-push):

  ```
  git filter-repo --path EDUQuest.API/wwwroot/uploads --invert-paths
  # or: java -jar bfg.jar --delete-folders uploads
  ```

  Both rewrite commit hashes, so anybody else with a clone has to re-clone.
- **Payments are not connected to a provider yet.** Enrolling creates an unpaid enrollment, and
  `POST /api/enrollments/{courseId}/pay` marks it paid without charging anything. A real
  integration has to charge and verify the result before that flag is set.
