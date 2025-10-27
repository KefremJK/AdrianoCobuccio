USE [DBAXYZ];
GO

CREATE FUNCTION dbo.Func_CalculaCategoria (@Valor DECIMAL(10, 2))
RETURNS Varchar(10)
AS
BEGIN
	DECLARE @Categoria VARCHAR(10);
    
    IF @VALOR <500
	BEGIN
		SET @Categoria='Baixa';
	END
	ELSE IF @VALOR >= 500 AND @VALOR <=1000
	BEGIN
		SET @Categoria='Média';
	END
	ELSE IF @VALOR > 1000 AND @VALOR <=2000
	BEGIN
		SET @Categoria='Alta';
	END
	ELSE IF @VALOR > 2000
	BEGIN
		SET @Categoria='Premium';
	END
    RETURN @Categoria;
END;





