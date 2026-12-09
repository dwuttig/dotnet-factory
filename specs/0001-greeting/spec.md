# 0001 Greeting (reference slice)
Status: done

## Goal
Prove the full path WPF -> view model -> gRPC -> business logic.

## Acceptance criteria
- AC1: Given a name, when the user selects "Greet", then "Hello, <name>!" is shown. Surrounding spaces are trimmed.
- AC2: Given a blank name, then the server answers `InvalidArgument`.
- AC3: Given the server call fails, then an error message is shown and the app stays usable.
