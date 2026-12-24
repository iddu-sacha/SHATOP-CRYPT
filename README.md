# SHATOP-CRYPT

A C# command-line text hashing engine built with Mono for Termux.

## Features

- MD5
- SHA-1
- SHA-256
- SHA-512
- NTLM
- BCrypt generation
- BCrypt verification
- John the Ripper format identification
- Hash export

## Requirements

- Android with Termux
- Mono
- BCrypt.Net-Next

## Compilation

From the project directory:

    mcs -r:$PREFIX/lib/mono/4.8-api/Facades/netstandard.dll -r:BCrypt.Net-Next.dll -out:SHATOP-CRYPT.exe Program.cs Algorithms/*.cs

## Execution

    mono SHATOP-CRYPT.exe

## BCrypt

Uses work factor 10. Passwords exceeding 72 UTF-8 bytes are rejected.

## Security

MD5, SHA-1 and NTLM are legacy algorithms. Do not use them for new password-storage systems.

## Third-party dependency

BCrypt.Net-Next:
https://github.com/BcryptNet/bcrypt.net

## Author

SHATOP
