create database Korean;
drop database Korean;
use Korean;

CREATE TABLE users(
	UserID int identity(1,1) primary key,
	UserLogin nvarchar(20),
	UserPassword nvarchar(20),
	UserAffiliation nvarchar(13) default 'client'
)

CREATE TABLE menu(
	DishId int identity(1,1) primary key,
	DishName nvarchar(50),
	DishPrice decimal(5,2),
	DishWeight int,
	DishDescription nvarchar(max),
	DishType nvarchar(20),
	DishImage nvarchar(500)
)

CREATE TABLE restables(
	TableID int identity(1,1) primary key,
	OrdinalNumber smallint
)

CREATE TABLE orders(
	OrderID int identity(1,1) primary key,
	UserOID int foreign key references USERS(UserID),
	BookingDatetime smalldatetime,
	TableOID int foreign key references RESTABLES(TableID),
	UserEmail nvarchar(30),
	Wishes nvarchar(200),
	OrderStatus int default 0
)

CREATE TABLE reviews(
	ReviewID int identity(1,1) primary key,
	UserRID int foreign key references USERS(UserID),
	ReviewText nvarchar(500),
	ReviewImage nvarchar (500)
)

CREATE TABLE messagess (
    MessageID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES USERS(UserID),
    Text NVARCHAR(MAX),
    Timestamp DATETIME DEFAULT GETDATE()
);

INSERT INTO USERS(UserLogin, UserPassword, UserAffiliation) 
				VALUES ('admin', 'admin1234', 'administrator'),
				       ('kitchen', '1234', 'administrator');

INSERT INTO restables (OrdinalNumber)
VALUES (1),
	   (2),
	   (3),
	   (4);
				