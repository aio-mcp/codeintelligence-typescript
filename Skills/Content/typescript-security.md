# TypeScript Security & Defensive Programming

Treat all external input as untrusted until validated, and place validation at trust boundaries. TypeScript types are compile-time only and provide no runtime protection for data from outside the program.

## Validate at trust boundaries

Sources needing validation: HTTP request params/body/headers/cookies, query strings, environment variables, file contents, message queue payloads, third-party API responses and `postMessage` data.

Use a schema library or explicit parsing functions rather than casts:

```ts
function parseUser(input: unknown): User {
  if (typeof input !== "object" || input === null) throw new ValidationError("Expected object");
  const record = input as Record<string, unknown>;
  if (typeof record.email !== "string") throw new ValidationError("Invalid email");
  // validate constraints, allowed fields and types
  return { email: record.email };
}
```

Validate allow-lists for enums/status values instead of accepting arbitrary strings. Enforce size limits on bodies, uploads and arrays to prevent resource exhaustion.

## Injection and output encoding

- **SQL/NoSQL**: use parameterised queries or an ORM query builder; never concatenate untrusted values into query strings.
- **HTML/XSS**: escape output in templates or use framework-safe rendering; avoid `innerHTML`/`dangerouslySetInnerHTML` with untrusted input. Sanitise rich HTML with a maintained library and strict configuration.
- **Shell/process**: avoid spawning shells with string concatenation; use `execFile`/`spawn` with argument arrays and allow-listed commands.
- **Path traversal**: resolve user-supplied paths against an allowed root, normalise, and verify the result stays within root before file access.
- **SSRF**: validate and allow-list outbound URLs/hosts, block private/link-local metadata addresses when fetching user-provided URLs.
- **Template/code injection**: never evaluate untrusted strings with `eval`, `new Function` or dynamic imports.

## Prototype pollution and object handling

Merging untrusted objects into configuration or caches can modify `__proto__`, `constructor` or `prototype`. Use safe merge logic, `Object.create(null)`, `Map`, or schema validation that strips unknown keys. Guard against unsafe dynamic property assignment.

## Authentication, authorization and secrets

- Authenticate at a central boundary and authorise every resource access using server-side checks, not client hints.
- Never embed secrets in frontend bundles or commit them; load from environment/secret manager and avoid logging them.
- Use established libraries for sessions, JWT validation, password hashing (bcrypt/argon2/scrypt) and crypto. Do not invent cryptographic schemes or use insecure random (`Math.random`) for tokens; use `crypto.randomUUID`/`getRandomValues`.
- Compare secrets/tokens with constant-time comparison where relevant.

## Error handling and logging

Do not expose stack traces, internal paths, SQL or upstream responses to untrusted callers. Return structured safe errors with correlation ids; log details server-side with redaction of tokens, passwords and personal data. Handle async errors so failures do not crash or bypass security middleware.

## Dependencies and configuration

Use a lockfile, review dependency changes and run the project's audit tooling. Be cautious with packages executing install scripts. Check secure defaults: CORS origins, cookie flags (`HttpOnly`, `Secure`, `SameSite`), security headers, TLS verification (do not disable certificate validation).

## Common mistakes

- `as User` on parsed JSON without validation.
- Concatenating user input into queries, shell commands or file paths.
- Returning raw error objects or stack traces from API handlers.
- Storing tokens in `localStorage` when `HttpOnly` cookies are appropriate.
- Trusting client-provided roles/prices/ids.

## Validation

- Trust boundaries have schema/format validation and negative tests.
- No injection sinks receive unvalidated input; file paths are confined to allowed roots.
- Secrets are not committed, logged or exposed to clients.
- Security-relevant configuration and dependencies are reviewed; audit/type checks pass.
