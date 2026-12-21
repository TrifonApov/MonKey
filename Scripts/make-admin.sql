-- Gives one user the Admin role. Run it by hand in SSMS, once per database.
-- Emails aren't verified, so check that the account is really yours before using its Id.

-- 1. Find your user's Id:
--    SELECT Id, Email FROM AspNetUsers ORDER BY Email;

-- 2. Paste it here and run the whole script:
DECLARE @UserId uniqueidentifier = '00000000-0000-0000-0000-000000000000';

INSERT INTO AspNetUserRoles (UserId, RoleId)
SELECT u.Id, r.Id
FROM AspNetUsers u
CROSS JOIN AspNetRoles r
WHERE u.Id = @UserId
  AND r.NormalizedName = N'ADMIN'
  AND NOT EXISTS (SELECT 1 FROM AspNetUserRoles ur WHERE ur.UserId = u.Id AND ur.RoleId = r.Id);

-- 3. This lists all admins. Your account must be in it:
SELECT u.Id, u.Email
FROM AspNetUsers u
JOIN AspNetUserRoles ur ON ur.UserId = u.Id
JOIN AspNetRoles r ON r.Id = ur.RoleId
WHERE r.NormalizedName = N'ADMIN';

-- 4. Sign out and in again in the app, so the Admin link appears. The admin pages open
--    after you turn on two-step sign-in for the account.

-- To remove the role:
--    DELETE ur FROM AspNetUserRoles ur JOIN AspNetRoles r ON r.Id = ur.RoleId
--    WHERE r.NormalizedName = N'ADMIN' AND ur.UserId = '<user id>';
