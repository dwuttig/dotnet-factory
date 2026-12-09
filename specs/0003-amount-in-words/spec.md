# 0003 Amount in words
Status: approved

## Goal
The user enters a non-negative money amount with up to two decimal places and picks a language.
The server converts the amount to its written form in that language, for example
`1,20` in English becomes `one dollar and twenty cents`.

Flow (as in spec 0002):
```
WPF view -> view model -> intent dispatcher -> intent handler -> gateway ==gRPC==> server
```

## Behaviour
- Languages: English and German. The server owns the list and the client shows it in a selector.
- Currency follows the language: English uses dollar/cent, German uses Euro/Cent.
- Output is lower case, except German nouns (`Euro`, `Cent`).
- English: `<n> dollar(s) and <n> cent(s)`; hyphen only inside numbers 21 to 99 (`twenty-one`).
  No "and" inside the number (`one hundred one`).
- German: numbers written as one word (`einhunderteinundzwanzig`); `ein Euro`, `zwei Euro`,
  `ein Cent`, `zwei Cent`.
- Zero cents are left out: `1,00` becomes `one dollar`. A zero main unit stays: `0,20` becomes
  `zero dollars and twenty cents`; `0,00` becomes `zero dollars`.
- Valid input: digits, optionally a `,` or `.` decimal separator and one or two decimal digits.
  No sign, no thousands separators. Range 0 to 999 999 999,99. Surrounding white space is trimmed.
- The server parses and validates the text (trust boundary). Invalid input or an unknown language
  answers `InvalidArgument`; the client shows the message and stays usable.
- Conversion runs when the user selects "Convert", not on every keystroke.

## Out of scope
- Other languages or currencies, a currency selector independent of the language.
- Negative amounts, more than two decimal places, thousands separators.
- Localising the UI itself (labels stay English).
- New NuGet packages: number-to-words is written in `App.Server.Application`.

## Acceptance criteria
- AC1: Given English and `1,20`, when the user selects "Convert", then `one dollar and twenty cents` is shown.
- AC2: Given German and `1,20`, then `ein Euro und zwanzig Cent` is shown.
- AC3: Given English, then `0,01` -> `zero dollars and one cent`, `2,00` -> `two dollars`,
  `21,05` -> `twenty-one dollars and five cents`,
  `1234567,89` -> `one million two hundred thirty-four thousand five hundred sixty-seven dollars and eighty-nine cents`.
- AC4: Given German, then `0,01` -> `null Euro und ein Cent`, `2,00` -> `zwei Euro`,
  `21,05` -> `einundzwanzig Euro und fünf Cent`,
  `1234567,89` -> `eine Million zweihundertvierunddreißigtausendfünfhundertsiebenundsechzig Euro und neunundachtzig Cent`.
- AC5: Given `1.20` instead of `1,20`, then the result equals AC1/AC2.
- AC6: Given `999999999,99`, then it converts; given `1000000000`, `-1`, `1,234`, `1.000,00`, `abc`
  or blank, then the server answers `InvalidArgument`.
- AC7: Given the app starts, then the language selector lists exactly the server's languages
  (English, German) and English is preselected.
- AC8: Given the server call fails, then an error message is shown and the app stays usable.
- AC9: Given the intent catalog, then it lists `ConvertAmount` (required `Amount` text, required
  `Language`) and `ListLanguages`, with titles and descriptions.

## Contract changes
New service in `src/App.Contracts/Protos` (additive, nothing existing changes):
- `ListLanguages() -> { languages: [ { code, display_name } ] }`
- `ConvertAmount({ amount: string, language_code: string }) -> { text: string }`

## Open questions
1. **Currency.** a) Tied to the language: English dollar, German Euro (recommended, matches your
   example). b) Euro for both. c) Separate currency selector.
2. **Hyphen in your example** (`one-dollar and twenty cents`). a) Typo: write `one dollar and
   twenty cents`, hyphens only in 21 to 99 (recommended, standard English). b) Hyphen between number
   and currency word on purpose.
3. **Zero parts.** a) Drop zero cents, keep zero dollars, as above (recommended). b) Always both
   parts (`one dollar and zero cents`). c) Drop either zero part (`0,20` -> `twenty cents`).
4. **Is 0,00 allowed?** "Positive" could exclude zero. a) Allow 0 (recommended). b) Reject 0.
5. **Maximum.** a) 999 999 999,99 (recommended; avoids billion vs. Milliarde). b) Higher, say what.
6. **Decimal input.** a) Accept `,` and `.` in both languages, 0 to 2 decimals, so `1` and `1,2`
   are fine (recommended). b) Exactly two decimals required. c) Separator depends on the language.
7. **Language list.** a) From the server via `ListLanguages` (recommended: the server knows what it
   can convert). b) Hard-coded in the client (one RPC less, can drift).

## Decisions
- 2026-12-09: Daniel approved the spec with all recommended answers ("all recommended", project thread, 19:43 UTC):
  1. Currency follows the language: English dollar/cent, German Euro/Cent.
  2. `one dollar and twenty cents`; hyphens only inside 21 to 99.
  3. Zero cents are dropped, a zero main unit is kept.
  4. `0,00` is allowed.
  5. Maximum 999 999 999,99.
  6. `,` and `.` accepted in both languages, 0 to 2 decimals, no thousands separators; the server validates.
  7. The language list comes from the server through `ListLanguages`.
- 2026-12-09: Daniel decided to trim white space around the amount ("trim inputs", project thread, 19:57 UTC).
