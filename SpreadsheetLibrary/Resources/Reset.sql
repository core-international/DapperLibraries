IF NOT EXISTS (
		SELECT count(1)
		FROM INFORMATION_SCHEMA.TABLES
		WHERE table_name = 'ClassificaFastbook'
		)
BEGIN
	CREATE TABLE [dbo].[ClassificaFastbook] (
		[ISBN13] [nvarchar](13) NOT NULL
		,[Autore] [nvarchar](500) NULL
		,[Title] [nvarchar](500) NULL
		,[Editore] [nvarchar](500) NULL
		,[Prezzo] [decimal](14, 2) NULL
		,[Classifica] [int] NULL
		,[DataPubblicazione] [datetime] NULL
		,CONSTRAINT [PK_ClassificaFastbook] PRIMARY KEY CLUSTERED ([ISBN13] ASC) WITH (
			PAD_INDEX = OFF
			,STATISTICS_NORECOMPUTE = OFF
			,IGNORE_DUP_KEY = OFF
			,ALLOW_ROW_LOCKS = ON
			,ALLOW_PAGE_LOCKS = ON
			) ON [PRIMARY]
		) ON [PRIMARY]
END
ELSE
BEGIN
	DELETE
	FROM ClassificaFastbook
END;
INSERT [dbo].[ClassificaFastbook] ([ISBN13], [Autore], [Title], [Editore], [Prezzo], [Classifica], [DataPubblicazione]) VALUES (N'7290019486206', N'AUTORI ', N'Obbligo veritA espositore pien', N'The Purple Cow', CAST(146.06 AS Decimal(14, 2)), 1, CAST(N'2023-12-06T00:00:00.000' AS DateTime));
INSERT [dbo].[ClassificaFastbook] ([ISBN13], [Autore], [Title], [Editore], [Prezzo], [Classifica], [DataPubblicazione]) VALUES (N'8008324076932', N'AUTORI ', N'Barbie dream summer villa', N'Liscianigiochi', CAST(45.07 AS Decimal(14, 2)), 345, CAST(N'2021-09-30T00:00:00.000' AS DateTime));
INSERT [dbo].[ClassificaFastbook] ([ISBN13], [Autore], [Title], [Editore], [Prezzo], [Classifica], [DataPubblicazione]) VALUES (N'8008324089017', N'AUTORI ', N'Kids love monsters tenda scacc', N'Liscianigiochi', CAST(40.98 AS Decimal(14, 2)), 4, CAST(N'2021-09-30T00:00:00.000' AS DateTime));
INSERT [dbo].[ClassificaFastbook] ([ISBN13], [Autore], [Title], [Editore], [Prezzo], [Classifica], [DataPubblicazione]) VALUES (N'8008324092871', N'AUTORI ', N'Ludoteca carte bambini display', N'Liscianigiochi', CAST(95.94 AS Decimal(14, 2)), 10, CAST(N'2022-01-15T00:00:00.000' AS DateTime));
