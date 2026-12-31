# Registration

The account goes to one database and the profile to another, so one transaction can't cover both.

If the profile fails, [the account is deleted too](AuthService.cs). Otherwise the user would be stuck with an account that doesn't work and an email that is already taken.
