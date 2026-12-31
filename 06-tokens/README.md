# Login tokens

People shouldn't have to log in every day, but a stolen token shouldn't work for long.

The access token is short-lived and is not checked in the database. The refresh token is, and it works only once: [`TokenService`](TokenService.cs) gives a new one and closes the old one.

[The old one](RefreshToken.cs) stays in the database, with the time, the IP address and the reason. If someone says "that wasn't me", I can follow the whole session.
