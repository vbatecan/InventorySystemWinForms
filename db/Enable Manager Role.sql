ALTER TABLE Users MODIFY UserRole ENUM ('Admin', 'Staff', 'Manager') NOT NULL DEFAULT 'Staff';
