USE DBAXYZ;
GO

CREATE VIEW vw_TotStatus
AS
SELECT T.Status_Transacao as Status , SUM(T.Valor_Transacao) as VlrTotal, Count(T.Id_Transacao) as QtdeTotal
FROM TRANSAC T
group by T.Status_Transacao
