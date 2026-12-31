# Registration

Signing up creates an account in one database and a profile in another, and one transaction can't cover both.

- **If the profile fails, [the account is deleted too](AuthService.cs).** Otherwise the user would have an account that doesn't work and an email that is already taken.
- **Login never says what was wrong.** A wrong password and an unknown email get the same answer, so nobody can check who has an account here.

The real reason for a failed login is only in the log.
