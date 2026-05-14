create table if not exists instructors
(
    Id int auto_increment,
    Name varchar(50) not null,
    Email varchar(50) unique,
    PhoneNo varchar (14) unique,
    LanguageId int,
    IsDeleted tinyint not null default(0),

    primary key(Id),
    foreign key(LanguageId) references languages(Id)
);