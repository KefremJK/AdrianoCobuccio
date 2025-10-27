USE [DBAXYZ];
GO

IF NOT EXISTS 
(SELECT * FROM sys.tables  
WHERE 
	name = N'TRANSAC' AND type = 'U') 
CREATE TABLE [dbo].[TRANSAC](
	[Id_Transacao] [Int] IDENTITY(1,1) PRIMARY KEY ,
	[Numero_Cartao] [numeric] (16,0) ,
	[Valor_Transacao] [numeric](18, 2) ,
	[Data_Transacao] [datetime] ,
	[Descricao] [varchar](255) ,
	[Status_Transacao] 
	[varchar](10))