# Transport and Hostel Controller Review

Date: 2026-10-25. Static review only; no runtime tests.

Files reviewed:
- `SeekerGateway/Controllers/Transport/TransportRouteController.cs` (blob `c43eba84fc9377575175c1fb6fcf818d384720b4`)
- `SeekerGateway/Controllers/Transport/TransportVehicleController.cs` (blob `eff5b0903cda07a79f849598142c938da5fce386`)
- `SeekerGateway/Controllers/Hostel/HostelController.cs` (blob `3ef3a274e6f18c5305b59e0134759dbb1782e67a`)
- `SeekerGateway/Controllers/Hostel/HostelMemberController.cs` (blob `195c9fde5d8bf68a918ecb05e3f2e5d27880dd16`)

## Inventory
TransportRoute: 12 public action signatures, including TransportMemberGetGrid. TransportVehicle: 11. Hostel: 12, including HostelRoomGetGrid. HostelMember: 11. Total: 46 signatures.

All inherit `BaseController`. No conventional tenant-key token appears in these controller files. This is not proof of a runtime bypass, but these actions do not visibly scope queries by tenant.

## Confirmed source patterns
- Standard MVC CRUD actions and local EF context.
- Entity models are bound directly on POST; edit paths use `EntityState.Modified`.
- Three POST paths per controller use `ValidateInput(false)` alongside anti-forgery.
- Grid methods materialize results with `ToArray()`.
- Exceptions are returned to the caller as text in catch blocks.
- Related child-grid actions need independent route/member or hostel/room authorization.

## Domain requirements for the rebuild
- Transport route/vehicle/member data must be tenant-scoped; validate route, vehicle, driver and member relationships.
- Confirm with owner whether stops/pickup points, capacity, maintenance/permit expiry, transport billing and route schedules are in scope. Do not invent these requirements.
- Hostel master/member data does not prove a complete room allocation lifecycle. Define room/bed capacity, allocation dates, check-in/out, transfer/cancellation, occupancy conflict prevention and audit only according to agreed product rules.
- Protect driver/student contact and identity details in grids; use minimum-purpose DTOs and pagination.
- Use DTO allowlists, server-derived tenant/audit fields, transactions for capacity/occupancy, safe error responses and immutable audit events.
- Enforce module entitlements on APIs, child grids, exports and background jobs—not only menus.

## Tests required
Cross-tenant access, invalid cross-tenant references, disabled module direct requests, over-posting, unauthorized personal-data access, concurrent capacity/occupancy updates, invalid/missing IDs and safe error responses.

## Status
Source patterns/signatures inventoried. Full route/inherited-auth trace, owner decisions and runtime tests remain open. No action marked closed.
