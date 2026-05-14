create table if not exists languages
(
    Id int auto_increment,
    Name varchar(20) not null,
    IsDeleted tinyint not null default(1),

    primary key(Id)
);