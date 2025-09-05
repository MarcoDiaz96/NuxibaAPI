/*Usuario que menos tiempo ha estado logueado*/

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
UserDurations AS (
    SELECT
        User_id,
        SUM(DATEDIFF(SECOND, LoginTime, LogoutTime)) AS TotalSeconds
    FROM LogPairs
    GROUP BY User_id
)
SELECT TOP 1
    User_id,
    CONCAT(
        TotalSeconds / 86400, ' días, ',
        (TotalSeconds % 86400) / 3600, ' horas, ',
        (TotalSeconds % 3600) / 60, ' minutos, ',
        TotalSeconds % 60, ' segundos'
    ) AS TiempoTotal
FROM UserDurations
ORDER BY TotalSeconds ASC;  -- <-- ASC para el menor tiempo
