CREATE TABLE Students
(
    StudentId INT PRIMARY KEY IDENTITY(1,1),

    FacultyNumber NVARCHAR(20) UNIQUE NOT NULL,

    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,

    Email NVARCHAR(100) UNIQUE NOT NULL,
    PhoneNumber NVARCHAR(20),

    EGN NVARCHAR(20) UNIQUE,

    PasswordHash NVARCHAR(255) NOT NULL,

    CreatedAt DATETIME DEFAULT GETDATE()
);


CREATE TABLE Teachers
(
    TeacherId INT PRIMARY KEY IDENTITY(1,1),

    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,

    Email NVARCHAR(100) UNIQUE NOT NULL,
    PhoneNumber NVARCHAR(20),

    Qualification NVARCHAR(200),

    PasswordHash NVARCHAR(255) NOT NULL,

    CreatedAt DATETIME DEFAULT GETDATE()
);


CREATE TABLE Courses
(
    CourseId INT PRIMARY KEY IDENTITY(1,1),

    CourseName NVARCHAR(100) NOT NULL,

    CourseDescription NVARCHAR(MAX),

    CourseDurationWeeks INT
);


CREATE TABLE Enrollments
(
    EnrollmentId INT PRIMARY KEY IDENTITY(1,1),

    StudentId INT NOT NULL,
    CourseId INT NOT NULL,

    EnrollmentDate DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (StudentId)
        REFERENCES Students(StudentId),

    FOREIGN KEY (CourseId)
        REFERENCES Courses(CourseId)
);


CREATE TABLE Grades
(
    GradeId INT PRIMARY KEY IDENTITY(1,1),

    StudentId INT NOT NULL,
    CourseId INT NOT NULL,

    GradeValue DECIMAL(3,2)
        CHECK (GradeValue >= 2.00 AND GradeValue <= 6.00),

    GradeDate DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (StudentId)
        REFERENCES Students(StudentId),

    FOREIGN KEY (CourseId)
        REFERENCES Courses(CourseId)
);

CREATE TABLE Users
(
    UserId INT PRIMARY KEY IDENTITY(1,1),

    FullName NVARCHAR(100) NOT NULL,

    Email NVARCHAR(100) NOT NULL UNIQUE,

    PasswordHash NVARCHAR(255) NOT NULL,

    Role NVARCHAR(20) NOT NULL
);

INSERT INTO Users
(
    FullName,
    Email,
    Password,
    Role
)
VALUES
(
    'admin',
    'admin@test.com',
    '$2a$12$CTibig3nxIbEWVuORT/03OLNITwxpEMcGDfWwxHFu2uIvoqJXOObu',
    'Admin'
);

INSERT INTO Users
(
    FullName,
    Email,
    Password,
    Role
)
VALUES
(
    'teacher',
    'teacher@test.com',
    '$2a$12$DRK77Qls44GBCdDOtlXs8ugagwBN6XAdkKS7CONFj3rkDClZmTZKm',
    'Teacher'
);

INSERT INTO Users
(
    FullName,
    Email,
    Password,
    Role
)
VALUES
(
    'student',
    'student@test.com',
    '$2a$12$U8VXc9y9z9.AJjgzxB0stuM29FrQnKRQ1JX/X.lrH8i7evERM0xMG',
    'Student'
);