// Target: MySQL 8.x
// Purpose: Add a photo column for each user in aspnetusers so the WinForms app can store user photos.
//
// NOTE: This file is compiled as C#. The SQL below already ran in MySQL, so it must not be left
// as raw SQL in a `.cs` file. Keep it as comments (or move it to a `.sql` file).
//
// ALTER TABLE `aspnetusers`
//   ADD COLUMN `Photo` LONGBLOB NULL AFTER `EmployeeId`;
//
// Optional: if you want to enforce a max size at DB level, you typically do that in app logic,
// because MySQL LONGBLOB allows up to 4GB.
