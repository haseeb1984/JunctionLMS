# Security and Dependencies — Initial Findings

## Important handling note
Do not copy secrets into this document or commit history. A privileged database credential was found in the tracked `SeekerGateway/Web.config`; its value is intentionally omitted.

## Findings
### Critical / urgent: committed database credential
- Evidence: `SeekerGateway/Web.config` contains a SQL Server connection string using a privileged SQL login and an inline password.
- Risk: source readers or repository history readers may obtain database access; a highly privileged login increases impact.
- Actions: rotate/revoke the exposed credential immediately; review SQL/server access logs; identify whether the credential was used elsewhere; remove the secret from current configuration and repository history using a coordinated process; move secrets to deployment-managed configuration or a secret store; use least-privilege SQL permissions. History rewriting does not replace rotation.
- Status: source-confirmed; whether the credential is still active or production-connected is unknown.

### High: detailed errors enabled
- Evidence: `customErrors mode="Off"` in `SeekerGateway/Web.config`.
- Risk: unhandled exceptions may expose stack traces, paths, configuration details or other internals.
- Actions: use safe production error handling and log detailed errors server-side with access controls.

### High: debug compilation enabled
- Evidence: `compilation debug="true"` in `SeekerGateway/Web.config`.
- Risk: performance and information exposure; indicates development-style config may be tracked as default.
- Actions: disable debug in production and separate environment configuration.

### High: legacy framework and dependencies
- Evidence: target framework 4.5.1; binding redirects include older MVC/OWIN/Newtonsoft versions.
- Risk: unsupported platform components and known-vulnerability exposure may exist.
- Actions: produce a full package/dependency inventory, check advisories, confirm runtime/hosting constraints, and plan staged modernization. Do not update packages blindly in the legacy application.

### Licensing/branding constraint
- Evidence: root `License.txt` includes jApCode-specific additional terms requiring visible attribution on each UI screen and limiting resale/multiple-client use.
- Risk: removing branding or distributing a derivative product without permission may breach the license.
- Actions: obtain and review the exact purchase terms and any written permission before white-label changes or redistribution.

## Dependency versions observed in `SeekerGateway/packages.config`
This is an initial inventory, not a complete vulnerability assessment:
- ASP.NET MVC 5.2.3; ASP.NET Web API 5.0.0
- Entity Framework 6.2.0
- ASP.NET Identity Core/EntityFramework/OWIN 1.0.0
- Microsoft OWIN packages 3.0.1
- Newtonsoft.Json 6.0.4
- jQuery 1.10.2; jQuery Validation 1.11.1
- Bootstrap 3.0.0
- Unity 5.2.0 and Unity.Mvc5 1.3.0
- Modernizr 2.6.2; WebGrease 1.5.2; Antlr 3.4.1.9004

Several of these versions are old enough to warrant an advisory and compatibility review. No current CVE/advisory check has yet been performed, so do not interpret this list as a confirmed list of exploitable vulnerabilities.

## Additional audit items (not yet verified)
- Authentication and password storage configuration
- CSRF protection on state-changing actions
- Output encoding, XSS and SQL injection paths
- Object-level authorization / IDOR and role bypass
- File upload type/size/path validation and download authorization
- Sensitive-data logging and PII exposure
- Session cookie flags, HTTPS enforcement and security headers
- Email credential handling and SMTP/TLS configuration
- Dependency CVEs and transitive packages
- Backup encryption, restore tests and database least privilege
- Authorization checks on controller actions, not only menu visibility

## Dependency inventory procedure
Inspect all `packages.config`, project files, assembly references, frontend package/vendor files, and build/deployment scripts. Record package name, version, direct/transitive status where known, usage, advisory status, and upgrade/replace strategy. Advisory status remains unverified until checked against current trusted sources.

## Immediate containment checklist
- [ ] Rotate exposed SQL credential and verify applications have moved to the new secret.
- [ ] Confirm whether repository history was shared or cloned; coordinate history cleanup if needed.
- [ ] Configure production-safe errors and disable debug mode in deployment configuration.
- [ ] Restrict SQL permissions to the minimum required.
- [ ] Confirm HTTPS and safe cookie/session settings.
- [ ] Preserve logs needed for incident review without exposing secrets.
