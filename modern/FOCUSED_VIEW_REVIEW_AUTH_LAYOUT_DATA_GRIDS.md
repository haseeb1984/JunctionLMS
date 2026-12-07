# Focused View Review — Authentication, Shared Layout and Data Grids

**Branch:** `work/phase-1-discovery`  
**Method:** Static reads of representative high-risk Razor views; not a claim that all 380 views have been individually read. No runtime or exploit testing.

## Files read in this pass

- `SeekerGateway/Views/Account/login.cshtml`
- `SeekerGateway/Views/Account/register.cshtml`
- `SeekerGateway/Views/Account/unauthorized.cshtml`
- `SeekerGateway/Views/Shared/_Layout.cshtml`
- `SeekerGateway/Views/EmailAttachment/Index.cshtml`
- `SeekerGateway/Views/MyDocument/Index.cshtml`
- `SeekerGateway/Views/Assignment/Index.cshtml`
- `SeekerGateway/Views/Student/Index.cshtml`
- `SeekerGateway/Views/Guardian/Index.cshtml`
- `SeekerGateway/Views/User/Index.cshtml`
- `SeekerGateway/Views/Notification/Index.cshtml`
- `SeekerGateway/Views/Setting/Index.cshtml`
- `SeekerGateway/Views/AppSetting/Index.cshtml`
- `SeekerGateway/Views/Invoice/Index.cshtml`
- `SeekerGateway/Views/SalaryPayment/Index.cshtml`

## Confirmed observations

1. **Shared layout raw HTML:** `_Layout.cshtml` renders stored `SchoolName` and `Footer` using `Html.Raw`. The title path strips only literal `<sup>` tags and is not a general HTML sanitizer. If these settings can be modified by an untrusted/less-trusted actor, stored script/markup injection may result. Actual exploitability depends on write permissions and data provenance; not tested.
2. **User-controlled upload path composition:** the layout concatenates the stored Logo value into `~/Uploads/@...`. Ensure the stored value is a server-generated safe filename, not an arbitrary path/URL; verify file validation and authorized upload ownership.
3. **GET sign-out link:** layout signs out via `~/Account/signout`, consistent with a state-changing GET pattern. Modern sign-out should be POST with anti-forgery protection and invalidate the relevant session/tokens.
4. **Login form:** form posts email/password fields without visible anti-forgery token in the view. Verify the controller's validation and CSRF protection; the previously reviewed controller has unsafe legacy password handling, so the login flow must not be ported.
5. **Registration form:** public-looking registration UI accepts name/password/password2 and includes an unchecked terms checkbox without a name/value. This UI alone does not enforce agreement, access policy, tenant provisioning, or server validation. Registration is not appropriate for arbitrary tenant/customer provisioning unless a deliberate invitation/approval flow exists.
6. **DataTables grids:** representative Index views build action-menu HTML by concatenating row identifiers and generate linked cells/images with `mRender`. Treat values inserted into HTML strings as untrusted; prefer DOM/text APIs or context-aware encoding, validate identifiers, and never trust client-side rendering as authorization.
7. **Sensitive data export surface:** the Invoice and SalaryPayment grids expose many financial columns and offer copy/Excel/CSV/PDF/print export controls. Exports need server-side authorization, tenant/record scope, field-level permissions and audit; hiding columns in DataTables is not a security control.
8. **Documents and assignments:** grids expose file URL/name metadata and use conventional action links. The UI does not establish that downloads are private, tenant-scoped, or authorized at time of access. Review every download endpoint and helper separately.
9. **Related-entity navigation:** Student/Guardian/User grids contain linked profile-related columns. A clickable link is not an authorization boundary; each destination endpoint must enforce tenant scope and relationship-based access.
10. **Settings screens:** generic Setting/AppSetting grid visibility and UI are not proof of platform-vs-tenant configuration separation. Generic key/value settings must never hold secrets, and tenant branding/configuration must not leak across tenants.
11. **External assets:** login and registration views reference external CDN assets and legacy UI libraries. For on-prem/offline installations, CSP/privacy requirements, dependency lifecycle and asset pinning need explicit decisions.

## Modern design implications

- Encode untrusted text by default; sanitize only where rich HTML is a deliberate feature with an explicit allowlist.
- Keep credentials out of student/staff/guardian profile DTOs; use framework identity/password hashing, verified recovery and rate limiting.
- Treat all grid IDs, hidden filenames, query parameters and client-side visibility as untrusted.
- Apply tenant/resource/module authorization on the server to list, detail, update, delete, export and download operations.
- Use private storage and authorized file streaming; do not expose private documents through a public static Uploads folder.
- Separate platform settings, tenant branding, tenant feature entitlements and secrets into distinct stores/policies.
- Ensure financial exports have the same authorization and audit policy as the underlying records.

## Remaining boundary

This is a focused representative view pass. It does not close individual review of all 380 Razor views, all JavaScript/vendor assets, every action/view pair, or file-download routes. No build, tests, runtime requests, database activity or code implementation were performed.
