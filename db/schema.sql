USE master;
GO
IF DB_ID(N'ToysShop') IS NULL EXEC(N'CREATE DATABASE [ToysShop]');
GO
USE [ToysShop];
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0 AND name <> 'sysdiagrams')
    THROW 50001, N'В базе уже есть таблицы. Импорт остановлен.', 1;

CREATE TABLE dbo.Roles (
    [RoleId] int IDENTITY PRIMARY KEY,
    [RoleName] nvarchar(150) NOT NULL UNIQUE
);

CREATE TABLE dbo.Users (
    [UserId] int IDENTITY PRIMARY KEY,
    [RoleId] int NOT NULL REFERENCES dbo.Roles(RoleId),
    [LastName] nvarchar(100) NOT NULL,
    [FirstName] nvarchar(100) NOT NULL,
    [Patronymic] nvarchar(100) NULL,
    [Login] nvarchar(150) NOT NULL UNIQUE,
    [Password] nvarchar(100) NOT NULL
);

CREATE TABLE dbo.Units (
    [UnitId] int IDENTITY PRIMARY KEY,
    [UnitName] nvarchar(150) NOT NULL UNIQUE
);

CREATE TABLE dbo.Suppliers (
    [SupplierId] int IDENTITY PRIMARY KEY,
    [SupplierName] nvarchar(150) NOT NULL UNIQUE
);

CREATE TABLE dbo.Manufacturers (
    [ManufacturerId] int IDENTITY PRIMARY KEY,
    [ManufacturerName] nvarchar(150) NOT NULL UNIQUE
);

CREATE TABLE dbo.Categories (
    [CategoryId] int IDENTITY PRIMARY KEY,
    [CategoryName] nvarchar(150) NOT NULL UNIQUE
);

CREATE TABLE dbo.Products (
    [Article] nvarchar(20) PRIMARY KEY,
    [ProductId] int NOT NULL UNIQUE,
    [ProductName] nvarchar(300) NOT NULL,
    [UnitId] int NOT NULL REFERENCES dbo.Units(UnitId),
    [Price] decimal(10,2) NOT NULL CHECK (Price >= 0),
    [SupplierId] int NOT NULL REFERENCES dbo.Suppliers(SupplierId),
    [ManufacturerId] int NOT NULL REFERENCES dbo.Manufacturers(ManufacturerId),
    [CategoryId] int NOT NULL REFERENCES dbo.Categories(CategoryId),
    [Discount] int NOT NULL CHECK (Discount BETWEEN 0 AND 100),
    [StockQuantity] int NOT NULL CHECK (StockQuantity >= 0),
    [Description] nvarchar(max) NULL,
    [Photo] nvarchar(120) NULL
);

CREATE TABLE dbo.PickupPoints (
    [PickupPointId] int IDENTITY PRIMARY KEY,
    [Address] nvarchar(240) NOT NULL
);

CREATE TABLE dbo.OrderStatuses (
    [StatusId] int IDENTITY PRIMARY KEY,
    [StatusName] nvarchar(150) NOT NULL UNIQUE
);

CREATE TABLE dbo.Orders (
    [OrderId] int IDENTITY PRIMARY KEY,
    [OrderDate] date NULL,
    [DeliveryDate] date NOT NULL,
    [PickupPointId] int NOT NULL REFERENCES dbo.PickupPoints(PickupPointId),
    [UserId] int NOT NULL REFERENCES dbo.Users(UserId),
    [ReceiveCode] int NOT NULL,
    [StatusId] int NOT NULL REFERENCES dbo.OrderStatuses(StatusId)
);

CREATE TABLE dbo.OrderItems (
    [OrderId] int NOT NULL REFERENCES dbo.Orders(OrderId),
    [Article] nvarchar(20) NOT NULL REFERENCES dbo.Products(Article),
    [Quantity] int NOT NULL CHECK (Quantity > 0),
    PRIMARY KEY (OrderId, Article)
);

SET IDENTITY_INSERT dbo.Roles ON;
INSERT INTO dbo.Roles ([RoleId], [RoleName]) VALUES
    (1, N'Администратор'),
    (2, N'Менеджер'),
    (3, N'Авторизированный клиент');
SET IDENTITY_INSERT dbo.Roles OFF;

SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users ([UserId], [RoleId], [LastName], [FirstName], [Patronymic], [Login], [Password]) VALUES
    (1, 1, N'Ворсин', N'Петр', N'Евгеньевич', N'94d5ous@gmail.com', N'uzWC67'),
    (2, 1, N'Старикова', N'Елена', N'Павловна', N'uth4iz@mail.com', N'2L6KZG'),
    (3, 1, N'Одинцов', N'Серафим', N'Артёмович', N'yzls62@outlook.com', N'JlFRCZ'),
    (4, 2, N'Михайлюк', N'Анна', N'Вячеславовна', N'1diph5e@tutanota.com', N'8ntwUp'),
    (5, 2, N'Ситдикова', N'Елена', N'Анатольевна', N'tjde7c@yahoo.com', N'YOyhfR'),
    (6, 2, N'Никифорова', N'Весения', N'Николаевна', N'wpmrc3do@tutanota.com', N'RSbvHv'),
    (7, 3, N'Степанов', N'Михаил', N'Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9'),
    (8, 3, N'Ворсин', N'Петр', N'Евгеньевич', N'ptec8ym@yahoo.com', N'LdNyos'),
    (9, 3, N'Старикова', N'Елена', N'Павловна', N'1qz4kw@mail.com', N'gynQMT'),
    (10, 3, N'Сазонов', N'Руслан', N'Германович', N'4np6se@mail.com', N'AtnDjr');
SET IDENTITY_INSERT dbo.Users OFF;

SET IDENTITY_INSERT dbo.Units ON;
INSERT INTO dbo.Units ([UnitId], [UnitName]) VALUES
    (1, N'шт.');
SET IDENTITY_INSERT dbo.Units OFF;

SET IDENTITY_INSERT dbo.Suppliers ON;
INSERT INTO dbo.Suppliers ([SupplierId], [SupplierName]) VALUES
    (1, N'Pikeshop'),
    (2, N'Playbig'),
    (3, N'Knauf'),
    (4, N'CHILITOY'),
    (5, N'Vinylon');
SET IDENTITY_INSERT dbo.Suppliers OFF;

SET IDENTITY_INSERT dbo.Manufacturers ON;
INSERT INTO dbo.Manufacturers ([ManufacturerId], [ManufacturerName]) VALUES
    (1, N'ABSпластик'),
    (2, N'BambiniFelici'),
    (3, N'Junion');
SET IDENTITY_INSERT dbo.Manufacturers OFF;

SET IDENTITY_INSERT dbo.Categories ON;
INSERT INTO dbo.Categories ([CategoryId], [CategoryName]) VALUES
    (1, N'Игровой набор'),
    (2, N'Конструктор'),
    (3, N'Детский музыкальный инструмент'),
    (4, N'Машинка');
SET IDENTITY_INSERT dbo.Categories OFF;

INSERT INTO dbo.Products ([Article], [ProductId], [ProductName], [UnitId], [Price], [SupplierId], [ManufacturerId], [CategoryId], [Discount], [StockQuantity], [Description], [Photo]) VALUES
    (N'PMEZMH', 1, N'Детский игровой набор машинок Щенячий патруль / Dogs mini . 9 героев + 9 инерфионных машинок', 1, 1414, 1, 1, 1, 22, 50, N'Детский набор машинок с героями мультсериала «Щенячий патруль» подойдет как для мальчиков, так и для девочек. В детский набор входит 9 фигурок щенков спасателей. ', N'1.jpg'),
    (N'BPV4MM', 2, N'Конструктор Гарри Поттер Сова Букля 630 деталей совместим с lego harry potter, лего совместимый)', 1, 771, 2, 1, 2, 15, 26, N'Коллекционная модель Букля состоит из множества потрясающих элементов, а также специального механизма внутри. С его помощью можно плавно поднимать-опускать крылья птицы.', N'2.jpg'),
    (N'JVL42J', 3, N'Музыкальные инструменты для детей, ксилофон, барабаны, развивающие игрушки, игрушки для детей', 1, 2750, 2, 2, 3, 15, 0, N'Откройте мир музыки для вашего ребенка с этой уникальной игрушкой! Это многофункциональное музыкальное чудо объединяет в себе всё, что нужно для творческого развития.', N'3.jpg'),
    (N'F895RB', 4, N'Машинка игрушка диско шар светящаяся музыкальная', 1, 368, 3, 1, 4, 6, 7, N'Светящаяся музыкальная машина с диско шаром переливается разными цветами, играет ритмичные мелодии, объезжает препятствия и крутится, поэтому с ней точно не будет скучно.', N'4.jpg'),
    (N'3XBOTN', 5, N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track, с машинкой и удобным хранением, HTK16', 1, 3426, 3, 2, 1, 10, 21, N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track - это уникальная игра, которая позволит вам испытать себя и своих друзей в скорости и ловкости. Этот набор состоит из металлической дорожки с циклоном, которая создает потрясающий эффект и добавляет дополнительную сложность в игру.', N'5.jpg'),
    (N'3L7RCZ', 6, N'Игровой набор с деревянными машинками Стройплощадка Кран-Паркс, Junion', 1, 7400, 3, 3, 1, 15, 0, N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', N'6.jpg'),
    (N'S72AM3', 7, N'Синтезатор детский с микрофоном 61 клавиша', 1, 1749, 4, 3, 3, 10, 35, N'Откройте для ребенка дверь в мир музыки с детским синтезатором! Этот компактный инструмент с микрофоном станет верным другом для юных музыкантов, помогая им развивать творческий потенциал и получать удовольствие от игры.', N'7.jpg'),
    (N'2G3280', 8, N'Деревянный игровой набор JUNION Стройплощадка "Кран-Паркс" с подъёмным, строительным краном и машинками, 18 предметов, подвижные элементы', 1, 1624, 5, 3, 1, 9, 20, N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', N'8.jpg'),
    (N'MIO8YV', 9, N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', 1, 305, 5, 2, 3, 9, 31, N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', N'9.jpg'),
    (N'UER2QD', 10, N'Большой набор опытов и экспериментов для детей 14 в 1', 1, 2506, 5, 2, 1, 8, 27, N'Большой набор опытов и экспериментов для детей 14 в 1', N'10.jpg');

SET IDENTITY_INSERT dbo.PickupPoints ON;
INSERT INTO dbo.PickupPoints ([PickupPointId], [Address]) VALUES
    (1, N'420151, г. Лесной, ул. Вишневая, 32'),
    (2, N'125061, г. Лесной, ул. Подгорная, 8'),
    (3, N'630370, г. Лесной, ул. Шоссейная, 24'),
    (4, N'400562, г. Лесной, ул. Зеленая, 32'),
    (5, N'614510, г. Лесной, ул. Маяковского, 47'),
    (6, N'410542, г. Лесной, ул. Светлая, 46'),
    (7, N'620839, г. Лесной, ул. Цветочная, 8'),
    (8, N'443890, г. Лесной, ул. Коммунистическая, 1'),
    (9, N'603379, г. Лесной, ул. Спортивная, 46'),
    (10, N'603721, г. Лесной, ул. Гоголя, 41'),
    (11, N'410172, г. Лесной, ул. Северная, 13'),
    (12, N'614611, г. Лесной, ул. Молодежная, 50'),
    (13, N'454311, г.Лесной, ул. Новая, 19'),
    (14, N'660007, г.Лесной, ул. Октябрьская, 19'),
    (15, N'603036, г. Лесной, ул. Садовая, 4'),
    (16, N'394060, г.Лесной, ул. Фрунзе, 43'),
    (17, N'410661, г. Лесной, ул. Школьная, 50'),
    (18, N'625590, г. Лесной, ул. Коммунистическая, 20'),
    (19, N'625683, г. Лесной, ул. 8 Марта'),
    (20, N'450983, г.Лесной, ул. Комсомольская, 26'),
    (21, N'394782, г. Лесной, ул. Чехова, 3'),
    (22, N'603002, г. Лесной, ул. Дзержинского, 28'),
    (23, N'450558, г. Лесной, ул. Набережная, 30'),
    (24, N'344288, г. Лесной, ул. Чехова, 1'),
    (25, N'614164, г.Лесной,  ул. Степная, 30'),
    (26, N'394242, г. Лесной, ул. Коммунистическая, 43'),
    (27, N'660540, г. Лесной, ул. Солнечная, 25'),
    (28, N'125837, г. Лесной, ул. Шоссейная, 40'),
    (29, N'125703, г. Лесной, ул. Партизанская, 49'),
    (30, N'625283, г. Лесной, ул. Победы, 46'),
    (31, N'614753, г. Лесной, ул. Полевая, 35'),
    (32, N'426030, г. Лесной, ул. Маяковского, 44'),
    (33, N'450375, г. Лесной ул. Клубная, 44'),
    (34, N'625560, г. Лесной, ул. Некрасова, 12'),
    (35, N'630201, г. Лесной, ул. Комсомольская, 17'),
    (36, N'190949, г. Лесной, ул. Мичурина, 26');
SET IDENTITY_INSERT dbo.PickupPoints OFF;

SET IDENTITY_INSERT dbo.OrderStatuses ON;
INSERT INTO dbo.OrderStatuses ([StatusId], [StatusName]) VALUES
    (1, N'Завершен'),
    (2, N'Новый');
SET IDENTITY_INSERT dbo.OrderStatuses OFF;

SET IDENTITY_INSERT dbo.Orders ON;
INSERT INTO dbo.Orders ([OrderId], [OrderDate], [DeliveryDate], [PickupPointId], [UserId], [ReceiveCode], [StatusId]) VALUES
    (1, '20250227', '20250420', 1, 7, 901, 1),
    (2, '20240928', '20250421', 11, 8, 902, 1),
    (3, '20250321', '20250422', 2, 9, 903, 1),
    (4, '20250220', '20250423', 11, 10, 904, 1),
    (5, '20250317', '20250424', 2, 7, 905, 1),
    (6, '20250301', '20250425', 15, 8, 906, 1),
    (7, NULL, '20250426', 3, 9, 907, 1),
    (8, '20250331', '20250427', 19, 10, 908, 2),
    (9, '20250402', '20250428', 5, 9, 909, 2),
    (10, '20250403', '20250429', 19, 10, 910, 2);
SET IDENTITY_INSERT dbo.Orders OFF;

INSERT INTO dbo.OrderItems ([OrderId], [Article], [Quantity]) VALUES
    (1, N'PMEZMH', 2),
    (1, N'BPV4MM', 2),
    (2, N'JVL42J', 1),
    (2, N'F895RB', 1),
    (3, N'3XBOTN', 10),
    (3, N'3L7RCZ', 10),
    (4, N'S72AM3', 5),
    (4, N'2G3280', 4),
    (5, N'MIO8YV', 2),
    (5, N'UER2QD', 2),
    (6, N'PMEZMH', 2),
    (6, N'BPV4MM', 2),
    (7, N'JVL42J', 1),
    (7, N'F895RB', 1),
    (8, N'3XBOTN', 10),
    (8, N'3L7RCZ', 10),
    (9, N'S72AM3', 5),
    (9, N'2G3280', 4),
    (10, N'MIO8YV', 2),
    (10, N'UER2QD', 2);

COMMIT;
