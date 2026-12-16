// VulnLab.Api — INTENTIONALLY VULNERABLE lab application.
// Run only on localhost / a private network you own. See SECURITY.md.
// Every planted flaw is marked VULN-00x and mapped in
// docs/seeded-vulnerabilities.md (flaw -> CWE -> expected scanner -> fix).

using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// NOTE (VULN-007): No security-headers middleware is registered.
// No HSTS, X-Content-Type-Options, X-Frame-Options, or CSP. ZAP will flag this.

// VULN-005: Hardcoded credential in source (CWE-798).
// Fix: environment variable / user secrets, and rotate the value.
const string AdminKey = "lab-admin-key-12345";

// --- Lab data: in-memory SQLite with a few fake "residents" -----------------
var connectionString = "Data Source=vulnlab;Mode=Memory;Cache=Shared";
await using var keepAlive = new SqliteConnection(connectionString);
await keepAlive.OpenAsync();
await using (var setup = keepAlive.CreateCommand())
{
    setup.CommandText = """
        CREATE TABLE residents (id INTEGER PRIMARY KEY, name TEXT, unit TEXT);
        INSERT INTO residents VALUES
          (1, 'Ada Alvarez',  '4B'),
          (2, 'Ben Brooks',   '7A'),
          (3, 'Cora Chen',    '2C');
        CREATE TABLE lab_users (username TEXT PRIMARY KEY, password TEXT);
        INSERT INTO lab_users VALUES ('demo', 'password123');
        """;
    await setup.ExecuteNonQueryAsync();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok", lab = "vulnlab" }));

// --- FIXED VULN-001: SQL injection (CWE-89) ---------------------------------
// User input is bound as a parameter, never concatenated into SQL.
// LIKE wildcards in the input are escaped so % and _ match literally.
// Regression check: /api/residents/search?name=' OR '1'='1 returns no rows,
// while ?name=Ada still returns Ada Alvarez.
app.MapGet("/api/residents/search", async (string? name) =>
{
    await using var conn = new SqliteConnection(connectionString);
    await conn.OpenAsync();
    await using var cmd = conn.CreateCommand();
    cmd.CommandText =
        "SELECT id, name, unit FROM residents WHERE name LIKE $name ESCAPE '\\'";
    var escaped = (name ?? "")
        .Replace("\\", "\\\\")
        .Replace("%", "\\%")
        .Replace("_", "\\_");
    cmd.Parameters.AddWithValue("$name", "%" + escaped + "%");
    var results = new List<object>();
    try
    {
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            results.Add(new { id = reader.GetInt32(0), name = reader.GetString(1), unit = reader.GetString(2) });
    }
    catch (Exception ex)
    {
        // VULN-009 also applies here: raw exception detail returned to client.
        return Results.Problem(ex.ToString());
    }
    return Results.Ok(results);
});

// --- VULN-002: Reflected XSS (CWE-79) ---------------------------------------
// User input is written back as HTML without encoding.
// Try: /welcome?name=<script>alert(1)</script>
// Fix: return text/JSON, or HtmlEncoder.Default.Encode(name).
app.MapGet("/welcome", (string? name) =>
{
    var html = $"<html><body><h1>Welcome, {name ?? "guest"}!</h1></body></html>";
    return Results.Content(html, "text/html");
});

// --- VULN-006 + VULN-005: Broken access control on an admin export ----------
// The only "auth" is knowing a static, hardcoded, guessable header value.
// No identity, no authorization, no audit log. (CWE-862 / CWE-287)
// Fix: real authentication + role check, secret from configuration.
app.MapGet("/api/admin/export", (HttpRequest req) =>
{
    if (req.Headers["X-Admin-Key"] != AdminKey)
        return Results.Unauthorized();
    return Results.Ok(new
    {
        export = "all-residents",
        note = "Lab data only. A real export endpoint must require authenticated, authorized identity."
    });
});

// --- VULN-010: Plaintext password comparison (CWE-256) -----------------------
// Lab users are stored with plaintext passwords and compared directly.
// Fix: store a PBKDF2 / Identity password hash and verify against the hash.
app.MapPost("/api/login", async (LoginRequest login) =>
{
    await using var conn = new SqliteConnection(connectionString);
    await conn.OpenAsync();
    await using var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT password FROM lab_users WHERE username = $u";
    cmd.Parameters.AddWithValue("$u", login.Username ?? "");
    var stored = await cmd.ExecuteScalarAsync() as string;
    if (stored is not null && stored == login.Password)
        return Results.Ok(new { message = "logged in (lab only)" });
    return Results.Unauthorized();
});

// --- VULN-009: Verbose errors (CWE-209) --------------------------------------
// The catch-all handler returns the full exception (message + stack) to clients.
// Fix: generic message to the client, full detail in server-side logs only.
app.Use(async (context, next) =>
{
    try { await next(); }
    catch (Exception ex)
    {
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync($"Error: {ex}");
    }
});

app.Run();

record LoginRequest(string? Username, string? Password);
