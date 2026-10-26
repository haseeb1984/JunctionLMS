-- Run this once in MySQL Workbench or the MySQL client.
-- This creates an empty local database only; it does not create application tables.
CREATE DATABASE IF NOT EXISTS `dbseekergatewayschool`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

-- Configure a local application user rather than using root for routine development.
-- Replace the password before running, and keep it out of source control.
-- CREATE USER 'junction_dev'@'localhost' IDENTIFIED BY 'REPLACE_WITH_LOCAL_PASSWORD';
-- GRANT ALL PRIVILEGES ON `dbseekergatewayschool`.* TO 'junction_dev'@'localhost';
-- FLUSH PRIVILEGES;
