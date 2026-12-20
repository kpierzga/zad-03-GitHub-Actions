## Continuous Integration

- **Projekt:** `MyApp` (`MyApp/MyApp.csproj`) oraz projekt testowy `MyApp.Tests` (`tests/MyApp.Tests/MyApp.Tests.csproj`)
- **Wersja .NET:** `9.0.x`
- **Zdarzenia uruchamiające (triggery):** `workflow_dispatch`, `push` do `main`, `pull_request` do `main` (z mechanizmem `concurrency` anulującym przestarzałe uruchomienia)
- **Lista kontroli (joby):**
  - `format` (równolegle z `build`): `dotnet format --verify-no-changes`
  - `build`: `dotnet restore`, `dotnet build` (`Release`), `dotnet run`
  - `test` (`needs: build`): `dotnet test` dla `tests/MyApp.Tests/MyApp.Tests.csproj` z zapisem raportu TRX do `./TestResults`
- **Artefakt i retencja:** `test-results` (katalog `./TestResults`, wysyłany zawsze dzięki `if: always()` — także po błędzie testów), retencja **7 dni**
- **Odczyt logów i wyników:** zakładka **Actions** w repozytorium GitHub → wybrane uruchomienie workflow → logi jobów (`format`, `build`, `test`) oraz sekcja **Artifacts** na dole podsumowania uruchomienia
