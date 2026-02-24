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

	managerId INT NOT NULL,

	[name] VARCHAR(100) NOT NULL,
    country VARCHAR(50) NOT NULL,
    stars INT NOT NULL CHECK(stars BETWEEN 1 AND 5),
	imagePath VARCHAR(200) NOT NULL,

    FOREIGN KEY (managerId) REFERENCES Users(id)
);

CREATE TABLE Bookings (
	id INT IDENTITY PRIMARY KEY,

	userId INT NOT NULL,
	hotelId INT NOT NULL,

	checkIn DATE NOT NULL,
	checkOut DATE NOT NULL,

	numberOfGuests INT NOT NULL,
	price MONEY NOT NULL,

    FOREIGN KEY (userId) REFERENCES Users(id),
    FOREIGN KEY (hotelId) REFERENCES Hotels(id),

    CHECK(checkOut > checkIn)
);