# OMNIA Security Testing Checklist

## Penetration Testing & Security Validation

---

## 1. Authentication Security

### Password Security
- [ ] Minimum password length enforced (8+ characters)
- [ ] Password complexity required (uppercase, lowercase, number)
- [ ] Password not stored in plaintext
- [ ] Password not logged or displayed in error messages
- [ ] Rate limiting on failed login attempts
- [ ] Account lockout after repeated failures

### Session Management
- [ ] Session tokens are cryptographically random
- [ ] Session tokens expire appropriately
- [ ] Session invalidated on logout
- [ ] Session stored securely (DPAPI encryption)
- [ ] No session fixation vulnerabilities
- [ ] Refresh token rotation implemented

### OAuth Security
- [ ] OAuth callback URL validated
- [ ] State parameter used to prevent CSRF
- [ ] Tokens not exposed in URLs/logs
- [ ] Proper scope limitations

---

## 2. Input Validation

### SQL Injection Testing
Test these patterns in all input fields:
- [ ] `' OR '1'='1`
- [ ] `'; DROP TABLE users; --`
- [ ] `1; SELECT * FROM users`
- [ ] `" OR ""="`

### XSS (Cross-Site Scripting) Testing
Test these patterns:
- [ ] `<script>alert('XSS')</script>`
- [ ] `<img src=x onerror=alert('XSS')>`
- [ ] `javascript:alert('XSS')`
- [ ] `<svg onload=alert('XSS')>`

### Path Traversal Testing
- [ ] `../../../etc/passwd`
- [ ] `..\..\..\..\windows\system32\config\sam`
- [ ] `....//....//....//etc/passwd`

### Command Injection Testing
- [ ] `; ls -la`
- [ ] `& dir`
- [ ] `| cat /etc/passwd`
- [ ] `$(whoami)`

---

## 3. Data Protection

### Sensitive Data Handling
- [ ] API keys not hardcoded
- [ ] Credentials encrypted at rest
- [ ] Sensitive data not in logs
- [ ] Secure deletion of temp files
- [ ] No sensitive data in error messages

### Network Security
- [ ] HTTPS enforced for API calls
- [ ] Certificate validation enabled
- [ ] No mixed content issues
- [ ] Secure headers configured

### Local Storage Security
- [ ] Session data encrypted with DPAPI
- [ ] Settings file doesn't contain secrets
- [ ] Game paths validated before use
- [ ] No sensitive data in SQLite (if used)

---

## 4. File System Security

### Path Validation
- [ ] User-provided paths sanitized
- [ ] No arbitrary file read
- [ ] No arbitrary file write
- [ ] No arbitrary file delete
- [ ] Symlink attacks prevented

### Game Launch Security
- [ ] Launch commands validated
- [ ] No command injection in game paths
- [ ] Executable paths verified
- [ ] No arbitrary code execution

---

## 5. API Security

### Supabase API
- [ ] API key not exposed in client
- [ ] Row-level security enabled
- [ ] Proper authentication required
- [ ] Rate limiting in place
- [ ] No unauthorized data access

### Request/Response Security
- [ ] No sensitive data in URLs
- [ ] Proper error handling (no stack traces)
- [ ] Request timeout configured
- [ ] Response size limits

---

## 6. Application Security

### Code Security
- [ ] No hardcoded credentials
- [ ] Secure random number generation
- [ ] Proper exception handling
- [ ] No debug code in production
- [ ] Obfuscation considered

### Memory Security
- [ ] Sensitive data cleared from memory
- [ ] No memory dumps with secrets
- [ ] Secure string usage where appropriate

### Update Security
- [ ] Updates verified (signed)
- [ ] Secure update channel (HTTPS)
- [ ] No downgrade attacks
- [ ] Integrity checks on downloads

---

## 7. Third-Party Dependencies

### Dependency Audit
- [ ] All packages up to date
- [ ] No known vulnerabilities (CVEs)
- [ ] Packages from trusted sources
- [ ] License compliance verified

### LibreHardwareMonitor
- [ ] Running with appropriate privileges
- [ ] No privilege escalation risks

---

## 8. Privacy

### Data Collection
- [ ] User consent for telemetry
- [ ] Clear privacy policy
- [ ] Data minimization practiced
- [ ] No PII in analytics

### User Data
- [ ] Account deletion available
- [ ] Data export available
- [ ] Clear data retention policy

---

## Testing Tools Recommended

| Tool | Purpose |
|------|---------|
| OWASP ZAP | Web security scanning |
| Burp Suite | API security testing |
| Fiddler | Network traffic analysis |
| Process Monitor | File/Registry access |
| Dependency Check | Vulnerability scanning |

---

## Vulnerability Severity Ratings

| Severity | Response Time | Examples |
|----------|---------------|----------|
| Critical | Immediate | RCE, Auth bypass |
| High | 24 hours | SQL injection, XSS |
| Medium | 1 week | CSRF, Info disclosure |
| Low | 1 month | Minor issues |

---

## Test Environment

| Item | Value |
|------|-------|
| Test Date | |
| Tester | |
| Build Version | |
| Tools Used | |

## Findings

| # | Severity | Description | Status |
|---|----------|-------------|--------|
| 1 | | | |
| 2 | | | |
| 3 | | | |

## Sign-off

- [ ] All critical/high issues resolved
- [ ] Risk acceptance for remaining issues
- [ ] Security review complete

Reviewed by: __________________ Date: __________
