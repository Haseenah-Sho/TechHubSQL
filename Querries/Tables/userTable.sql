create table if not exists users
(
    Id int auto_increment,
    Email varchar(50) unique,
    Password varchar(20) not null,
    Role varchar(20) not null,
    IsDeleted tinyint not null default(0),

    primary key(Id)
);