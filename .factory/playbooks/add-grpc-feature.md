# Add a gRPC feature (inside out)
1. Contract: `.proto` in `src/App.Contracts/Protos`.
2. Logic: class in `App.Server.Application` with unit tests.
3. Adapter: service in `App.Server` (validate, call logic, map errors to status codes); register in `Program.cs`.
4. Integration test through the real pipeline in `App.Server.IntegrationTests`.
5. Client: gateway interface and gRPC implementation, view model, tests with a fake gateway.
6. View: XAML in `App.Client.Wpf`; register in `App.xaml.cs`.

Reference slice: greeting (`specs/0001-greeting`).
