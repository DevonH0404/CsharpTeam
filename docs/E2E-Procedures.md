# E2E Test Procedures — Login & Registration

Manual end-to-end test procedures for the new member login and registration
functionality. Run the app first:

- **Visual Studio:** open `LibraryApp.sln` and press **F5**.
- **Command line:** `dotnet run --project LibraryApp`

The app seeds two demo members on startup (IDs **1** and **2**, password
`demo1234`) and three books, one of which (`The DevOps Handbook`) is already
checked out so reservation can be tested.

Pass criteria for every procedure below: the app never crashes, all expected
messages appear, and the app exits cleanly with option 6.

---

## Procedure 1 — Registration (happy path)

| Step | Action | Expected result |
|------|--------|-----------------|
| 1 | Start the app | Menu shows: 1. Login, 2. Register, 3. Checkout book, 4. Return Book, 5. Reserve a Book, 6. Exit |
| 2 | Choose `2` | Prompt: `Enter your name:` |
| 3 | Enter a name, e.g. `Alice` | Prompt: `Choose a password (at least 4 characters):` |
| 4 | Enter a password, e.g. `alice123` | Message: `Registration successful! Your member ID is 3. Please log in.` (next free ID) |
| 5 | Choose `6` | App prints `Exiting the application.` and exits |

## Procedure 2 — Registration (invalid input)

1. Choose `2`, enter a name, then a password shorter than 4 characters (e.g. `abc`).
   **Expected:** `Error: Password must be at least 4 characters long.` — no member ID is assigned.
2. Choose `2`, enter an empty name (press Enter immediately).
   **Expected:** `Error: Name cannot be empty.`
3. Re-register with a valid name and password afterwards — it must still succeed,
   proving failed registrations do not consume a member ID.

## Procedure 3 — Login (happy path)

1. Start the app, choose `1`.
2. Enter member ID `1` and password `demo1234`.
   **Expected:** `Welcome, TestMember! You are now logged in.`
3. Back at the menu, the header now shows `Logged in as: TestMember (ID: 1)`.

## Procedure 4 — Login (invalid credentials)

1. Choose `1`, enter member ID `1` and a wrong password.
   **Expected:** `Error: Invalid member ID or password.` — nobody is logged in.
2. Choose `1`, enter member ID `999` (does not exist) and any password.
   **Expected:** same error, no crash, no stack trace.
3. Verify no menu header shows `Logged in as:` after either failure.

## Procedure 5 — Actions are blocked before login

1. On a fresh app start (nobody logged in), choose `3` (Checkout book).
   **Expected:** `You must be logged in to do that. Please log in or register first.`
2. Repeat with `4` (Return Book) and `5` (Reserve a Book).
   **Expected:** same message each time, and the menu re-displays.

## Procedure 6 — Full journey: register → login → checkout → return

1. Register a new member (Procedure 1) and note the assigned ID.
2. Log in with that ID and password.
3. Choose `3`; the available books are listed. Select `1`
   (`The Pragmatic Programmer`).
4. Choose `4`; the checked-out book is listed. Select `1`.
   **Expected:** `Successfully returned The Pragmatic Programmer.`
5. Choose `3` again and confirm the book is available once more
   (`3/3 available`).
6. Choose `6` to exit.

## Procedure 7 — Reservation still works for a logged-in member

1. Log in as demo member `1` (`demo1234`).
2. Choose `5` (Reserve a Book). `The DevOps Handbook` (0 copies available)
   should be listed. Select it.
3. Log out is not implemented yet, so exit with `6` and restart the app to
   verify the reservation persists only within a session (documented
   limitation — members are not stored between runs yet).

## Procedure 8 — Password privacy check

1. Register a member with a memorable password.
2. Inspect any output shown by the app: the password must never be echoed
   back, and only its salted hash is kept in memory (never printed).

> **Known limitation:** members and passwords live in memory only. Restarting
> the app discards registered accounts. Persisting them (e.g. CSV/JSON) is a
> planned follow-up, at which point Procedure 7 step 3 should be re-tested
> with persistence enabled.
