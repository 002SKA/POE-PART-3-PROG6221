create database mockTaskdb; 


use mockTaskdb; 


create table Tasks (
    TaskId int identity(1,1) primary key,
    Title varchar (100) not null, 
    Description varchar(255) not null,
    reminderDate datetime null,
    IsCompleted bit default 0


);  

select * from Tasks;