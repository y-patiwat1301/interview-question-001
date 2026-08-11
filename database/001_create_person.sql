CREATE TABLE dbo.occupations
(
    id INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_occupations PRIMARY KEY,

    name NVARCHAR(100) NOT NULL,

    is_active BIT NOT NULL
        CONSTRAINT DF_occupations_is_active DEFAULT 1,

    create_date DATETIME2 NOT NULL
        CONSTRAINT DF_occupations_create_date DEFAULT GETDATE()
);
GO

INSERT INTO dbo.occupations (name)
VALUES
(N'Programmer'),
(N'IT Support'),
(N'System Analyst'),
(N'Project Manager'),
(N'Database Administrator'),
(N'Business Analyst');
GO


CREATE TABLE dbo.persons
(
    id BIGINT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_persons PRIMARY KEY,

    first_name NVARCHAR(100) NOT NULL,

    last_name NVARCHAR(100) NOT NULL,

    email NVARCHAR(255) NOT NULL,

    phone NVARCHAR(30) NOT NULL,

    profile_base64 NVARCHAR(MAX) NOT NULL,

    birth_day DATE NOT NULL,

    occupation_id INT NOT NULL,

    sex CHAR(1) NOT NULL,

    create_date DATETIME2 NOT NULL
        CONSTRAINT DF_persons_create_date DEFAULT GETDATE(),

    update_date DATETIME2 NULL,

    CONSTRAINT FK_persons_occupations
        FOREIGN KEY (occupation_id)
        REFERENCES dbo.occupations(id),

    CONSTRAINT CK_persons_sex
        CHECK (sex IN ('M', 'F'))
);
GO