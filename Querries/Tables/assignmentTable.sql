create table if not exists assignments
(
    Id int auto_increment,
    InstructorId int,
    BatchId int,
    QuestionStoragePath varchar(100) not null,
    SubmissionDate datetime,
    IsDeleted tinyint not null default(1),

    primary key(Id),
    foreign key(InstructorId) references instructors(Id),
    foreign key(BatchId) references batches(Id)
);