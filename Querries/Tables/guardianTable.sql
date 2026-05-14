create table if not exists guardians
(
    Id int auto_increment,
    Name varchar(50) not null,
    Email varchar(50) unique,
    PhoneNo varchar(14),
    IsDeleted tinyint not null default(1),

    primary key(Id)
);