/*
-------------------------------------------------------------------------------
-- DATA SEEDING: UTM MARKET - PRODUCTOS 2025
-- ROL: Senior Database Architect
-- MERCADO: Retail México 2025 (Fidelidad Brand Footprint / ANAM)
-- DESCRIPCIÓN: Carga de 250 productos de alta rotación con precios reales.
-------------------------------------------------------------------------------
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

BEGIN TRY
    PRINT 'Iniciando limpieza y carga de datos semilla...';

    -- Limpieza previa para asegurar idempotencia
    DELETE FROM [dbo].[DetalleVenta];
    DELETE FROM [dbo].[Producto];
    
    -- Reiniciar el contador de identidad
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 0);

    -- Permitir inserción manual de IDs para control absoluto
    SET IDENTITY_INSERT [dbo].[Producto] ON;

    PRINT 'Insertando Bloque 1: Refrescos y Bebidas (1-50)...';
    INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
    (1, 'Coca-Cola Original 600ml', '7501055300075', 'Coca-Cola', 21.5000, 100),
    (2, 'Coca-Cola Sin Azúcar 600ml', '7501055365470', 'Coca-Cola', 19.0000, 85),
    (3, 'Pepsi Black 600ml', '7501031302734', 'Pepsi', 18.5000, 70),
    (4, 'Sidral Mundet 600ml', '7501055305339', 'Mundet', 18.0000, 60),
    (5, 'Sprite Limón 600ml', '7501055310869', 'Sprite', 18.0000, 55),
    (6, 'Fanta Naranja 600ml', '7501055320608', 'Fanta', 18.0000, 50),
    (7, 'Peñafiel Agua Mineral 600ml', '7501071115509', 'Peñafiel', 17.5000, 90),
    (8, 'Squirt 600ml', '7501071110016', 'Squirt', 18.0000, 65),
    (9, 'Manzanita Sol 600ml', '7501031301058', 'Manzanita Sol', 17.5000, 45),
    (10, 'Mirinda Naranja 600ml', '7501031302055', 'Mirinda', 17.5000, 40),
    (11, '7UP 600ml', '7501031311057', '7UP', 18.0000, 35),
    (12, 'Jarritos Sabor Tamarindo 600ml', '7501004800205', 'Jarritos', 16.5000, 50),
    (13, 'Jarritos Sabor Mandarina 600ml', '7501004800212', 'Jarritos', 16.5000, 50),
    (14, 'Coca-Cola Original 2.5L NR', '7501055304745', 'Coca-Cola', 42.0000, 120),
    (15, 'Coca-Cola Sin Azúcar 2.5L NR', '7501055365494', 'Coca-Cola', 38.0000, 80),
    (16, 'Pepsi 2.5L', '7501031302758', 'Pepsi', 36.5000, 100),
    (17, 'Sidral Mundet 2.5L', '7501055305353', 'Mundet', 35.0000, 70),
    (18, 'Peñafiel Naranjada 2L', '7501071165016', 'Peñafiel', 32.5000, 60),
    (19, 'Squirt 2L', '7501071110030', 'Squirt', 34.0000, 55),
    (20, 'Fanta Naranja 2.5L', '7501055320622', 'Fanta', 35.0000, 45),
    (21, 'Sprite Limón 2.5L', '7501055310883', 'Sprite', 35.0000, 40),
    (22, 'Jarritos Sabor Ponche 2L', '7501004800311', 'Jarritos', 28.5000, 30),
    (23, 'Topo Chico Agua Mineral 600ml', '7501055331109', 'Topo Chico', 24.5000, 50),
    (24, 'Agua Ciel 600ml', '7501055340156', 'Ciel', 12.0000, 200),
    (25, 'Agua Bonafont 600ml', '7506040500122', 'Bonafont', 13.5000, 180),
    (26, 'Agua Epura 600ml', '7501031311682', 'Epura', 11.5000, 150),
    (27, 'Ciel Exprim Limón 600ml', '7501055340170', 'Ciel', 16.5000, 60),
    (28, 'Levité Fresa 1L', '7506040510527', 'Bonafont', 22.0000, 50),
    (29, 'Gatorade Ponche 600ml', '7501031303021', 'Gatorade', 28.5000, 75),
    (30, 'Powerade Frutas Tropicales 600ml', '7501055350155', 'Powerade', 27.5000, 65),
    (31, 'Electrolit Coco 625ml', '7501108731115', 'Electrolit', 34.5000, 100),
    (32, 'Electrolit Fresa 625ml', '7501108731122', 'Electrolit', 34.5000, 100),
    (33, 'Monster Energy 473ml', '7501055365517', 'Monster', 48.0000, 40),
    (34, 'Red Bull Energy 250ml', '9002490100070', 'Red Bull', 52.0000, 30),
    (35, 'Jugos del Valle Durazno 413ml', '7501055325016', 'Del Valle', 19.5000, 50),
    (36, 'Jumex Néctar Mango 450ml', '7501013110258', 'Jumex', 18.5000, 55),
    (37, 'Boing Guayaba 500ml Glass', '7501021400112', 'Boing', 17.0000, 80),
    (38, 'Boing Mango 500ml Glass', '7501021400129', 'Boing', 17.0000, 80),
    (39, 'Arizon Té Verde 680ml', '613008713061', 'Arizona', 24.5000, 45),
    (40, 'Fuze Tea Limón 600ml', '7501055340194', 'Fuze Tea', 22.5000, 40),
    (41, 'Vive 100 Original 500ml', '7501004810112', 'Vive 100', 16.0000, 120),
    (42, 'Volt Blue Energy 473ml', '7501004810211', 'Volt', 21.0000, 100),
    (43, 'Victoria Cerveza 473ml Lata', '7501064110115', 'Victoria', 24.5000, 150),
    (44, 'Corona Extra 355ml Botella', '7501064191541', 'Corona', 21.0000, 200),
    (45, 'Modelo Especial 355ml Lata', '7501064192012', 'Modelo', 26.5000, 100),
    (46, 'Michelob Ultra 355ml Lata', '7501064195129', 'Michelob', 28.0000, 80),
    (47, 'Sol Cerveza 473ml Lata', '7501052300016', 'Sol', 22.5000, 90),
    (48, 'Tecate Original 473ml Lata', '7501052320113', 'Tecate', 23.5000, 180),
    (49, 'Heineken 355ml Lata', '7501052340111', 'Heineken', 27.5000, 70),
    (50, 'Indio Cerveza 473ml Lata', '7501052330112', 'Indio', 23.5000, 110);

    PRINT 'Insertando Bloque 2: Botanas (51-100)...';
    INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
    (51, 'Sabritas Original 42g', '7501011115613', 'Sabritas', 18.5000, 150),
    (52, 'Ruffles Queso 50g', '7501011131057', 'Sabritas', 19.0000, 120),
    (53, 'Doritos Nacho 61g', '7501011133327', 'Sabritas', 19.5000, 140),
    (54, 'Cheetos Torciditos 52g', '7501011111059', 'Sabritas', 15.0000, 160),
    (55, 'Tostitos Salsa Verde 65g', '7501011144408', 'Sabritas', 20.0000, 90),
    (56, 'Takis Fuego 65g', '7501030456513', 'Barcel', 19.0000, 180),
    (57, 'Chips Fuego 55g', '7501030467113', 'Barcel', 19.5000, 100),
    (58, 'Runners 60g', '7501030455011', 'Barcel', 16.5000, 85),
    (59, 'Churrumais con Limón 65g', '7501011111509', 'Sabritas', 14.5000, 120),
    (60, 'Pake-T-Xo 70g', '7501011166608', 'Sabritas', 22.0000, 70),
    (61, 'Cacahuates Mafer Salados 65g', '7501011122208', 'Mafer', 22.5000, 60),
    (62, 'Hot Nuts Original 50g', '7501030444114', 'Barcel', 17.5000, 110),
    (63, 'Kranky 40g', '7501000111213', 'Ricolino', 15.5000, 95),
    (64, 'Paleta Payaso 45g', '7501000122318', 'Ricolino', 19.5000, 80),
    (65, 'Bati-Bati 35g', '7501000133413', 'Ricolino', 12.0000, 150),
    (66, 'Bubulubu 35g', '7501000144518', 'Ricolino', 14.5000, 130),
    (67, 'Panditas Ricolino 45g', '7501000155613', 'Ricolino', 16.0000, 200),
    (68, 'Duvalín Trisabor 15g', '7501000166718', 'Ricolino', 6.5000, 300),
    (69, 'Pelon Pelo Rico 30g', '7501000177812', 'Hershey', 12.5000, 250),
    (70, 'Pulparindo Original 14g', '7501000188911', 'De La Rosa', 8.5000, 400),
    (71, 'Mazapán De La Rosa 28g', '7501000199016', 'De La Rosa', 9.5000, 500),
    (72, 'Skwinkles Rellenos 26g', '7501000122011', 'Lucas', 14.5000, 180),
    (73, 'Lucas Muecas Chamoy 24g', '7501000133112', 'Lucas', 15.5000, 150),
    (74, 'Kinder Sorpresa 20g', '80052760', 'Ferrero', 34.5000, 60),
    (75, 'Ferrero Rocher 3pzs', '80052765', 'Ferrero', 42.0000, 40),
    (76, 'Carlos V Chocolate 18g', '7501000155118', 'Nestlé', 12.5000, 220),
    (77, 'KitKat 41.5g', '7501000166224', 'Nestlé', 24.5000, 100),
    (78, 'Snickers 52g', '7501000177331', 'Mars', 26.5000, 90),
    (79, 'Milky Way 52g', '7501000188448', 'Mars', 26.5000, 80),
    (80, 'M&Ms Chocolate 47g', '7501000199555', 'Mars', 24.5000, 110),
    (81, 'Trident Yerba Buena 12s', '7501000111664', 'Trident', 18.5000, 150),
    (82, 'Clorets 12s', '7501000122770', 'Clorets', 19.5000, 140),
    (83, 'Halls Mentol 9s', '7501000133887', 'Halls', 14.5000, 200),
    (84, 'Mentos Mint 38g', '7501000144994', 'Mentos', 16.5000, 120),
    (85, 'Palomitas ACT II Mantequilla 80g', '7501000155001', 'ACT II', 22.5000, 70),
    (86, 'Botana Sol Sal y Limón 60g', '7501030411123', 'Barcel', 15.5000, 100),
    (87, 'Takis Blue Heat 65g', '7501030422234', 'Barcel', 20.5000, 80),
    (88, 'Doritos Flamin Hot 61g', '7501011133441', 'Sabritas', 21.5000, 110),
    (89, 'Sabritas Adobadas 42g', '7501011115620', 'Sabritas', 19.5000, 95),
    (90, 'Que Totis 50g', '7501000166113', 'Totis', 10.5000, 200),
    (91, 'Donitas Totis 25g', '7501000177220', 'Totis', 7.5000, 250),
    (92, 'Chicharrón Sabritas 30g', '7501011122116', 'Sabritas', 16.5000, 80),
    (93, 'Crujitos 50g', '7501011133112', 'Sabritas', 17.5000, 90),
    (94, 'Sabritones 60g', '7501011144224', 'Sabritas', 16.5000, 100),
    (95, 'Cacahuates Sabritas Sal 50g', '7501011155331', 'Sabritas', 16.5000, 150),
    (96, 'Japoneses Mafer 65g', '7501011166448', 'Mafer', 21.5000, 80),
    (97, 'Pop Karameladas 60g', '7501011177554', 'Sabritas', 24.5000, 60),
    (98, 'Rancheritos 60g', '7501011188667', 'Sabritas', 17.5000, 120),
    (99, 'Fritos Sal y Limón 60g', '7501011199770', 'Sabritas', 17.0000, 110),
    (100, 'Tostitos Flamin Hot 65g', '7501011122888', 'Sabritas', 21.5000, 85);

    PRINT 'Insertando Bloque 3: Lácteos y Panadería (101-150)...';
    INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
    (101, 'Leche Lala Entera 1L', '7501020511116', 'Lala', 28.5000, 100),
    (102, 'Leche Lala Deslactosada 1L', '7501020511123', 'Lala', 31.0000, 80),
    (103, 'Leche Alpura Clásica 1L', '7501017001019', 'Alpura', 27.5000, 90),
    (104, 'Leche Alpura Deslactosada 1L', '7501017001026', 'Alpura', 30.5000, 75),
    (105, 'Yoghurt Lala Fresa 220g', '7501020522228', 'Lala', 14.5000, 120),
    (106, 'Yoghurt Danone Bebible Fresa 220g', '7501032411114', 'Danone', 13.5000, 100),
    (107, 'Yakult 80ml', '7501046500118', 'Yakult', 11.5000, 200),
    (108, 'Queso Panela Lala 200g', '7501020533330', 'Lala', 48.0000, 40),
    (109, 'Mantequilla Gloria con Sal 90g', '7501004100114', 'Gloria', 24.5000, 60),
    (110, 'Media Crema Nestlé 190g', '7501059211117', 'Nestlé', 18.5000, 80),
    (111, 'Pan Blanco Bimbo Grande 680g', '7501000111114', 'Bimbo', 52.0000, 60),
    (112, 'Pan Integral Bimbo Grande 680g', '7501000111121', 'Bimbo', 58.0000, 40),
    (113, 'Medias Noches Bimbo 8pzs', '7501000122221', 'Bimbo', 46.5000, 50),
    (114, 'Pan para Hot Dog Bimbo 8pzs', '7501000133337', 'Bimbo', 48.0000, 45),
    (115, 'Donas Bimbo 4pzs', '7501000144443', 'Bimbo', 24.5000, 100),
    (116, 'Conchas Bimbo 2pzs', '7501000155559', 'Bimbo', 22.5000, 80),
    (117, 'Mantecadas Bimbo 4pzs', '7501000166665', 'Bimbo', 28.5000, 70),
    (118, 'Nito Bimbo 62g', '7501000177771', 'Bimbo', 18.5000, 150),
    (119, 'Gansito Marinela 50g', '7501000188887', 'Marinela', 19.5000, 140),
    (120, 'Pingüinos Marinela 80g', '7501000199993', 'Marinela', 24.5000, 120),
    (121, 'Choco Roles Marinela 67g', '7501000111107', 'Marinela', 22.5000, 100),
    (122, 'Barritas Fresa Marinela 67g', '7501000122213', 'Marinela', 18.5000, 130),
    (123, 'Príncipe Marinela 106g', '7501000133329', 'Marinela', 21.5000, 110),
    (124, 'Canelitas Marinela 90g', '7501000144435', 'Marinela', 17.5000, 95),
    (125, 'Triki-Trakes Marinela 85g', '7501000155541', 'Marinela', 18.5000, 90),
    (126, 'Galletas María Gamesa 170g', '7501000611119', 'Gamesa', 19.5000, 200),
    (127, 'Galletas Saladitas Gamesa 186g', '7501000622221', 'Gamesa', 22.5000, 150),
    (128, 'Galletas Chokis 57g', '7501000633333', 'Gamesa', 18.5000, 140),
    (129, 'Galletas Emperador Chocolate 101g', '7501000644446', 'Gamesa', 21.5000, 130),
    (130, 'Galletas Mamut 44g', '7501000655558', 'Gamesa', 12.5000, 250),
    (131, 'Leche Condensada La Lechera 375g', '7501059222229', 'Nestlé', 32.5000, 60),
    (132, 'Leche Evaporada Carnation Clavel 360g', '7501059233331', 'Nestlé', 24.5000, 100),
    (133, 'Huevo Blanco 12pzs', '7501111111111', 'Generico', 42.0000, 50),
    (134, 'Tortillas de Harina Tía Rosa 10pzs', '7501000166610', 'Tía Rosa', 28.5000, 120),
    (135, 'Doraditas Tía Rosa 110g', '7501000177726', 'Tía Rosa', 24.5000, 80),
    (136, 'Panqué de Nuez Bimbo 255g', '7501000188832', 'Bimbo', 48.5000, 40),
    (137, 'Bimbunuelos 66g', '7501000199948', 'Bimbo', 21.5000, 90),
    (138, 'Roles de Canela Bimbo 120g', '7501000111152', 'Bimbo', 26.5000, 70),
    (139, 'Submarinos Vainilla Marinela 105g', '7501000122268', 'Marinela', 22.5000, 85),
    (140, 'Sponch Marinela 120g', '7501000133374', 'Marinela', 24.5000, 60),
    (141, 'Leche Santa Clara Entera 1L', '7501055900015', 'Santa Clara', 34.5000, 50),
    (142, 'Leche Santa Clara Chocolate 200ml', '7501055900114', 'Santa Clara', 14.5000, 100),
    (143, 'Danonino Fresa 42g 4pzs', '7501032422226', 'Danone', 24.5000, 150),
    (144, 'Yoghurt Griego Oikos Fresa 150g', '7501032433338', 'Oikos', 22.5000, 60),
    (145, 'Gelatina Dany Fresa 100g', '7501032444440', 'Danone', 8.5000, 120),
    (146, 'Queso Philadelphia 190g', '7501020544445', 'Philadelphia', 52.5000, 45),
    (147, 'Crema Alpura 200ml', '7501017002016', 'Alpura', 21.5000, 70),
    (148, 'Leche Lala 100 Sin Lactosa 1L', '7501020555557', 'Lala', 36.5000, 40),
    (149, 'Yoghurt Vitalinea Sin Azúcar 217g', '7501032455552', 'Danone', 19.5000, 50),
    (150, 'Queso Americano Nutrileche 140g', '7501020566660', 'Nutrileche', 24.5000, 80);

    PRINT 'Insertando Bloque 4: Abarrotes (151-200)...';
    INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
    (151, 'Arroz Extra Verde Valle 900g', '7501071301117', 'Verde Valle', 38.5000, 100),
    (152, 'Frijol Negro Verde Valle 900g', '7501071302220', 'Verde Valle', 42.5000, 100),
    (153, 'Aceite Vegetal 1-2-3 1L', '7501006500011', '1-2-3', 44.5000, 80),
    (154, 'Aceite Nutrioli 1L', '7501045400112', 'Nutrioli', 52.0000, 60),
    (155, 'Azúcar Estándar Zulka 1kg', '7501006500110', 'Zulka', 34.5000, 150),
    (156, 'Sal de Mesa La Fina 1kg', '7501018101114', 'La Fina', 16.5000, 200),
    (157, 'Atún Herdez en Agua 130g', '7501003111111', 'Herdez', 22.5000, 120),
    (158, 'Atún Dolores en Aceite 130g', '7501014111117', 'Dolores', 21.5000, 120),
    (159, 'Chiles Jalapeños La Costeña 220g', '7501017001118', 'La Costeña', 18.5000, 100),
    (160, 'Frijoles Refritos Isadora 430g', '7501017002221', 'Isadora', 22.5000, 90),
    (161, 'Sopa Maruchan Pollo 64g', '041789001112', 'Maruchan', 16.5000, 250),
    (162, 'Pasta Barilla Spaghetti 500g', '7501001111113', 'Barilla', 19.5000, 80),
    (163, 'Pasta La Moderna Codo 200g', '7501018301118', 'La Moderna', 9.5000, 200),
    (164, 'Mayonesa McCormick con Limón 190g', '7501003311115', 'McCormick', 28.5000, 70),
    (165, 'Mostaza McCormick 215g', '7501003311221', 'McCormick', 16.5000, 60),
    (166, 'Salsa Catsup Del Monte 320g', '7501017003334', 'Del Monte', 19.5000, 80),
    (167, 'Salsa Valentina Etiqueta Amarilla 370ml', '7501011100015', 'Valentina', 14.5000, 150),
    (168, 'Salsa San Luis 370ml', '7501011100114', 'San Luis', 12.5000, 100),
    (169, 'Knorr Suiza Caldo de Pollo 8 cubos', '7501005111119', 'Knorr', 18.5000, 120),
    (170, 'Puré de Tomate Del Fuerte 210g', '7501003111227', 'Del Fuerte', 9.5000, 150),
    (171, 'Café Nescafé Clásico 42g', '7501058611116', 'Nestlé', 32.5000, 80),
    (172, 'Café Soluble Legal 180g', '7501001111229', 'Legal', 48.5000, 60),
    (173, 'Té McCormick Manzanilla 25 sobres', '7501003311337', 'McCormick', 24.5000, 50),
    (174, 'Chocolate Abuelita 90g 1 tablilla', '7501058611222', 'Nestlé', 18.5000, 100),
    (175, 'Chocomilk Chocolate 160g', '7501001111335', 'Chocomilk', 32.5000, 70),
    (176, 'Cereal Zucaritas Kellogg''s 490g', '7501008011119', 'Kellogg''s', 68.5000, 40),
    (177, 'Cereal Corn Flakes Kellogg''s 500g', '7501008011225', 'Kellogg''s', 54.5000, 45),
    (178, 'Mermelada McCormick Fresa 270g', '7501003311443', 'McCormick', 38.5000, 50),
    (179, 'Cajeta Coronado Quemada 370g', '7501001111441', 'Coronado', 52.5000, 40),
    (180, 'Crema de Cacahuate Aladino 425g', '7501001111557', 'Aladino', 64.5000, 30),
    (181, 'Harina de Maíz Maseca 1kg', '7501016601111', 'Maseca', 24.5000, 120),
    (182, 'Harina de Trigo Tres Estrellas 1kg', '7501018301224', 'Tres Estrellas', 22.5000, 100),
    (183, 'Elote Dorado Herdez 220g', '7501003111333', 'Herdez', 16.5000, 90),
    (184, 'Ensalada de Legumbres Herdez 220g', '7501003111449', 'Herdez', 14.5000, 80),
    (185, 'Champiñones Rebanados La Costeña 186g', '7501017004447', 'La Costeña', 22.5000, 60),
    (186, 'Vinagre Blanco La Costeña 530ml', '7501017005550', 'La Costeña', 12.5000, 70),
    (187, 'Mole Poblano Doña María 125g', '7501003111555', 'Doña María', 24.5000, 100),
    (188, 'Salsa Casera Herdez 210g', '7501003111661', 'Herdez', 16.5000, 110),
    (189, 'Avena 3 Minutos Quaker 400g', '7501001111663', 'Quaker', 28.5000, 80),
    (190, 'Grenetina Sayes 4 sobres', '7501001111779', 'Sayes', 18.5000, 60),
    (191, 'Polvo para Hornear Royal 110g', '7501001111885', 'Royal', 32.5000, 50),
    (192, 'Vainilla Molina 120ml', '7501001111991', 'Molina', 24.5000, 70),
    (193, 'Canela Entera Verde Valle 25g', '7501071303333', 'Verde Valle', 19.5000, 40),
    (194, 'Pimienta Negra Molida McCormick 40g', '7501003311559', 'McCormick', 22.5000, 50),
    (195, 'Lentejas Verde Valle 500g', '7501071304446', 'Verde Valle', 24.5000, 60),
    (196, 'Garbanzos Verde Valle 500g', '7501071305559', 'Verde Valle', 22.5000, 40),
    (197, 'Pasta La Moderna Letra 200g', '7501018301330', 'La Moderna', 9.5000, 150),
    (198, 'Arroz Integral Verde Valle 900g', '7501071306665', 'Verde Valle', 44.5000, 30),
    (199, 'Alimento para Perro Ganador Adulto 2kg', '7501001112004', 'Ganador', 115.0000, 20),
    (200, 'Alimento para Gato Whiskas Carne 1.4kg', '7501001112110', 'Whiskas', 125.0000, 15);

    PRINT 'Insertando Bloque 5: Higiene y Cuidado Personal (201-250)...';
    INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
    (201, 'Jabón Zote Blanco 400g', '7501021111117', 'La Corona', 22.5000, 100),
    (202, 'Jabón Zote Rosa 400g', '7501021111124', 'La Corona', 22.5000, 100),
    (203, 'Detergente Roma 1kg', '7501021111223', 'La Corona', 38.5000, 80),
    (204, 'Detergente Ariel Power Liquid 1L', '7501001112226', 'Ariel', 54.5000, 60),
    (205, 'Suavizante Downy Libre Enjuague 800ml', '7501001112332', 'Downy', 42.5000, 70),
    (206, 'Cloro Cloralex 950ml', '7501017006663', 'Cloralex', 18.5000, 120),
    (207, 'Limpiador Fabuloso Lavanda 1L', '7501035911116', 'Fabuloso', 24.5000, 90),
    (208, 'Lavatrastes Salvo Limón 750ml', '7501001112448', 'Salvo', 38.5000, 80),
    (209, 'Papel Higiénico Regio Aires de Frescura 4 rollos', '7501035911222', 'Regio', 28.5000, 150),
    (210, 'Papel Higiénico Pétalo Ultra Care 4 rollos', '7501035911338', 'Pétalo', 26.5000, 150),
    (211, 'Servilletas Pétalo 100pzs', '7501035911444', 'Pétalo', 19.5000, 120),
    (212, 'Toallas Femeninas Saba Confort 10pzs', '7501035911550', 'Saba', 24.5000, 100),
    (213, 'Pañales Huggies UltraConfort Etapa 3 40pzs', '7501035911666', 'Huggies', 215.0000, 30),
    (214, 'Shampoo Pantene Restauración 400ml', '7501001112554', 'Pantene', 68.5000, 40),
    (215, 'Shampoo Head & Shoulders Limpieza Renovadora 375ml', '7501001112660', 'Head & Shoulders', 72.5000, 40),
    (216, 'Jabón de Tocador Palmolive Naturals 120g', '7501035911772', 'Palmolive', 18.5000, 120),
    (217, 'Jabón de Tocador Dove Original 90g', '7501035911888', 'Dove', 24.5000, 100),
    (218, 'Pasta Dental Colgate Triple Acción 100ml', '7501035911994', 'Colgate', 32.5000, 80),
    (219, 'Cepillo Dental Colgate Premier 1pz', '7501035911000', 'Colgate', 16.5000, 60),
    (220, 'Desodorante Speed Stick Clinical 50g', '7501035911109', 'Speed Stick', 58.5000, 50),
    (221, 'Desodorante Lady Speed Stick 45g', '7501035911215', 'Lady Speed Stick', 42.5000, 50),
    (222, 'Rastrillo Gillette Prestobarba 3 2pzs', '7501001112776', 'Gillette', 48.5000, 70),
    (223, 'Crema Corporal Lubriderm Tapa Azul 400ml', '7501035911321', 'Lubriderm', 95.0000, 30),
    (224, 'Gel para Cabello Ego Black 200ml', '7501035911437', 'Ego', 24.5000, 60),
    (225, 'Insecticida Raid Casa y Jardín 400ml', '7501035911543', 'Raid', 85.0000, 40),
    (226, 'Fibras para Trastes Scotch-Brite 1pz', '7501035911659', 'Scotch-Brite', 16.5000, 100),
    (227, 'Escoba Económica 1pz', '7501035911765', 'Generico', 45.0000, 30),
    (228, 'Recogedor de Plástico 1pz', '7501035911871', 'Generico', 25.0000, 30),
    (229, 'Velas de Cera 12pzs', '7501035911987', 'Generico', 35.0000, 40),
    (230, 'Cerillos La Central 50 luces', '7501001112882', 'La Central', 12.5000, 200),
    (231, 'Encendedor Bic Maxi 1pz', '7501001112998', 'Bic', 22.5000, 100),
    (232, 'Pilas Duracell AA 4pzs', '7501001113001', 'Duracell', 115.0000, 40),
    (233, 'Pilas Energizer AAA 4pzs', '7501001113117', 'Energizer', 105.0000, 40),
    (234, 'Toallitas Húmedas Huggies 80pzs', '7501035911221', 'Huggies', 42.5000, 80),
    (235, 'Alcohol Etílico 250ml', '7501035911337', 'Generico', 18.5000, 100),
    (236, 'Algodón Protec 50g', '7501035911443', 'Protec', 16.5000, 80),
    (237, 'Curitas 10pzs', '7501035911559', 'Curitas', 14.5000, 150),
    (238, 'Pomada Campana 19g', '7501035911665', 'Campana', 18.5000, 100),
    (239, 'VapoRub 50g', '7501001113223', 'Vicks', 68.5000, 50),
    (240, 'Pepto Bismol 118ml', '7501001113339', 'Pepto Bismol', 75.0000, 40),
    (241, 'Aspirina 500mg 10 tabs', '7501035911771', 'Bayer', 32.5000, 100),
    (242, 'Alka-Seltzer 12 tabs', '7501035911887', 'Bayer', 38.5000, 100),
    (243, 'Condones Sico Original 3pzs', '7501035911993', 'Sico', 52.5000, 60),
    (244, 'Toallitas Desinfectantes Lysol 35pzs', '7501035911009', 'Lysol', 65.0000, 50),
    (245, 'Aromatizante Glade Aerosol 400ml', '7501035911115', 'Glade', 42.5000, 70),
    (246, 'Pinol Original 1L', '7501017007776', 'Pinol', 24.5000, 100),
    (247, 'Quitamanchas Vanish 450ml', '7501035911247', 'Vanish', 48.5000, 60),
    (248, 'Lavatrastes Axion Limón 400g', '7501035911248', 'Axion', 22.5000, 100),
    (249, 'Bolsas para Basura 10pzs', '7501035911249', 'Generico', 28.5000, 80),
    (250, 'Guantes de Látex 1 par', '7501035911250', 'Generico', 19.5000, 60);

    -- Finalizar inserción de identidad
    SET IDENTITY_INSERT [dbo].[Producto] OFF;

    -- Sincronizar el contador de identidad (Reseeding)
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 250);

    COMMIT TRANSACTION;
    PRINT 'Carga finalizada exitosamente. Total: 250 productos.';

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'ERROR: Se produjo un error durante la carga.';
    PRINT ERROR_MESSAGE();
END CATCH
