# Login tokens

Nobody wants to log in every day, and nobody wants a stolen token to work for a month.

The access token lives for a short time. The refresh token lives longer, but [it works only once](TokenService.cs).

Used tokens [are kept](RefreshToken.cs), so when someone says "that wasn't me", the whole session can be followed.
