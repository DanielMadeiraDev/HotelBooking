CREATE TABLE Users (
	id INT IDENTITY PRIMARY KEY,
	email VARCHAR (100) NOT NULL UNIQUE CHECK(email LIKE '%@%.%'),
	[name] VARCHAR(100),
	[password] VARCHAR(64),
	salt INT,
	[type] INT -- 0 admin, 1 user, 2 hotel manager
);

CREATE TABLE Hotels (
	id INT IDENTITY PRIMARY KEY,
	[name] VARCHAR(100) NOT NULL,
	--TODO
);

CREATE TABLE Bookings (
	id INT IDENTITY PRIMARY KEY,
	--TODO
);