-- Turns off two-step sign-in for one user who lost both their phone and their recovery codes.
-- Run it by hand in SSMS. Be sure that the person asking really owns the account:
-- afterwards the password alone is enough to sign in.

-- 1. Find the user's Id:
--    SELECT Id, Email, TwoFactorEnabled FROM AspNetUsers ORDER BY Email;

-- 2. Paste it here and run the whole script:
DECLARE @UserId uniqueidentifier = '00000000-0000-0000-0000-000000000000';

DELETE FROM AspNetUserTokens
WHERE UserId = @UserId AND LoginProvider = N'[AspNetUserStore]' AND Name IN (N'AuthenticatorKey', N'RecoveryCodes');

-- The new security stamp signs the user out on all devices within a few minutes.
UPDATE AspNetUsers
SET TwoFactorEnabled = 0, SecurityStamp = CONVERT(nvarchar(36), NEWID()), ConcurrencyStamp = CONVERT(nvarchar(36), NEWID())
WHERE Id = @UserId;

SELECT Id, Email, TwoFactorEnabled FROM AspNetUsers WHERE Id = @UserId;
