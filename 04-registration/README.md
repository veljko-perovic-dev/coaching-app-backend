# Registration

The account goes to one database, and the profile to another. One transaction can't cover both.

If saving the profile fails, [`AuthService`](AuthService.cs) deletes the account. Without that, the person would have an account that doesn't work and an email that is already taken.

The profile and the coach are in the same database, so they are saved together.

Login gives the same answer for a wrong password and an unknown email. The real reason is only in the log.
