# Registration

Registration looks like the simplest feature in any application. Here it writes to two databases: the account goes to one and the profile to the other, and no single transaction can cover both.

If the second write fails, the user is stuck. The account exists but doesn't work, and registering again is impossible because the email is already taken.

[`AuthService`](AuthService.cs) handles that moment explicitly. When the profile can't be saved, it deletes the account and leaves everything as it was, so the user can simply try again. The profile and the coach are in the same database, so they are saved together and need no such care.

Login follows a rule of its own: a wrong password and an unknown email get the same answer. Otherwise anyone could find out who has an account here. The real reason is written only to the log.
