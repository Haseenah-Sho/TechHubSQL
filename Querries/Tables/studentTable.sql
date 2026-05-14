create table if not exists students
(
    Id int auto_increment,
    Name varchar(50) not null,
    Email varchar(50) unique,
    PhoneNo varchar(14) unique,
    Address varchar(50),
    BatchId int,
    IsDeleted tinyint not null default(0),

    primary key(Id),
    foreign key(BatchId) references batches(Id)
);