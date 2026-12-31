# Login tokens

Users stay logged in for days without typing a password again, but a stolen token shouldn't stay useful that long.

- **The access token is short-lived.** It is checked without the database, which is fast, but it also can't be taken back.
- **The refresh token works only once.** [Every use](TokenService.cs) closes the old one and creates a new one.

[Closed tokens](RefreshToken.cs) stay in the database with the time, the IP address and the reason, so a suspicious login can be traced.
