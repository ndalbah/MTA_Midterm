IF db_id('exam1en') IS NULL CREATE DATABASE exam1en;
GO

USE exam1en;

CREATE TABLE Employees
(EmpId INT PRIMARY KEY NOT NULL,
 Name VARCHAR(50) NOT NULL,
 Age INT NOT NULL,
 Salary DECIMAL(10,2) NOT NULL,
 DeptId INT NOT NULL);
 GO

 CREATE TABLE Departments
 (DeptId INT NOT NULL,
  Name VARCHAR(50) NOT NULL,
  MgrId INT,
  PRIMARY KEY(DeptId));
  
  INSERT INTO Departments(DeptId, Name, MgrId)
  VALUES (1, 'Marketing', 3),
  (2, 'Accounting', 1),
  (3, 'Finance', 1),
  (4, 'IT', 14);

  INSERT INTO Employees(EmpId, Name, Age, Salary, DeptId)
  VALUES (1, 'Mary', 27, 90000, 3),
  (3, 'John', 32, 90000, 1),
  (7, 'Brian', 28, 80000, 2),
  (14, 'Anne', 28, 95000, 4),
  (32, 'James', 29, 85000, 1);

GO

  ALTER TABLE Employees
  ADD CONSTRAINT FK_DeptId FOREIGN KEY(DeptId)
  REFERENCES Departments(DeptId)
  ON UPDATE CASCADE;

  ALTER TABLE Departments
  ADD CONSTRAINT FK_MgrId FOREIGN KEY(MgrId)
  REFERENCES Employees(EmpId)
  ON DELETE NO ACTION
  ON UPDATE NO ACTION;