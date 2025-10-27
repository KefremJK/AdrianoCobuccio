USE [DBAXYZ];
GO

CREATE PROCEDURE Proc_TotalTransac
    @Data_Inicial DATETIME,
	@Data_Final DATETIME,
	@Status_Transacao VARCHAR(10)
AS
BEGIN
	SELECT 
		T.Numero_Cartao, SUM(T.Valor_Transacao) as Valor_Total, COUNT(T.Id_Transacao) AS Quantidade_Transacoes, T.Status_Transacao
    FROM 
		TRANSAC T
    WHERE 
		(T.Data_transacao >= @Data_Inicial  AND 
		 T.Data_transacao <= @Data_Final) AND 
		 T.STATUS_TRANSACAO = @Status_Transacao
    GROUP BY 
		T.NUMERO_CARTAO, T.STATUS_TRANSACAO
	ORDER BY 
		T.NUMERO_CARTAO, T.STATUS_TRANSACAO
END;
GO

