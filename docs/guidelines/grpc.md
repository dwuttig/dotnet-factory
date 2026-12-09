# gRPC
- Never reuse or renumber fields; mark removed ones `reserved`.
- Services stay thin. Map expected failures to specific status codes.
- Clients set a deadline on every call.
