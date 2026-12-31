# netstandard13-short-testable-r3

Small repro repo for TDL-415 (`cs_all_defs_uses` on a .NET Standard 1.x library).

- `src/Ledger.Core` targets `netstandard1.3` (no `Thread` type available there).
- `tests/Ledger.Core.Tests` is an xUnit project on `net8.0` that references it.
