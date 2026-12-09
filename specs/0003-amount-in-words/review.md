# Review 0003 Amount in words
Reviewed: `git diff main...HEAD` (commits 9833f8d, 02d5f29, 2990dcc on `feature/0003-amount-in-words`) against `spec.md`
and `docs/guidelines/`. I did not rely on the author's summary or on the `plan.md` claims.

Verdict: **1 blocking finding**, 7 optional findings.

## What I checked
- `pwsh build/verify.ps1`: `GATE PASSED`. That covers build with 0 warnings and 0 errors, and all tests: Server.Application 41,
  Architecture 6, Client.Core 7, Client.Intents 15, Server.IntegrationTests 11. `git status` was clean afterwards.
- Number words probe: a throw-away console app in the session scratchpad, outside the repo, called `AmountInWordsConverter.Convert`
  for both languages. I changed no repo files. Results:

| Amount | English | German |
|---|---|---|
| 1 | one dollar | ein Euro |
| 11 / 16 / 17 | eleven / sixteen / seventeen dollars | elf / sechzehn / siebzehn Euro |
| 20 / 30 / 70 | twenty / thirty / seventy dollars | zwanzig / dreißig / siebzig Euro |
| 100 | one hundred dollars | einhundert Euro |
| 101 | one hundred one dollars | einhunderteins Euro |
| 110 | one hundred ten dollars | einhundertzehn Euro |
| 1001 | one thousand one dollars | eintausendeins Euro |
| 100000 | one hundred thousand dollars | einhunderttausend Euro |
| 1000001 | one million one dollars | eine Million eins Euro |
| 2000001 | two million one dollars | zwei Millionen eins Euro |
| 1001000 | one million one thousand dollars | eine Million eintausend Euro |
| 21000000 | twenty-one million dollars | einundzwanzig Millionen Euro |
| 101000000 | one hundred one million dollars | **einhundertein Millionen Euro** (see O1) |
| 1,01 | one dollar and one cent | ein Euro und ein Cent |
| 0,1 | zero dollars and ten cents | null Euro und zehn Cent |
| `007` | seven dollars | sieben Euro |
| `" 1"`, `"1 "`, `"0000000001"` | InvalidArgument | InvalidArgument |

  Every English result is correct and follows the spec: no "and" inside the number, hyphens only in 21 to 99.
  Every German result is correct except the "-ein Millionen" family (O1). `einhunderteins Euro` and `eine Million eins Euro`
  are accepted German: Duden allows an uninflected final "eins" before a noun.

## Acceptance criteria to tests
| AC | Test(s) | Would fail without the change? |
|---|---|---|
| AC1 | `AmountIntentTests.PerformAsync_ConvertEnglish_ReturnsServerText` (real server), `AmountInWordsConverterTests.Convert_English_ReturnsWords("1,20")`, `MainViewModelTests.ConvertAsync_Success_ShowsTextForAmountAndSelectedLanguage` | Yes |
| AC2 | `Convert_German_ReturnsWords("1,20")`, `AmountInWordsServiceTests.Convert_GermanAmount_ReturnsWords` | Yes |
| AC3 | `Convert_English_ReturnsWords` cases `0,01`, `2,00`, `21,05`, `1234567,89` | Yes |
| AC4 | `Convert_German_ReturnsWords` cases `0,01`, `2,00`, `21,05`, `1234567,89` | Yes |
| AC5 | `1.20` cases in both converter tests | Yes |
| AC6 | `Convert_English_ReturnsWords("999999999,99")`, `Convert_InvalidAmount_Throws` (all six inputs from the AC and more), `AmountInWordsServiceTests.Convert_InvalidAmount_ReturnsInvalidArgument`, `Convert_UnknownLanguage_ReturnsInvalidArgument` | Yes. At the gRPC level only `1000000000` and `fr` are tested. The mapping is generic, so that is enough |
| AC7 | `AmountInWordsServiceTests.ListLanguages_Always_ReturnsEnglishThenGerman`, `AmountIntentTests.PerformAsync_ListLanguages_ReturnsServerLanguages`, `MainViewModelTests.LoadLanguagesAsync_Success_ListsLanguagesAndSelectsFirst` | Yes. No test covers the call of `LoadLanguagesAsync` from `App.xaml.cs`, because the Wpf project has no tests |
| AC8 | `MainViewModelTests.ConvertAsync_Failure_ShowsErrorAndStaysUsable`, `LoadLanguagesAsync_Failure_ShowsErrorAndCannotConvert` | Yes. But the second test locks in the behaviour in B1 |
| AC9 | `IntentCatalogTests.Intents_AmountIntentsRegistered_DescribesConvertAmountAndListLanguages`, plus the existing `IntentMetadataTests.For_EveryIntentInApp_HasCompleteMetadata` and `IntentHandlerCoverageTests` | Yes |

## Findings

### B1 **blocking**: a failed language load disables "Convert" until the client is restarted
- Files: `src/App.Client.Core/MainViewModel.cs:24` (`CanExecute` requires `SelectedLanguage is not null`), `src/App.Client.Core/MainViewModel.cs:103-119`
  (`LoadLanguagesAsync` runs only once), `src/App.Client.Wpf/App.xaml.cs:21` (the only call site), and
  `tests/App.Client.Core.Tests/MainViewModelTests.cs:61-73` (asserts `CanExecute() == false` after a failure).
- Problem: AC8 says "the server call fails, then an error message is shown and the app stays usable". If `ListLanguages`
  fails, `Languages` stays empty and `SelectedLanguage` stays null. Nothing loads the languages again, so `ConvertCommand` stays
  disabled for the rest of the session. The whole feature of this slice is then unusable. `plan.md` lists this as a risk,
  but the spec does not accept it, and the human has not accepted it.
- Failure scenario: the developer starts the client and the server together (`AGENTS.md` commands), and the client wins the race.
  The user may also start the client while the server is restarting. The amount area shows a connection error, and "Convert"
  stays grey even after the server is up. The only way out is to restart the client.
- Fix (pick one):
  a) When `Languages` is empty, let `ConvertCommand` run `LoadLanguagesAsync` first: `CanExecute` becomes `!IsBusy`, and
     `ConvertAsync` loads, then converts if a language is selected. Change the failure test so it asserts that a later attempt recovers.
  b) Add a small "Reload languages" action.
  c) The human records in `spec.md` Decisions that this limitation is accepted.
  Recommendation: (a). It is a few lines, and it adds no new UI.

### O1 **optional**: German "-ein Millionen" is wrong for 101, 201, ..., 901 million
- File: `src/App.Server.Application/AmountInWordsConverter.cs:124` with `:141-145`.
- `GermanBelowThousand(millions, final: false)` turns a final 1 into "ein", so `101000000` gives `einhundertein Millionen Euro`.
  "Million" is feminine, so the correct form is `einhunderteine Millionen` (or `hundertundeine Million`). The same applies to
  201, 301, ..., 901 million. Amounts such as 21 million are correct (`einundzwanzig Millionen`), because the "ein" there is
  part of the "-und-" form.
- Failure scenario: `101000000,00` with German shows a grammatically wrong text. Rare, but in the allowed range. No test covers it.
- Suggestion: for the millions group, end a remainder of 1 with "eine". Add the test case `101000000` -> `einhunderteine Millionen Euro`.

### O2 **optional**: no tests for several German branches
- File: `tests/App.Server.Application.Tests/AmountInWordsConverterTests.cs:24-37`.
- There is no test for a million followed by a small remainder (`1000001`, `2000001`, `1001000`), for `100000`, or for `110`.
  `1001` is covered only indirectly by `21001`. The `final` parameter and the space after "Million(en)" are exactly where a
  regression would go unnoticed. All of these work today (see the probe table).
- Suggestion: add `1001`, `100000`, `1000001`, `2000001` and `1001000` to `Convert_German_ReturnsWords`, and `1001` and `1000001` to the English cases.

### O3 **optional**: the RPC is named `Convert`, but the spec contract says `ConvertAmount`
- File: `src/App.Contracts/Protos/amount_in_words.proto:8`, compared with `specs/0003-amount-in-words/spec.md` "Contract changes".
- The messages are named `ConvertAmountRequest` and `ConvertAmountReply`, but the RPC is `Convert`. Renaming an RPC is a breaking contract change
  once a client ships. Today it costs one line.
- Failure scenario: another client, written against the spec, calls `/app.v1.AmountInWords/ConvertAmount` and gets `Unimplemented`.
- Suggestion: rename the RPC to `ConvertAmount` now, or record the different name in the spec.

### O4 **optional**: the user sees `(Parameter 'amount')` in the error text
- Files: `src/App.Server.Application/AmountInWordsConverter.cs:16-17,29`, `src/App.Server/AmountInWordsService.cs:25`.
- `ArgumentException.Message` adds the parameter name, so the status detail, and therefore the UI, shows
  `Error: Amount must be a number from 0 to 999999999.99 with at most two decimals. (Parameter 'amount')`. This leaks an internal parameter name.
  `AmountIntentTests` uses `Does.StartWith`, so the test does not see the suffix.
- Suggestion: throw a dedicated exception from the converter, or create the `RpcException` without the param name. Then assert the exact message in one test.

### O5 **optional**: leading or trailing whitespace is rejected
- File: `src/App.Server.Application/AmountInWordsConverter.cs:13,33`.
- `"1 "` and `" 1"` answer `InvalidArgument`. The spec allows only digits and a separator, so this is correct. But a trailing space
  from copy and paste gives an error that the user cannot see in the text box. Trimming at the server is not prohibited by the spec.
- Suggestion: decide with the human. Either trim before matching and add a test, or leave it as it is and note it in the spec.

### O6 **optional**: unexpected exceptions from the fire-and-forget language load are lost without a message
- Files: `src/App.Client.Wpf/App.xaml.cs:21` (`_ = viewModel.LoadLanguagesAsync();`), `src/App.Client.Core/MainViewModel.cs:111`.
- Only `IntentFailedException` is caught. If any other exception occurs (for example the dispatcher's `InvalidOperationException` for an unregistered
  handler), the task holds it unobserved. The user sees an empty language list with no message, and nothing is logged.
  `IntentHandlerCoverageTests` reduces this risk but does not remove it: the hand-written `IntentHandlers` list is still not covered.
- Suggestion: fix this together with B1, or log faulted tasks in the composition root.

### O7 **optional**: `plan.md` names do not match the code
- File: `specs/0003-amount-in-words/plan.md`, task 4 and the AC1 row.
- The plan says `Language` record in `Gateways`. The code has `LanguageOption` in `App.Client.Intents.Amounts`. The plan also says
  `AmountInWordsIntentTests`, but the file is `AmountIntentTests`. The plan is traceability documentation for the next agent.
- Suggestion: update the two names.

## Correctness notes (no finding)
- Parsing: `[0-9]` (not `\d`) rejects non-ASCII digits, and `\z` rejects a trailing newline. Both have tests. At most 9 integer digits keeps
  `int.Parse` in range. One decimal is padded (`0,2` -> 20 cents). A `null` amount is handled. The pattern has no nested
  quantifiers, so there is no backtracking risk.
- Errors: `ArgumentException` maps to `InvalidArgument` in the thin adapter (gRPC guideline). The gateway maps every `RpcException` to `GatewayException`,
  the same way as the greeting slice. The dispatcher maps that to `IntentFailedException`, and the view model shows it.
- Cancellation and deadlines: both gateway calls set a 10 second deadline and pass the token on. The view model passes no token, as before.
- UI thread: there is no `ConfigureAwait(false)`, `.Result` or `.Wait()`. `LoadLanguagesAsync` starts from `CreateShell` on the UI thread and resumes there.
  Greet and Convert share `IsBusy`, so they cannot overlap.
- Layering: `App.Server.Application` references nothing new. `App.Server` uses Contracts and Application. The intents, handlers and gateway are in
  `App.Client.Intents` and reference Contracts only. `MainViewModel` uses `Amounts.LanguageOption` and intents only, never a type from `Gateways`.
  The architecture tests, including `IntentLayerTests`, pass.
- Contract: one new `.proto` file, additive. No existing field or message changed.
- Gate: `build/`, `Directory.Build.props`, `Directory.Packages.props` and the `.csproj` files are unchanged. No package was added.
  No test was deleted or weakened. There is no `#pragma`, `SuppressMessage` or `NoWarn` in the diff.

## Fix round 1
- B1 fixed: "Convert" stays enabled and loads the languages first when the list is empty (`ConvertAsync_LanguagesNotLoaded_LoadsThemAndConverts`). Earlier catch: the plan risk contradicted AC8; lesson L-0004 proposes a planner rule.
- O1 fixed: `einhunderteine Millionen`; O2 cases added to `AmountInWordsConverterTests`.
- O3 fixed: RPC renamed to `ConvertAmount`.
- O4 fixed: error messages carry no `(Parameter '...')` suffix.
- O7 fixed: plan names match the code.
- O5 not changed: the spec rejects surrounding spaces; left for the human.
- O6 not changed: unexpected exceptions behave like the existing Greet command.

## Learn step (after merging main with lessons L-0001 to L-0003)
- L-0001: no doc in this branch claims a rule is enforced; `docs/architecture.md` only lists the slices.
- L-0002: the spec decision now names where Daniel stated it.
- L-0003: no process decision was made in this feature.
- Gate failures: one failure (`ClientCore_UsesNoGatewayType`, `LanguageOption` in the gateway namespace), fixed in one round; no lesson needed.
- B1: lesson L-0004 proposed (prose, needs the human).
