# 1004. The length bounds are checked as a pair, not by their setters

- **Status:** Accepted
- **Date:** 2026-11-28
- **Deciders:** NCode Group maintainers
- **Amends:** 1003

## Context

`MinLength` and `MaxLength` bound one range, so whether one value is valid depends on the other. A setter sees only the
other bound's current value, not the one a caller is about to set. `ConfigurationBinder`, which
`services.Configure<PasswordGeneratorOptions>(section)` uses, sets the properties one at a time in the order the type
declares them, `MinLength` first, while `MaxLength` still holds its default of 64. A setter that rejects a `MinLength`
above the current `MaxLength` throws `ArgumentOutOfRangeException` for `{ "MinLength": 80, "MaxLength": 100 }`, a valid
range, and no order of the section's keys avoids it. Object initializers and chained `SetMinLength` and `SetMaxLength`
calls meet the same trap.

`AddPasswordGenerator` validates the options when the host starts, through `GetConfigurationErrors`
([ADR-1002](1002-password-generator-options-are-validated-when-the-host-starts.md)), and `Generate` checks the options
passed to it. Both see the final pair.

## Decision

The `MinLength` and `MaxLength` setters, and `SetMinLength` and `SetMaxLength`, accept any value. The pair is checked
where both bounds are final:

- `GetConfigurationErrors` reports "MinLength is <min>, more than MaxLength (<max>)." when `MinLength` is greater than
  `MaxLength`, so `AddPasswordGenerator` refuses such options with `OptionsValidationException` when the host starts.
- `Generate` and `GeneratePinned` throw `InvalidOperationException` ("MinLength cannot be greater than MaxLength.") for
  such options passed to them directly.

`SetLengthRange(minLength, maxLength)` receives both bounds in one call, so it rejects a `minLength` greater than
`maxLength` with `ArgumentOutOfRangeException`, as [ADR-1003](1003-options-reject-an-out-of-range-value-with-argument-out-of-range-exception.md)
decides. `ExactLength` and `SetExactLength` can't make an inverted range. ADR-1003's rule holds for every member that can
judge the value passed to it on its own.

## Options considered

- **Check the pair at validation and generation (chosen).** Binding, initializers and chained setters work in any
  order, and an inverted range fails when the host starts, with every problem listed, or at `Generate` with a message.
- **Keep the setters' checks and document `SetLengthRange`.** Configuration binding, the usual way a host sets the
  options, then can't express a range above the default `MaxLength` at all.
- **Setters that defer the check, such as a pending bound.** It adds hidden state to a plain options class, and a setter
  still can't tell when the caller has set both bounds.
- **A larger default `MaxLength`.** It moves the limit without removing it: a range above any default still fails.

## Consequences

- Any valid range binds from configuration, whatever the order of its keys.
- An inverted range set through the setters is reported when the host starts, for options from `AddPasswordGenerator`,
  or on the first `Generate` or `GeneratePinned` call, for options passed directly. `IsValid` returns `false` for every
  password under such options.
- ADR-1003 stays accepted for `SetLengthRange`, `EstimateEntropyBits` and any member that rejects a value on its own;
  its description of the `MinLength` and `MaxLength` setters is amended by this record.
- The changelog lists the setters' change as a breaking change in 2.0.0.

## References

- [PasswordGeneratorOptions.cs](../../src/NCode.PasswordGenerator/PasswordGeneratorOptions.cs): the `MinLength` and
  `MaxLength` setters, `SetLengthRange` and `GetConfigurationErrors`.
- [PasswordGenerator.cs](../../src/NCode.PasswordGenerator/PasswordGenerator.cs): `GetLength` and
  `Generate(PasswordGeneratorOptions, Span<char>)`.
- [#51](https://github.com/NCodeGroup/PasswordGenerator/issues/51): let configuration bind any valid length range.
- [ADR-1002](1002-password-generator-options-are-validated-when-the-host-starts.md): the options are validated when the
  host starts.
- [ADR-1003](1003-options-reject-an-out-of-range-value-with-argument-out-of-range-exception.md): options reject an
  out-of-range value with `ArgumentOutOfRangeException`.
