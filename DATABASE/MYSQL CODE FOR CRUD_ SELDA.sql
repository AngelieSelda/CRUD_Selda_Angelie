use mysystem;

CREATE TABLE users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_name VARCHAR(50) NOT NULL UNIQUE,
    name VARCHAR(50) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL
);

CREATE TABLE plans (
  id INT AUTO_INCREMENT PRIMARY KEY,
  user_id INT NOT NULL,
  ProjectName VARCHAR(255),
  Subject VARCHAR(255),
  DueDate DATETIME,
  Note TEXT,
  Progress INT

);

ALTER TABLE plans ADD COLUMN user_plan_number INT;

use mysystem;

select * from users;
SELECT * FROM plans;
SELECT * FROM plans WHERE user_id = 1;

	

