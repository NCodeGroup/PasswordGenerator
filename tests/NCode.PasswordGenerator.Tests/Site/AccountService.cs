// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.PasswordGenerator.Tests.Site;

// begin-snippet: AccountService
public class AccountService(IPasswordGenerator passwordGenerator)
{
    public string CreateTemporaryPassword() => passwordGenerator.Generate();
}
// end-snippet
