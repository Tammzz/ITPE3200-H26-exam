# Data files

## common-passwords.txt

Registration and password changes reject any password that appears in this list exactly as written ([spec 03](../../../specs/phase-02/03-accounts-profiles.md#passwords-and-sessions)). The check runs offline, with no requests to another service.

| Field   | Value                                                                                                                                                                                                      |
| ------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Source  | [SecLists `Passwords/Common-Credentials/Pwdb_top-1000000.txt`](https://github.com/danielmiessler/SecLists/blob/913b327317496d062bcc7cace524aaad8a693be2/Passwords/Common-Credentials/Pwdb_top-1000000.txt) |
| Version | Commit `913b327317496d062bcc7cace524aaad8a693be2` (8 Sep 2026)                                                                                                                                             |
| Filter  | Only entries 15–128 characters long, the lengths the password rules accept. 5,406 of the 1,000,000 entries remain, in their original order                                                                 |
| SHA-256 | Source file `e9a88f67aafe65496682dc374559ee714e978bee50314767494c3e37a18c9fc8`. Filtered file with LF line endings `8ec9f8fff2ee16372ea402cc1cdfba88fe120a48134bfefd5e338978208dbb73`                      |
| Licence | MIT, © 2018 Daniel Miessler                                                                                                                                                                                |

Shorter entries are left out because the 15-character minimum already rejects them. The smaller 10,000-entry list was not used: only one of its entries is 15 characters or longer, so it would block almost nothing.

Length is counted the same way as the app's password rules (.NET string length). To rebuild the file, download the source at the pinned commit and keep the lines whose length is from 15 to 128. Replace it only with another pinned version, and update this table at the same time.
