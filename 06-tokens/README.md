# Login tokens

Nobody wants to type a password every day, and nobody wants a stolen token to work for a month. One token can't solve both, so there are two.

The access token goes with every request and is checked without asking the database. That makes it fast, but it also means it can't be taken back, so it lives only for a short time.

The refresh token lives longer, and that is why it is guarded better. It is stored in the database and works exactly once: every time it is used, [`TokenService`](TokenService.cs) closes it and issues a new one.

Used tokens are not thrown away. [Each one](RefreshToken.cs) remembers when it was closed, from which address and why. When a user says "that wasn't me", the whole session can be followed from one token to the next.
