-- MySQL 8.0 script to create `protocol` table and link it to `machine`
-- Charset/collation aligned with existing schema (utf8mb4_0900_ai_ci)

START TRANSACTION;

-- 1) Create table `protocol`
CREATE TABLE IF NOT EXISTS `protocol` (
  `ProtocolId` INT NOT NULL AUTO_INCREMENT,
  `ProtocolName` VARCHAR(50) NOT NULL,
  `CreateDateTime` DATETIME NULL,
  PRIMARY KEY (`ProtocolId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 2) Add nullable foreign key column to `machine`
ALTER TABLE `machine`
  ADD COLUMN IF NOT EXISTS `ProtocolId` INT NULL AFTER `TypeId`;

-- 3) Index for the FK column (run once; will error if it already exists)
ALTER TABLE `machine`
  ADD INDEX `FK_Machine_Protocol` (`ProtocolId`);

-- 4) Add foreign key constraint (run once; will error if it already exists)
ALTER TABLE `machine`
  ADD CONSTRAINT `FK_Machine_Protocol`
  FOREIGN KEY (`ProtocolId`) REFERENCES `protocol` (`ProtocolId`);

COMMIT;