# Plan 0003
## Tasks
- [x] 1. Contract `amount_in_words.proto`: service `AmountInWords` with `ListLanguages` and `Convert` (src/App.Contracts/Protos)
- [x] 2. Logic `AmountInWordsConverter`: languages, parsing, English and German number words (src/App.Server.Application)
- [x] 3. Adapter `AmountInWordsService`, `ArgumentException` -> `InvalidArgument`; register in `Program.cs` (src/App.Server)
- [x] 4. Gateway `IAmountInWordsGateway` + `GrpcAmountInWordsGateway`, `Language` record (src/App.Client.Intents/Gateways)
- [x] 5. Intents `ConvertAmountIntent`, `ListLanguagesIntent` + handlers (src/App.Client.Intents/Amounts)
- [x] 6. `MainViewModel`: languages, selected language, amount, `ConvertCommand`, `LoadLanguagesAsync` (src/App.Client.Core)
- [x] 7. View and composition root (MainWindow.xaml, App.xaml.cs); docs/architecture.md

## Test mapping
| Criterion | Test |
|---|---|
| AC1 | `MainViewModelTests.ConvertAsync_Success_ShowsTextForAmountAndSelectedLanguage`, `AmountInWordsIntentTests.PerformAsync_ConvertEnglish_ReturnsServerText` (real server) |
| AC2 | `AmountInWordsConverterTests.Convert_German_ReturnsWords("1,20")` |
| AC3 | `AmountInWordsConverterTests.Convert_English_ReturnsWords` cases |
| AC4 | `AmountInWordsConverterTests.Convert_German_ReturnsWords` cases |
| AC5 | `AmountInWordsConverterTests` `1.20` cases |
| AC6 | `AmountInWordsConverterTests.Convert_InvalidAmount_Throws` cases, `AmountInWordsServiceTests.Convert_InvalidAmount_ReturnsInvalidArgument`, `Convert_UnknownLanguage_ReturnsInvalidArgument` |
| AC7 | `AmountInWordsServiceTests.ListLanguages_Always_ReturnsEnglishThenGerman`, `MainViewModelTests.LoadLanguagesAsync_Success_ListsLanguagesAndSelectsFirst` |
| AC8 | `MainViewModelTests.ConvertAsync_Failure_ShowsErrorAndStaysUsable`, `LoadLanguagesAsync_Failure_ShowsErrorAndCannotConvert` |
| AC9 | `IntentCatalogTests.Intents_AmountIntentsRegistered_DescribesConvertAmountAndListLanguages`; existing metadata and handler coverage tests |

## Risks
- Languages load once at start; if the server is down then, the user must restart the client to get them.
