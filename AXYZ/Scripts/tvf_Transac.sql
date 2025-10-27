USE [DBAXYZ];
GO

CREATE FUNCTION dbo.tvf_Transac (
	@Data_Inicial DATETIME,
	@Data_Final DATETIME)
RETURNS TABLE
AS
RETURN
(
    SELECT
        T.Id_Transacao, T.Numero_Cartao, T.Valor_Transacao, T.Data_Transacao
        , (SELECT dbo.Func_CalculaCategoria(TRANSAC.Valor_Transacao)) AS Categoria
    FROM
        TRANSAC T
    WHERE 
		(T.Data_transacao >= @Data_Inicial  AND 
		 T.Data_transacao <= @Data_Final)  
);

