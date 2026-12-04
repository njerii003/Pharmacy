CREATE DATABASE pharmacy_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

CREATE USER 'app_user'@'localhost'
  IDENTIFIED BY 'choose_a_strong_password';

GRANT SELECT, INSERT, UPDATE, DELETE
  ON pharmacy_db.* TO 'app_user'@'localhost';

FLUSH PRIVILEGES;

USE pharmacy_db;

CREATE TABLE users (
  user_id       INT AUTO_INCREMENT PRIMARY KEY,
  username      VARCHAR(50)  NOT NULL UNIQUE,
  password_hash VARCHAR(255) NOT NULL,
  full_name     VARCHAR(100) NOT NULL,
  role          ENUM('Admin','Pharmacist','Cashier') NOT NULL DEFAULT 'Cashier'
);

CREATE TABLE drugs (
  drug_id       INT AUTO_INCREMENT PRIMARY KEY,
  drug_name     VARCHAR(100) NOT NULL,
  category      VARCHAR(50),
  unit_price    DECIMAL(10,2) NOT NULL,
  reorder_level INT NOT NULL DEFAULT 10
);

CREATE TABLE drug_batches (
  batch_id    INT AUTO_INCREMENT PRIMARY KEY,
  drug_id     INT NOT NULL,
  batch_no    VARCHAR(50),
  quantity    INT NOT NULL,
  expiry_date DATE NOT NULL,
  date_added  DATETIME DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (drug_id) REFERENCES drugs(drug_id)
);

CREATE TABLE sales (
  sale_id    INT AUTO_INCREMENT PRIMARY KEY,
  receipt_no VARCHAR(20) NOT NULL UNIQUE,
  user_id    INT NOT NULL,
  sale_date  DATETIME DEFAULT CURRENT_TIMESTAMP,
  total      DECIMAL(10,2) NOT NULL,
  FOREIGN KEY (user_id) REFERENCES users(user_id)
);

CREATE TABLE sale_items (
  item_id    INT AUTO_INCREMENT PRIMARY KEY,
  sale_id    INT NOT NULL,
  drug_id    INT NOT NULL,
  quantity   INT NOT NULL,
  unit_price DECIMAL(10,2) NOT NULL,
  FOREIGN KEY (sale_id) REFERENCES sales(sale_id),
  FOREIGN KEY (drug_id) REFERENCES drugs(drug_id)
);