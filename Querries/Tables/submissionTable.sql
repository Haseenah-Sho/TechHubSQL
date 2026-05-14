create table if not exists submissions
(
    Id int auto_increment,
    StudentId int,
    AssignmentId int,
    SolutionStoragePath varchar(100),
    Score double,
    Feedback varchar(100),
    IsDeleted tinyint not null default(1),

    primary key(Id),
    foreign key(StudentId) references students(Id),
    foreign key(AssignmentId) references assignments(Id)
);