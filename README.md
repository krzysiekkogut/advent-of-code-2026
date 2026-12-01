# Advent of Code 2026

Rozwiązania w C# dla .NET 10. Klasy kolejnych dni trafiają do `src/AdventOfCode2026/DayXX`, a ich testy xUnit do `tests/AdventOfCode2026.Tests/DayXX`.

Uruchom testy z katalogu repozytorium:

```powershell
dotnet test
```

Dla konkretnego dnia użyj np. `dotnet test --filter FullyQualifiedName~Day01Tests`.

W testach dnia 1 zastąp przykładowe wartości w `InlineData` ścieżką do pliku wejściowego i oczekiwanym wynikiem, a następnie usuń `Skip`. Ścieżki względne są rozwiązywane względem katalogu wyjściowego testów. Domyślny plik Day01/Day01.in jest kopiowany tam podczas kompilacji.
