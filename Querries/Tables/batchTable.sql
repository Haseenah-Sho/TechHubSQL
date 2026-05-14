create table if not exists batches
(
    Id int auto_increment,
    Name varchar(50) not null,
    ResumptionDate datetime,
    IsDeleted tinyint not null default(1),

    primary key(Id)
);