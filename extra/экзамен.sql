create table school(
schoolId serial primary key,
schoolTitle varchar(50),
levelCount int,
isActive bool,
createdAt timestamp default current_timestamp,
updatedAt timestamp default current_timestamp
);
create table teacher(
teacherId serial primary key,
teacherCode varchar(12),
teacherFullName varchar(75),
gender int,
dob date,
email varchar(75),
phone varchar(15),
isActive bool,
joinDate date,
workingDays int,
createdAt timestamp default current_timestamp,
updatedAt timestamp default current_timestamp
);
create table classroom(
classroomId serial primary key,
capacity int,
roomType int,
description varchar(100),
createdAt timestamp default current_timestamp,
updatedAt timestamp default current_timestamp
);
create table subject(
subjectId serial primary key,
title varchar(100),
schoolId int references school(schoolId),
stage int,
term int,
carryMark int,
createdAt timestamp default current_timestamp,
updatedAt timestamp default current_timestamp
);
create table student(
studentId serial primary key,
studentCode varchar(12),
studentFullName varchar(50),
gender int,
dob date,
email varchar(75),
phone varchar(15),
schoolId int references school(schoolId),
stage int,
section char(2),
isActive bool,
joinDate date default current_date,
createdAt timestamp default current_timestamp,
updatedAt timestamp default current_timestamp
);
create table parent(
parentId serial primary key,
parentCode varchar(12),
parentFullName varchar(50),
email varchar(100),
phone varchar(20),
createdAt timestamp default current_timestamp,
updatedAt timestamp default current_timestamp
);
create table studentParent(
studentParentId serial primary key,
studentId int references student(studentId),
parentId int references parent(parentId),
relationship int
);
create table classes(
classId serial primary key,
className varchar(50),
subjectId int references subject(subjectId),
teacherId int references teacher(teacherId),
classroomId int references classroom(classroomId),
section char(2),
createdAt timestamp default current_timestamp,
updatedAt timestamp default current_timestamp
);

INSERT INTO school (schoolTitle, levelCount, isActive) VALUES
('Dushanbe High School', 11, true),
('Khujand Lyceum', 9, true),
('Kulob Gymnasium', 11, true),
('Bokhtar School №5', 11, false),
('Istaravshan College', 12, true);
INSERT INTO teacher (teacherCode, teacherFullName, gender, dob, email, phone, isActive, joinDate, workingDays) VALUES
('T001', 'Saidov Alisher', 0, '1980-03-15', 'alisher@example.com', '+992900000001', true, '2010-09-01', 5),
('T002', 'Rahmonova Dilbar', 1, '1985-07-20', 'dilbar@example.com', '+992900000002', true, '2012-09-01', 5),
('T003', 'Karimov Farid', 0, '1990-02-10', 'farid@example.com', '+992900000003', true, '2015-09-01', 4),
('T004', 'Nodira Safarova', 1, '1992-12-05', 'nodira@example.com', '+992900000004', false, '2017-09-01', 3),
('T005', 'Bekhzod Rustamov', 0, '1988-11-11', 'bekhzod@example.com', '+992900000005', true, '2014-09-01', 5);
INSERT INTO classroom (capacity, roomType, description) VALUES
(30, 1, 'Standard classroom'),
(25, 2, 'Laboratory'),
(40, 1, 'Large classroom'),
(20, 3, 'Computer room'),
(35, 1, 'Lecture hall');
INSERT INTO subject (title, schoolId, stage, term, carryMark) VALUES
('Mathematics', 1, 10, 1, 40),
('Physics', 2, 9, 2, 35),
('Chemistry', 3, 11, 1, 30),
('Biology', 4, 10, 2, 25),
('History', 5, 12, 1, 50);
INSERT INTO student (studentCode, studentFullName, gender, dob, email, phone, schoolId, stage, section, isActive) VALUES
('S001', 'Abdulloev Jamshid', 0, '2005-04-15', 'jamshid@example.com', '+992900000101', 1, 10, 'A1', true),
('S002', 'Sharipova Malika', 1, '2006-06-20', 'malika@example.com', '+992900000102', 2, 9, 'B1', true),
('S003', 'Rahimov Zafar', 0, '2004-09-11', 'zafar@example.com', '+992900000103', 3, 11, 'C1', true),
('S004', 'Ismoilova Nodira', 1, '2005-02-28', 'nodira@example.com', '+992900000104', 4, 10, 'A2', false),
('S005', 'Juraev Farrukh', 0, '2003-12-30', 'farrukh@example.com', '+992900000105', 5, 12, 'D1', true);

INSERT INTO parent (parentCode, parentFullName, email, phone) VALUES
('P001', 'Abdulloev Rustam', 'rustam@example.com', '+992900001001'),
('P002', 'Sharipov Islom', 'islom@example.com', '+992900001002'),
('P003', 'Rahimova Zebo', 'zebo@example.com', '+992900001003'),
('P004', 'Ismoilov Karim', 'karim@example.com', '+992900001004'),
('P005', 'Juraeva Saida', 'saida@example.com', '+992900001005');


INSERT INTO studentParent (studentId, parentId, relationship) VALUES
(1, 1, 1),
(2, 2, 1),
(3, 3, 2), 
(4, 4, 1),
(5, 5, 2);
INSERT INTO classes (className, subjectId, teacherId, classroomId, section) VALUES
('Math 10A', 1, 1, 1, 'A'),
('Physics 9B', 2, 2, 2, 'B'),
('Chemistry 11C', 3, 3, 3, 'C'),
('Biology 10A', 4, 4, 4, 'A'),
('History 12D', 5, 5, 5, 'D');






