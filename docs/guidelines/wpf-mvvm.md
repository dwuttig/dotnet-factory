# WPF / MVVM
- No logic in code-behind.
- View models derive from `BindableBase` and live in `App.Client.Core`.
- Do not use `ConfigureAwait(false)` in view models.
- Async commands disable themselves while running and surface errors in the view model.
- View models never call gateways; they perform intents through `IIntentDispatcher`.
