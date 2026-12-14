# Adliance.Buddy.Crypto

Small helpers for hashing passwords and other secrets with PBKDF2 (built on `Microsoft.AspNetCore.Cryptography.KeyDerivation`)
and for generating cryptographically secure random strings, e.g. for tokens or one-time codes.

## Installation

```
dotnet add package Adliance.Buddy.Crypto
```

Target framework: `net10.0`. Depends on: `Microsoft.AspNetCore.Cryptography.KeyDerivation`.

## Setup

No setup is needed. Everything is a static method on `Adliance.Buddy.Crypto.Crypto`:

```csharp
using Adliance.Buddy.Crypto;
```

## Usage

### Hash and verify a password (V2, recommended)

```csharp
// hash with a random salt; store both hash and salt
string hash = Crypto.HashV2(password, out string salt);

// later: verify the entered password
bool valid = Crypto.VerifyHashV2(enteredPassword, hash, salt);
```

Instead of a random salt you can use a `Guid` (e.g. the user's ID) or your own base64 encoded salt:

```csharp
string hash = Crypto.HashV2(password, user.Id);
bool valid = Crypto.VerifyHashV2(enteredPassword, hash, user.Id);
```

Without a salt (only for values that are random themselves, like API tokens):

```csharp
string hash = Crypto.HashWithoutSaltV2(token);
bool valid = Crypto.VerifyHashWithoutSaltV2(token, hash);
```

### V1 hashes

The V1 methods (`Hash`, `HashWithoutSalt`) exist for compatibility with existing data. There are no V1 verify methods;
compare the result of `Hash(value, salt)` with the stored hash yourself.

```csharp
string hash = Crypto.Hash(password, out string salt);
bool valid = Crypto.Hash(enteredPassword, salt) == hash;
```

### Random strings

```csharp
string token = Crypto.RandomString(32);              // A-Z, a-z, 0-9
string pin = Crypto.RandomString(6, "0123456789");    // custom character set
```

## API overview

`Adliance.Buddy.Crypto.Crypto` (static class):

- `HashV2(string, out string salt)`, `HashV2(string, string salt)`, `HashV2(string, Guid salt)`, `HashWithoutSaltV2(string)` – V2 hashes.
- `VerifyHashV2(string, string hash, string salt)`, `VerifyHashV2(string, string hash, Guid salt)`, `VerifyHashWithoutSaltV2(string, string hash)` – verify V2 hashes.
- `Hash(string, out string salt)`, `Hash(string, string? salt)`, `Hash(string, Guid salt)`, `HashWithoutSalt(string)` – V1 hashes.
- `RandomString(int length, string charSet = "A-Za-z0-9")` – cryptographically secure random string.

## Notes

| | V1 | V2 |
|---|---|---|
| Algorithm | PBKDF2 with HMAC-SHA1 | PBKDF2 with HMAC-SHA256 |
| Iterations | 10,000 | 600,000 |
| Output | 32 bytes, base64 (44 characters) | 32 bytes, base64 (44 characters) |

- V1 and V2 produce different hashes for the same input; verify with the version that created the hash.
- V2 is intentionally slow (600,000 iterations); hashing takes noticeable CPU time, so don't call it in tight loops.
- Values are encoded as UTF-8. String salts must be valid base64 (otherwise `FormatException`); generated salts are 16 random bytes.
  A `Guid` salt uses the UTF-16 bytes of `guid.ToString()`.
- `RandomString` throws `ArgumentException` if `length` is not greater than zero or the character set has fewer than two characters.
  Duplicate characters in the character set make them proportionally more likely.
- The verify methods compare the base64 strings with `==`, not in constant time.
