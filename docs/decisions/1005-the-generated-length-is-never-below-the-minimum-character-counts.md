# 1005. The generated length is never below the minimum character counts

- **Status:** Accepted
- **Date:** 2026-12-13
- **Deciders:** NCode Group maintainers

## Context

`Generate(options)` draws a length from `MinLength` to `MaxLength`, and the minimum character counts must fit in it.
`GetConfigurationErrors` accepts a sum of the minimum counts up to `MaxLength`
([ADR-1002](1002-password-generator-options-are-validated-when-the-host-starts.md)), so with a `MinLength` below the
sum, a draw below the sum fails with "The provided destination buffer is too small to hold the minimum amount of
required characters." at random. `MinLength` 1, `MaxLength` 8 and the default counts, which add up to 4, are such
options. A test run can pass and production still fail.

## Decision

`GetLength` draws from the larger of `MinLength` and the sum of the minimum counts, capped at `MaxLength`, to
`MaxLength`. Equal bounds are unchanged, and options whose sum is above `MaxLength` still fail, as the validator
reports.

## Options considered

- **Draw at least the sum (chosen).** Every option set the validator accepts generates, and no caller that works
  breaks.
- **Refuse such options in `GetConfigurationErrors`, as ADR-1002's rule for random failures allows.** A host that starts
  with such options stops at start, and the direct `Generate(options)` path still fails at random.
- **Document it only.** The random failure stays.

## Consequences

- `MinLength` is a lower bound on the password length, and a larger sum raises the shortest password drawn.
- A password is never shorter than the sum of the minimum counts.
- A `MinLength` below 1 is still reported by the validator.

## References

- [PasswordGenerator.cs](../../src/NCode.PasswordGenerator/PasswordGenerator.cs): `GetLength`.
- [ADR-1002](1002-password-generator-options-are-validated-when-the-host-starts.md): the options are validated when the
  host starts.
- [#55](https://github.com/NCodeGroup/PasswordGenerator/issues/55): property tests for the password rules.
