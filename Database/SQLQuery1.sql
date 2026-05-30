ALTER TABLE Courses
ADD CONSTRAINT FK_Courses_Teachers
FOREIGN KEY (TeacherId)
REFERENCES Teachers(TeacherId);