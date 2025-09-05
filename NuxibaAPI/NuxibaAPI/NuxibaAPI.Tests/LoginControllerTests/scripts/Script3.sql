/*Promedio de logueo por mes por usuario*/

WITH LogPairs AS (
    SELECT
        l1.User_id,
        l1.Fecha AS LoginTime,
        MIN(l2.Fecha) AS LogoutTime
    FROM ccloglogin l1
    LEFT JOIN ccloglogin l2
        ON l1.User_id = l2.User_id
        AND l2.TipoMov = 0
        AND l2.Fecha > l1.Fecha
    WHERE l1.TipoMov = 1
    GROUP BY l1.User_id, l1.Fecha
),
UserMonthDurations AS (
    SELECT
        User_id,
        YEAR(LoginTime) AS Año,
        MONTH(LoginTime) AS Mes,
        DATEDIFF(SECOND, LoginTime, LogoutTime) AS SessionSeconds
    FROM LogPairs
)
SELECT
    User_id,
    Año,
    Mes,
    CONCAT(
        AVG(SessionSeconds) / 86400, ' días, ',
        (AVG(SessionSeconds) % 86400) / 3600, ' horas, ',
        (AVG(SessionSeconds) % 3600) / 60, ' minutos, ',
        AVG(SessionSeconds) % 60, ' segundos'
    ) AS PromedioTiempo
FROM UserMonthDurations
GROUP BY User_id, Año, Mes
ORDER BY User_id, Año, Mes;

